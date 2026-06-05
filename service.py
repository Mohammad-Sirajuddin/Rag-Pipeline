"""
FastAPI service wrapping the Inventor Interop RAG.

Endpoints:
  GET  /health           -- liveness + build info (chunk count, model, dim)
  POST /retrieve         -- single-query retrieval
  POST /execute_recipe   -- convenience: run a list of steps with context-chaining

Start with:
  python service.py
or:
  uvicorn service:app --host 127.0.0.1 --port 8000
"""

from __future__ import annotations

import json
import sys
import time
from contextlib import asynccontextmanager
from pathlib import Path
from typing import Literal

from fastapi import FastAPI, HTTPException
from pydantic import BaseModel, Field

sys.path.insert(0, str(Path(__file__).parent))
from config import PIPELINE_DIR, EMBED_MODEL, AZURE_SEARCH_INDEX, TOP_K, EMBED_DIM, RERANK_THRESHOLD
from intent import classify_intent, VALID_INTENTS

# ── Pydantic models ─────────────────────────────────────────────────────────

IntentName = Literal[
    "NAVIGATE_TYPE",
    "NAVIGATE_COLLECTION",
    "READ_PROPERTY",
    "VALIDATE_CONSTANT",
]

LayerName = Literal[
    "exact",
    "constrained",
    "full",
    "no_confident_match",
    "full_unverified",
]


class RetrieveRequest(BaseModel):
    query: str = Field(..., min_length=1, description="Natural-language step text")
    current_type: str | None = Field(
        None, description="Anchor type for context-scoping; omit if unknown"
    )
    intent: IntentName | None = Field(
        None, description="Override the auto-classified intent; omit to use classify_intent(query)"
    )
    top_k: int = Field(TOP_K, ge=1, le=50)
    confidence_threshold: float = Field(
        RERANK_THRESHOLD, ge=0.0, le=4.0,
        description="Semantic rerankerScore floor (0-4); results below are 'no_confident_match'",
    )


class ResultChunk(BaseModel):
    chunk_id: str
    chunk_type: str
    type_name: str
    member_name: str | None
    member_kind: str | None
    return_type: str | None
    reach_path: str
    text: str


class RetrieveResponse(BaseModel):
    layer: LayerName
    intent_used: IntentName
    chunks: list[ResultChunk]


class HealthResponse(BaseModel):
    ok: bool
    build_id: str
    chunk_count: int
    embed_model: str
    embed_dim: int
    collection: str
    uptime_seconds: float


class RecipeStep(BaseModel):
    query: str = Field(..., min_length=1)
    current_type: str | None = None
    intent: IntentName | None = None


class ExecuteRecipeRequest(BaseModel):
    steps: list[RecipeStep] = Field(..., min_length=1, max_length=50)
    top_k: int = Field(TOP_K, ge=1, le=50)
    auto_chain: bool = Field(
        True,
        description="When True, each step's resolved return_type becomes the next step's "
                    "current_type if the caller didn't explicitly set it.",
    )


class ExecuteRecipeStepResult(BaseModel):
    step_index: int
    query: str
    current_type_used: str | None
    intent_used: IntentName
    layer: LayerName
    top_chunk: ResultChunk | None
    chunks: list[ResultChunk]
    next_anchor: str | None = Field(
        None, description="The return_type of the top chunk -- next step's auto-chained anchor"
    )


class ExecuteRecipeResponse(BaseModel):
    step_count: int
    steps: list[ExecuteRecipeStepResult]


# ── Lifespan: warm up singletons + load build info ──────────────────────────

_BUILD_INFO: dict = {}
_STARTED_AT: float = 0.0


@asynccontextmanager
async def lifespan(app: FastAPI):
    global _BUILD_INFO, _STARTED_AT
    _STARTED_AT = time.time()

    # Touch the lazy singletons so the first /retrieve call is fast
    from retrieve import _get_corpus, _get_search_client, _get_openai
    _get_corpus()
    search_client = _get_search_client()
    _get_openai()  # ensures Azure/OpenAI client constructs cleanly

    # Build info: live counts + optional manifest overlay
    manifest = PIPELINE_DIR / "build_manifest.json"
    overlay = {}
    if manifest.exists():
        try:
            overlay = json.loads(manifest.read_text(encoding="utf-8"))
        except Exception:
            overlay = {}

    try:
        doc_count = search_client.get_document_count()
    except Exception as exc:
        print(f"[service] WARN: could not read Azure document count ({exc!r})")
        doc_count = 0

    _BUILD_INFO = {
        "build_id":   overlay.get("build_id", "live"),
        "chunk_count": doc_count,
        "embed_model": EMBED_MODEL,
        "embed_dim":   EMBED_DIM,
        "collection":  AZURE_SEARCH_INDEX,
    }
    print(f"[service] ready: {_BUILD_INFO}")

    yield  # ----- app runs here -----

    # Shutdown: nothing to clean up (Azure AI Search is a remote service)


app = FastAPI(
    title="Inventor Interop RAG",
    description="Retrieval-augmented search over the decompiled Inventor 2024 COM API.",
    version="1.0.0",
    lifespan=lifespan,
)


# ── Helpers ──────────────────────────────────────────────────────────────────

def _chunk_to_result(chunk: dict) -> ResultChunk:
    from retrieve import _reach_path
    meta = chunk.get("metadata", {}) or {}
    return ResultChunk(
        chunk_id    = chunk["chunk_id"],
        chunk_type  = meta.get("chunk_type", chunk.get("chunk_type", "")),
        type_name   = meta.get("type_name", ""),
        member_name = meta.get("member_name") or None,
        member_kind = meta.get("member_kind") or None,
        return_type = meta.get("return_type") or None,
        reach_path  = _reach_path(chunk),
        text        = chunk.get("text_for_embedding", ""),
    )


# ── Endpoints ────────────────────────────────────────────────────────────────

@app.get("/health", response_model=HealthResponse)
def health() -> HealthResponse:
    return HealthResponse(
        ok             = True,
        build_id       = _BUILD_INFO.get("build_id", "unknown"),
        chunk_count    = _BUILD_INFO.get("chunk_count", 0),
        embed_model    = _BUILD_INFO.get("embed_model", EMBED_MODEL),
        embed_dim      = _BUILD_INFO.get("embed_dim", 0),
        collection     = _BUILD_INFO.get("collection", AZURE_SEARCH_INDEX),
        uptime_seconds = time.time() - _STARTED_AT,
    )


@app.post("/retrieve", response_model=RetrieveResponse)
def retrieve_endpoint(req: RetrieveRequest) -> RetrieveResponse:
    from retrieve import retrieve as do_retrieve
    try:
        chunks, layer = do_retrieve(
            req.query,
            current_type         = req.current_type,
            intent               = req.intent,
            top_k                = req.top_k,
            confidence_threshold = req.confidence_threshold,
        )
    except Exception as exc:
        raise HTTPException(
            status_code=500,
            detail=f"Retrieval failed: {type(exc).__name__}: {exc}",
        )

    intent_used = req.intent or classify_intent(req.query)
    return RetrieveResponse(
        layer       = layer,
        intent_used = intent_used,
        chunks      = [_chunk_to_result(c) for c in chunks],
    )


@app.post("/execute_recipe", response_model=ExecuteRecipeResponse)
def execute_recipe_endpoint(req: ExecuteRecipeRequest) -> ExecuteRecipeResponse:
    """
    Run a list of steps sequentially. If `auto_chain` is True and a step
    doesn't specify `current_type`, the previous step's top-chunk return_type
    is used as the anchor (context chaining). Each step is also gated by the
    confidence threshold, so caller can spot weak results step-by-step.
    """
    from retrieve import retrieve as do_retrieve

    results: list[ExecuteRecipeStepResult] = []
    chained_anchor: str | None = None

    for i, step in enumerate(req.steps):
        anchor = step.current_type if step.current_type is not None else (
            chained_anchor if req.auto_chain else None
        )
        try:
            chunks, layer = do_retrieve(
                step.query,
                current_type = anchor,
                intent       = step.intent,
                top_k        = req.top_k,
            )
        except Exception as exc:
            raise HTTPException(
                status_code=500,
                detail=f"Step {i} failed: {type(exc).__name__}: {exc}",
            )

        intent_used = step.intent or classify_intent(step.query)
        out_chunks  = [_chunk_to_result(c) for c in chunks]
        top         = out_chunks[0] if out_chunks else None
        next_anchor = top.return_type if (top and top.return_type) else None

        results.append(ExecuteRecipeStepResult(
            step_index        = i,
            query             = step.query,
            current_type_used = anchor,
            intent_used       = intent_used,
            layer             = layer,
            top_chunk         = top,
            chunks            = out_chunks,
            next_anchor       = next_anchor,
        ))
        chained_anchor = next_anchor

    return ExecuteRecipeResponse(
        step_count = len(results),
        steps      = results,
    )


# ── CLI ──────────────────────────────────────────────────────────────────────

if __name__ == "__main__":
    import argparse
    import uvicorn

    p = argparse.ArgumentParser(description="Inventor Interop RAG service")
    p.add_argument("--host", default="127.0.0.1")
    p.add_argument("--port", type=int, default=8000)
    p.add_argument("--reload", action="store_true", help="auto-reload on code changes (dev)")
    args = p.parse_args()

    uvicorn.run("service:app", host=args.host, port=args.port, reload=args.reload)
