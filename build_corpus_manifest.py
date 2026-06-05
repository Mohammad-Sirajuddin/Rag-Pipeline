"""
Phase 0 - Build the production corpus manifest.

Scans every .cs file under CORPUS_DIR, identifies the primary declared kind
(interface / enum / class / delegate / struct), applies the include/exclude
rules, and emits corpus_manifest.json.

Selection rules (see ARCHITECTURE.html section 4):
  INCLUDE  if declared kind is `interface` or `enum`.
  EXCLUDE  if kind is class / delegate / struct.
  EXCLUDE  interface if its NAME signals an event/sink dispinterface:
             - ends in 'Events' / 'Sink' / '_Event'
             - matches IRx<...>Events<...>
  EXCLUDE  interface if it inherits a known event-interface base
             (e.g. anything in EVENT_BASE_NAMES or matching *_Event).

Outputs corpus_manifest.json:
{
  "generated":   "2026-05-29T...",
  "totals":      {"scanned": N, "included": N, "excluded": N},
  "by_kind":     {"interface": N, "enum": N, ...},
  "by_exclude":  {"reason": count, ...},
  "included":    [{"file": "...", "name": "...", "kind": "interface|enum"}],
  "excluded":    [{"file": "...", "name": "...", "kind": "...", "reason": "..."}]
}
"""

from __future__ import annotations

import json
import re
import sys
from datetime import datetime, timezone
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from config import CORPUS_DIR, PIPELINE_DIR

MANIFEST_PATH = PIPELINE_DIR / "corpus_manifest.json"

# ---------------------------------------------------------------------------
# Patterns
# ---------------------------------------------------------------------------
TYPE_DECL_RE = re.compile(
    r'^public\s+(?:sealed\s+)?(?P<kind>interface|enum|class|delegate|struct)\s+'
    r'(?P<name>\w+)(?:\s*:\s*(?P<bases>[^{]+))?',
    re.MULTILINE,
)

# Name suffix patterns that flag an event/sink dispinterface.
EVENT_NAME_RE = re.compile(
    r'(?:Events|Sink|_Event)$|^IRx\w*Events\w*$',
    re.IGNORECASE,
)

# Bases whose presence in the inherits list flags an event-side interface.
# These are the well-known event-base interfaces; pattern-fallback covers the rest.
EVENT_BASE_NAMES = {
    "_VbaImplementationEvents_Event",
    "_VbaImplementationDrawingEvents_Event",
    "_VbaImplementationAssemblyEvents_Event",
    "_VbaImplementationPartEvents_Event",
}
EVENT_BASE_RE = re.compile(r'_Event$|Events?_Event$', re.IGNORECASE)


# ---------------------------------------------------------------------------
# Per-file classification
# ---------------------------------------------------------------------------
def classify_file(path: Path) -> dict:
    """
    Read enough of `path` to find the primary type declaration. Return a dict:
      { "file": str, "name": str | None, "kind": str | None,
        "bases": [str], "include": bool, "reason": str }
    """
    text = path.read_text(encoding="utf-8", errors="replace")
    m = TYPE_DECL_RE.search(text)
    if not m:
        return {
            "file": path.name, "name": None, "kind": None, "bases": [],
            "include": False, "reason": "no_public_type_declaration",
        }

    kind  = m.group("kind")
    name  = m.group("name")
    bases = [b.strip() for b in (m.group("bases") or "").split(",") if b.strip()]

    # 1) Kind-based exclusion
    if kind in ("class", "delegate", "struct"):
        return {
            "file": path.name, "name": name, "kind": kind, "bases": bases,
            "include": False, "reason": f"kind_{kind}",
        }

    # 2) Interface: semantic event/sink exclusion
    if kind == "interface":
        if EVENT_NAME_RE.search(name):
            return {
                "file": path.name, "name": name, "kind": kind, "bases": bases,
                "include": False, "reason": "event_sink_name_pattern",
            }
        # Exclude ONLY when the interface is a pure event aggregate -- i.e. every
        # base it inherits from is an event interface. If it inherits a real
        # API base alongside an event provider (e.g. `_Document : Document,
        # _VbaImplementationEvents_Event`), keep it -- it's a primary interface.
        if bases:
            event_bases     = [b for b in bases if b in EVENT_BASE_NAMES or EVENT_BASE_RE.search(b)]
            non_event_bases = [b for b in bases if b not in event_bases]
            if event_bases and not non_event_bases:
                return {
                    "file": path.name, "name": name, "kind": kind, "bases": bases,
                    "include": False, "reason": "purely_event_aggregate",
                }

    # 3) Default: include
    return {
        "file": path.name, "name": name, "kind": kind, "bases": bases,
        "include": True, "reason": "ok",
    }


# ---------------------------------------------------------------------------
# Manifest build
# ---------------------------------------------------------------------------
def build_manifest() -> dict:
    files = sorted(CORPUS_DIR.glob("*.cs"), key=lambda p: p.name.lower())
    included: list[dict] = []
    excluded: list[dict] = []
    by_kind:    dict[str, int] = {}
    by_exclude: dict[str, int] = {}

    for p in files:
        c = classify_file(p)
        k = c["kind"] or "unknown"
        by_kind[k] = by_kind.get(k, 0) + 1
        if c["include"]:
            included.append({"file": c["file"], "name": c["name"], "kind": c["kind"]})
        else:
            by_exclude[c["reason"]] = by_exclude.get(c["reason"], 0) + 1
            excluded.append({
                "file": c["file"], "name": c["name"], "kind": c["kind"],
                "reason": c["reason"],
            })

    return {
        "generated":  datetime.now(timezone.utc).isoformat(timespec="seconds"),
        "corpus_dir": str(CORPUS_DIR),
        "totals":     {"scanned": len(files), "included": len(included), "excluded": len(excluded)},
        "by_kind":    dict(sorted(by_kind.items())),
        "by_exclude": dict(sorted(by_exclude.items(), key=lambda kv: -kv[1])),
        "included":   included,
        "excluded":   excluded,
    }


# ---------------------------------------------------------------------------
# CLI
# ---------------------------------------------------------------------------
def main() -> None:
    print(f"Scanning {CORPUS_DIR} ...")
    manifest = build_manifest()

    MANIFEST_PATH.write_text(
        json.dumps(manifest, indent=2, ensure_ascii=False), encoding="utf-8"
    )

    t = manifest["totals"]
    print(f"\nScanned : {t['scanned']:>5}")
    print(f"Included: {t['included']:>5}")
    print(f"Excluded: {t['excluded']:>5}")

    print("\nBy declared kind:")
    for k, n in manifest["by_kind"].items():
        print(f"  {k:<12} {n:>5}")

    print("\nExclusion reasons:")
    for r, n in manifest["by_exclude"].items():
        print(f"  {r:<28} {n:>5}")

    print(f"\nManifest written: {MANIFEST_PATH}")


if __name__ == "__main__":
    main()
