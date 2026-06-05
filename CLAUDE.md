# CLAUDE.md — Inventor Interop RAG Pipeline

Architecture reference for this repository. Read this before changing anything.

> **⚠️ DO NOT CHANGE THE INGESTION ARCHITECTURE.**
> The 3-pass data pipeline (manifest → parse → enrich) and the chunk schema it
> produces are the hard-won core of this system. They must stay intact. Only the
> **index/retrieval backend** is allowed to evolve (it was migrated from ChromaDB
> to Azure AI Search — see "Vector backend" below).

---

## 1. Overview

A retrieval system over the **decompiled Autodesk Inventor 2024 COM API**
(`Autodesk.Inventor.Interop`). It turns ~2,475 decompiled C# interface/enum files
into retrievable chunks, embeds them, and serves grounded API facts (types,
members, return types, and the **access chain** needed to reach each member from
the application root). It is **retrieval-only** — generation happens downstream in
the caller's LLM.

Primary consumer: an agent that needs to verify/generate C# against the Inventor
COM API without hallucinating member names or navigation paths.

---

## 2. Ingestion architecture — PROTECTED (do not alter)

```
Phase 0  build_corpus_manifest.py  → corpus_manifest.json   (which .cs files to ingest)
Phase 1  pass1_parse.py            → raw_json/<Type>.json    (state-machine C# parser)
Phase 2  pass2_enrich.py           → enriched_json/<Type>.json + cast_edges.json
                                       + unreachable_report.json
Phase 3  pass3_embed.py            → embeddings + push to Azure AI Search
                                       + corpus_chunks.json   (flat chunk list, source of truth)
```

- **Phase 0 — manifest:** scans all `.cs` files, includes interfaces + enums,
  excludes classes/delegates/structs and event/sink interfaces. Output:
  `corpus_manifest.json` (`included` list drives `config.load_corpus_files()`).
- **Phase 1 — parse:** `pass1_parse.py` extracts type kind, XML-doc summary,
  members (properties/methods/enum values/indexers), params, return types,
  inheritance, GUID. Strips COM/decompiler boilerplate. One `raw_json/<Type>.json`
  per type (`{name, kind, summary, inherits, members, ...}`).
- **Phase 2 — enrich:** `pass2_enrich.py`
  - Collects **cast edges** (curated `MANUAL_CASTABLE_TO`, inferred from
    discriminator enums, propagated through inheritance) → `cast_edges.json`.
  - Builds a navigation **graph** (member return types, indexer element types,
    inheritance upcasts, runtime downcasts).
  - Runs **multi-root BFS** from `{Application, ApprenticeServer}` to compute the
    shortest **access chain** to every reachable type/member; unreachable types →
    `unreachable_report.json`.
  - Produces **chunks** with `text_for_embedding` (natural-language, not raw JSON)
    and metadata (see §4).

These three phases require no Azure AI Search and are unaffected by the vector
backend. Re-running them is deterministic.

---

## 3. Chunk identity

- Type overview chunk: `chunk_id = "<Type>::__type__"`
- Member chunk:         `chunk_id = "<Type>::<MemberName>"`
- COM indexers are stored under the COM name **`Item`** (`<Type>::Item`) while
  `member_kind` stays `"indexer"`. Exact-name aliases `Item` / `get_Item` /
  `ItemByName` all resolve to the indexer chunk (see `retrieve._INDEXER_ALIASES`).

`chunk_id` is the stable logical identity used everywhere (exact-name lookup,
rehydration, BM25 legacy). In Azure AI Search the document **key** is
`base64url(chunk_id)` because `::` is not a legal Azure key character; the original
`chunk_id` is kept as a retrievable/filterable field.

---

## 4. Chunk schema (produced by pass2_enrich)

Every chunk: `{chunk_id, chunk_type, text_for_embedding, metadata}`.
`pass3.load_all_chunks` additionally attaches `_type_kind` and `_access_chain`
(used by `retrieve._reach_path`).

**Type chunk** metadata: `type_name`, `kind`, `chunk_type="type"`.

**Member chunk** metadata (string-typed by historical "stringly" contract):
`type_name`, `member_name`, `member_kind` (property|method|indexer|enum_value),
`return_type`, `chunk_type="member"`, `type` (property|method|enum), `signature`,
`access_chain`, `access_chain_drawing`, `access_chain_part`,
`access_chain_assembly`, `doc_types`, `is_universal` ("True"/"False"),
`has_broken_chain` ("False"). Conditional: properties/indexers add `can_read` /
`can_write`; methods add `has_parameters` / `param_count`.

At Azure push time (§6) the "True"/"False"/numeric strings are converted to
`Edm.Boolean` / `Edm.Int32`; absent fields are simply omitted (null in the index).

---

## 5. Retrieval architecture (Azure-native hybrid + semantic)

`retrieve.retrieve(query, current_type=None, intent=None, top_k=5,
confidence_threshold=...)` → `(chunks, layer)`.

```
query
 └─ Layer 1  exact-name fast path   (UNCHANGED, pure Python over corpus_chunks.json)
      • dotted "Type.Member" → chunk            (strongest)
      • whole-word member name + current_type anchor
      └─ hit → return (chunks, "exact")
 └─ Layer 2  Azure hybrid query, constrained:  filter = type_name eq '<current_type>'
 └─ Layer 3  Azure hybrid query, full:          no filter
      Each Azure query does, server-side:
        • vector search  (query embedding via Azure OpenAI text-embedding-3-large)
        • keyword search (BM25 over `content`)
        • RRF fusion of the two
        • semantic reranking (semantic configuration "inventor-semantic")
        • scoring profile "inventor-scoring" (text-field weighting)
      Confidence gate: top @search.rerankerScore (range 0–4) < RERANK_THRESHOLD
        → layer "no_confident_match"; verification failure → "full_unverified".
```

Layer labels returned to callers are unchanged: `exact` | `constrained` | `full`
| `no_confident_match` | `full_unverified`.

Results from Azure are **rehydrated** by `chunk_id` from `corpus_chunks.json`, so
the full chunk (text + metadata + `_access_chain`) is always available to
`format_result` and the service — Azure only supplies ordering + scores.

**Intent** (`intent.classify_intent`) is retained for reporting (`intent_used` in
the API). It no longer drives fusion weights — Azure owns fusion now.

### Vector backend (migrated)
Was: local ChromaDB (dense) + `rank-bm25` (sparse) + Python weighted-RRF.
Now: **Azure AI Search Basic** doing vector + keyword + RRF + semantic rerank.
`chromadb`, `rank-bm25`, `bm25_index.pkl`, and the weighted-RRF fusion were
removed. Embeddings are still computed by Azure OpenAI and **pushed directly**
(no Azure indexer/data-source).

---

## 6. Azure AI Search setup

- **Tier:** Basic (15 GB storage, ~5 GB vector index quota, semantic ranker
  available). Provision the service yourself; create the index by uploading
  **`index.json`** (portal "Add index (JSON)" or REST
  `PUT {endpoint}/indexes/{name}?api-version=2024-07-01`, header `api-key`).
- **Index `index.json`** defines: key `id`, `chunk_id`, searchable `content`,
  `contentVector` (Collection(Edm.Single), dim **3072**, HNSW, **cosine**), the
  typed metadata fields, vector profile, **scoring profile** `inventor-scoring`,
  and **semantic configuration** `inventor-semantic`.
- **Ingestion (direct push):** `pass3_embed.py` embeds chunks and calls
  `SearchClient.merge_or_upload_documents` in batches.

### Vector score math (for calibration)
Azure returns `@search.score = 1 / (1 + cosine_distance)` for cosine vector
queries (range 0.333–1.0). To recover cosine:
`cosine_distance = (1 - score) / score`. The live confidence gate uses the
**semantic** `@search.rerankerScore` (0–4), not this value.

---

## 7. Config & environment

`config.py` central settings. Environment (`.env`, see `.env.example`):

```
OPENAI_PROVIDER=azure
AZURE_OPENAI_ENDPOINT / AZURE_OPENAI_API_KEY / AZURE_OPENAI_API_VERSION
AZURE_OPENAI_EMBEDDING_DEPLOYMENT=text-embedding-3-large
AZURE_OPENAI_DEPLOYMENT=gpt-4o
AZURE_SEARCH_ENDPOINT=https://<service>.search.windows.net
AZURE_SEARCH_API_KEY=<admin key>
AZURE_SEARCH_INDEX=inventor-api
```

Key constants: `EMBED_MODEL`, `AZURE_SEARCH_INDEX`, `SEMANTIC_CONFIG_NAME`,
`SCORING_PROFILE_NAME`, `RERANK_THRESHOLD`, `TOP_K`.

---

## 8. Run order

```bash
pip install -r requirements.txt
copy .env.example .env          # fill in Azure OpenAI + Azure Search values
# one-time: upload index.json to your Azure AI Search service

python build_corpus_manifest.py   # Phase 0 (if manifest not present)
python pass1_parse.py             # Phase 1
python pass2_enrich.py            # Phase 2
python pass3_embed.py             # Phase 3: embed + push to Azure AI Search

python retrieve.py "how to get drawing sheet size" --type Sheet   # ad-hoc query
python service.py                 # FastAPI on 127.0.0.1:8000
```

---

## 9. Service API (`service.py`, unchanged contract)

- `GET  /health`        → liveness + build info (`chunk_count` via Azure document
  count, `embed_model`, `embed_dim=3072`, index name).
- `POST /retrieve`      → single-query retrieval (`RetrieveResponse`: layer,
  intent_used, chunks).
- `POST /execute_recipe`→ multi-step retrieval with auto context-chaining (each
  step's top `return_type` anchors the next step's `current_type`).
