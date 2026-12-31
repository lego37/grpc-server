"""Extrait l'API des types LOT-07.

Usage :
    python -u _audio_extract.py > _audio_api.txt
"""
import os

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = os.path.join(HERE, "_audio_types.txt")
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"

for line in open(TYPES, encoding="utf-8"):
    parts = line.rstrip("\n").split("\t")
    if len(parts) < 3:
        continue
    name, kind, rel = parts
    text = open(os.path.join(DIFF, rel), encoding="utf-8-sig",
                errors="replace").read()
    print("===== %s (%s) %s =====" % (name, kind, rel))
    for raw in text.splitlines():
        s = raw.strip()
        if not s:
            continue
        if "//Field offset:" in s:
            print("  F " + s)
        elif s.startswith(("public ", "internal ", "protected ")) and s.endswith("{ }") and "(" in s:
            print("  M " + s)
        elif s.endswith(";") and "(" in s and any(
                k in s for k in ("public ", "internal ", "protected ", "private ")):
            print("  M " + s)
        elif s.startswith("public ") and s.endswith(";"):
            print("  P " + s)
        elif s.startswith(("public ", "internal ", "protected ")) and s.endswith(")") and "(" in s:
            print("  M " + s)
    print()