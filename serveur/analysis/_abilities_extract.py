"""Extrait l'API (champs + offsets, proprietes, methodes) des types LOT-04.

Usage :
    python -u _abilities_extract.py > _abilities_api.txt
"""
import os

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = os.path.join(HERE, "_abilities_types.txt")
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"

cur = None
for line in open(TYPES, encoding="utf-8"):
    parts = line.rstrip("\n").split("\t")
    if len(parts) < 3:
        continue
    name, kind, rel = parts
    path = os.path.join(DIFF, rel)
    text = open(path, encoding="utf-8-sig", errors="replace").read()
    print("===== %s (%s) %s =====" % (name, kind, rel))
    # enums imbriques + membres
    in_enum = False
    for raw in text.splitlines():
        s = raw.strip()
        if not s:
            continue
        if "//Field offset:" in s:
            print("  F " + s)
        elif s.startswith(("public ", "internal ", "protected ")) and s.endswith("{ }") and "(" in s:
            print("  M " + s)
        elif s.endswith(";") and ("(" in s or "=" in s) and not s.startswith(("using", "namespace", "return")):
            if any(k in s for k in ("public ", "internal ", "protected ", "private ")):
                print("  M " + s)
        elif s.startswith("public ") and s.endswith(";"):
            print("  P " + s)
        elif s.startswith(("public ", "internal ", "protected ")) and s.endswith(")") and "(" in s and not s.startswith("//"):
            print("  M " + s)
    print()