# Inventor Interop RAG Pipeline

Trial RAG over 47 selected .cs files from Autodesk.Inventor.Interop.dll.

## Setup

```bash
cd rag-pipeline
pip install -r requirements.txt
copy .env.example .env        # fill in OPENAI_API_KEY
```

## Run order

```bash
# Parse .cs files → raw JSON (no API key needed)
python pass1_parse.py

# Enrich: BFS access chains + two-level chunks (no API key needed)
python pass2_enrich.py

# Embed + index: OpenAI + ChromaDB (uses OPENAI_API_KEY)
python pass3_embed.py

# Run 5 test queries
python test_queries.py
```

## Ad-hoc queries

```bash
python retrieve.py "how to get drawing sheet size" --type Sheet --intent READ_PROPERTY
```

## File layout

```
rag-pipeline/
  config.py          — paths, 47 trial files, constants, intent weights
  pass1_parse.py     — state-machine CS parser → raw_json/
  pass2_enrich.py    — BFS graph + chunking → enriched_json/
  pass3_embed.py     — OpenAI embed + ChromaDB + BM25 index
  retrieve.py        — 3-layer retrieval engine
  test_queries.py    — 5 sample queries
  raw_json/          — one JSON per parsed type
  enriched_json/     — one JSON per enriched type (with chunks)
  chroma_db/         — ChromaDB persistent store
  corpus_chunks.json — flat list of all chunks (for BM25)
  bm25_index.pkl     — fitted BM25Okapi
  name_index.json    — token → [chunk_id] for exact-name fast path
```

## Retrieval layers

| Layer | Fires when | Notes |
|-------|-----------|-------|
| **exact** | Query tokens match a known API name exactly | Deterministic, no embedding needed |
| **constrained** | `current_type` anchor set | Hybrid search inside that type's chunks |
| **full** | No anchor or no constrained match | Hybrid search over whole corpus |
