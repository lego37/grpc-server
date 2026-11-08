"""Normalise `_ent_cosmetics.tsv` (UTF-16 PowerShell) en UTF-8 et resume."""
import os

A = r"E:\Battle Aces (Beta)\work\serveur\analysis"
src = os.path.join(A, "_ent_cosmetics.tsv")
raw = open(src, "rb").read()
enc = "utf-16" if raw[:2] in (b"\xff\xfe", b"\xfe\xff") else "utf-8-sig"
t = raw.decode(enc, errors="replace").replace("\r", "")
open(src, "w", encoding="utf-8", newline="\n").write(t)

ids = []
for l in t.splitlines():
    if l.startswith("#"):
        continue
    p = l.split("\t")
    if len(p) == 4 and p[3] not in ("None", "0"):
        ids.append(int(p[3]))
print("count", len(ids), "min", min(ids), "max", max(ids))
print(sorted(ids))