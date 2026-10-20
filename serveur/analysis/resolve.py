"""Resolution 'symbole le plus proche <= adresse' depuis names_index.tsv.

Usage :
    python resolve.py 0x3e50d75 0x508c0e2 ...
"""
import bisect
import sys

PATH = r"E:\Battle Aces (Beta)\work\serveur\analysis\names_index.tsv"


def load():
    rows = []
    with open(PATH, "r", encoding="utf-8", errors="replace") as f:
        for line in f:
            parts = line.rstrip("\n").split("\t")
            if len(parts) < 2:
                continue
            try:
                a = int(parts[0], 16)
            except ValueError:
                continue
            rows.append((a, parts[1], parts[2] if len(parts) > 2 else ""))
    rows.sort()
    return rows


def main():
    rows = load()
    addrs = [r[0] for r in rows]
    for arg in sys.argv[1:]:
        a = int(arg, 16)
        i = bisect.bisect_right(addrs, a) - 1
        if i < 0:
            print("%-14s ?" % arg)
            continue
        base, name, sig = rows[i]
        print("0x%X  %-55s +0x%X   %s" % (a, name, a - base, sig))


if __name__ == "__main__":
    main()
