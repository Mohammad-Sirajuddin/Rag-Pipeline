# Inventor Interop RAG Pipeline

RAG over selected `.cs` files from `Autodesk.Inventor.Interop.dll`, served from
**Azure AI Search** (vector + keyword + RRF + semantic rerank). See
[CLAUDE.md](CLAUDE.md) for the full architecture.

## Setup

```bash
cd rag-pipeline
pip install -r requirements.txt
copy .env.example .env        # fill in Azure OpenAI + Azure Search values
```

### One-time: create the Azure AI Search index

Provision a **Basic-tier** Azure AI Search service (15 GB storage, ~5 GB vector
quota, semantic ranker available), then create the index from `index.json`:

- Portal: *Indexes → Add index (JSON)* and paste `index.json`, **or**
- REST: `PUT {AZURE_SEARCH_ENDPOINT}/indexes/inventor-api?api-version=2024-07-01`
  with header `api-key: <admin key>` and `index.json` as the body.

## Run order

```bash
# Parse .cs files → raw JSON (no API key needed)
python pass1_parse.py

# Enrich: BFS access chains + two-level chunks (no API key needed)
python pass2_enrich.py

# Embed (fresh, every run) + push directly to Azure AI Search
python pass3_embed.py
```

## Ad-hoc queries

```bash
python retrieve.py "how to get drawing sheet size" --type Sheet --intent READ_PROPERTY
```

## Service

```bash
python service.py                      # FastAPI on 127.0.0.1:8000
# GET /health  POST /retrieve  POST /execute_recipe
```

## File layout

```
rag-pipeline/
  config.py          — paths, trial files, Azure Search settings, intent
  pass1_parse.py     — state-machine CS parser → raw_json/
  pass2_enrich.py    — BFS graph + chunking → enriched_json/
  pass3_embed.py     — Azure OpenAI embed (fresh) + push to Azure AI Search
  retrieve.py        — 3-layer retrieval (exact + Azure hybrid/semantic)
  service.py         — FastAPI wrapper
  index.json         — Azure AI Search index schema (upload manually)
  raw_json/          — one JSON per parsed type
  enriched_json/     — one JSON per enriched type (with chunks)
  corpus_chunks.json — flat chunk list (Layer 1 + result rehydration)
```

## Retrieval layers

| Layer | Fires when | Notes |
|-------|-----------|-------|
| **exact** | Query tokens match a known API name exactly | Deterministic, pure Python, no Azure call |
| **constrained** | `current_type` anchor set | Azure hybrid+semantic query filtered to that type |
| **full** | No anchor or no constrained match | Azure hybrid+semantic query over whole corpus |
| **no_confident_match** | Top semantic `rerankerScore` (0–4) below threshold | Results returned but flagged low-confidence |
