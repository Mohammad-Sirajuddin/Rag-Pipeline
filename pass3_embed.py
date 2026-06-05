"""
Pass 3 -- Embed chunks with text-embedding-3-large (Azure or OpenAI) and
push them directly into Azure AI Search.

Every run re-embeds every chunk from scratch (no cache) and pushes the fresh
vectors + metadata to the Azure AI Search index via direct document upload.

Features:
  - Retry with exponential backoff: handles transient 429 / 5xx errors.
  - Batched embedding (Azure OpenAI) and batched upload (Azure AI Search).

Also writes (always rebuilt fresh, derived from current chunks):
  corpus_chunks.json   -- flat chunk list; source of truth for retrieve.py
                          (exact-name fast path + result rehydration)

Prerequisite: the Azure AI Search index must already exist (upload index.json
to your Basic-tier service before running this).
"""

import base64
import json
import sys
import time
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from config import (
    ENRICHED_JSON_DIR, PIPELINE_DIR,
    EMBED_MODEL, OPENAI_PROVIDER, make_openai_client, make_search_client,
    AZURE_SEARCH_INDEX,
)

import openai

CORPUS_CHUNKS_PATH = PIPELINE_DIR / "corpus_chunks.json"

# Metadata fields that are stored as "True"/"False" strings by pass2 but typed
# as Edm.Boolean in index.json. Converted at push time.
_BOOL_FIELDS = {"is_universal", "has_broken_chain", "can_read", "can_write", "has_parameters"}
# Metadata fields stored as numeric strings but typed as Edm.Int32.
_INT_FIELDS  = {"param_count"}

EMBED_BATCH = 100   # chunks per embedding API call
RATE_SLEEP  = 0.3   # seconds between successful batches
MAX_RETRIES = 5     # per-batch retry on 429 / 5xx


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


# ── Fresh embedder over all chunks (no cache) ────────────────────────────────

def embed_all(chunks: list[dict], client, model: str) -> list[list[float]]:
    """Embed every chunk fresh, in chunk order. No caching -- each run re-embeds
    everything from scratch."""
    vectors: list[list[float] | None] = [None] * len(chunks)
    batches = [list(range(i, min(i + EMBED_BATCH, len(chunks))))
               for i in range(0, len(chunks), EMBED_BATCH)]
    total_b = len(batches)
    for bi, inds in enumerate(batches, 1):
        texts = [chunks[i]["text_for_embedding"] for i in inds]
        print(f"  [batch {bi:>3}/{total_b}]  embedding {len(texts):>3} chunks ...", flush=True)
        vecs = _embed_batch_with_retry(client, texts, model)
        for i, v in zip(inds, vecs):
            vectors[i] = v
        if bi < total_b:
            time.sleep(RATE_SLEEP)
    return vectors  # type: ignore[return-value]  # every slot filled above


# ── Azure AI Search direct push ──────────────────────────────────────────────

def encode_key(chunk_id: str) -> str:
    """`Type::Member` -> base64url. Azure document keys can't contain ':'.
    The original chunk_id is preserved in the `chunk_id` field for rehydration."""
    return base64.urlsafe_b64encode(chunk_id.encode("utf-8")).decode("ascii")


def _typed_metadata(meta: dict) -> dict:
    """Convert pass2's stringly metadata to the index.json field types
    (bool / int), dropping empty/absent values so they index as null."""
    out: dict = {}
    for k, v in meta.items():
        if k in _BOOL_FIELDS:
            if isinstance(v, bool):
                out[k] = v
            elif isinstance(v, str) and v.strip():
                out[k] = v.strip().lower() == "true"
            continue
        if k in _INT_FIELDS:
            try:
                out[k] = int(v)
            except (TypeError, ValueError):
                pass
            continue
        # plain string fields -- skip empties so they don't shadow null
        if v not in (None, ""):
            out[k] = v
    return out


def to_azure_doc(chunk: dict, vector: list[float]) -> dict:
    """Build one Azure AI Search document from a chunk + its embedding vector."""
    doc = {
        "id":            encode_key(chunk["chunk_id"]),
        "chunk_id":      chunk["chunk_id"],
        "content":       chunk["text_for_embedding"],
        "contentVector": vector,
    }
    doc.update(_typed_metadata(chunk.get("metadata", {})))
    return doc


def push_to_azure(chunks: list[dict], embeddings: list[list[float]], client) -> int:
    """merge_or_upload all docs in batches. Returns number of docs uploaded."""
    PUSH_BATCH = 1000  # Azure caps a batch at 1000 docs / 16 MB
    total = 0
    n_batches = (len(chunks) + PUSH_BATCH - 1) // PUSH_BATCH
    for i in range(0, len(chunks), PUSH_BATCH):
        batch = [
            to_azure_doc(c, v)
            for c, v in zip(chunks[i : i + PUSH_BATCH], embeddings[i : i + PUSH_BATCH])
        ]
        results = client.merge_or_upload_documents(documents=batch)
        failed = [r for r in results if not r.succeeded]
        if failed:
            raise RuntimeError(
                f"{len(failed)} docs failed to upload (first: key={failed[0].key!r} "
                f"status={failed[0].status_code} error={failed[0].error_message!r})"
            )
        total += len(batch)
        print(f"  [push {i // PUSH_BATCH + 1}/{n_batches}]  uploaded {total}/{len(chunks)} docs", flush=True)
    return total


# ── Entry point ──────────────────────────────────────────────────────────────

def main() -> None:
    print(f"Provider: {OPENAI_PROVIDER}")
    client = make_openai_client()

    print("Loading enriched chunks...")
    chunks = load_all_chunks(ENRICHED_JSON_DIR)
    print(f"  {len(chunks)} chunks loaded.")

    # Flat corpus for retrieve.py (exact-name fast path + result rehydration).
    CORPUS_CHUNKS_PATH.write_text(
        json.dumps(chunks, indent=2, ensure_ascii=False), encoding='utf-8'
    )
    print(f"  Saved corpus_chunks.json ({len(chunks)} entries).")

    # Embed every chunk fresh (no cache, batched + retried).
    print(f"Embedding {len(chunks)} chunks with {EMBED_MODEL} ({OPENAI_PROVIDER}) ...")
    embeddings = embed_all(chunks, client, EMBED_MODEL)

    # Push directly to Azure AI Search (index must already exist via index.json).
    print(f"Pushing to Azure AI Search index '{AZURE_SEARCH_INDEX}' ...")
    search_client = make_search_client()
    uploaded = push_to_azure(chunks, embeddings, search_client)

    print()
    print("=" * 60)
    print(f"Pass 3 complete. {uploaded} documents indexed in Azure AI Search.")


if __name__ == "__main__":
    import argparse
    p = argparse.ArgumentParser(description="Embed chunks fresh and push to Azure AI Search")
    p.parse_args()
    main()
