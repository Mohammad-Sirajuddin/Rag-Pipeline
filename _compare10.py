"""
Side-by-side retrieval/codegen comparison: new ChromaDB corpus vs AIEngine Azure.

Modes (argv[1]):
  retrieval  (default) -- CHEAP. Derives queries deterministically from each recipe's
             notes/formula (the dotted Type.Member "Key API terms"), runs them through
             both corpora, reports exact rank-1 hit rate. Embeddings + search only (pennies).
  full       -- EXPENSIVE. Runs the real code agent (gpt-4o ReAct) per recipe per corpus
             and also reports code-grounding (suspect API refs). ~20 LLM runs.

argv[2] (optional): number of recipes to use (default 10).
"""
import os, sys, json, warnings, re
warnings.filterwarnings("ignore")
from dotenv import load_dotenv
load_dotenv(r'D:/samiksha-phase2/AIEngine/.env.dev'); load_dotenv(r'D:/rag-pipeline/.env.example')
sys.path.insert(0, r'D:/samiksha-phase2/AIEngine'); sys.path.insert(0, r'D:/rag-pipeline')

MODE = sys.argv[1] if len(sys.argv) > 1 else "retrieval"
N    = int(sys.argv[2]) if len(sys.argv) > 2 else 10

import retrieve as NEW
from rag_pipeline.retriever import semantic_search_for_step as AIE

_c = json.load(open('corpus_chunks.json', encoding='utf-8'))
NEW_PAIRS = {f"{x['metadata']['type_name']}.{x['metadata'].get('member_name')}" for x in _c if x['metadata'].get('chunk_type') == 'member'}
NEW_TYPES = {x['metadata']['type_name'] for x in _c}

RECIPES = ['recipe_pinned (31).json', 'recipe_pinned (18).json', 'recipe_pinned (21).json', 'recipe (2).json',
           'recipe_pinned (7).json', 'recipe_pinned (13).json', 'recipe_pinned (20).json', 'recipe_pinned (26).json',
           'recipe_pinned (15).json', 'recipe_pinned (27).json'][:N]

_DOTTED = re.compile(r'\b([A-Z][A-Za-z0-9]+)\.([A-Za-z][A-Za-z0-9]+)\b')

def recipe_queries(recipe):
    """Deterministic queries = dotted Type.Member refs from each step's notes + formula."""
    qs = []
    for s in recipe.get("recipe-steps", []):
        text = " ".join(str(s.get(k, "")) for k in ("notes", "formula", "instruction"))
        for T, M in _DOTTED.findall(text):
            if M in ("as",):  # skip cast noise
                continue
            q = f"{T}.{M}"
            if q not in qs:
                qs.append(q)
    return qs

def new_top(q):
    chunks, layer = NEW.retrieve(q, current_type=None, top_k=5)
    return (f"{chunks[0]['metadata'].get('type_name')}.{chunks[0]['metadata'].get('member_name')}" if chunks else "(none)"), layer

def aie_top(q, doc):
    hits = AIE(q, document_type=doc, step_number=2, top_k=5, rerank=False)
    return (f"{hits[0]['metadata'].get('type_name')}.{hits[0]['metadata'].get('member_name')}" if hits else "(none)")

def retrieval_mode():
    agg = {'new': [0, 0], 'aie': [0, 0]}
    rows = []
    for rp in RECIPES:
        recipe = json.load(open('D:/recipe/' + rp, encoding='utf-8'))
        doc = recipe.get("required_inputs", {}).get("document_type", "").lower()
        qs = recipe_queries(recipe)
        print("#" * 96); print("RECIPE:", rp, "—", recipe.get("rule_title", "")[:64]); print("#" * 96)
        nh = ah = 0
        for q in qs:
            nt, layer = new_top(q); at = aie_top(q, doc)
            n_ok = nt.lower() == q.lower(); a_ok = at.lower() == q.lower()
            nh += n_ok; ah += a_ok
            print(f"  {q:42}  NEW {'OK ' if n_ok else '.  '}{nt:32}  AIE {'OK ' if a_ok else '.  '}{at}")
        agg['new'][0] += nh; agg['new'][1] += len(qs); agg['aie'][0] += ah; agg['aie'][1] += len(qs)
        rows.append((rp, nh, ah, len(qs)))
        print(f"  -> NEW {nh}/{len(qs)}   AIE {ah}/{len(qs)}\n")
    print("=" * 70); print("AGGREGATE — exact rank-1 hit rate (recipe-derived dotted queries)"); print("=" * 70)
    print(f"{'recipe':26}{'NEW':>10}{'AIE':>10}")
    for rp, nh, ah, n in rows:
        print(f"{rp:26}{f'{nh}/{n}':>10}{f'{ah}/{n}':>10}")
    nt = f"{agg['new'][0]}/{agg['new'][1]}"; at = f"{agg['aie'][0]}/{agg['aie'][1]}"
    nr = agg['new'][0] / max(1, agg['new'][1]); ar = agg['aie'][0] / max(1, agg['aie'][1])
    print("-" * 46)
    print(f"{'TOTAL':26}{nt:>10}{at:>10}")
    print(f"{'rate':26}{nr:>10.2f}{ar:>10.2f}")
    print("=== DONE ===")

def full_mode():
    from langchain_openai import AzureChatOpenAI
    from langchain_core.tools import Tool
    from langchain_core.messages import HumanMessage
    from langgraph.prebuilt import create_react_agent
    from agent_code_Inventor.prompts.system_prompts import agent_system_prompt
    from agent_code_Inventor.utils.structured_output import CodeNXOutput

    def fmt(chunks):
        out = []
        for c in chunks:
            m = c['metadata']; tn = m.get('type_name', '?'); mn = m.get('member_name', '__type__'); rt = m.get('return_type', '')
            path = NEW._reach_path(c) if '_access_chain' in c else (m.get('access_chain') or '')
            out.append((f"- {tn}.{mn}" + (f" -> {rt}" if rt else "") + f"\n    path: {path}\n    {(c.get('text') or c.get('text_for_embedding',''))}")[:220])
        return "\n".join(out)

    def make_tool(kind, doc):
        calls = []
        def f(raw):
            q = raw
            if isinstance(raw, str) and raw.strip().startswith("{"):
                try: q = json.loads(raw).get("query", raw)
                except Exception: pass
            if kind == "new":
                chunks, layer = NEW.retrieve(q, current_type=None, top_k=8); tag = f"layer:{layer}"
            else:
                chunks = AIE(q, document_type=doc, step_number=2, top_k=8, rerank=False); tag = "azure"
            calls.append((q, [(c['metadata'].get('type_name'), c['metadata'].get('member_name', '__type__')) for c in chunks[:5]]))
            return f"[{tag}]\n" + fmt(chunks)
        return Tool(name="search_relevant_api", func=f, description="Search Inventor API docs. Input JSON with 'query' field."), calls

    def exact_rate(calls):
        dotted = [(q, h) for q, h in calls if re.fullmatch(r'[A-Za-z_]\w*\.[A-Za-z_]\w*', q.strip())]
        if not dotted: return (0, 0)
        return (sum(1 for q, h in dotted if h and f"{h[0][0]}.{h[0][1]}".lower() == q.strip().lower()), len(dotted))

    def suspect(code):
        return sorted({f"{T}.{M}" for T, M in _DOTTED.findall(code) if T in NEW_TYPES and f"{T}.{M}" not in NEW_PAIRS})

    model = AzureChatOpenAI(azure_endpoint=os.environ['AZURE_OPENAI_ENDPOINT'],
        azure_deployment=os.getenv('AZURE_OPENAI_DEPLOYMENT', 'gpt-4o'),
        api_version=os.getenv('AZURE_OPENAI_API_VERSION', '2025-01-01-preview'),
        api_key=os.environ['AZURE_OPENAI_API_KEY'], temperature=0, timeout=180, max_retries=4)

    def run(recipe, kind):
        r = json.loads(json.dumps(recipe)); doc = r.get("required_inputs", {}).get("document_type", "").lower()
        for s in r.get("recipe-steps", []):
            s.pop("formula", None); s.pop("resolved_api", None)
        r.pop("api_corrections", None); r.pop("api_corrections_applied", None)
        tool, calls = make_tool(kind, doc)
        agent = create_react_agent(model, [tool], prompt=agent_system_prompt, response_format=CodeNXOutput)
        human = f"## CAD Rule Recipe (JSON)\n{json.dumps(r, indent=2, ensure_ascii=True)}\n\nGenerate the C# implementation for the above recipe."
        try:
            resp = agent.invoke({"messages": [HumanMessage(content=human)]}, config={"recursion_limit": 60})
            sr = resp.get("structured_response"); code = sr.code_snippet if sr else ""
            if not code:
                lm = resp.get("messages", [])[-1]; mm = re.search(r'```csharp\n(.*?)\n```', getattr(lm, 'content', ''), re.DOTALL); code = mm.group(1) if mm else getattr(lm, 'content', '')
        except Exception as e:
            code = f"<<ERROR: {type(e).__name__}: {e}>>"
        return calls, code

    agg = {'new': [0, 0, 0], 'aie': [0, 0, 0]}; rows = []
    for rp in RECIPES:
        recipe = json.load(open('D:/recipe/' + rp, encoding='utf-8'))
        print("#" * 100); print("RECIPE:", rp, "—", recipe.get("rule_title", "")[:70]); print("#" * 100)
        line = {'file': rp}
        for kind, label in [("new", "NEW rag-pipeline (ChromaDB, Item fix)"), ("aie", "AIEngine (Azure Search)")]:
            calls, code = run(recipe, kind)
            h, n = exact_rate(calls); s = suspect(code)
            agg[kind][0] += h; agg[kind][1] += n; agg[kind][2] += len(s); line[kind] = (h, n, len(s))
            print(f"\n===== {label} =====")
            print(f"search calls: {len(calls)} | dotted exact: {h}/{n} | suspect API refs: {len(s)} {s if s else ''}")
            for q, hits in calls:
                print(f"   '{q}' -> {(hits[0][0]+'.'+hits[0][1]) if hits else '(none)'}")
            print("---- generated C# ----"); print(code); print()
        rows.append(line); print()
    print("=" * 90); print("AGGREGATE (full code-gen)"); print("=" * 90)
    print(f"{'recipe':26}{'NEW exact':>12}{'AIE exact':>12}{'NEW susp':>10}{'AIE susp':>10}")
    for s in rows:
        nh, nn, ns = s['new']; ah, an, asu = s['aie']
        print(f"{s['file']:26}{f'{nh}/{nn}':>12}{f'{ah}/{an}':>12}{ns:>10}{asu:>10}")
    nt = f"{agg['new'][0]}/{agg['new'][1]}"; at = f"{agg['aie'][0]}/{agg['aie'][1]}"
    print("-" * 90)
    print(f"{'TOTAL':26}{nt:>12}{at:>12}{agg['new'][2]:>10}{agg['aie'][2]:>10}")
    print("=== DONE ===")

if MODE == "full":
    full_mode()
else:
    retrieval_mode()
