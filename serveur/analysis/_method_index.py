"""Liste les methodes (RVA + signature) des classes d'un namespace/prefixe.

Lit ``names_index.tsv`` (RVA, nom, signature) et filtre par prefixe de classe.
Sert a retrouver l'adresse native d'une methode dont le corps managE est un stub.

Usage :
    python -u _method_index.py Uncapped.Systems.FundSystem
    python -u _method_index.py --contains FundSystem
    python -u _method_index.py --contains Reset --class System
    python -u _method_index.py RGameInstance
    python -u _method_index.py --rva 0x183C100F0

Sortie : ``RVA  Nom  Signature`` (RVA en hexa, base ``0x180000000``).
"""
import argparse
import os

ANALYSIS = os.path.dirname(os.path.abspath(__file__))
INDEX = os.path.join(ANALYSIS, "names_index.tsv")


def load():
    rows = []
    with open(INDEX, encoding="utf-8", errors="replace") as fh:
        for line in fh:
            parts = line.rstrip("\n").split("\t")
            if len(parts) >= 3:
                rows.append((parts[0], parts[1], parts[2]))
    return rows


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("prefix", nargs="?", default=None)
    parser.add_argument("--contains", default=None)
    parser.add_argument("--class", dest="klass", default=None)
    parser.add_argument("--rva", default=None)
    args = parser.parse_args()

    rows = load()
    if args.rva:
        raw = args.rva.lower().replace("0x", "")
        value = int(raw, 16)
        if value >= 0x180000000:
            value -= 0x180000000        # VA -> RVA (base IL2CPP)
        target = "%x" % value
        for rva, name, sig in rows:
            if rva.lower().lstrip("0") == target:
                print("%-10s  %-60s  %s" % (rva, name, sig))
        return

    for rva, name, sig in rows:
        if args.prefix and not name.startswith(args.prefix):
            continue
        if args.contains and args.contains not in name:
            continue
        if args.klass and args.klass not in name:
            continue
        print("%-10s  %-60s  %s" % (rva, name, sig))


if __name__ == "__main__":
    main()