"""
Retrieval engine for the Inventor Interop RAG pipeline.

Three-layer retrieval (in order):
  1. Exact-name fast path — deterministic, fires when query contains a known API name
  2. Parent-constrained search — shrinks search space to current_type's chunks
  3. Full corpus search — fallback when no anchor or constraint found

Hybrid scoring: dense (ChromaDB cosine) + sparse (BM25) fused via weighted RRF.
Weights depend on the step's declared intent (NAVIGATE_TYPE, READ_PROPERTY, etc.).
"""

import json
import os
import pickle
import re
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from config import (
    CHROMA_DIR, PIPELINE_DIR,
    EMBED_MODEL, CHROMA_COLLECTION, TOP_K, BM25_TOP_K,
    INTENT_WEIGHTS, DEFAULT_INTENT, make_openai_client,
)
from intent import classify_intent

import openai
import chromadb

CORPUS_CHUNKS_PATH = PIPELINE_DIR / "corpus_chunks.json"
BM25_INDEX_PATH    = PIPELINE_DIR / "bm25_index.pkl"

# ── Lazy singletons ──────────────────────────────────────────────────────────

_openai_client:  openai.OpenAI | None         = None
_chroma_col:     chromadb.Collection | None   = None
_corpus_chunks:  list[dict] | None            = None
_chunk_by_id:    dict[str, dict] | None       = None
_bm25_obj       = None
_bm25_ids:       list[str] | None             = None


def _get_openai():
    global _openai_client
    if _openai_client is None:
        _openai_client = make_openai_client()
    return _openai_client


def _get_chroma() -> chromadb.Collection:
    global _chroma_col
    if _chroma_col is None:
        client    = chromadb.PersistentClient(path=str(CHROMA_DIR))
        _chroma_col = client.get_collection(CHROMA_COLLECTION)
    return _chroma_col


def _get_corpus() -> tuple[list[dict], dict[str, dict]]:
    global _corpus_chunks, _chunk_by_id
    if _corpus_chunks is None:
        _corpus_chunks = json.loads(CORPUS_CHUNKS_PATH.read_text(encoding='utf-8'))
        _chunk_by_id   = {c["chunk_id"]: c for c in _corpus_chunks}
    return _corpus_chunks, _chunk_by_id


def _get_bm25():
    global _bm25_obj, _bm25_ids
    if _bm25_obj is None:
        payload   = pickle.loads(BM25_INDEX_PATH.read_bytes())
        _bm25_obj = payload["bm25"]
        _bm25_ids = payload["chunk_ids"]
    return _bm25_obj, _bm25_ids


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


# ── Layer 2+3: Hybrid search ─────────────────────────────────────────────────

def _bm25_search(query: str, allowed_ids: set[str] | None = None) -> list[str]:
    """Returns ranked chunk_ids from BM25, optionally filtered to allowed_ids."""
    bm25, ids = _get_bm25()
    scores = bm25.get_scores(query.lower().split())

    ranked = sorted(enumerate(scores), key=lambda x: x[1], reverse=True)
    result: list[str] = []
    for idx, score in ranked:
        if score <= 0:
            break
        cid = ids[idx]
        if allowed_ids is None or cid in allowed_ids:
            result.append(cid)
        if len(result) >= BM25_TOP_K:
            break
    return result


def _dense_search(
    query_vec: list[float],
    n_results: int,
    where: dict | None = None,
) -> tuple[list[str], list[float]]:
    """Returns (ranked chunk_ids, cosine distances) from ChromaDB dense search.
    Cosine distance: 0 = identical, ~1 = orthogonal/unrelated."""
    col = _get_chroma()
    kwargs: dict = {"query_embeddings": [query_vec], "n_results": n_results}
    if where:
        kwargs["where"] = where
    results = col.query(**kwargs)
    if not results["ids"] or not results["ids"][0]:
        return [], []
    return results["ids"][0], (results.get("distances") or [[]])[0]


def _weighted_rrf(
    dense_ids: list[str],
    sparse_ids: list[str],
    intent:     str,
    k:          int = 60,
) -> list[str]:
    """Fuse dense + sparse ranked lists via weighted Reciprocal Rank Fusion."""
    dw, sw = INTENT_WEIGHTS.get(intent, INTENT_WEIGHTS[DEFAULT_INTENT])
    scores: dict[str, float] = {}

    for rank, cid in enumerate(dense_ids):
        scores[cid] = scores.get(cid, 0.0) + dw / (k + rank + 1)
    for rank, cid in enumerate(sparse_ids):
        scores[cid] = scores.get(cid, 0.0) + sw / (k + rank + 1)

    return sorted(scores, key=scores.__getitem__, reverse=True)


def hybrid_search(
    query:        str,
    intent:       str,
    top_k:        int = TOP_K,
    allowed_ids:  set[str] | None = None,
    where_filter: dict | None = None,
) -> tuple[list[dict], float | None]:
    """Dense + sparse + weighted RRF over the (optionally filtered) corpus.

    Returns (chunks, top_dense_distance). top_dense_distance is the cosine
    distance of the best-matching dense result *after* anchor filtering --
    used by the confidence gate. None if no dense hits.
    """
    _, chunk_by_id = _get_corpus()

    query_vec = _embed(query)
    dense_ids, dense_dists = _dense_search(query_vec, n_results=top_k * 4, where=where_filter)
    sparse_ids = _bm25_search(query, allowed_ids=allowed_ids)

    # Map id -> distance, then optionally filter to anchor scope
    dense_dist_by_id = {cid: d for cid, d in zip(dense_ids, dense_dists)}
    if allowed_ids:
        dense_ids = [cid for cid in dense_ids if cid in allowed_ids]

    # Best distance after filtering -- this is the confidence signal
    top_dense_dist = dense_dist_by_id.get(dense_ids[0]) if dense_ids else None

    fused = _weighted_rrf(dense_ids, sparse_ids, intent)[:top_k]
    chunks = [chunk_by_id[cid] for cid in fused if cid in chunk_by_id]
    return chunks, top_dense_dist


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

# Cosine-distance threshold above which a dense match is considered weak.
# Calibrated against the eval set via calibrate_confidence.py:
#   - hit distances ranged 0.18 - 0.36
#   - negative-case distance: 0.55
#   - 0.45 sits in the 0.19-wide gap with clear margin on both sides.
# 0 = identical, 1 = orthogonal. Re-calibrate per corpus as the eval set grows.
CONFIDENCE_THRESHOLD = 0.45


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
      "constrained"         -- hybrid search scoped to current_type chunks
      "full"                -- hybrid search over whole corpus
      "no_confident_match"  -- best dense distance > threshold; results returned but
                               the caller should treat them as low-confidence guesses
      "full_unverified"     -- verification failed; results returned, logged for review

    If `intent` is None it is auto-classified from the query via
    intent.classify_intent. Callers (including the eventual FastAPI service)
    should leave it None unless they have a specific reason to override.

    The confidence gate only applies to hybrid (constrained / full) layers.
    Exact-name matches are deterministic and never gated.
    """
    if intent is None:
        intent = classify_intent(query)

    corpus_chunks, chunk_by_id = _get_corpus()

    # ── Layer 1: Exact-name fast path (always confident) ──────────────────────
    exact = exact_name_lookup(query, current_type)
    if exact:
        return exact, "exact"

    # ── Layer 2: Parent-constrained hybrid search ─────────────────────────────
    if current_type:
        allowed = {c["chunk_id"] for c in corpus_chunks
                   if c.get("metadata", {}).get("type_name") == current_type}
        if allowed:
            results, top_dist = hybrid_search(query, intent, top_k=top_k, allowed_ids=allowed)
            results = _promote_indexer_if_collection_intent(results, intent)
            verified = [r for r in results if _verify(r, current_type)]
            if verified:
                if top_dist is not None and top_dist > confidence_threshold:
                    return verified, "no_confident_match"
                return verified, "constrained"

    # ── Layer 3: Full corpus search ───────────────────────────────────────────
    results, top_dist = hybrid_search(query, intent, top_k=top_k)
    results = _promote_indexer_if_collection_intent(results, intent)
    verified = [r for r in results if _verify(r, current_type)]
    if verified:
        if top_dist is not None and top_dist > confidence_threshold:
            return verified, "no_confident_match"
        return verified, "full"

    # Fallback: return unverified results but log for review
    _REVIEW_LOG.append({
        "query":        query,
        "current_type": current_type,
        "intent":       intent,
        "results":      [r["chunk_id"] for r in results],
        "reason":       "verification_failed",
        "top_dense_distance": top_dist,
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
