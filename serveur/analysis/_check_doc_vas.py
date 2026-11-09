"""Verifie que chaque VA citee dans une doc existe dans names_index.tsv.

VA = 0x180000000 + RVA. Les TypeInfo/chaines (0x186..., 0x185...) et le code
natif (0x1800...) ne sont pas des methodes : ils sont ignores.

Usage :
    python -u _check_doc_vas.py <fichier.md> [...]
    python -u _check_doc_vas.py --root <dossier>      (tous les *.md)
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


def collect(paths):
    out = []
    for p in paths:
        if os.path.isdir(p):
            for dirpath, _dn, fn in os.walk(p):
                for f in fn:
                    if f.endswith(".md"):
                        out.append(os.path.join(dirpath, f))
        else:
            out.append(p)
    return out


def main(args):
    vas = load_vas()
    files = collect(args)
    bad = {}
    for path in files:
        try:
            text = open(path, encoding="utf-8").read()
        except OSError:
            continue
        for m in VA_RE.finditer(text):
            va = int(m.group(1), 16)
            if va in vas:
                continue
            if va >= 0x186000000 or va < 0x180010000:
                continue          # TypeInfo / base / natif
            bad.setdefault(path, []).append(m.group(0))
    total = sum(len(v) for v in bad.values())
    for path, vas_ in sorted(bad.items(), key=lambda kv: -len(kv[1]))[:40]:
        print("%-58s %2d  %s" % (os.path.basename(path), len(vas_),
                                 " ".join(sorted(set(vas_))[:4])))
    print("# fichiers=%d, VAs inconnues=%d" % (len(files), total))


if __name__ == "__main__":
    args = sys.argv[1:]
    if args and args[0] == "--root":
        args = args[1:]
    main(args)