"""Inventaire des assets LOT-05 (ObjectiveFramework / FTUE / Proving Grounds).

Distingue les assets par **couple (fileID, GUID)** : le fileID seul ne suffit
pas (deux assemblies peuvent reutiliser le meme fileID).

Usage :
    python -u _objectives_assets.py > _objectives_assets.txt
"""
import collections
import json
import os
import re

from paths import GAME_ROOT

EXPORT = os.path.join(GAME_ROOT, "unity", "ripped_2026_2_0_0",
                      "ExportedProject", "Assets")
GAME_GUID = "dd44eea2348736c5433002f2f1066f5a"

CLASSES = {
    "1646351328": "ObjectiveController",
    "1070452320": "MissionDefinition",
    "868490889": "ObjectiveDefinition",
    "-1104367014": "OpponentObjectiveDefinition",
    "-444890791": "MenuObjectiveStepDefinition",
    "501694324": "DynamicTutorialTipDefinition",
    "579520227": "DynamicTutorialTipGroupDefinition",
    "-569478085": "ProvingGroundsDefinition",
}

RX_SCRIPT = re.compile(
    r"m_Script:\s*\{fileID:\s*(-?\d+),\s*guid:\s*([0-9a-f]+)")

by_pair = collections.Counter()
examples = collections.defaultdict(list)
graphs = []

for dirpath, _dn, files in os.walk(EXPORT):
    for name in files:
        if not name.endswith(".asset"):
            continue
        path = os.path.join(dirpath, name)
        try:
            text = open(path, encoding="utf-8", errors="replace").read()
        except OSError:
            continue
        m = RX_SCRIPT.search(text)
        if not m:
            continue
        fid, guid = m.group(1), m.group(2)
        by_pair[(fid, guid)] += 1
        if len(examples[(fid, guid)]) < 3:
            examples[(fid, guid)].append(name)
        if "_json:" in text and "VisualScripting" in text:
            graphs.append((name, path))

print("assets (fileID, GUID) du domaine :")
total = 0
for (fid, guid), n in sorted(by_pair.items(), key=lambda kv: -kv[1]):
    cls = CLASSES.get(fid)
    if not cls:
        continue
    total += n
    tag = "jeu" if guid == GAME_GUID else guid[:8]
    print("  %-14s %-32s %4d  (%s)  %s" % (
        fid, cls, n, tag, ", ".join(examples[(fid, guid)])))
print("TOTAL assets structurants (hors graphes) :", total)
print()

states = []
macros = []
for name, path in sorted(graphs):
    text = open(path, encoding="utf-8", errors="replace").read()
    raw = text[text.find("'", text.find("_json:")) + 1:text.rfind("'")]
    try:
        g = json.loads(raw)["graph"]
    except Exception as exc:
        print("  parse error", name, exc)
        continue
    if any(e["$type"].endswith("FlowState") for e in g.get("elements", [])):
        states.append(name)
        n_states = sum(1 for e in g["elements"]
                       if e["$type"].endswith("FlowState"))
        n_trans = sum(1 for e in g["elements"]
                      if e["$type"].endswith("FlowStateTransition"))
        print("  StateGraph %-24s %d etats, %d transitions" % (
            name, n_states, n_trans))
    else:
        macros.append(name)
        print("  Macro      %-24s %d elements" % (
            name, len(g.get("elements", []))))

print()
print("StateGraph :", ", ".join(states))
print("Macros     :", ", ".join(macros))