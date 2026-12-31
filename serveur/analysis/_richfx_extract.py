"""Extrait l'API des types LOT-18 (IE.RichFX) par indentation.

Les fichiers declarent le type d'effet, puis ses types imbriques, PUIS les
champs de l'effet : un decoupage naif attribue les champs au dernier type
imbrique. On parse donc par profondeur d'indentation (tabulations).

Usage :
    python -u _richfx_extract.py > _richfx_api.txt
"""
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = os.path.join(HERE, "_richfx_types.txt")
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"

RX_DECL = re.compile(
    r"^(\t*)(?:public|internal|private|protected)?\s*"
    r"(?:static\s+|sealed\s+|abstract\s+|partial\s+|readonly\s+|ref\s+)*"
    r"(class|struct|interface|enum)\s+([A-Za-z0-9_`]+)")
RX_FIELD = re.compile(
    r"^(\t*)(?:public|private|protected|internal)\s+"
    r"(?:static\s+|readonly\s+|const\s+)*"
    r"([\w<>\[\],\.` ]+?)\s+([\w<>`]+);\s*//Field offset:\s*(0x[0-9A-Fa-f]+)")
RX_METHOD = re.compile(
    r"^(\t*)(?:public|internal|protected)\s+(?!static readonly|const|readonly)"
    r"[^;{}=]*\([^;]*\)\s*\{ \}")


def parse(path):
    lines = open(path, encoding="utf-8-sig", errors="replace").read().split("\n")
    decls = []
    for i, l in enumerate(lines):
        m = RX_DECL.match(l)
        if m and not m.group(3).startswith("<"):
            decls.append({"line": i, "depth": len(m.group(1)),
                          "name": m.group(3), "kind": m.group(2)})
    for idx, d in enumerate(decls):
        end = len(lines)
        for nxt in decls[idx + 1:]:
            if nxt["depth"] <= d["depth"]:
                end = nxt["line"]
                break
        fields, methods = [], []
        for l in lines[d["line"] + 1:end]:
            fm = RX_FIELD.match(l)
            if fm and len(fm.group(1)) == d["depth"] + 1:
                fields.append((fm.group(3), fm.group(2).strip(), fm.group(4)))
            mm = RX_METHOD.match(l)
            if mm and len(mm.group(1)) == d["depth"] + 1:
                methods.append(l.strip())
        d["fields"] = fields
        d["methods"] = methods
    return {d["name"]: d for d in decls}


wanted = {}
for line in open(TYPES, encoding="utf-8"):
    parts = line.rstrip("\n").split("\t")
    if len(parts) >= 3:
        wanted.setdefault(parts[2], []).append((parts[0], parts[1]))

for rel, names in wanted.items():
    table = parse(os.path.join(DIFF, rel))
    for name, kind in names:
        d = table.get(name, {"fields": [], "methods": []})
        print("===== %s (%s) %s =====" % (name, kind, rel))
        for fname, ftype, foff in d["fields"]:
            print("  F %s %s; //Field offset: %s" % (ftype, fname, foff))
        for m in d["methods"]:
            print("  M " + m)
        print()
