"""Table Markdown des types LOT-12 (par type, champs corrects).

Usage :
    python -u _uivm_table.py
"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import _uivm_common as C  # noqa: E402

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = os.path.join(HERE, "_uivm_types.txt")
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"


def family(name, kind):
    if kind == "interface":
        return "Interfaces"
    if kind == "enum":
        return "Enums"
    if kind == "struct":
        return "Signaux et structs"
    if name.endswith("Converter"):
        return "Convertisseurs Bindy"
    if name.startswith("Bindable") or name.endswith("Operator"):
        return "Operateurs de binding"
    if name.endswith("SettingModel"):
        return "Models de reglages"
    if name.endswith("Accessor"):
        return "Accessors d'ecran"
    if name.endswith("VM"):
        return "ViewModels"
    if name.endswith("Model"):
        return "Models"
    if name.startswith("UI"):
        return "Composants UI"
    if name.startswith("Mock"):
        return "Mocks"
    return "Divers"


wanted = {}
for line in open(TYPES, encoding="utf-8"):
    parts = line.rstrip("\n").split("\t")
    if len(parts) >= 3:
        wanted.setdefault(parts[2], []).append((parts[0], parts[1]))

rows = []
for rel, names in wanted.items():
    text = open(os.path.join(DIFF, rel), encoding="utf-8-sig", errors="replace").read()
    blocks = {n: (k, b) for n, k, b in C.iter_types(text)}
    for name, kind in names:
        blk = blocks.get(name)
        fields = C.fields_of(blk[1]) if blk else []
        ch = " ; ".join("%s:%s@%s" % (f[0], f[1], f[2]) for f in fields) or "\u2014"
        rows.append((name, kind, family(name, kind), ch))

rows.sort(key=lambda r: (r[2], r[0]))
lines = ["| Type | Genre | Famille | Champs (offset) |", "|---|---|---|---|"]
for name, kind, fam, ch in rows:
    lines.append("| `%s` | %s | %s | %s |" % (name, kind, fam, ch))
out = os.path.join(HERE, "_uivm_table.md")
open(out, "w", encoding="utf-8", newline="\n").write("\n".join(lines) + "\n")
print(len(rows), "rows ->", out)
