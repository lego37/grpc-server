"""Extrait l'API (champs/offsets, methodes) des types LOT-12, par type.

Usage :
    python -u _uivm_extract.py > _uivm_api.txt
"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import _uivm_common as C  # noqa: E402

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = os.path.join(HERE, "_uivm_types.txt")
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"

wanted = {}
for line in open(TYPES, encoding="utf-8"):
    parts = line.rstrip("\n").split("\t")
    if len(parts) >= 3:
        wanted.setdefault(parts[2], []).append((parts[0], parts[1]))

for rel, names in wanted.items():
    text = open(os.path.join(DIFF, rel), encoding="utf-8-sig", errors="replace").read()
    blocks = {n: (k, b) for n, k, b in C.iter_types(text)}
    for name, kind in names:
        blk = blocks.get(name)
        print("===== %s (%s) %s =====" % (name, kind, rel))
        if not blk:
            print("  (bloc introuvable)")
            print()
            continue
        for fname, ftype, foff in C.fields_of(blk[1]):
            print("  F %s %s; //Field offset: %s" % (ftype, fname, foff))
        for raw in blk[1].splitlines():
            s = raw.strip()
            if "//Field offset:" in s or not s:
                continue
            if s.startswith(("public ", "internal ", "protected ")) and (
                    s.endswith("{ }") or s.endswith(")") or
                    (s.endswith(";") and "(" in s)):
                print("  M " + s)
        print()
