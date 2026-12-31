"""Fige la liste LOT-18 (IE.RichFX).

Tous les types de Assembly-CSharp/IE/RichFX (noms uniques ; ShaderIDs est
imbrique dans plusieurs fichiers).

Sortie : _richfx_types.txt (nom<TAB>genre<TAB>chemin)
"""
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"
ROOT = os.path.join(DIFF, "Assembly-CSharp", "IE", "RichFX")

RX_TYPE = re.compile(
    r"^\s*(?:public|internal|private|protected)?\s*"
    r"(?:static\s+|sealed\s+|abstract\s+|partial\s+|readonly\s+|ref\s+)*"
    r"(class|struct|interface|enum)\s+([A-Za-z0-9_`]+)", re.M)

seen = {}
for fn in sorted(os.listdir(ROOT)):
    if not fn.endswith(".cs"):
        continue
    text = open(os.path.join(ROOT, fn), encoding="utf-8-sig", errors="replace").read()
    rel = "Assembly-CSharp/IE/RichFX/" + fn
    for tm in RX_TYPE.finditer(text):
        name = tm.group(2)
        if name.startswith("<"):
            continue
        seen.setdefault(name, (tm.group(1), rel))

rows = sorted((n, k, r) for n, (k, r) in seen.items())
with open(os.path.join(HERE, "_richfx_types.txt"), "w", encoding="utf-8",
          newline="\n") as fh:
    for name, kind, rel in rows:
        fh.write("%s\t%s\t%s\n" % (name, kind, rel))

print(len(rows), "types uniques ->", os.path.join(HERE, "_richfx_types.txt"))
for name, kind, rel in rows:
    print("%-32s %-9s %s" % (name, kind, rel))