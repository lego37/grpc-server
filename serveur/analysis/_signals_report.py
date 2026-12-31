#!/usr/bin/env python
"""Synthese par signal : champs + producteurs / abonnes / desabonnes.

Entree :
  - DiffableCs/RGame/Uncapped/Signals/*.cs  (declarations + offsets)
  - _signals_map.tsv                        (produit par _signals_map.py)

Sortie TSV :
  type  genre  fichier  champs  nb_post  post  nb_add  add  nb_remove  remove
"""
from __future__ import annotations

import csv
import glob
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(os.path.dirname(HERE))
SRC = os.path.join(ROOT, "DiffableCs", "RGame", "Uncapped", "Signals")
MAP = os.path.join(HERE, "_signals_map.tsv")

TYPE_RX = re.compile(r"^\s*(?:public|internal)\s+(struct|class|enum)\s+(\w+)")
FIELD_RX = re.compile(r"^\s*public\s+(?:readonly\s+)?([\w<>\[\],\.` ]+?)\s+(\w+);\s*//Field offset: (0x[0-9A-Fa-f]+)")


def parse_types():
    types = []
    for path in sorted(glob.glob(os.path.join(SRC, "*.cs"))):
        fname = os.path.basename(path)
        text = open(path, encoding="utf-8").read()
        # type de premier niveau
        m = re.search(r"public\s+(struct|class|enum)\s+(\w+)", text)
        if m:
            genre, name = m.group(1), m.group(2)
            fields = []
            for line in text.splitlines():
                fm = FIELD_RX.match(line)
                if fm:
                    fields.append(f"{fm.group(2)}:{fm.group(1).strip()}@{fm.group(3)}")
            types.append({"type": name, "genre": genre, "file": fname,
                          "fields": fields})
        # enums imbriques (FlowState, PostGameScreens)
        for em in re.finditer(r"^\s*(?:internal|public)\s+enum\s+(\w+)", text, re.M):
            ename = em.group(1)
            if ename in {t["type"] for t in types}:
                continue
            types.append({"type": ename, "genre": "enum", "file": fname,
                          "fields": [f"nested in {types[-1]['type'] if types else '?'}"]})
    return types


def load_map():
    out = {}
    raw = open(MAP, "rb").read()
    enc = "utf-16" if raw[:2] in (b"\xff\xfe", b"\xfe\xff") else "utf-8-sig"
    import io
    f = io.StringIO(raw.decode(enc))
    for row in csv.DictReader(f, delimiter="\t"):
        out.setdefault(row["signal"], {"post": [], "add": [], "remove": []})
        key = (int(row["caller_va"], 16), row["caller_group"], row["caller_sig"])
        out[row["signal"]][row["kind"]].append(key)
    return out


def main():
    types = parse_types()
    themap = load_map()
    print("type\tgenre\tfichier\tchamps\tnb_post\tpost\tnb_add\tadd\tnb_remove\tremove")
    for t in types:
        m = themap.get(t["type"], {"post": [], "add": [], "remove": []})
        def fmt(k):
            return " ; ".join(f"0x{v:X} {g}.{s}" for v, g, s in sorted(set(m[k])))
        print("\t".join([
            t["type"], t["genre"], t["file"], " ; ".join(t["fields"]),
            str(len(set(m["post"]))), fmt("post"),
            str(len(set(m["add"]))), fmt("add"),
            str(len(set(m["remove"]))), fmt("remove"),
        ]))
    print(f"# {len(types)} types", file=sys.stderr)


if __name__ == "__main__":
    main()