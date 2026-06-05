"""
Retrieval engine for the Inventor Interop RAG pipeline.

Three-layer retrieval (in order):
  1. Exact-name fast path — deterministic, fires when query contains a known API name
  2. Parent-constrained search — Azure query filtered to current_type's chunks
  3. Full corpus search — fallback when no anchor or constraint found

Layers 2 & 3 issue an Azure AI Search hybrid query: vector (query embedding) +
keyword (BM25 over `content`) fused by Azure's RRF, then reranked by the semantic
ranker. The confidence gate uses the semantic @search.rerankerScore (range 0-4).
Results are rehydrated from corpus_chunks.json by chunk_id.
"""

import json
import re
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from config import (
    PIPELINE_DIR, EMBED_MODEL, TOP_K, DEFAULT_INTENT,
    SEMANTIC_CONFIG_NAME, SCORING_PROFILE_NAME, VECTOR_FIELD, RERANK_THRESHOLD,
    make_openai_client, make_search_client,
)
from intent import classify_intent

import openai

CORPUS_CHUNKS_PATH = PIPELINE_DIR / "corpus_chunks.json"

# ── Lazy singletons ──────────────────────────────────────────────────────────

_openai_client:  openai.OpenAI | None    = None
_search_client                           = None
_corpus_chunks:  list[dict] | None       = None
_chunk_by_id:    dict[str, dict] | None  = None


def _get_openai():
    global _openai_client
    if _openai_client is None:
        _openai_client = make_openai_client()
    return _openai_client


def _get_search_client():
    global _search_client
    if _search_client is None:
        _search_client = make_search_client()
    return _search_client


def _get_corpus() -> tuple[list[dict], dict[str, dict]]:
    global _corpus_chunks, _chunk_by_id
    if _corpus_chunks is None:
        _corpus_chunks = json.loads(CORPUS_CHUNKS_PATH.read_text(encoding='utf-8'))
        _chunk_by_id   = {c["chunk_id"]: c for c in _corpus_chunks}
    return _corpus_chunks, _chunk_by_id


# ── Embed query ──────────────────────────────────────────────────────────────

def _embed(text: str) -> list[float]:
    resp = _get_openai().embeddings.create(model=EMBED_MODEL, input=[text])
    return resp.data[0].embedding


# ── Full-name indexes (built lazily from corpus) ─────────────────────────────

_member_index: dict[str, list[str]] | None = None  # lower(member name) -> [chunk_id]
_type_index:   dict[str, str]       | None = None   # lower(type name)   -> __type__ chunk_id


def _get_name_indexes() -> tuple[dict[str, list[str]], dict[str, str]]:
    global _member_index, _type_index
    if _member_index is None:
        corpus, _ = _get_corpus()
        _member_index = {}
        _type_index   = {}
        for c in corpus:
            meta = c.get("metadata", {})
            if meta.get("chunk_type") == "member":
                key = meta.get("member_name", "").lower()
                if key:
                    _member_index.setdefault(key, []).append(c["chunk_id"])
            elif meta.get("chunk_type") == "type":
                _type_index[meta.get("type_name", "").lower()] = c["chunk_id"]
    return _member_index, _type_index


# ── Layer 1: Exact-name fast path ────────────────────────────────────────────

_DOTTED_RE = re.compile(r'([A-Za-z_]\w*)\.([A-Za-z_]\w*)')
_WORD_RE   = re.compile(r'[A-Za-z_]\w*')

# COM collections expose their accessor as `.Item` (the name the LLM and recipes
# use), but the decompiled interop names the C# `this[...]` indexer `__indexer__`.
# These member names all alias to the type's indexer chunk in the exact layer.
_INDEXER_ALIASES = {"Item", "get_Item", "ItemByName"}


def exact_name_lookup(query: str, current_type: str | None) -> list[dict] | None:
    """
    High-confidence deterministic lookup. Fires only when the query names a
    specific API identifier, otherwise returns None so the hybrid layer runs.

    Confidence order:
      1. Dotted 'Type.Member' that resolves to a real chunk  (strongest)
      2. A whole query word that exactly equals a member name, disambiguated
         by the current_type anchor
    """
    _, chunk_by_id = _get_corpus()
    member_index, _ = _get_name_indexes()

    # 1) Dotted Type.Member
    dotted: list[str] = []
    for type_part, member_part in _DOTTED_RE.findall(query):
        cid = f"{type_part}::{member_part}"
        if cid in chunk_by_id:
            dotted.append(cid)
        elif member_part in _INDEXER_ALIASES:
            # Alias `.Item` / `.get_Item` / `.ItemByName` to the type's indexer.
            # Try the canonical `::Item` first (in case the corpus was rebuilt with
            # the rename), then fall back to the raw `::__indexer__`.
            for alias_cid in (f"{type_part}::Item", f"{type_part}::__indexer__"):
                if alias_cid in chunk_by_id:
                    dotted.append(alias_cid)
                    break
    if dotted:
        seen = list(dict.fromkeys(dotted))
        return [chunk_by_id[c] for c in seen[:TOP_K]]

    # 2) Exact member-name word match (only trustworthy when anchored)
    words = {w.lower() for w in _WORD_RE.findall(query)}
    member_cids: list[str] = []
    for w in words:
        member_cids.extend(member_index.get(w, []))

    if member_cids and current_type:
        anchored = [c for c in member_cids
                    if chunk_by_id[c]["metadata"].get("type_name") == current_type]
        if anchored:
            seen = list(dict.fromkeys(anchored))
            return [chunk_by_id[c] for c in seen[:TOP_K]]

    return None  # fall through to hybrid search


# ── Layer 2+3: Azure hybrid + semantic search ────────────────────────────────

def _escape_odata(value: str) -> str:
    """Escape a string literal for an OData $filter (single-quote -> '')."""
    return value.replace("'", "''")


def hybrid_search(
    query:       str,
    top_k:       int = TOP_K,
    filter_expr: str | None = None,
) -> tuple[list[dict], float | None]:
    """Azure AI Search hybrid query: vector + keyword fused by Azure RRF, then
    reranked by the semantic ranker. Optionally constrained by an OData filter.

    Azure owns the fusion; we only embed the query and rehydrate the returned
    chunk_ids from corpus_chunks.json. Returns (chunks, top_reranker_score).
    top_reranker_score (range 0-4, higher = better) is the confidence signal;
    None if there were no hits.
    """
    from azure.search.documents.models import VectorizedQuery

    _, chunk_by_id = _get_corpus()
    client = _get_search_client()

    vector_query = VectorizedQuery(
        vector=_embed(query),
        k_nearest_neighbors=top_k * 4,
        fields=VECTOR_FIELD,
    )
    results = client.search(
        search_text=query,
        vector_queries=[vector_query],
        query_type="semantic",
        semantic_configuration_name=SEMANTIC_CONFIG_NAME,
        scoring_profile=SCORING_PROFILE_NAME,
        filter=filter_expr,
        select=["chunk_id"],
        top=top_k,
    )

    # Semantic results arrive ordered by rerankerScore (best first).
    chunks: list[dict] = []
    top_reranker: float | None = None
    for r in results:
        if top_reranker is None:
            top_reranker = r.get("@search.reranker_score")
        cid = r.get("chunk_id")
        if cid in chunk_by_id:
            chunks.append(chunk_by_id[cid])
    return chunks, top_reranker


# ── Verification guard ───────────────────────────────────────────────────────

def _verify(chunk: dict, current_type: str | None) -> bool:
    """Return True if the chunk is plausibly relevant given current_type."""
    if current_type is None:
        return True
    type_name = chunk.get("metadata", {}).get("type_name", "")
    return type_name == current_type


# ── Indexer-rank promotion ──────────────────────────────────────────────────

def _promote_indexer_if_collection_intent(
    chunks: list[dict], intent: str,
) -> list[dict]:
    """
    For NAVIGATE_COLLECTION queries, when the dense+sparse search returns the
    collection's overview chunk (Type::__type__) as top-1 and the matching
    indexer (Type::__indexer__) sits at rank 2-N, swap them.  The indexer is
    almost always the actually-useful API for iteration, but the type chunk
    out-scores it because its text is longer and contains the member list.

    Conservative: only fires when (a) intent is NAVIGATE_COLLECTION,
    (b) top-1 is a type chunk, and (c) there is an indexer for that same type
    later in the results.  Avoids regressing mixed queries like "iterate X and
    read its .Name" where the real answer is a member chunk, not the indexer.
    """
    if intent != "NAVIGATE_COLLECTION" or len(chunks) < 2:
        return chunks
    top_meta = chunks[0].get("metadata", {})
    if top_meta.get("chunk_type") != "type":
        return chunks
    top_type = top_meta.get("type_name")
    if not top_type:
        return chunks
    for i in range(1, len(chunks)):
        m = chunks[i].get("metadata", {})
        if ((m.get("member_kind") == "indexer" or m.get("member_name") == "__indexer__")
                and m.get("type_name") == top_type):
            # Swap: indexer to front, everything else preserved in order
            return [chunks[i]] + chunks[:i] + chunks[i + 1 :]
    return chunks


# ── Main retrieve() ──────────────────────────────────────────────────────────

_REVIEW_LOG: list[dict] = []

# Semantic reranker-score threshold below which a match is considered weak.
# rerankerScore ranges 0-4 (higher = better); see config.RERANK_THRESHOLD.
# Calibrate per corpus by spot-checking known hits vs misses.
CONFIDENCE_THRESHOLD = RERANK_THRESHOLD


def retrieve(
    query:                str,
    current_type:         str | None  = None,
    intent:               str | None  = None,
    top_k:                int         = TOP_K,
    confidence_threshold: float       = CONFIDENCE_THRESHOLD,
) -> tuple[list[dict], str]:
    """
    Returns (chunks, layer_fired) where layer_fired is one of:
      "exact"               -- deterministic full-identifier match (always confident)
      "constrained"         -- Azure hybrid search filtered to current_type chunks
      "full"                -- Azure hybrid search over whole corpus
      "no_confident_match"  -- top rerankerScore < threshold; results returned but
                               the caller should treat them as low-confidence guesses
      "full_unverified"     -- verification failed; results returned, logged for review

    If `intent` is None it is auto-classified from the query via
    intent.classify_intent. It is used only for indexer-promotion and reporting
    now -- Azure AI Search owns hybrid fusion.

    The confidence gate (top rerankerScore < confidence_threshold) only applies
    to hybrid (constrained / full) layers. Exact-name matches are never gated.
    """
    if intent is None:
        intent = classify_intent(query)

    # ── Layer 1: Exact-name fast path (always confident) ──────────────────────
    exact = exact_name_lookup(query, current_type)
    if exact:
        return exact, "exact"

    # ── Layer 2: Parent-constrained hybrid search (Azure $filter) ─────────────
    if current_type:
        filter_expr = f"type_name eq '{_escape_odata(current_type)}'"
        results, top_score = hybrid_search(query, top_k=top_k, filter_expr=filter_expr)
        results = _promote_indexer_if_collection_intent(results, intent)
        verified = [r for r in results if _verify(r, current_type)]
        if verified:
            if top_score is not None and top_score < confidence_threshold:
                return verified, "no_confident_match"
            return verified, "constrained"

    # ── Layer 3: Full corpus search ───────────────────────────────────────────
    results, top_score = hybrid_search(query, top_k=top_k)
    results = _promote_indexer_if_collection_intent(results, intent)
    verified = [r for r in results if _verify(r, current_type)]
    if verified:
        if top_score is not None and top_score < confidence_threshold:
            return verified, "no_confident_match"
        return verified, "full"

    # Fallback: return unverified results but log for review
    _REVIEW_LOG.append({
        "query":        query,
        "current_type": current_type,
        "intent":       intent,
        "results":      [r["chunk_id"] for r in results],
        "reason":       "verification_failed",
        "top_reranker_score": top_score,
    })
    return results, "full_unverified"


# ── Pretty-print result ───────────────────────────────────────────────────────

def _reach_path(chunk: dict) -> str:
    """Full path to reach this chunk = chain-to-owner + member suffix."""
    chain = chunk.get("_access_chain", "")
    meta  = chunk.get("metadata", {})
    if meta.get("chunk_type") != "member":
        return chain
    member = meta.get("member_name", "")
    if meta.get("member_kind") == "indexer" or member == "__indexer__":
        return f"{chain}[index]"
    return f"{chain}.{member}" if chain else member


def format_result(chunks: list[dict], layer: str, max_desc: int = 280) -> str:
    lines = [f"[Layer: {layer}]  {len(chunks)} result(s)\n"]
    for i, chunk in enumerate(chunks, 1):
        meta = chunk.get("metadata", {})
        tn = meta.get("type_name", "?")
        mn = meta.get("member_name", "__type__")
        rt = meta.get("return_type", "")
        rt_str = f" -> {rt}" if rt else ""
        lines.append(f"  {i}. [{chunk['chunk_type']}] {tn}::{mn}{rt_str}")
        lines.append(f"       path : {_reach_path(chunk)}")
        text = chunk.get("text_for_embedding", "")
        if len(text) > max_desc:
            text = text[:max_desc] + "..."
        lines.append(f"       desc : {text}")
    return "\n".join(lines)


# ── CLI for ad-hoc queries ───────────────────────────────────────────────────

if __name__ == "__main__":
    import argparse

    parser = argparse.ArgumentParser(description="Query the Inventor Interop RAG index")
    parser.add_argument("query",        help="Natural-language query")
    parser.add_argument("--type",       default=None,         help="Current type anchor (e.g. Sheet)")
    parser.add_argument("--intent",     default=DEFAULT_INTENT, help="Step intent class")
    parser.add_argument("--top-k",      type=int, default=TOP_K)
    args = parser.parse_args()

    results, layer = retrieve(args.query, current_type=args.type, intent=args.intent, top_k=args.top_k)
    print(format_result(results, layer))
