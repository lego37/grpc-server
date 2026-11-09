"""Verifie que chaque VA citee dans une doc existe dans names_index.tsv.

VA = 0x180000000 + RVA. Les TypeInfo/chaines (0x186..., 0x185..., 0x1806...)
ne sont pas des methodes : elles sont signalees a part.

Usage : python -u _check_doc_vas.py <fichier.md> [...]
"""
import os
import re
import sys

A = os.path.dirname(os.path.abspath(__file__))
NAMES = os.path.join(A, "names_index.tsv")
VA_RE = re.compile(r"0x([0-9a-fA-F]{7,10})")


def load_vas():
    vas = {}
    with open(NAMES, encoding="utf-8") as f:
        for line in f:
            p = line.rstrip("\n").split("\t")
            if len(p) < 2:
                continue
            try:
                vas.setdefault(0x180000000 + int(p[0], 16), p[1])
            except ValueError:
                pass
    return vas


def main(paths):
    vas = load_vas()
    bad = 0
    for path in paths:
        text = open(path, encoding="utf-8").read()
        for m in VA_RE.finditer(text):
            va = int(m.group(1), 16)
            if va in vas:
                continue
            # TypeInfo / chaines / code natif : hors names_index
            if va >= 0x186000000 or va < 0x180000000:
                continue
            bad += 1
            print("%-55s %s" % (os.path.basename(path), m.group(0)))
    print("# VAs inconnues :", bad)


if __name__ == "__main__":
    main(sys.argv[1:])