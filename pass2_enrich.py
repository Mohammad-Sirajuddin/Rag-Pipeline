"""
Pass 2 -- Enrich raw JSON with cast edges, BFS access chains, and chunks.

Pipeline:
  load raw JSON
    |
    v
  collect cast edges
    |  - curated      (MANUAL_CASTABLE_TO)
    |  - inferred-discriminator  (e.g. DocumentTypeEnum -> Document family)
    |  - inherited    (propagated from ancestor to every descendant)
    v
  build navigation graph
    |  - member return types
    |  - indexer element types
    |  - cast edges
    v
  multi-root BFS from {Application, ApprenticeServer}
    |
    v
  enrich + write enriched_json/<Type>.json

Outputs:
  enriched_json/<Type>.json     one per type
  cast_edges.json               provenance-tagged cast inventory
  unreachable_report.json       types BFS couldn't reach

Enriched-JSON schema per type:
{
  "type_name":    str,
  "kind":         "interface" | "enum",
  "summary":      str,
  "inherits":     [str],
  "castable_to":  [str],           # flat list -- full provenance lives in cast_edges.json
  "element_type": str | null,
  "access_chain": [str],           # BFS shortest path from any root
  "chunks":       [ ... ]
}
"""

from __future__ import annotations

import json
import re
import sys
from collections import deque
from datetime import datetime, timezone
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from config import (
    RAW_JSON_DIR, ENRICHED_JSON_DIR, PIPELINE_DIR,
    MANUAL_CASTABLE_TO,
)

CAST_EDGES_PATH         = PIPELINE_DIR / "cast_edges.json"
UNREACHABLE_REPORT_PATH = PIPELINE_DIR / "unreachable_report.json"

BFS_ROOTS = ("Application", "ApprenticeServer")


# ── Load raw JSON ────────────────────────────────────────────────────────────

def load_corpus(raw_dir: Path) -> dict[str, dict]:
    corpus: dict[str, dict] = {}
    for f in raw_dir.glob("*.json"):
        data = json.loads(f.read_text(encoding="utf-8"))
        corpus[data["name"]] = data
    return corpus


# ── Cast-edge discovery ──────────────────────────────────────────────────────

_DISCRIMINATOR_ENUM_RE = re.compile(r"^(.+)Enum$")
_ENUM_VALUE_RE         = re.compile(r"^k([A-Z]\w*?)(Object)?$")


def _candidate_bases(enum_name: str) -> list[str]:
    """Given 'FooBarTypeEnum' return ['FooBarType', 'FooBar']; for 'FooBarEnum' return ['FooBar']."""
    m = _DISCRIMINATOR_ENUM_RE.match(enum_name)
    if not m:
        return []
    prefix = m.group(1)
    candidates = [prefix]
    if prefix.endswith("Type") and len(prefix) > 4:
        candidates.append(prefix[:-4])
    return candidates


def find_discriminator_cast_edges(corpus: dict[str, dict]) -> list[dict]:
    """
    Discover base -> concrete cast edges from polymorphic discriminator enums.

    Rule:
      1. Enum name matches '<X>Enum'.
      2. Find a base interface by trying <X>, then <X> with a trailing 'Type'
         stripped (so 'SweepDefinitionTypeEnum' tries SweepDefinitionType,
         then SweepDefinition).
      3. The enum's 'k<Name>(Object)?' values, stripped, must match >=2 real
         corpus interfaces. Those are the concretes (with the base excluded).

    The discriminator property may live on the base itself (e.g.
    Document.DocumentType) OR on a parent that holds the base
    (e.g. ExtrudeFeature.ExtentType discriminates PartFeatureExtent
    subtypes). Both cases are handled.

    The 'base interface must exist in the corpus' filter alone keeps
    ObjectTypeEnum out -- there is no corpus interface named 'Object'.
    """
    enums = {n: t for n, t in corpus.items() if t["kind"] == "enum"}
    interfaces = {n: t for n, t in corpus.items() if t["kind"] == "interface"}
    edges: list[dict] = []

    for enum_name, enum_data in enums.items():
        # 1. Identify the base interface from candidate name patterns
        base: str | None = None
        for cand in _candidate_bases(enum_name):
            if cand in interfaces:
                base = cand
                break
        if base is None:
            continue

        # 2. Extract concretes from enum values
        concretes: list[str] = []
        for v in enum_data.get("members", []):
            if v.get("kind") != "enum_value":
                continue
            vm = _ENUM_VALUE_RE.match(v.get("name", ""))
            if not vm:
                continue
            candidate = vm.group(1)
            if candidate in interfaces and candidate != base:
                concretes.append(candidate)
        if len(concretes) < 2:
            continue

        # 3. Identify which type holds the discriminator (for provenance)
        owner = None
        for t_name, t_data in interfaces.items():
            if any(m.get("return_type") == enum_name for m in t_data.get("members", [])):
                owner = t_name
                break

        for concrete in concretes:
            edge = {
                "from":     base,
                "to":       concrete,
                "source":   "inferred-discriminator",
                "via_enum": enum_name,
            }
            if owner and owner != base:
                edge["discriminator_owner"] = owner
            edges.append(edge)

    return edges


def _build_descendants(corpus: dict[str, dict]) -> dict[str, set[str]]:
    """Reverse inheritance closure: ancestor -> {all transitive descendants}."""
    interfaces = {n: t for n, t in corpus.items() if t["kind"] == "interface"}
    direct: dict[str, set[str]] = {n: set() for n in interfaces}
    for n, t in interfaces.items():
        for base in t.get("inherits", []):
            if base in interfaces:
                direct[base].add(n)

    descendants: dict[str, set[str]] = {n: set(ds) for n, ds in direct.items()}
    changed = True
    while changed:
        changed = False
        for ancestor, ds in descendants.items():
            new = set()
            for d in ds:
                new |= descendants.get(d, set())
            if not new.issubset(ds):
                ds |= new
                changed = True
    return descendants


def propagate_through_inheritance(
    cast_edges: list[dict], corpus: dict[str, dict],
) -> list[dict]:
    """For every cast edge X -> Y, also emit D -> Y for each descendant D of X."""
    descendants = _build_descendants(corpus)
    seen = {(e["from"], e["to"]) for e in cast_edges}
    out = list(cast_edges)

    for edge in cast_edges:
        for d in descendants.get(edge["from"], set()):
            if (d, edge["to"]) in seen:
                continue
            inherited = {
                "from":         d,
                "to":           edge["to"],
                "source":       "inherited",
                "via_ancestor": edge["from"],
            }
            if edge.get("via_enum"):
                inherited["via_enum"] = edge["via_enum"]
            out.append(inherited)
            seen.add((d, edge["to"]))
    return out


def collect_all_cast_edges(
    corpus: dict[str, dict],
) -> tuple[list[dict], dict[str, list[str]]]:
    """
    Combine curated + inferred-discriminator edges, then propagate via
    inheritance. Returns:
      cast_edges -- list of dicts with provenance
      cast_map   -- {from_type: [to_type, ...]} for the graph builder
    """
    edges: list[dict] = []

    # Curated (hand-verified) -----------------------------------------------
    for src, targets in MANUAL_CASTABLE_TO.items():
        if src not in corpus:
            continue
        for tgt in targets:
            if tgt in corpus:
                edges.append({"from": src, "to": tgt, "source": "curated"})

    # Inferred from discriminator enums -------------------------------------
    edges.extend(find_discriminator_cast_edges(corpus))

    # Propagate every edge through inheritance ------------------------------
    edges = propagate_through_inheritance(edges, corpus)

    # Build the flat map used by build_graph --------------------------------
    cast_map: dict[str, list[str]] = {}
    for e in edges:
        cast_map.setdefault(e["from"], []).append(e["to"])
    # Dedup while preserving order
    for k, v in cast_map.items():
        cast_map[k] = list(dict.fromkeys(v))

    return edges, cast_map


# ── Graph build ──────────────────────────────────────────────────────────────

def build_graph(
    corpus: dict[str, dict], cast_map: dict[str, list[str]],
) -> dict[str, list[tuple[str, str]]]:
    graph: dict[str, list[tuple[str, str]]] = {t: [] for t in corpus}

    for type_name, tdata in corpus.items():
        # Member return-type edges
        for member in tdata.get("members", []):
            ret = member.get("return_type", "")
            if member.get("kind") == "indexer":
                if ret in corpus:
                    graph[type_name].append(("[index]", ret))
            else:
                if ret in corpus and ret != type_name:
                    graph[type_name].append((member["name"], ret))

        # Upcast (inheritance) edges -- you can always navigate to a declared base.
        # This lets BFS pass through empty aggregate types like `_Document` to
        # the real members on the base (`Document`).
        for base in tdata.get("inherits", []):
            if base in corpus and base != type_name:
                graph[type_name].append(("(inherits)", base))

        # Downcast (runtime-checked cast) edges
        for target in cast_map.get(type_name, []):
            if target in corpus:
                graph[type_name].append(("(cast)", target))

    return graph


# ── Multi-root BFS ───────────────────────────────────────────────────────────

def bfs_chains_multi_root(
    graph: dict[str, list[tuple[str, str]]],
    roots: list[str],
) -> dict[str, list[str]]:
    """BFS from many roots concurrently; each type gets its shortest chain."""
    visited: dict[str, list[str]] = {}
    queue: deque[tuple[str, list[str]]] = deque()
    for r in roots:
        if r in graph and r not in visited:
            visited[r] = [r]
            queue.append((r, [r]))

    while queue:
        node, chain = queue.popleft()
        for label, neighbour in graph.get(node, []):
            if neighbour not in visited:
                step = f"{label}->{neighbour}"
                new_chain = chain + [step]
                visited[neighbour] = new_chain
                queue.append((neighbour, new_chain))
    return visited


# ── Per-type helpers ─────────────────────────────────────────────────────────

def _element_type(tdata: dict, corpus: dict[str, dict]) -> str | None:
    for m in tdata.get("members", []):
        if m.get("kind") == "indexer":
            ret = m.get("return_type", "")
            return ret if ret in corpus else None
    return None


# ── Text builders ────────────────────────────────────────────────────────────

# Cap the member-name lists in type chunks so even big interfaces
# (Application has 170 members) fit within the 8192-token embedding limit.
# Each individual member still has its own chunk for fine-grained retrieval,
# so anything trimmed here is recoverable via the per-member chunks.
MEMBER_LIST_CAP = 50


def _cap_names(names: list[str], cap: int = MEMBER_LIST_CAP) -> str:
    if len(names) <= cap:
        return ", ".join(names)
    return ", ".join(names[:cap]) + f", ... and {len(names) - cap} more"


def _type_text(
    tdata: dict, chains: dict[str, list[str]], cast_map: dict[str, list[str]],
) -> str:
    name     = tdata["name"]
    kind     = tdata["kind"]
    summary  = tdata.get("summary", "")
    inherits = tdata.get("inherits", [])
    members  = tdata.get("members", [])

    if kind == "interface":
        props   = [m["name"] for m in members if m["kind"] == "property"]
        methods = [m["name"] for m in members if m["kind"] == "method"]
        indexer = [m for m in members if m["kind"] == "indexer"]

        parts = [f"Interface {name}."]
        if summary:
            parts.append(summary)
        if inherits:
            parts.append(f"Inherits: {', '.join(inherits)}.")
        if props:
            parts.append(f"Properties: {_cap_names(props)}.")
        if methods:
            parts.append(f"Methods: {_cap_names(methods)}.")
        if indexer:
            elem = indexer[0].get("return_type", "object")
            parts.append(f"Collection of {elem} (indexed access).")
        chain = chains.get(name)
        if chain and len(chain) > 1:
            parts.append(f"Access path: {' > '.join(chain)}.")
        casts = cast_map.get(name, [])
        if casts:
            parts.append(f"Can be cast to: {', '.join(casts)}.")
    else:
        values = [m["name"] for m in members if m["kind"] == "enum_value"]
        parts = [f"Enum {name}."]
        if summary:
            parts.append(summary)
        if values:
            parts.append(f"Values: {_cap_names(values)}.")

    return " ".join(parts)


def _member_text(member: dict, type_name: str) -> str:
    kind    = member["kind"]
    name    = member["name"]
    summary = member.get("summary", "")

    if kind == "property":
        ret = member.get("return_type", "")
        rw  = "Read-only. " if member.get("is_readonly") else "Read-write. "
        parts = [f"Property {name} on {type_name}.", f"Returns {ret}.", rw]
        if summary:
            parts.append(summary)
        return " ".join(parts)

    if kind == "indexer":
        ret = member.get("return_type", "object")
        parts = [f"Item indexer on {type_name}.", f"Returns {ret} by index."]
        if summary:
            parts.append(summary)
        return " ".join(parts)

    if kind == "method":
        ret    = member.get("return_type", "void")
        params = member.get("params", [])
        param_str = ", ".join(f"{p['type']} {p['name']}".strip() for p in params) if params else "no parameters"
        parts = [f"Method {name} on {type_name}.", f"Returns {ret}.", f"Parameters: {param_str}."]
        if summary:
            parts.append(summary)
        return " ".join(parts)

    if kind == "enum_value":
        val  = member.get("value", "")
        parts = [f"Enum value {name} in {type_name}."]
        if val:
            parts.append(f"Numeric value: {val}.")
        if summary:
            parts.append(summary)
        return " ".join(parts)

    return f"{kind} {name} on {type_name}. {summary}"


# ── Member metadata enrichment (AIEngine-agent-compatible fields) ─────────────
# These fields are derived from data already present (the BFS access chain + each
# member's is_readonly / params / return_type). They live in metadata only — the
# embedding text is NOT changed, so re-embedding is a 100% cache hit. The AIEngine
# agents read these (APIExtractor, member_lookup, doc-type filter, recipe patching).
# Bool-ish fields use "True"/"False" strings to match AIEngine's stringly contract.

_TYPE_FIELD = {"property": "property", "method": "method", "indexer": "property", "enum_value": "enum"}


def _classify_doc_type_from_chain(chain_str: str) -> str:
    """Classify which document context an access chain reaches (DrawingDocument
    first — most common for our rules). Mirrors AIEngine's classifier."""
    if "DrawingDocument" in chain_str:
        return "drawing"
    if "PartDocument" in chain_str or "PartComponentDefinition" in chain_str:
        return "part"
    if "AssemblyDocument" in chain_str or "AssemblyComponentDefinition" in chain_str:
        return "assembly"
    return "universal"


def _member_metadata(member: dict, type_name: str, chain: list[str], m_name: str, m_kind: str) -> dict:
    """Build the agent-compatible metadata dict for a member chunk."""
    chain_str = " > ".join(chain)
    # Reach path to the member = chain-to-owner-type + member (mirrors retrieve._reach_path)
    if m_kind == "indexer":
        access_chain = f"{chain_str}[index]" if chain_str else "[index]"
    else:
        access_chain = f"{chain_str}.{m_name}" if chain_str else m_name

    ret = member.get("return_type", "") or ""

    if m_kind in ("property", "indexer"):
        rw = "[get]" if member.get("is_readonly") else "[get/set]"
        signature = f"{type_name}.{m_name}: {ret} {rw}".strip()
    elif m_kind == "method":
        params = member.get("params", []) or []
        pstr = ", ".join(f"{p.get('type', '')} {p.get('name', '')}".strip() for p in params)
        signature = f"{type_name}.{m_name}({pstr}): {ret or 'void'}"
    else:  # enum_value
        signature = f"{type_name}.{m_name}"

    dt = _classify_doc_type_from_chain(chain_str)
    if dt == "universal":
        doc_types, is_universal = "part,assembly,drawing", "True"
        acd = acp = aca = ""
    else:
        doc_types, is_universal = dt, "False"
        acd = access_chain if dt == "drawing" else ""
        acp = access_chain if dt == "part" else ""
        aca = access_chain if dt == "assembly" else ""

    meta = {
        "type_name":             type_name,
        "member_name":           m_name,
        "member_kind":           m_kind,
        "return_type":           ret,
        "chunk_type":            "member",
        "type":                  _TYPE_FIELD.get(m_kind, m_kind),
        "signature":             signature,
        "access_chain":          access_chain,
        "access_chain_drawing":  acd,
        "access_chain_part":     acp,
        "access_chain_assembly": aca,
        "doc_types":             doc_types,
        "is_universal":          is_universal,
        "has_broken_chain":      "False",  # BFS chains have no '..' gaps
    }
    if m_kind in ("property", "indexer"):
        meta["can_read"]  = "True"
        meta["can_write"] = "False" if member.get("is_readonly") else "True"
    elif m_kind == "method":
        params = member.get("params", []) or []
        meta["has_parameters"] = "True" if params else "False"
        meta["param_count"]    = str(len(params))
    return meta


# ── Build enriched record ────────────────────────────────────────────────────

def enrich(
    tdata: dict,
    chains: dict[str, list[str]],
    corpus: dict[str, dict],
    cast_map: dict[str, list[str]],
) -> dict:
    name = tdata["name"]
    kind = tdata["kind"]
    chain = chains.get(name, [name])

    enriched = {
        "type_name":    name,
        "kind":         kind,
        "summary":      tdata.get("summary", ""),
        "inherits":     tdata.get("inherits", []),
        "castable_to":  cast_map.get(name, []),
        "element_type": _element_type(tdata, corpus),
        "access_chain": chain,
        "chunks":       [],
    }

    enriched["chunks"].append({
        "chunk_id":           f"{name}::__type__",
        "chunk_type":         "type",
        "text_for_embedding": _type_text(tdata, chains, cast_map),
        "metadata": {
            "type_name":  name,
            "kind":       kind,
            "chunk_type": "type",
        },
    })

    for member in tdata.get("members", []):
        m_kind = member["kind"]
        # COM collections expose their accessor as `.Item`; the parser records the
        # C# `this[...]` indexer as `__indexer__`. Store it under its real COM name
        # so exact-match (`Type.Item`) and dense retrieval resolve it. member_kind
        # stays "indexer" so reach-path still renders `chain[index]`.
        m_name = "Item" if m_kind == "indexer" else member["name"]
        enriched["chunks"].append({
            "chunk_id":           f"{name}::{m_name}",
            "chunk_type":         "member",
            "text_for_embedding": _member_text(member, name),
            "metadata":           _member_metadata(member, name, chain, m_name, m_kind),
        })

    return enriched


# ── Report builders ──────────────────────────────────────────────────────────

def _write_cast_edges_report(cast_edges: list[dict]) -> dict:
    by_source: dict[str, int] = {}
    for e in cast_edges:
        by_source[e["source"]] = by_source.get(e["source"], 0) + 1

    payload = {
        "generated": datetime.now(timezone.utc).isoformat(timespec="seconds"),
        "totals":    {"total": len(cast_edges), **by_source},
        "edges":     cast_edges,
    }
    CAST_EDGES_PATH.write_text(json.dumps(payload, indent=2, ensure_ascii=False), encoding="utf-8")
    return payload["totals"]


def _write_unreachable_report(
    corpus: dict[str, dict], chains: dict[str, list[str]], roots: list[str],
) -> dict:
    unreachable = sorted(t for t in corpus if t not in chains)
    by_kind: dict[str, int] = {}
    for t in unreachable:
        k = corpus[t]["kind"]
        by_kind[k] = by_kind.get(k, 0) + 1

    payload = {
        "generated":   datetime.now(timezone.utc).isoformat(timespec="seconds"),
        "roots_used":  roots,
        "totals": {
            "reachable":   len(chains),
            "unreachable": len(unreachable),
            "by_kind":     by_kind,
        },
        "unreachable": [{"name": t, "kind": corpus[t]["kind"]} for t in unreachable],
    }
    UNREACHABLE_REPORT_PATH.write_text(json.dumps(payload, indent=2, ensure_ascii=False), encoding="utf-8")
    return payload["totals"]


# ── Entry point ──────────────────────────────────────────────────────────────

def main() -> None:
    ENRICHED_JSON_DIR.mkdir(parents=True, exist_ok=True)

    print("Loading raw JSON...")
    corpus = load_corpus(RAW_JSON_DIR)
    print(f"  {len(corpus)} types loaded.")

    print("Discovering cast edges...")
    cast_edges, cast_map = collect_all_cast_edges(corpus)
    cast_totals = _write_cast_edges_report(cast_edges)
    print(f"  Cast edges: {cast_totals['total']} total")
    for src in ("curated", "inferred-discriminator", "inherited"):
        if src in cast_totals:
            print(f"    {src:<28} {cast_totals[src]:>5}")
    print(f"  Saved {CAST_EDGES_PATH.name}.")

    print("Building navigation graph...")
    graph = build_graph(corpus, cast_map)
    total_edges = sum(len(v) for v in graph.values())
    print(f"  {total_edges} graph edges.")

    roots_present = [r for r in BFS_ROOTS if r in corpus]
    print(f"BFS roots: {roots_present}")
    chains = bfs_chains_multi_root(graph, roots_present)

    reach_totals = _write_unreachable_report(corpus, chains, roots_present)
    print(f"  Reachable  : {reach_totals['reachable']} / {len(corpus)}")
    print(f"  Unreachable: {reach_totals['unreachable']}")
    if reach_totals["unreachable"]:
        print(f"    by kind: {reach_totals['by_kind']}")
    print(f"  Saved {UNREACHABLE_REPORT_PATH.name}.")

    print("Enriching and writing chunks...")
    total_chunks = 0
    n_types = len(corpus)
    for idx, (type_name, tdata) in enumerate(sorted(corpus.items()), 1):
        enriched = enrich(tdata, chains, corpus, cast_map)
        out = ENRICHED_JSON_DIR / f"{type_name}.json"
        out.write_text(json.dumps(enriched, indent=2, ensure_ascii=False), encoding="utf-8")
        total_chunks += len(enriched["chunks"])
        if idx % 500 == 0 or idx == n_types:
            print(f"  [{idx:>4}/{n_types}]  ({total_chunks} chunks so far)")

    print(f"\nDone. {n_types} types -> {total_chunks} total chunks.")


if __name__ == "__main__":
    main()
