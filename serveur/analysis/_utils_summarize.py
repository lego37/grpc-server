"""Resume un fichier de desassemblage il2cpp en preuves compactes.

Pour chaque fonction (bloc `### ...`) : annotations `;=` (TypeInfo, chaines,
methodes), appels resolus via names_index.tsv, comparaisons (cmp/test) et
immediats notables.

Usage : python -u _utils_summarize.py _utils_dis11.u8.txt [prefixeVA ...]
"""
import re
import sys

ANALYSIS = r"E:\Battle Aces (Beta)\work\serveur\analysis"


def load_names():
    names = {}
    with open(ANALYSIS + r"\names_index.tsv", encoding="utf-8") as f:
        for line in f:
            p = line.rstrip("\n").split("\t")
            if len(p) < 3:
                continue
            names.setdefault(p[0].lower(), []).append(p[1])
    return names


def main():
    path = sys.argv[1]
    only = [a.lower().replace("0x", "").lstrip("0") for a in sys.argv[2:]]
    names = load_names()
    lines = open(path, encoding="utf-8").read().splitlines()
    blocks = []
    for i, l in enumerate(lines):
        if l.startswith("###"):
            blocks.append([i, l])
    for bi, (start, header) in enumerate(blocks):
        end = blocks[bi + 1][0] if bi + 1 < len(blocks) else len(lines)
        m = re.search(r"\((0x[0-9a-fA-F]+)", header)
        va = m.group(1).lower() if m else ""
        if only and va.replace("0x", "").lstrip("0") not in only:
            continue
        body = lines[start + 1:end]
        print("=" * 90)
        print(header)
        ann = []
        calls = []
        cmps = []
        for l in body:
            am = re.search(r";=\s*(.+?)\s*$", l)
            if am:
                ann.append(am.group(1))
            cm = re.search(r"call (0x[0-9a-fA-F]+)", l)
            if cm:
                rva = cm.group(1).lower().replace("0x", "").lstrip("0")
                nm = names.get(rva)
                calls.append("%s -> %s" % (cm.group(1), nm[:2] if nm else "?"))
            if re.search(r"\b(cmp|test|jle|jge|jg|jl|je|jne|jae|jb)\b", l):
                cmps.append(l.strip())
        if ann:
            print("-- annotations:")
            for a in dict.fromkeys(ann):
                print("   ", a)
        if calls:
            print("-- calls:")
            for c in dict.fromkeys(calls):
                print("   ", c)
        if cmps:
            print("-- control (%d):" % len(cmps))
            for c in cmps[:40]:
                print("   ", c)


if __name__ == "__main__":
    main()
