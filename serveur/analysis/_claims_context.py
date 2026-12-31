# -*- coding: utf-8 -*-
"""Affiche le contexte (±N lignes) de chaque 'claim' du tracker 05_audit_inference.md.

Usage : python -u _claims_context.py [N]
"""
import os
import re
import sys

DOC = r"E:\Battle Aces (Beta)\work\Documentation"
TRACKER = os.path.join(DOC, "stack", "05_audit_inference.md")
N = int(sys.argv[1]) if len(sys.argv) > 1 else 4

rows = []
section = None
for line in open(TRACKER, encoding="utf-8"):
    if line.startswith("## 1."):
        section = "claim"
        continue
    if line.startswith("## 2."):
        section = "limite"
        continue
    if line.startswith("## 3."):
        section = "methode"
        continue
    if section != "claim":
        continue
    m = re.match(r"\| `([^`]+)` \| (\d+) \|", line)
    if m:
        rows.append((m.group(1), int(m.group(2))))

out = ["# %d claims" % len(rows)]
for path, lineno in rows:
    p = os.path.join(DOC, path.replace("/", os.sep))
    lines = open(p, encoding="utf-8", errors="replace").read().split("\n")
    out.append("\n===== %s : %d =====" % (path, lineno))
    lo = max(0, lineno - 1 - N)
    hi = min(len(lines), lineno + N)
    for i in range(lo, hi):
        mark = ">>" if (i + 1) == lineno else "  "
        out.append("%s %5d| %s" % (mark, i + 1, lines[i][:240]))
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "_claims_ctx.txt")
open(OUT, "w", encoding="utf-8").write("\n".join(out) + "\n")
print("# %d claims -> %s" % (len(rows), OUT))
