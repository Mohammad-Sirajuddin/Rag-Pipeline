"""
Intent classification for retrieval queries.

Maps natural-language step text to one of:

  NAVIGATE_TYPE       -- get a document / cast to a concrete type
  NAVIGATE_COLLECTION -- iterate / access a collection / "for each X"
  READ_PROPERTY       -- read a specific property or member value
  VALIDATE_CONSTANT   -- compare against a constant or enum value

The intent only affects the RRF dense/sparse weighting in retrieve.py:
  NAVIGATE_TYPE       -> 0.7 / 0.3   (dense-heavy)
  NAVIGATE_COLLECTION -> 0.7 / 0.3   (dense-heavy)
  READ_PROPERTY       -> 0.5 / 0.5   (balanced)
  VALIDATE_CONSTANT   -> 0.3 / 0.7   (sparse-heavy -- exact name match matters)

Rules-first, no LLM. The patterns below were derived from the 221-case
recipe eval; if eval surfaces ambiguous cases we can add an LLM fallback,
but in practice the exact layer dominates and intent matters less than
anchor extraction.
"""
from __future__ import annotations

import re
from typing import Literal

Intent = Literal[
    "NAVIGATE_TYPE",
    "NAVIGATE_COLLECTION",
    "READ_PROPERTY",
    "VALIDATE_CONSTANT",
]

VALID_INTENTS: tuple[Intent, ...] = (
    "NAVIGATE_TYPE",
    "NAVIGATE_COLLECTION",
    "READ_PROPERTY",
    "VALIDATE_CONSTANT",
)

# VALIDATE_CONSTANT: explicit comparison or constraint phrases.
# These are very specific -- they win over iteration/navigation signals when
# the step's actual operation is a comparison.
_VALIDATE_RE = re.compile(
    r"\b("
    r"validate(?:\s+that)?|"
    r"compar(?:e|ing)(?:\s+(?:against|to|with))?|"
    r"assert(?:\s+that)?|"
    r"check\s+(?:if|whether|that)|"
    r"verify\s+(?:that|the\s+\w+\s+is|it\s+is)|"
    r"must\s+(?:be|equal|match|contain)|"
    r"should\s+(?:be|equal|match|contain)|"
    r"equals?\s+(?:to|the|'|\")|"
    r"matches?\s+(?:the|a|'|\")|"
    r"contains?\s+(?:the|a|'|\")|"
    r"in\s*[\[\(]|"               # "in [A0, A1, A2, A3]"
    r"one\s+of\s+(?:the\s+)?(?:allowed|valid|standard)"
    r")\b",
    re.IGNORECASE,
)

# NAVIGATE_COLLECTION (iteration): strong signals.
_ITER_RE = re.compile(
    r"\b("
    r"iterate(?:\s+(?:through|over|each))?|"
    r"loop\s+(?:through|over)|"
    r"for\s+each|foreach|"
    r"each\s+[A-Z]|"              # "each Sheet"
    r"every\s+[A-Z]|"
    r"all\s+(?:the\s+)?[a-z]+s\b"  # "all sheets", "all properties"
    r")",
    re.IGNORECASE,
)

# NAVIGATE_COLLECTION (access without iteration): "the Sheets collection",
# "PropertySets collection", etc. Weaker than ITER, used as a fallback so
# "get the active X" (NAV_TYPE) still wins when both could fire.
_COLLECTION_REF_RE = re.compile(
    r"\b[A-Z][A-Za-z]+\s+collection\b",
)

# NAVIGATE_TYPE: get-active / cast-as / "ensure it is X".
_NAV_TYPE_RE = re.compile(
    r"\b("
    r"get\s+the\s+active|active\s+(?:document|drawing|part|assembly)|"
    r"cast(?:\s+(?:it\s+)?(?:as|to))?\s+(?:a\s+|an\s+|the\s+)?[A-Z][A-Za-z]+|"
    r"ensure\s+(?:it\s+is|the\s+document\s+(?:is|type\s+is))(?:\s+(?:a|an|of\s+type))?\s+[A-Z][A-Za-z]+|"
    r"verify\s+(?:it\s+is|the\s+document\s+type\s+is)\s+(?:a\s+)?[A-Z][A-Za-z]+"
    r")",
    re.IGNORECASE,
)


def classify_intent(query: str) -> Intent:
    """
    Rule-based intent classifier.

    Order:
      1. VALIDATE_CONSTANT  -- explicit comparison/constraint phrases
      2. NAVIGATE_COLLECTION via iteration ("iterate", "for each", "every X")
      3. NAVIGATE_TYPE      -- "get the active X", "cast as X"
      4. NAVIGATE_COLLECTION via collection-name reference ("the Sheets collection")
      5. READ_PROPERTY      -- default

    The split between ITER (step 2) and COLLECTION_REF (step 4) lets us pick
    NAV_TYPE for a query like "Access the active Sheet from the DrawingDocument"
    (which mentions "Sheet" but is really a navigation to a specific instance),
    while still classifying "Access the Sheets collection" as NAV_COLLECTION.
    """
    if _VALIDATE_RE.search(query):
        return "VALIDATE_CONSTANT"
    if _ITER_RE.search(query):
        return "NAVIGATE_COLLECTION"
    if _NAV_TYPE_RE.search(query):
        return "NAVIGATE_TYPE"
    if _COLLECTION_REF_RE.search(query):
        return "NAVIGATE_COLLECTION"
    return "READ_PROPERTY"


def normalize_intent(value: str | None) -> Intent:
    """Coerce an external intent string to a valid intent; fall back to
    READ_PROPERTY if value is None or unrecognised."""
    if not value:
        return "READ_PROPERTY"
    v = value.strip().upper()
    if v in VALID_INTENTS:
        return v  # type: ignore[return-value]
    return "READ_PROPERTY"


if __name__ == "__main__":
    # Quick self-test with representative recipe-step queries
    samples = [
        ("Get the active DrawingDocument object",                      "NAVIGATE_TYPE"),
        ("Access the Sheets collection from the DrawingDocument",      "NAVIGATE_COLLECTION"),
        ("Iterate through each Sheet in the Sheets collection",        "NAVIGATE_COLLECTION"),
        ("Retrieve the Size property of each Sheet",                   "NAVIGATE_COLLECTION"),
        ("Validate the Size property against A0, A1, A2, A3",          "VALIDATE_CONSTANT"),
        ("Check if the TitleBlock name contains 'AC'",                 "VALIDATE_CONSTANT"),
        ("Compare the extracted 10-digit numbers",                     "VALIDATE_CONSTANT"),
        ("Read the FullFileName property of the DrawingDocument",      "READ_PROPERTY"),
        ("Cast the active document as a DrawingDocument",              "NAVIGATE_TYPE"),
    ]
    print(f"{'expected':<22}  {'classified':<22}  query")
    print("-" * 90)
    for q, expected in samples:
        got = classify_intent(q)
        mark = "OK" if got == expected else "!!"
        print(f"  {mark} {expected:<19} {got:<22}  {q[:55]}")
