"""
Pass 1 — Parse .cs files → raw JSON (one file per type in raw_json/).

Output schema (one JSON per type):
{
  "name": str,
  "kind": "interface" | "enum",
  "file": str,
  "summary": str,
  "inherits": [str, ...],
  "members": [
    {
      "kind": "property" | "indexer" | "method" | "enum_value",
      "name": str,
      "return_type": str,       # property / indexer / method
      "value": str,             # enum_value only
      "is_readonly": bool,      # property / indexer
      "params": [{"type":str,"name":str},...],  # method
      "summary": str
    }, ...
  ]
}
"""

import re
import json
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from config import (
    CORPUS_DIR, RAW_JSON_DIR, PIPELINE_DIR, TRIAL_FILES, CORPUS_FILES,
    SKIP_MEMBER_NAMES,
)

PARSE_REPORT_PATH = PIPELINE_DIR / "parse_report.json"

# ── Regex helpers ────────────────────────────────────────────────────────────
_TYPE_DECL_RE = re.compile(r'public\s+(interface|enum)\s+(\w+)(?:\s*:\s*(.+))?')
_SUMMARY_RE   = re.compile(r'<summary>(.*?)</summary>', re.DOTALL | re.IGNORECASE)


def _clean_summary(comment_lines: list[str]) -> str:
    joined = ' '.join(ln.lstrip('/ ').strip() for ln in comment_lines)
    m = _SUMMARY_RE.search(joined)
    raw = m.group(1) if m else joined
    return re.sub(r'\s+', ' ', raw).strip()


# ── Completion check (interface members only) ────────────────────────────────

def _is_complete(decl_lines: list[str]) -> bool:
    """Return True once the accumulated lines form one complete member declaration."""
    last = decl_lines[-1].rstrip()
    if last.endswith('}'):          # property / indexer on one line
        return True
    if last.endswith(');'):         # method (single or multi-line)
        joined = '\n'.join(decl_lines)
        return joined.count('(') >= joined.count(')')
    # Event or no-paren prototype: ends with ; and no open parens
    if last.endswith(';') and '(' not in '\n'.join(decl_lines):
        return True
    return False


# ── Property / indexer ───────────────────────────────────────────────────────

def _parse_property(decl: str, summary: str) -> dict | None:
    brace = decl.find('{')
    if brace == -1:
        return None
    before = decl[:brace].strip()
    inside = decl[brace:]

    tokens = before.split()
    if len(tokens) < 2:
        return None

    # Indexer: "ReturnType this[params] { ... }"
    if 'this[' in before or 'this [' in before:
        return {
            "kind":        "indexer",
            "name":        "__indexer__",
            "return_type": tokens[0],
            "is_readonly": 'set;' not in inside,
            "summary":     summary,
        }

    return {
        "kind":        "property",
        "name":        tokens[-1],
        "return_type": ' '.join(tokens[:-1]),
        "is_readonly": 'set;' not in inside,
        "summary":     summary,
    }


# ── Method ───────────────────────────────────────────────────────────────────

def _parse_method(decl_lines: list[str], summary: str) -> dict | None:
    first = decl_lines[0].strip()
    if first.startswith('new '):
        first = first[4:].lstrip()

    paren = first.find('(')
    if paren == -1:
        return None

    before_tokens = first[:paren].strip().split()
    if len(before_tokens) < 2:
        return None

    return_type = before_tokens[0]
    name        = before_tokens[-1]

    params: list[dict] = []
    joined = '\n'.join(decl_lines)
    m = re.search(r'\((.+)\)\s*;', joined, re.DOTALL)
    if m:
        raw = m.group(1).strip()
        if raw:
            for part in raw.split(','):
                part = re.sub(r'\[[^\]]*\]', '', part).strip()   # strip [In], [MarshalAs]
                part = re.sub(r'\s*=\s*\S+$', '', part).strip()  # strip defaults
                toks = part.split()
                if len(toks) >= 2:
                    params.append({"type": toks[-2], "name": toks[-1]})
                elif len(toks) == 1 and toks[0]:
                    params.append({"type": toks[0], "name": ""})

    return {
        "kind":        "method",
        "name":        name,
        "return_type": return_type,
        "params":      params,
        "summary":     summary,
    }


# ── Enum value ───────────────────────────────────────────────────────────────

def _parse_enum_value(line: str, summary: str) -> dict | None:
    # Strip leading [TypeLibVar(...)] attribute (same line in decompiled enums)
    line = re.sub(r'^\[TypeLibVar\([^\)]+\)\]\s*', '', line).strip()
    line = line.split('//')[0].rstrip().rstrip(',').strip()
    if not line:
        return None
    name, val = (line.split('=', 1) + [''])[:2]
    name = name.strip()
    if not re.match(r'^[A-Za-z_]\w*$', name):
        return None
    return {
        "kind":    "enum_value",
        "name":    name,
        "value":   val.strip(),
        "summary": summary,
    }


# ── Interface body parser ────────────────────────────────────────────────────

def _parse_interface_members(
    lines: list[str], start: int, anomalies: list[dict] | None = None,
) -> list[dict]:
    if anomalies is None:
        anomalies = []
    members:     list[dict] = []
    summary_buf: list[str]  = []
    decl_buf:    list[str]  = []
    in_member   = False
    i = start

    while i < len(lines):
        line = lines[i].strip(); i += 1

        if not in_member:
            if not line:
                continue
            if line == '}':
                break
            if line.startswith('///'):
                summary_buf.append(line)
                continue
            if line.startswith('['):
                # Type-lib attributes (FHidden, FRestricted, DispId, MethodImpl, ...) -- skip;
                # we no longer differentiate hidden vs visible members.
                continue
            # Start of a declaration
            decl_buf  = [line]
            in_member = True
        else:
            decl_buf.append(line)

        if in_member and _is_complete(decl_buf):
            in_member = False
            summary  = _clean_summary(summary_buf)
            decl_str = decl_buf[0].strip()
            summary_buf.clear()

            # Classify: property/indexer vs method/event
            if '{' in decl_str and decl_str.endswith('}'):
                member = _parse_property(decl_str, summary)
            elif '(' in '\n'.join(decl_buf):
                member = _parse_method(decl_buf, summary)
            else:
                anomalies.append({
                    "kind":       "unrecognized_declaration",
                    "first_line": decl_str[:200],
                    "n_lines":    len(decl_buf),
                })
                decl_buf.clear()
                continue  # event or unrecognised -- skip

            decl_buf.clear()

            if member is None:
                anomalies.append({
                    "kind":       "member_parse_returned_none",
                    "first_line": decl_str[:200],
                })
                continue
            if member["name"] in SKIP_MEMBER_NAMES:
                continue
            # Keep `Parent` only when strongly typed (real parent-type info);
            # drop the generic `object Parent` boilerplate.
            if member["name"] == "Parent" and member.get("return_type", "object").strip() == "object":
                continue
            members.append(member)

    return members


# ── Enum body parser ─────────────────────────────────────────────────────────

def _parse_enum_members(
    lines: list[str], start: int, anomalies: list[dict] | None = None,
) -> list[dict]:
    if anomalies is None:
        anomalies = []
    members:     list[dict] = []
    summary_buf: list[str]  = []
    i = start

    while i < len(lines):
        line = lines[i].strip(); i += 1

        if not line or line == '{':
            continue
        if line == '}':
            break
        if line.startswith('///'):
            summary_buf.append(line)
            continue
        # Non-value attribute (shouldn't appear in enum body except TypeLibVar same-line)
        if line.startswith('[') and 'TypeLibVar' not in line:
            summary_buf.clear()
            continue

        raw_line = line
        member   = _parse_enum_value(line, _clean_summary(summary_buf))
        summary_buf.clear()

        if member is None:
            anomalies.append({
                "kind":       "enum_value_parse_failed",
                "first_line": raw_line[:200],
            })
            continue
        members.append(member)

    return members


# ── Top-level file parser ────────────────────────────────────────────────────

def parse_cs_file(filepath: Path) -> dict | None:
    text  = filepath.read_text(encoding='utf-8', errors='replace')
    lines = text.splitlines()

    result = {
        "name": "", "kind": "", "file": filepath.name,
        "summary": "", "inherits": [], "members": [],
    }
    anomalies: list[dict] = []

    summary_buf: list[str] = []

    for idx, raw in enumerate(lines):
        line = raw.strip()

        if line.startswith('///'):
            summary_buf.append(line)
            continue

        # Lines that don't reset summary accumulation
        if (not line or line.startswith('//') or line.startswith('[')
                or line.startswith('using') or line.startswith('namespace')
                or line.startswith('#')):
            continue

        # Type declaration
        m = _TYPE_DECL_RE.search(line)
        if m:
            result["kind"]    = m.group(1)
            result["name"]    = m.group(2)
            result["summary"] = _clean_summary(summary_buf)
            if m.group(3):
                result["inherits"] = [x.strip() for x in m.group(3).split(',')]

            # Locate the opening brace of the type body
            body_start = idx + 1
            while body_start < len(lines) and lines[body_start].strip() != '{':
                body_start += 1
            body_start += 1  # skip '{'

            if result["kind"] == "interface":
                result["members"] = _parse_interface_members(lines, body_start, anomalies)
            else:
                result["members"] = _parse_enum_members(lines, body_start, anomalies)
            break

        # Any other content before the type declaration resets summary
        summary_buf.clear()

    if not result["name"]:
        return None
    result["_anomalies"] = anomalies
    return result


# ── Entry point ──────────────────────────────────────────────────────────────

def _pick_file_list(mode: str) -> list[str]:
    if mode == "corpus":
        if not CORPUS_FILES:
            print("ERROR: CORPUS_FILES is empty. Run build_corpus_manifest.py first.")
            sys.exit(1)
        return CORPUS_FILES
    return TRIAL_FILES


def main(mode: str = "trial", verbose: bool = False) -> None:
    from datetime import datetime, timezone

    RAW_JSON_DIR.mkdir(parents=True, exist_ok=True)
    files = _pick_file_list(mode)

    # Per-run buckets for the parse report
    ok_files:           list[dict] = []
    not_found:          list[str]  = []
    no_type_found:      list[str]  = []
    parse_exceptions:   list[dict] = []
    zero_member_types:  list[dict] = []   # interfaces parsed with 0 members
    anomalies_by_kind:  dict[str, int] = {}
    anomaly_samples:    dict[str, list[dict]] = {}  # first N of each kind
    ANOMALY_SAMPLE_CAP = 8

    for idx, fname in enumerate(files, 1):
        src = CORPUS_DIR / fname
        if not src.exists():
            not_found.append(fname)
            continue
        try:
            data = parse_cs_file(src)
        except Exception as exc:
            parse_exceptions.append({"file": fname, "error": f"{type(exc).__name__}: {exc}"})
            continue

        if data is None:
            no_type_found.append(fname)
            continue

        # Write the raw JSON
        out = RAW_JSON_DIR / f"{data['name']}.json"
        # Strip _anomalies before persisting to keep raw_json clean
        anomalies = data.pop("_anomalies", [])
        out.write_text(json.dumps(data, indent=2, ensure_ascii=False), encoding='utf-8')

        n_members = len(data["members"])
        ok_files.append({
            "file":      fname,
            "name":      data["name"],
            "kind":      data["kind"],
            "n_members": n_members,
            "n_anomalies": len(anomalies),
        })

        # Zero-member interface flag (enums with 0 members would be weird too)
        if data["kind"] == "interface" and n_members == 0:
            zero_member_types.append({"file": fname, "name": data["name"]})

        # Tally anomalies
        for a in anomalies:
            k = a.get("kind", "unknown")
            anomalies_by_kind[k] = anomalies_by_kind.get(k, 0) + 1
            bucket = anomaly_samples.setdefault(k, [])
            if len(bucket) < ANOMALY_SAMPLE_CAP:
                bucket.append({"file": fname, **a})

        if verbose or idx % 250 == 0 or idx == len(files):
            print(f"  [{idx:>4}/{len(files)}]  {data['name'][:50]:<50}  ({data['kind']}, {n_members} members)")

    # Build the report
    report = {
        "generated":         datetime.now(timezone.utc).isoformat(timespec="seconds"),
        "mode":              mode,
        "totals": {
            "attempted":             len(files),
            "ok":                    len(ok_files),
            "not_found":             len(not_found),
            "no_type_found":         len(no_type_found),
            "parse_exceptions":      len(parse_exceptions),
            "zero_member_types":     len(zero_member_types),
            "total_anomalies":       sum(anomalies_by_kind.values()),
        },
        "anomalies_by_kind":  dict(sorted(anomalies_by_kind.items(), key=lambda kv: -kv[1])),
        "anomaly_samples":    anomaly_samples,
        "parse_exceptions":   parse_exceptions,
        "no_type_found":      no_type_found,
        "not_found":          not_found,
        "zero_member_types":  zero_member_types,
    }
    PARSE_REPORT_PATH.write_text(
        json.dumps(report, indent=2, ensure_ascii=False), encoding='utf-8',
    )

    # Console summary
    t = report["totals"]
    print(f"\n{'='*60}")
    print(f"Mode               : {mode}")
    print(f"Attempted          : {t['attempted']}")
    print(f"Parsed OK          : {t['ok']}")
    print(f"Not found on disk  : {t['not_found']}")
    print(f"No type declaration: {t['no_type_found']}")
    print(f"Parse exceptions   : {t['parse_exceptions']}")
    print(f"Zero-member types  : {t['zero_member_types']}")
    print(f"Total anomalies    : {t['total_anomalies']}")
    if report["anomalies_by_kind"]:
        print("\nAnomalies by kind:")
        for k, n in report["anomalies_by_kind"].items():
            print(f"  {k:<32} {n:>6}")
    print(f"\nReport written: {PARSE_REPORT_PATH}")


if __name__ == "__main__":
    import argparse
    p = argparse.ArgumentParser(description="Parse Inventor Interop .cs files into raw JSON")
    p.add_argument("--mode", choices=["trial", "corpus"], default="trial",
                   help="trial = 47 hand-curated files; corpus = full manifest (~2,475)")
    p.add_argument("--verbose", action="store_true", help="Print every file (default: every 250th)")
    args = p.parse_args()
    main(mode=args.mode, verbose=args.verbose)
