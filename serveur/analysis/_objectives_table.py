"""Genere la table Markdown des 119 types LOT-05.

Usage :
    python -u _objectives_table.py > _objectives_table.md
"""
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = os.path.join(HERE, "_objectives_types.txt")
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"

RX_FIELD = re.compile(
    r"^\s*(?:public|private|protected|internal)\s+(?:static\s+|readonly\s+|const\s+)*"
    r"([\w<>\[\],\.` ]+?)\s+([\w<>`]+);\s*//Field offset:\s*(0x[0-9A-Fa-f]+)")
RX_BASE = re.compile(
    r"^\s*(?:public|internal)?\s*(?:sealed\s+|abstract\s+|partial\s+)*"
    r"(?:class|struct)\s+\w+\s*:\s*([\w<>,\. ]+)", re.M)


def family(name, kind, base):
    if kind == "interface":
        return "Interface"
    if kind == "enum":
        return "Enum"
    if base and ("WaitUnit" in base or base.strip().split(",")[0].strip() == "Unit"):
        return "Unite de graphe"
    if "Definition" in name:
        return "Definition"
    if name in ("ObjectiveController", "ObjectiveOwner", "MenuObjectiveOwner",
                "ObjectiveRuntimeData", "ObjectiveExtensions",
                "ObjectiveTaskExtension"):
        return "Execution"
    if name in ("ObjectiveCompleteEvent", "ObjectiveStartEvent",
                "ObjectiveOnActivateEvent", "ObjectiveOnExitEvent",
                "ObjectiveSkippedEvent", "ObjectiveCanSkipEvent"):
        return "Evenement / meta"
    if "Context" in name or "UIElementFlag" in name:
        return "Contexte UI"
    if "UIController" in name or "Popup" in name or "TutorialTip" in name \
            or "Keyboard" in name or "Counter" in name:
        return "UI"
    if "Condition" in name:
        return "Condition"
    return "Unite de graphe"


rows = []
for line in open(TYPES, encoding="utf-8"):
    parts = line.rstrip("\n").split("\t")
    if len(parts) < 3:
        continue
    name, kind, rel = parts
    path = os.path.join(DIFF, rel)
    text = open(path, encoding="utf-8-sig", errors="replace").read()
    fields = []
    for raw in text.splitlines():
        m = RX_FIELD.match(raw)
        if m:
            fields.append("%s:%s@%s" % (m.group(2), m.group(1).strip(), m.group(3)))
    bm = RX_BASE.search(text)
    base = bm.group(1).strip() if bm else ""
    rows.append((name, kind, rel, family(name, kind, base), fields))

print("| Type | Genre | Famille | Champs (offset) |")
print("|---|---|---|---|")
for name, kind, rel, fam, fields in rows:
    ch = " ; ".join(fields) if fields else "—"
    print("| `%s` | %s | %s | %s |" % (name, kind, fam, ch))