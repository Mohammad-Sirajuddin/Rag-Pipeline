"""
Neutral retrieval comparison: natural-language step instructions as queries,
blind LLM judge scores whether the correct API (or a valid equivalent) surfaces.

- Query = the step's plain-English `instruction` (no dotted identifiers -> neutral).
- Both corpora retrieved with their REAL deployed retriever (NEW full incl. exact
  layer; AIE Azure semantic + doc filter).
- Judge is BLIND: sets are shown as A/B with order randomized per step; the judge
  never learns which pipeline is which. It credits the exact API OR any valid
  equivalent that accomplishes the step. Scores 0/1/2.
"""
import os, sys, json, re, random
from dotenv import load_dotenv
load_dotenv(r'D:/samiksha-phase2/AIEngine/.env.dev'); load_dotenv(r'D:/rag-pipeline/.env.example')
sys.path.insert(0, r'D:/samiksha-phase2/AIEngine'); sys.path.insert(0, r'D:/rag-pipeline')

import retrieve as NEW
from rag_pipeline.retriever import semantic_search_for_step as AIE
from langchain_openai import AzureChatOpenAI
from pydantic import BaseModel, Field

RECIPES = ['recipe_pinned (31).json', 'recipe_pinned (18).json', 'recipe_pinned (21).json', 'recipe (2).json',
           'recipe_pinned (7).json', 'recipe_pinned (13).json', 'recipe_pinned (20).json', 'recipe_pinned (26).json',
           'recipe_pinned (15).json', 'recipe_pinned (27).json']

rng = random.Random(0)

def cands(hits):
    out = []
    for h in hits[:6]:
        m = h['metadata']; tn = m.get('type_name', '?'); mn = m.get('member_name', '__type__'); rt = m.get('return_type', '')
        out.append(f"{tn}.{mn}" + (f" -> {rt}" if rt else ""))
    return "\n".join(f"  - {x}" for x in out) if out else "  (no results)"

class JudgeOut(BaseModel):
    a: int = Field(description="score 0-2 for Set A")
    b: int = Field(description="score 0-2 for Set B")
    reason: str = Field(description="one sentence")

model = AzureChatOpenAI(azure_endpoint=os.environ['AZURE_OPENAI_ENDPOINT'],
    azure_deployment=os.getenv('AZURE_OPENAI_DEPLOYMENT', 'gpt-4o'),
    api_version=os.getenv('AZURE_OPENAI_API_VERSION', '2025-01-01-preview'),
    api_key=os.environ['AZURE_OPENAI_API_KEY'], temperature=0, timeout=120, max_retries=4)
judge = model.with_structured_output(JudgeOut, method="function_calling")

SYS = (
    "You are an Autodesk Inventor COM API expert evaluating two API-search result sets (A and B) "
    "for a single rule-automation step. Decide, for EACH set independently, whether it contains the "
    "Inventor API member(s) needed to implement the step. Credit the exact API OR any valid equivalent "
    "that accomplishes the same thing (e.g. reaching sheets via ApprenticeServerDrawingDocument.Sheets is "
    "a valid equivalent of DrawingDocument.Sheets). Score each set: 2 = needed API clearly present; "
    "1 = related/partial but not the precise API; 0 = absent. Be strict and consistent across A and B."
)

agg = {'new': [], 'aie': []}
rows = []
for rp in RECIPES:
    recipe = json.load(open('D:/recipe/' + rp, encoding='utf-8'))
    doc = recipe.get("required_inputs", {}).get("document_type", "").lower()
    title = recipe.get("rule_title", "")
    ns = as_ = 0; cnt = 0
    for s in recipe.get("recipe-steps", []):
        instr = s.get("instruction", "")
        if not instr:
            continue
        notes = s.get("notes", "")
        step_no = s.get("step_number", 1)
        new_hits, _ = NEW.retrieve(instr, current_type=None, top_k=6)
        aie_hits = AIE(instr, document_type=doc, step_number=step_no, top_k=6, rerank=False)
        # blind: randomize which pipeline is A
        new_is_a = rng.random() < 0.5
        set_a = cands(new_hits if new_is_a else aie_hits)
        set_b = cands(aie_hits if new_is_a else new_hits)
        human = (
            f"Rule: {title}\nStep: {instr}\nIntended approach (hint): {notes}\n\n"
            f"Set A results:\n{set_a}\n\nSet B results:\n{set_b}"
        )
        try:
            r = judge.invoke([{"role": "system", "content": SYS}, {"role": "user", "content": human}])
            new_score = r.a if new_is_a else r.b
            aie_score = r.b if new_is_a else r.a
        except Exception as e:
            new_score = aie_score = -1
        agg['new'].append(new_score); agg['aie'].append(aie_score)
        ns += max(0, new_score); as_ += max(0, aie_score); cnt += 1
    rows.append((rp, ns, as_, cnt))
    print("%-26s NEW %2d/%2d   AIE %2d/%2d  (steps=%d)" % (rp, ns, cnt * 2, as_, cnt * 2, cnt))

print("=" * 70)
def avg(xs): xs = [x for x in xs if x >= 0]; return sum(xs) / max(1, len(xs))
nwin = sum(1 for n, a in zip(agg['new'], agg['aie']) if n > a)
awin = sum(1 for n, a in zip(agg['new'], agg['aie']) if a > n)
tie = sum(1 for n, a in zip(agg['new'], agg['aie']) if a == n)
tot_new = sum(max(0, x) for x in agg['new']); tot_aie = sum(max(0, x) for x in agg['aie']); steps = len(agg['new'])
print("NEURAL JUDGE (blind, NL-instruction queries, %d steps)" % steps)
print("  NEW  total %d/%d  avg %.2f/2" % (tot_new, steps * 2, avg(agg['new'])))
print("  AIE  total %d/%d  avg %.2f/2" % (tot_aie, steps * 2, avg(agg['aie'])))
print("  per-step: NEW better %d | AIE better %d | tie %d" % (nwin, awin, tie))
print("=== DONE ===")
