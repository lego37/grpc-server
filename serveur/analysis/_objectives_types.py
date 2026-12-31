"""Fige la liste LOT-05 (ObjectiveFramework) : types du namespace
``Uncapped.ObjectiveFramework`` dans les deux assemblies
``RGame`` et ``RGame.ObjectiveFramework``.

Sortie : ``_objectives_types.txt`` (nom<TAB>genre<TAB>fichier).
"""
import collections
import os
import re

DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "_objectives_types.txt")

RX_NS = re.compile(r"^\s*namespace\s+([A-Za-z0-9_.`]+)", re.M)
RX_TYPE = re.compile(
    r"^\s*(?:public|internal|private|protected)?\s*"
    r"(?:static\s+|sealed\s+|abstract\s+|partial\s+|readonly\s+|ref\s+)*"
    r"(class|struct|interface|enum)\s+([A-Za-z0-9_`]+)", re.M)

rows = []
for directory in os.listdir(DIFF):
    if not directory.startswith("RGame"):
        continue
    root = os.path.join(DIFF, directory)
    for dirpath, _dn, files in os.walk(root):
        for name in files:
            if not name.endswith(".cs"):
                continue
            path = os.path.join(dirpath, name)
            text = open(path, encoding="utf-8-sig", errors="replace").read()
            m = RX_NS.search(text)
            ns = m.group(1) if m else "(global)"
            if ns != "Uncapped.ObjectiveFramework":
                continue
            for tm in RX_TYPE.finditer(text):
                rows.append((tm.group(2), tm.group(1),
                             os.path.relpath(path, DIFF)))

rows.sort()
with open(OUT, "w", encoding="utf-8", newline="\n") as fh:
    for t, k, p in rows:
        fh.write("%s\t%s\t%s\n" % (t, k, p))
print(len(rows), "types ->", OUT)
for t, k, p in rows:
    print("%-46s %-9s %s" % (t, k, p))