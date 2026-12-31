"""Resume les graphes Visual Scripting de LOT-05.

Lit les assets ``Assets/MonoBehaviour/*.asset`` qui contiennent un champ
``_json`` (graphe Visual Scripting) et imprime :

- pour un **StateGraph** : etats (nom, unites embarquees) et transitions
  (source, destination, evenement declencheur) ;
- pour un **macro (FlowGraph)** : unites (type + ``defaultValues``) et
  connexions de controle (source -> destination).

Usage :
    python -u _objectives_graph.py > _objectives_graph.txt
"""
import collections
import json
import os

from paths import GAME_ROOT

MB = os.path.join(GAME_ROOT, "unity", "ripped_2026_2_0_0",
                  "ExportedProject", "Assets", "MonoBehaviour")


def load_graph(name):
    text = open(os.path.join(MB, name), encoding="utf-8", errors="replace").read()
    idx = text.find("_json:")
    start = text.find("'", idx)
    end = text.rfind("'")
    return json.loads(text[start + 1:end])["graph"]


def units_of(elements):
    return [e for e in elements
            if "Connection" not in e.get("$type", "")]


def default_values(unit):
    dv = unit.get("defaultValues") or {}
    out = {}
    for k, v in dv.items():
        if isinstance(v, dict) and "$content" in v:
            out[k] = v["$content"]
        else:
            out[k] = v
    return out


def short(t):
    return t.replace("Unity.VisualScripting.", "VS.").replace(
        "Uncapped.ObjectiveFramework.", "OF.")


def dump_macro(g, name):
    elements = g.get("elements", [])
    by_id = {e.get("$id"): e for e in elements}
    units = units_of(elements)
    print("## %s (macro, %d elements, %d unites)" % (name, len(elements), len(units)))
    counter = collections.Counter(short(u["$type"]) for u in units)
    for t, n in counter.most_common():
        print("   %4d  %s" % (n, t))
    print("   -- unites et valeurs par defaut (hors VS generiques) --")
    for u in units:
        t = short(u["$type"])
        if t.startswith("VS."):
            continue
        dv = default_values(u)
        print("   %-46s %s" % (t, dv if dv else ""))
    print()


def dump_state_graph(g, name):
    elements = g.get("elements", [])
    states = [e for e in elements if e["$type"].endswith("FlowState")]
    trans = [e for e in elements if e["$type"].endswith("FlowStateTransition")]
    print("## %s (StateGraph, %d etats, %d transitions)" % (name, len(states), len(trans)))
    for st in states:
        embed = (st.get("nest") or {}).get("embed") or {}
        us = units_of(embed.get("elements", []))
        counter = collections.Counter(short(u["$type"]) for u in us)
        print("   - etat %s : %d unites" % (st.get("$id"), len(us)))
        for t, n in counter.most_common():
            print("        %3d  %s" % (n, t))
    print("   -- transitions --")
    for tr in trans:
        src = (tr.get("source") or {}).get("$ref")
        dst = (tr.get("destination") or {}).get("$ref")
        embed = (tr.get("nest") or {}).get("embed") or {}
        ev = ""
        for u in embed.get("elements", []):
            dv = default_values(u)
            if "name" in dv:
                ev = dv["name"]
        print("   %s -> %s  [%s]" % (src, dst, ev))
    print()


def main():
    names = [n for n in sorted(os.listdir(MB)) if n.endswith(".asset")]
    found = []
    for n in names:
        text = open(os.path.join(MB, n), encoding="utf-8", errors="replace").read()
        if "_json:" in text and "VisualScripting" in text:
            found.append(n)
    print("// %d assets de graphe" % len(found))
    for n in found:
        try:
            g = load_graph(n)
        except Exception as exc:
            print("## %s : parse error %s" % (n, exc))
            continue
        if any(e["$type"].endswith("FlowState") for e in g.get("elements", [])):
            dump_state_graph(g, n)
        else:
            dump_macro(g, n)


if __name__ == "__main__":
    main()