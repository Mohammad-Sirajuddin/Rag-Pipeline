# Autodesk Inventor Interop — RAG Building Strategy

## Project Overview

Building a RAG (Retrieval Augmented Generation) system over **3,231 decompiled C# files** from `Autodesk.Inventor.Interop.dll` (Inventor 2024, v28.3.0.0). All files are in a flat directory under `namespace Inventor;`.

**Goal:** Given a recipe step from a rule (e.g. "Get the Size property of each Sheet"), retrieve the correct Inventor API interface, method, property, or enum to generate verified C# code.

**Application context:** A rule-checking system with 2000+ rules across Part, Assembly and Drawing document types. Each rule has recipe steps. Each recipe step is queried individually against the RAG. The RAG returns the correct API path, access chain, and member details to validate or generate the formula for that step.

**Example rule:**
```json
{
  "rule_title": "Is the selected sheet size appropriate for information visibility",
  "required_inputs": {
    "document_type": "Drawing",
    "primary_entity": "Sheet",
    "check_type": "Property",
    "parameters": {
      "target_property": "SheetSize",
      "constraint": "in ['A0', 'A1', 'A2', 'A3']"
    }
  }
}
```

---

## Section 1: File Corpus — What to Include and Exclude

### Include (~848 files)

| File Pattern | Count | Reason |
|---|---|---|
| Core interfaces (no suffix + `I*` prefix) | ~272 | The entire API surface — types, methods, properties, access chains |
| `*Enum.cs` | ~463 | Constants rules compare against |
| `*Enumerator.cs` | ~103 | How to iterate collections |
| `*Collection.cs` | ~10 | Add/Remove/Count patterns |
| **Total** | **~848** | |

### Exclude (~2,383 files)

| File Pattern | Reason |
|---|---|
| `*Proxy.cs` (~274) | Near-duplicate of core interfaces, assembly-context variant only — duplicate noise |
| `*Sink.cs` (~200) | Event callbacks — irrelevant to rule checking which is query/inspection not reactive |
| `*_Event.cs` (~200) | Pure `add_/remove_` wire-up boilerplate, zero XML documentation |
| `*EventsObject.cs` / `*EventsClass.cs` (~150) | Empty COM coclass stubs, no members |
| `*EventsSink_EventProvider.cs` (~50) | Auto-generated COM event routing plumbing |
| `IRx*.cs` (~10) | Raw internal COM stubs, no docs |
| `*Class.cs` (~78) | Empty extern constructors, no members at all |
| `*Object.cs` event objects (~150) | Empty COM stubs |

### Why interfaces are the primary data source

In this codebase, `*Class.cs` files contain only an empty extern constructor — no methods, no properties, no documentation. The `interface` keyword in these decompiled files is the .NET representation of a COM interface contract. At runtime, what the developer holds is a Runtime Callable Wrapper (RCW) — an actual .NET object. The developer calls these "objects" or "types", never "interfaces". But the interface file is the only place where methods, properties, return types, and XML documentation exist. Without interface files there are no members at all.

---

## Section 2: What Is Noise — Strip Before Parsing

These elements appear identically across thousands of files and add zero retrieval signal:

| Element | Action |
|---|---|
| Lines 1–6 decompiler header (identical in all 3,231 files) | Strip |
| `using System.Runtime.*` imports | Strip |
| `#nullable disable` | Strip |
| `[ComImport]` | Strip |
| `[TypeLibType(TypeLibTypeFlags.FDispatchable)]` | Strip |
| `[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]` | Strip |
| `[MethodImpl(MethodImplOptions.PreserveSig \| InternalCall, ...)]` on every method | Strip |
| `[return: MarshalAs(...)]` / `[param: MarshalAs(...)]` | Strip |
| `ObjectTypeEnum Type { get; }` property | Strip from members, it is present in 80%+ of interfaces |
| `object Application { get; }` property | Strip from members |
| `Parent` property | Extract return type into `parent_type` field then strip from members |
| DispId values `2130706433`, `2130706434`, `2130706435` | Strip — these are the standard Type/Application/Parent IDs |
| `<returns />` empty tag | Strip |
| `[TypeLibFunc(TypeLibFuncFlags.FHidden)]` methods | Keep in JSON with `is_hidden: true` but exclude from `text_for_embedding` |
| `[TypeLibVar(TypeLibVarFlags.FHidden)]` enum values | Keep in JSON with `is_hidden: true` but exclude from `text_for_embedding` |

### XML doc parsing note

The decompiler produces nested `<summary>` inside `<param>`:
```xml
<param name="Row"><summary>the actual description here</summary></param>
```
Not the standard format. Parser must extract the inner `<summary>` text from within `<param>` tags.

---

## Section 3: JSON Structure Per File Type

### 3a. Interface

```json
{
  "id": "Inventor.iAssemblyFactory",
  "file": "iAssemblyFactory.cs",
  "kind": "interface",
  "name": "iAssemblyFactory",
  "guid": "B76D6529-D84D-4A66-8215-58B6A32D56A9",
  "summary": "The iAssemblyFactory object provides access to the iAssembly table and provides methods to create iAssembly members.",
  "parent_type": "AssemblyComponentDefinition",
  "members": [
    {
      "name": "DefaultRow",
      "kind": "property",
      "return_type": "iAssemblyTableRow",
      "is_read_write": true,
      "is_hidden": false,
      "summary": "Gets and sets the default row for this iAssemblyFactory.",
      "access_chain": [],
      "access_chain_string": ""
    },
    {
      "name": "CreateMember",
      "kind": "method",
      "return_type": "void",
      "is_hidden": false,
      "summary": "Creates an iAssembly member using the parameter values in a row.",
      "params": [
        {
          "name": "Row",
          "type": "object",
          "optional": true,
          "summary": "Row number, member name string, or iAssemblyTableRow object. If not specified, the default row is used."
        }
      ],
      "access_chain": [],
      "access_chain_string": ""
    }
  ],
  "related_types": [
    "iAssemblyTableRow",
    "iAssemblyTableColumns",
    "iAssemblyTableRows",
    "FactoryOptions",
    "FileFormatEnum",
    "MemberEditScopeEnum",
    "AssemblyComponentDefinition"
  ],
  "text_for_embedding": ""
}
```

Note: `access_chain`, `access_chain_string`, and `text_for_embedding` are empty in Pass 1 raw JSON. They are populated in Pass 2.

### 3b. Enum

```json
{
  "id": "Inventor.AccuracyEnum",
  "file": "AccuracyEnum.cs",
  "kind": "enum",
  "name": "AccuracyEnum",
  "guid": "44DFACF2-5DB1-4BE6-8C08-10B27F13F2B2",
  "summary": "Constants specifying the different computational accuracies of property calculations.",
  "values": [
    {
      "name": "kLow",
      "integer_value": 69377,
      "is_hidden": false,
      "summary": "Low Accuracy."
    },
    {
      "name": "kMedium",
      "integer_value": 69378,
      "is_hidden": false,
      "summary": "Medium Accuracy."
    }
  ],
  "text_for_embedding": ""
}
```

### 3c. Enumerator

```json
{
  "id": "Inventor.PartFeaturesEnumerator",
  "file": "PartFeaturesEnumerator.cs",
  "kind": "enumerator",
  "name": "PartFeaturesEnumerator",
  "guid": "XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX",
  "summary": "Enumerator that provides read-only iteration over a collection of PartFeature objects.",
  "element_type": "PartFeature",
  "has_count": true,
  "text_for_embedding": ""
}
```

### 3d. Collection

```json
{
  "id": "Inventor.ObjectCollection",
  "file": "ObjectCollection.cs",
  "kind": "collection",
  "name": "ObjectCollection",
  "guid": "6939FFDD-BA10-11D2-B779-0060B0F159EF",
  "summary": "Generic collection of weakly-typed objects.",
  "element_type": "object",
  "has_count": true,
  "members": [
    {
      "name": "Add",
      "kind": "method",
      "return_type": "void",
      "summary": "Adds an object to the collection.",
      "params": [
        {
          "name": "Object",
          "type": "object",
          "optional": false,
          "summary": "The object to add."
        }
      ]
    },
    {
      "name": "Remove",
      "kind": "method",
      "return_type": "void",
      "summary": "Removes an object from the collection by index.",
      "params": [
        {
          "name": "Index",
          "type": "int",
          "optional": false,
          "summary": "One-based index of the object to remove."
        }
      ]
    }
  ],
  "text_for_embedding": ""
}
```

### Notes on `file` and `guid`

- `file` — zero retrieval value, derivable from `name + .cs`. Keep only as a debug/traceability field. Never include in `text_for_embedding`.
- `guid` — zero retrieval value. No user queries a GUID. Keep only if COM type library cross-referencing is needed. Can be dropped entirely.

### Notes on `related_types`

`related_types` is every unique type name that appears as a property return type or method parameter type across all members of the interface. It serves two purposes:
1. **Pass 2 access chain building** — BFS traversal uses these as graph edges
2. **Reverse lookup** — "which interfaces use FileFormatEnum?" → filter all docs where `related_types` contains `FileFormatEnum`

After access chains are precomputed, `related_types` is still kept for reverse lookup and context expansion at query time.

---

## Section 4: Three-Pass Ingestion Pipeline

Never do parsing + chain building + embedding in a single pipeline. A failure in any stage corrupts everything. Three separate passes with checkpointed output means any stage can be re-run independently.

```
PASS 1 — Parse & Extract
  Read each .cs file from the ~848 included files
  Strip all COM boilerplate (see Section 2)
  Extract all fields into raw JSON
  access_chain fields left empty
  text_for_embedding left empty
  Output: /raw_json/*.json  (848 files, one per type)

PASS 2 — Enrich & Build Access Chains
  Load all 848 raw JSONs into memory
  Build type_map: { "TypeName": full_json_doc }
  For every member in every interface doc:
    Run BFS from "Application" node through type_map
    Compute shortest path to current member
    Store as access_chain[] and access_chain_string
  Build text_for_embedding for every doc (see Section 6)
  Output: /enriched_json/*.json  (848 files, chains + embedding text populated)

PASS 3 — Embed & Index
  Load all 848 enriched JSONs
  For each doc: send text_for_embedding to embedding model
  Push vector + all metadata fields to vector store
  Output: vector store populated and ready
```

### Directory structure

```
/raw_json/
    Application.json
    DrawingDocument.json
    Sheet.json
    DrawingSheetSizeEnum.json
    ... 848 files

/enriched_json/
    Application.json       ← same structure + access_chain + text_for_embedding
    DrawingDocument.json
    Sheet.json
    DrawingSheetSizeEnum.json
    ... 848 files

/vector_store/
    (Pinecone / Qdrant / Chroma — your choice)
```

### Access chain BFS (Pass 2)

```python
def build_access_chain(type_map, target_type, target_member):
    visited = set()
    # BFS queue: (current_type_name, path_so_far)
    queue = [("Application", [])]

    while queue:
        current_type, chain = queue.pop(0)  # BFS = pop from front
        if current_type in visited:
            continue
        visited.add(current_type)

        doc = type_map.get(current_type)
        if not doc:
            continue

        for member in doc.get("members", []):
            new_chain = chain + [f"{current_type}.{member['name']}"]

            if current_type == target_type and member["name"] == target_member:
                return new_chain

            return_type = member.get("return_type")
            if return_type and return_type in type_map:
                queue.append((return_type, new_chain))

    return []  # not reachable from Application
```

### Handling casts (`_Document` → `PartDocument`)

`Application.ActiveDocument` returns `_Document` but code casts it to `PartDocument`, `AssemblyDocument`, or `DrawingDocument`. These are not explicit edges in the graph. Add a `castable_to[]` field during Pass 1 parsing by detecting interfaces that share identical structural patterns and a common base return type:

```json
{
  "id": "Inventor._Document",
  "castable_to": ["PartDocument", "AssemblyDocument", "DrawingDocument"]
}
```

BFS traversal must follow `castable_to` edges in addition to `return_type` edges.

---

## Section 5: text_for_embedding Formula

The `text_for_embedding` field is the only field sent to the embedding model. Everything else is stored as structured metadata. Build it as a natural language string — not raw JSON, not code.

### Interface

```
Interface: {name}
Summary: {summary}
Parent: {parent_type}
Properties: {for each non-hidden property: name (return_type, read-write?): summary}
Methods: {for each non-hidden method: name(param1, param2?, ...): summary}
Access: {access_chain_string of first reachable member, as representative path}
Related types: {related_types joined by comma}
```

**Example:**
```
Interface: Sheet
Summary: Represents a single sheet within a drawing document.
Parent: Sheets
Properties: Size (DrawingSheetSizeEnum, read-only): Returns the size of the sheet.
  Name (string, read-write): Gets and sets the name of the sheet.
  DrawingViews (DrawingViews): Returns the collection of drawing views on the sheet.
Methods: Delete(): Deletes the sheet from the drawing.
Access: Application.ActiveDocument → (cast to DrawingDocument) → .Sheets[index] → Sheet
Related types: DrawingSheetSizeEnum, DrawingViews, DrawingView, Sheets
```

### Enum

```
Enum: {name}
Summary: {summary}
Values: {for each non-hidden value: name: summary}
```

**Example:**
```
Enum: DrawingSheetSizeEnum
Summary: Specifies the sheet size for a drawing sheet.
Values: kA0DrawingSheetSize: A0 sheet size. kA1DrawingSheetSize: A1 sheet size.
  kA2DrawingSheetSize: A2 sheet size. kA3DrawingSheetSize: A3 sheet size.
  kA4DrawingSheetSize: A4 sheet size.
```

### Enumerator

```
Enumerator: {name}
Summary: {summary}
Element type: {element_type}
Use Count property to get total number of items.
Use index to access individual {element_type} objects.
```

---

## Section 6: RAG Retrieval Strategy

### 6a. Query construction per recipe step

Do not query with the instruction alone. Combine multiple fields from the rule and step:

```python
def build_query(rule, step, current_type=None):
    query = step["instruction"]
    query += f" {step['notes']}"
    query += f" Entity: {rule['required_inputs']['primary_entity']}"
    query += f" Document type: {rule['required_inputs']['document_type']}"
    if current_type:
        query += f" Starting from: {current_type}"
    return query
```

### 6b. Step intent classification

Classify each step before retrieval to use the right top_k and post-process the right fields:

```python
def classify_step(step):
    instruction = step["instruction"].lower()
    if any(w in instruction for w in ["validate", "check", "compare", "verify"]):
        return "VALIDATE_CONSTANT"
    elif "collection" in instruction or "iterate" in instruction:
        return "NAVIGATE_COLLECTION"
    elif any(w in instruction for w in ["get", "access", "retrieve", "cast"]):
        return "NAVIGATE_TYPE"
    else:
        return "READ_PROPERTY"
```

| Intent | top_k | Fields used from retrieved doc |
|---|---|---|
| `NAVIGATE_TYPE` | 3 | `access_chain_string`, `parent_type` |
| `NAVIGATE_COLLECTION` | 3 | `access_chain_string`, `element_type`, `has_count` |
| `READ_PROPERTY` | 5 | `member.name`, `member.return_type`, `member.summary`, `member.access_chain_string` |
| `VALIDATE_CONSTANT` | 2 | `enum.values[]` filtered to matching names |

### 6c. Hybrid search (dense + sparse)

Run both retrievers in parallel and merge with Reciprocal Rank Fusion (RRF):

```python
def hybrid_search(query, top_k=5):
    dense_results  = vector_store.semantic_search(query, top_k=top_k*2)
    sparse_results = vector_store.bm25_search(query, top_k=top_k*2)
    return reciprocal_rank_fusion(dense_results, sparse_results, top_k=top_k)

def reciprocal_rank_fusion(dense, sparse, top_k, k=60):
    scores = {}
    for rank, doc in enumerate(dense):
        scores[doc["id"]] = scores.get(doc["id"], 0) + 1 / (k + rank + 1)
    for rank, doc in enumerate(sparse):
        scores[doc["id"]] = scores.get(doc["id"], 0) + 1 / (k + rank + 1)
    sorted_ids = sorted(scores, key=scores.get, reverse=True)
    return sorted_ids[:top_k]
```

**Why hybrid:** Natural language queries ("get sheet size") are handled by dense retrieval. Exact API name queries ("DrawingSheetSizeEnum", "Sheet.Size") are handled by BM25. Neither alone is sufficient.

### 6d. No domain filtering — search full corpus

The corpus is ~848 documents. Modern vector stores search this in under 10ms with no filtering. Domain filtering adds complexity (domain maps, adjacency tables, relaxation logic, three-tier fallback) for zero performance gain at this scale.

Additionally, Drawing rules frequently cross into Part and Assembly APIs mid-chain (e.g. checking material of a part referenced in a drawing view). Hard domain filtering breaks on these cross-domain rules and relaxation logic ends up running full-corpus search anyway after Tier 1 and Tier 2 fail.

**Decision: no domain filtering. Always search all 848 documents.**

Put complexity budget into query construction and context chaining instead — these are what actually determine retrieval correctness.

### 6e. Multi-step context chaining

Each recipe step builds on the type resolved in the previous step. Pass the resolved type as an anchor into the next step's query. This is the primary guard against API hallucination.

```python
def execute_recipe(rule):
    current_type = "Application"
    results = []

    for step in rule["recipe_steps"]:
        intent = classify_step(step)
        query  = build_query(rule, step, current_type)
        docs   = hybrid_search(query, top_k=get_top_k(intent))
        result = extract_fields(docs[0], intent)

        # Carry forward resolved type to next step
        current_type = result.get("resolved_type", current_type)
        results.append(result)

    return results
```

**Example chain for the sheet size rule:**
```
Step 1: query anchored to "Application"
  → resolves DrawingDocument
  → current_type = "DrawingDocument"

Step 2: query anchored to "DrawingDocument"
  → resolves Sheets collection, element_type = Sheet
  → current_type = "Sheet"

Step 3: query anchored to "Sheet"
  → resolves Sheet.Size → returns DrawingSheetSizeEnum
  → current_type = "DrawingSheetSizeEnum"

Step 4: query anchored to "DrawingSheetSizeEnum"
  → retrieves enum values kA0, kA1, kA2, kA3
```

Without chaining, Step 3 may retrieve `FeatureControlFrameStyle.Size` — a GD&T annotation property that has nothing to do with sheet dimensions. This is exactly the bug present in the example recipe before RAG correction.

### 6f. Re-ranking

After hybrid search, re-score results using structural metadata before passing top result to LLM:

```python
def rerank(results, step, current_type, rule):
    intent = classify_step(step)
    for r in results:
        score = r["base_score"]

        # Exact name match on primary entity
        if r["name"] == rule["required_inputs"]["primary_entity"]:
            score += 0.3

        # Reachability from current step's resolved type
        if current_type in r.get("related_types", []):
            score += 0.2

        # Kind match to step intent
        if intent in ["NAVIGATE_TYPE", "READ_PROPERTY"] and r["kind"] == "interface":
            score += 0.1
        if intent == "VALIDATE_CONSTANT" and r["kind"] == "enum":
            score += 0.2

        r["final_score"] = score

    return sorted(results, key=lambda x: x["final_score"], reverse=True)
```

### 6g. LLM context construction

Pass only the fields relevant to the step intent — not the full JSON doc. This saves tokens and focuses the LLM.

```python
def build_llm_context(intent, doc, target_member=None):

    if intent == "NAVIGATE_TYPE":
        return f"""
Type: {doc['name']}
Summary: {doc['summary']}
Access chain: {doc['access_chain_string']}
"""

    elif intent == "READ_PROPERTY":
        member = next(m for m in doc["members"] if m["name"] == target_member)
        return f"""
Type: {doc['name']}
Property: {member['name']} → returns {member['return_type']}
Summary: {member['summary']}
Read-write: {member['is_read_write']}
Access chain: {member['access_chain_string']}
"""

    elif intent == "VALIDATE_CONSTANT":
        visible_values = [v for v in doc["values"] if not v["is_hidden"]]
        return f"""
Enum: {doc['name']}
Summary: {doc['summary']}
Values: {", ".join(f"{v['name']}: {v['summary']}" for v in visible_values)}
"""
```

---

## Section 7: Complete Flow

```
Rule received
  │
  ├── Extract: document_type, primary_entity, parameters
  │
  └── For each recipe step:
        │
        ├── 1. Classify step intent
        │       NAVIGATE_TYPE / NAVIGATE_COLLECTION / READ_PROPERTY / VALIDATE_CONSTANT
        │
        ├── 2. Build query
        │       instruction + notes + primary_entity + document_type + current_type anchor
        │
        ├── 3. Hybrid search (full 848 corpus, no domain filter)
        │       Dense (embedding) + Sparse (BM25) → RRF merge
        │
        ├── 4. Re-rank
        │       Entity name match + reachability + kind boost
        │
        ├── 5. Extract step-specific fields from top result
        │
        ├── 6. Build trimmed LLM context (intent-specific fields only)
        │
        ├── 7. LLM generates / validates formula for this step
        │
        └── 8. Update current_type for next step
```

---

## Section 8: Known API Errors in Example Recipe

The example recipe for "sheet size" rule contains incorrect API paths that a correctly built RAG would have prevented:

| Step | Wrong formula | Correct formula | Why wrong |
|---|---|---|---|
| Step 2 | `ApprenticeServerDrawingDocument.Sheets` | `DrawingDocument.Sheets` | ApprenticeServer is a separate read-only lightweight API, not the full Inventor API |
| Step 3 | `FeatureControlFrameStyle.Size` | `Sheet.Size` | FeatureControlFrameStyle is a GD&T annotation style object, unrelated to sheet dimensions |
| Step 4 | `FeatureControlFrameStyle.Size in [...]` | `Sheet.Size in [DrawingSheetSizeEnum.kA0DrawingSheetSize, ...]` | Same wrong object carried forward from Step 3 |

These errors indicate the recipe generator hallucinated API paths without RAG grounding. Context chaining (Strategy 6e) prevents this by anchoring each step to the verified type from the previous step.
