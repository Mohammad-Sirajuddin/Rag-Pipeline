"""
Pass 3 -- Embed chunks with text-embedding-3-large (Azure or OpenAI) and
index in ChromaDB.

Production features:
  - Content-hash cache: skip re-embedding chunks whose text_for_embedding
    is unchanged since last build (keyed by model + SHA-256). Future re-runs
    are near-free.
  - Checkpointing: persist cache every N batches; a crashed run resumes
    without losing the embedded vectors so far.
  - Retry with exponential backoff: handles transient 429 / 5xx errors.

Also writes (always rebuilt fresh, derived from current chunks):
  corpus_chunks.json
  bm25_index.pkl
"""

import hashlib
import json
import os
import pickle
import sys
import time
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from config import (
    ENRICHED_JSON_DIR, CHROMA_DIR, PIPELINE_DIR,
    EMBED_MODEL, CHROMA_COLLECTION, TOP_K, OPENAI_PROVIDER, make_openai_client,
)

import openai
import chromadb
from rank_bm25 import BM25Okapi

CORPUS_CHUNKS_PATH    = PIPELINE_DIR / "corpus_chunks.json"
BM25_INDEX_PATH       = PIPELINE_DIR / "bm25_index.pkl"
EMBEDDING_CACHE_PATH  = PIPELINE_DIR / "embedding_cache.pkl"

EMBED_BATCH      = 100   # chunks per API call
RATE_SLEEP       = 0.3   # seconds between successful batches
MAX_RETRIES      = 5     # per-batch retry on 429 / 5xx
CHECKPOINT_EVERY = 5     # save cache every N batches


# ── Load enriched chunks ─────────────────────────────────────────────────────

def load_all_chunks(enriched_dir: Path) -> list[dict]:
    chunks: list[dict] = []
    for f in enriched_dir.glob("*.json"):
        data = json.loads(f.read_text(encoding='utf-8'))
        for chunk in data.get("chunks", []):
            chunk["_type_kind"]    = data["kind"]
            chunk["_access_chain"] = " > ".join(data.get("access_chain", []))
            chunks.append(chunk)
    return chunks


# ── Content-hash cache ───────────────────────────────────────────────────────

def _text_hash(text: str) -> str:
    return hashlib.sha256(text.encode("utf-8")).hexdigest()


def _load_cache() -> dict:
    """Cache layout: {model_name: {text_hash: vector}}."""
    if not EMBEDDING_CACHE_PATH.exists():
        return {}
    try:
        return pickle.loads(EMBEDDING_CACHE_PATH.read_bytes())
    except Exception as exc:
        print(f"  [WARN] failed to load cache ({exc!r}); starting fresh")
        return {}


def _save_cache(cache: dict) -> None:
    tmp = EMBEDDING_CACHE_PATH.with_suffix(".pkl.tmp")
    tmp.write_bytes(pickle.dumps(cache))
    tmp.replace(EMBEDDING_CACHE_PATH)


# ── OpenAI / Azure batch embedder with retry ─────────────────────────────────

def _embed_batch_with_retry(client, texts: list[str], model: str) -> list[list[float]]:
    last_exc: Exception | None = None
    for attempt in range(MAX_RETRIES):
        try:
            resp = client.embeddings.create(model=model, input=texts)
            return [d.embedding for d in resp.data]
        except openai.BadRequestError as exc:
            # 400 = caller's fault (oversized input, malformed call). Don't retry.
            print(f"    [non-retryable 400] {exc}")
            raise
        except Exception as exc:
            last_exc = exc
            wait = 2 ** attempt  # 1, 2, 4, 8, 16 seconds
            print(f"    [retry {attempt+1}/{MAX_RETRIES}] {type(exc).__name__}: {exc} -- waiting {wait}s")
            time.sleep(wait)
    raise RuntimeError(f"embedding failed after {MAX_RETRIES} retries") from last_exc


# ── Cached embedder over all chunks ──────────────────────────────────────────

def embed_all_cached(
    chunks: list[dict], client, model: str, no_cache: bool = False,
) -> tuple[list[list[float]], dict]:
    """
    Embed every chunk. Returns (vectors_in_chunk_order, stats).
    Reuses any cached vectors (keyed by model + SHA-256 of text_for_embedding).
    Saves the cache to disk every CHECKPOINT_EVERY batches.
    """
    cache       = {} if no_cache else _load_cache()
    model_cache = cache.setdefault(model, {})

    hashes        = [_text_hash(c["text_for_embedding"]) for c in chunks]
    need_indices  = [i for i, h in enumerate(hashes) if h not in model_cache]
    n_cached      = len(chunks) - len(need_indices)
    print(f"  Cache hits  : {n_cached} / {len(chunks)} ({n_cached / max(1, len(chunks)):.0%})")
    print(f"  To embed    : {len(need_indices)}")

    if need_indices:
        batches = [need_indices[i : i + EMBED_BATCH]
                   for i in range(0, len(need_indices), EMBED_BATCH)]
        total_b = len(batches)
        for bi, batch_inds in enumerate(batches, 1):
            texts = [chunks[i]["text_for_embedding"] for i in batch_inds]
            print(f"  [batch {bi:>3}/{total_b}]  embedding {len(texts):>3} chunks ...", flush=True)
            vectors = _embed_batch_with_retry(client, texts, model)
            for idx, vec in zip(batch_inds, vectors):
                model_cache[hashes[idx]] = vec
            if bi % CHECKPOINT_EVERY == 0 or bi == total_b:
                _save_cache(cache)
                print(f"    [checkpoint] cache now {len(model_cache):>5} vectors")
            if bi < total_b:
                time.sleep(RATE_SLEEP)

    vectors_in_order = [model_cache[h] for h in hashes]
    stats = {
        "cache_hits":   n_cached,
        "newly_embedded": len(need_indices),
        "total_chunks": len(chunks),
        "cache_size":   len(model_cache),
    }
    return vectors_in_order, stats


# ── ChromaDB upsert ──────────────────────────────────────────────────────────

def upsert_chroma(
    chunks:     list[dict],
    embeddings: list[list[float]],
    collection: chromadb.Collection,
) -> None:
    ids        = [c["chunk_id"]           for c in chunks]
    documents  = [c["text_for_embedding"] for c in chunks]
    metadatas  = [c["metadata"]           for c in chunks]
    collection.upsert(ids=ids, embeddings=embeddings, documents=documents, metadatas=metadatas)
    print(f"  Upserted {len(ids)} chunks into ChromaDB collection.")


# ── BM25 index ───────────────────────────────────────────────────────────────

def build_bm25(chunks: list[dict]) -> BM25Okapi:
    tokenised = [c["text_for_embedding"].lower().split() for c in chunks]
    return BM25Okapi(tokenised)


# ── Entry point ──────────────────────────────────────────────────────────────

def main(no_cache: bool = False) -> None:
    print(f"Provider: {OPENAI_PROVIDER}")
    client = make_openai_client()

    print("Loading enriched chunks...")
    chunks = load_all_chunks(ENRICHED_JSON_DIR)
    print(f"  {len(chunks)} chunks loaded.")

    # Save flat corpus for BM25 / retrieve.py
    CORPUS_CHUNKS_PATH.write_text(
        json.dumps(chunks, indent=2, ensure_ascii=False), encoding='utf-8'
    )
    print(f"  Saved corpus_chunks.json ({len(chunks)} entries).")

    # BM25 index
    print("Building BM25 index…")
    bm25 = build_bm25(chunks)
    BM25_INDEX_PATH.write_bytes(pickle.dumps({"bm25": bm25, "chunk_ids": [c["chunk_id"] for c in chunks]}))
    print(f"  Saved bm25_index.pkl.")

    # Embed (cached + checkpointed + retried)
    print(f"Embedding {len(chunks)} chunks with {EMBED_MODEL} ({OPENAI_PROVIDER}) ...")
    embeddings, stats = embed_all_cached(chunks, client, EMBED_MODEL, no_cache=no_cache)

    # ChromaDB -- rebuild collection from scratch to guarantee freshness.
    # Cheap because vectors are all in the cache; we're just re-upserting.
    print("Rebuilding ChromaDB collection ...")
    CHROMA_DIR.mkdir(parents=True, exist_ok=True)
    chroma_client = chromadb.PersistentClient(path=str(CHROMA_DIR))
    try:
        chroma_client.delete_collection(CHROMA_COLLECTION)
    except Exception:
        pass
    collection = chroma_client.create_collection(
        name=CHROMA_COLLECTION,
        metadata={"hnsw:space": "cosine"},
    )
    # Upsert in batches -- ChromaDB has a per-call size limit; batches keep us safe
    UPSERT_BATCH = 1000
    for i in range(0, len(chunks), UPSERT_BATCH):
        batch = chunks[i : i + UPSERT_BATCH]
        vecs  = embeddings[i : i + UPSERT_BATCH]
        collection.upsert(
            ids        = [c["chunk_id"]           for c in batch],
            embeddings = vecs,
            documents  = [c["text_for_embedding"] for c in batch],
            metadatas  = [c["metadata"]           for c in batch],
        )
    print(f"  Upserted {len(chunks)} chunks into ChromaDB collection.")

    print()
    print("=" * 60)
    print(f"Pass 3 complete. {len(chunks)} chunks indexed.")
    print(f"  Cache hits     : {stats['cache_hits']}")
    print(f"  Newly embedded : {stats['newly_embedded']}")
    print(f"  Cache size     : {stats['cache_size']}")


if __name__ == "__main__":
    import argparse
    p = argparse.ArgumentParser(description="Build dense+sparse index for the RAG")
    p.add_argument("--no-cache", action="store_true",
                   help="Ignore the embedding cache and re-embed every chunk")
    args = p.parse_args()
    main(no_cache=args.no_cache)
