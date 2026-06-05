"""Central configuration for the Inventor Interop RAG pipeline."""

import os
from pathlib import Path

# Load environment from .env (preferred) or .env.example (fallback).
try:
    from dotenv import load_dotenv
    _here = Path(__file__).parent
    for _f in (_here / ".env", _here / ".env.example"):
        if _f.exists():
            load_dotenv(_f, override=False)
except ImportError:
    pass

# ---------------------------------------------------------------------------
# Paths
# ---------------------------------------------------------------------------
PIPELINE_DIR = Path(__file__).parent                       # d:\rag-pipeline\
CORPUS_DIR   = PIPELINE_DIR / "Autodesk.Inventor.Interop"  # d:\rag-pipeline\Autodesk.Inventor.Interop\
RAW_JSON_DIR      = PIPELINE_DIR / "raw_json"
ENRICHED_JSON_DIR = PIPELINE_DIR / "enriched_json"
MANIFEST_PATH     = PIPELINE_DIR / "corpus_manifest.json"


def load_corpus_files() -> list[str]:
    """
    Return the list of .cs filenames to ingest, from corpus_manifest.json.
    Empty list if the manifest hasn't been generated yet (run
    build_corpus_manifest.py to create it).
    """
    import json
    if not MANIFEST_PATH.exists():
        return []
    data = json.loads(MANIFEST_PATH.read_text(encoding="utf-8"))
    return [e["file"] for e in data.get("included", [])]


# Lazily-loaded production file list (empty before Phase 0 runs).
CORPUS_FILES: list[str] = load_corpus_files()

# ---------------------------------------------------------------------------
# 47 trial files  (relative to CORPUS_DIR)
# ---------------------------------------------------------------------------
TRIAL_FILES = [
    # Core interfaces (10)
    "Application.cs",
    "_Document.cs",
    "DrawingDocument.cs",
    "Sheet.cs",
    "Sheets.cs",
    "DrawingView.cs",
    "DrawingViews.cs",
    "DrawingNote.cs",
    "DrawingNotes.cs",
    "PartDocument.cs",

    # I* interfaces (10)
    "iAssemblyFactory.cs",
    "iAssemblyMember.cs",
    "iAssemblyTableCell.cs",
    "iAssemblyTableColumn.cs",
    "iAssemblyTableColumns.cs",
    "iAssemblyTableRow.cs",
    "iAssemblyTableRows.cs",
    "iFeature.cs",
    "iFeatureComponent.cs",
    "iFeatureComponents.cs",

    # Enums (10)
    "DrawingSheetSizeEnum.cs",
    "DrawingViewTypeEnum.cs",
    "DrawingSheetStatusBits.cs",
    "DocumentTypeEnum.cs",
    "PageOrientationTypeEnum.cs",
    "AccuracyEnum.cs",
    "ActionTypeEnum.cs",
    "AlignmentTypeEnum.cs",
    "AngularPrecisionEnum.cs",
    "ArrowheadTypeEnum.cs",

    # Enumerators (10)
    "AttributeSetsEnumerator.cs",
    "AttributesEnumerator.cs",
    "BOMRowsEnumerator.cs",
    "AssemblyConstraintsEnumerator.cs",
    "BalloonStylesEnumerator.cs",
    "CentermarkStylesEnumerator.cs",
    "CheckPointsEnumerator.cs",
    "CommandControlsEnumerator.cs",
    "BrowserFoldersEnumerator.cs",
    "BrowserNodesEnumerator.cs",

    # Collections (7)
    "ClientGraphicsCollection.cs",
    "CommandBarBaseCollection.cs",
    "EdgeCollection.cs",
    "EnvironmentBaseCollection.cs",
    "FaceCollection.cs",
    "GraphicsDataSetsCollection.cs",
    "ObjectCollection.cs",
]

# ---------------------------------------------------------------------------
# Members to strip from every type (COM boilerplate).
# `Parent` is handled specially in pass1: kept when strongly typed
# (e.g. DrawingView.Parent -> Sheet), dropped only when it returns `object`.
# Note: pass1 no longer filters on TypeLibFuncFlags.FHidden / FRestricted --
# hidden COM members are still callable API surface, so we keep them all.
# ---------------------------------------------------------------------------
SKIP_MEMBER_NAMES = {"Type", "Application", "ClassType", "_catalogueName"}

# ---------------------------------------------------------------------------
# Runtime cast relationships NOT derivable from interface declarations.
# _Document can be runtime-cast to the three concrete document types.
# ---------------------------------------------------------------------------
MANUAL_CASTABLE_TO: dict[str, list[str]] = {
    "_Document": ["DrawingDocument", "PartDocument", "AssemblyDocument"],
}

# ---------------------------------------------------------------------------
# Embedding / retrieval
# ---------------------------------------------------------------------------
# Provider: "azure" or "openai"
OPENAI_PROVIDER = os.environ.get("OPENAI_PROVIDER", "openai").lower()

# Azure OpenAI settings (used when OPENAI_PROVIDER == "azure")
AZURE_ENDPOINT        = os.environ.get("AZURE_OPENAI_ENDPOINT", "")
AZURE_API_KEY         = os.environ.get("AZURE_OPENAI_API_KEY", "")
AZURE_API_VERSION     = os.environ.get("AZURE_OPENAI_API_VERSION", "2024-02-01")
AZURE_CHAT_DEPLOYMENT = os.environ.get("AZURE_OPENAI_DEPLOYMENT", "gpt-4o")
AZURE_EMBED_DEPLOYMENT = os.environ.get("AZURE_OPENAI_EMBEDDING_DEPLOYMENT", "text-embedding-3-large")

# Model names. For Azure these are deployment names.
EMBED_MODEL = AZURE_EMBED_DEPLOYMENT if OPENAI_PROVIDER == "azure" else "text-embedding-3-large"
CHAT_MODEL  = AZURE_CHAT_DEPLOYMENT  if OPENAI_PROVIDER == "azure" else "gpt-4o-mini"

TOP_K            = 5

# ---------------------------------------------------------------------------
# Azure AI Search (vector + keyword + RRF + semantic rerank backend)
# Provision a Basic-tier service, then upload index.json to create the index.
# ---------------------------------------------------------------------------
AZURE_SEARCH_ENDPOINT = os.environ.get("AZURE_SEARCH_ENDPOINT", "")
AZURE_SEARCH_API_KEY  = os.environ.get("AZURE_SEARCH_API_KEY", "")
AZURE_SEARCH_INDEX    = os.environ.get("AZURE_SEARCH_INDEX", "inventor-api-new-chunks-updated-data")

# Names must match index.json.
SEMANTIC_CONFIG_NAME = "inventor-semantic"
SCORING_PROFILE_NAME = "inventor-scoring"
VECTOR_FIELD         = "contentVector"

# Confidence gate: semantic reranker score (range 0-4) below this is treated as
# a low-confidence guess ("no_confident_match"). Calibrate against your eval set.
RERANK_THRESHOLD = 1.5

# Embedding dimensions for text-embedding-3-large (must match index.json).
EMBED_DIM = 3072


def make_openai_client():
    """Return an OpenAI or AzureOpenAI client based on OPENAI_PROVIDER."""
    import openai
    if OPENAI_PROVIDER == "azure":
        return openai.AzureOpenAI(
            api_key=AZURE_API_KEY,
            azure_endpoint=AZURE_ENDPOINT,
            api_version=AZURE_API_VERSION,
        )
    return openai.OpenAI(api_key=os.environ.get("OPENAI_API_KEY", ""))


def make_search_client():
    """Return an Azure AI Search SearchClient for the configured index."""
    from azure.core.credentials import AzureKeyCredential
    from azure.search.documents import SearchClient
    return SearchClient(
        endpoint=AZURE_SEARCH_ENDPOINT,
        index_name=AZURE_SEARCH_INDEX,
        credential=AzureKeyCredential(AZURE_SEARCH_API_KEY),
    )


# ---------------------------------------------------------------------------
# Intent classification is retained for reporting (intent_used in the API).
# It no longer drives fusion weights -- Azure AI Search owns hybrid fusion.
# ---------------------------------------------------------------------------
DEFAULT_INTENT = "READ_PROPERTY"
