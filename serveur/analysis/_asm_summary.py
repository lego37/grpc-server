"""Resume un journal Frida d'ASM trace : cible -> RVA -> nom (names_index)."""
import json
import os
import re
import sys

HERE = r"E:\Battle Aces (Beta)\work\serveur\analysis"
LOG = sys.argv[1] if len(sys.argv) > 1 else os.path.join(
    r"E:\Battle Aces (Beta)\work\serveur\frontemu", "frida_asm_isowned2.log")

names = {}
for line in open(os.path.join(HERE, "names_index.tsv"), encoding="utf-8"):
    p = line.rstrip("\n").split("\t")
    if len(p) >= 2:
        names.setdefault(int(p[0], 16), p[1])

rows = []
base = None
for line in open(LOG, encoding="utf-8", errors="replace"):
    m = re.search(r"EVT (\{.*\})", line)
    if not m:
        continue
    try:
        d = json.loads(m.group(1))
    except Exception:
        continue
    if d.get("ev") == "READY":
        base = int(d["target"], 16) - int(d["rva"], 16)
        print("base = 0x%x" % base)
    if d.get("ev") == "ASM" and d.get("to"):
        rows.append(int(d["to"], 16))

print("evenements ASM :", len(rows))
seen = {}
for a in rows:
    if base is None or not (base <= a < base + 0x10000000):
        continue
    rva = a - base
    seen[rva] = seen.get(rva, 0) + 1

for rva, n in sorted(seen.items(), key=lambda kv: -kv[1])[:40]:
    name = names.get(rva)
    if name is None:
        # fonction interne : prendre le nom connu le plus proche avant
        cand = [k for k in names if k <= rva]
        near = max(cand) if cand else None
        if near is not None and rva - near < 0x400:
            name = "%s+0x%x" % (names[near], rva - near)
    print("  %-52s x%d  (rva 0x%x)" % (name or "?", n, rva))