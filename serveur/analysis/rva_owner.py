"""rva_owner.py - retrouve la fonction contenant une RVA.

    python rva_owner.py 0x3c50cbe 0x4dec531 ...

Utilise analysis/names_index.tsv (RVA -> Class.Method + signature, trie par
adresse). Affiche la fonction dont l'adresse est la plus grande <= RVA, avec
l'offset, ce qui identifie l'appelant d'un hook Frida (returnAddress - base).
"""
import sys
from pathlib import Path

INDEX = Path(__file__).with_name("names_index.tsv")


def load():
    rows = []
    with INDEX.open(encoding="utf-8", errors="replace") as f:
        for line in f:
            parts = line.rstrip("\n").split("\t")
            if len(parts) < 3:
                continue
            try:
                rva = int(parts[0], 16)
            except ValueError:
                continue
            rows.append((rva, parts[1], "\t".join(parts[2:])))
    rows.sort()
    return rows


def main(argv):
    rows = load()
    addrs = [r[0] for r in rows]
    import bisect
    for arg in argv:
        target = int(arg, 16)
        i = bisect.bisect_right(addrs, target) - 1
        if i < 0:
            print(f"0x{target:x}\t?")
            continue
        rva, name, sig = rows[i]
        print(f"0x{target:x}\t{name}\t+0x{target - rva:x}\t({sig})")


if __name__ == "__main__":
    main(sys.argv[1:])
