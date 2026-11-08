"""Rapport semantique des transformeurs Bindy (LOT-21).

Pour chaque transformeur du jeu, affiche :
  - le nom de classe (via _integ_tf.u8.txt) ;
  - les chaines de `get_description` ;
  - les appels "semantiques" de `Transform` (hors plomberie de type/cast) ;
  - les immediats de comparaison.

Usage : python -u _integ_tf_sem.py > _integ_tf_sem.txt
"""
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))

PLUMBING = {
    "0x18061cc00",  # TypeInfo init
    "0x1805ea590",  # class init helper
    "0x1805e46f0", "0x1805e4700", "0x1805e46e0", "0x1805e46b0", "0x1805e46a0",
    "0x1806570c0", "0x180657140", "0x180014140", "0x180010080",
    "0x1835b3200",  # Type.GetTypeFromHandle
    "0x180603300", "0x1805ecbc0", "0x1806019f0", "0x1806016f0",
    "0x1805e4d90", "0x1805e4070", "0x180600da0", "0x180010110",
    "0x1805e4920", "0x1805e4280", "0x1805e4500", "0x1805e46b0",
}


def load_names():
    names = {}
    for line in open(os.path.join(HERE, "names_index.tsv"), encoding="utf-8"):
        p = line.rstrip("\n").split("\t")
        if len(p) >= 3:
            names.setdefault(p[0].lower(), p[1])
    return names


def load_groups():
    """VA -> (groupe court, signature) pour les methodes RGame de transformers."""
    g = {}
    for line in open(os.path.join(HERE, "_integ_tf.u8.txt"), encoding="utf-8"):
        p = line.rstrip("\n").split("\t")
        if len(p) < 3 or not p[0].startswith("0x"):
            continue
        if p[2].startswith("DoozyRuntime.dll"):
            continue
        g[hex(int(p[0], 16))] = (p[2].split("Transformers/")[-1], p[1])
    return g


def blocks(path):
    lines = open(path, encoding="utf-8").read().splitlines()
    idx = [i for i, l in enumerate(lines) if l.startswith("###")]
    for n, i in enumerate(idx):
        j = idx[n + 1] if n + 1 < len(idx) else len(lines)
        m = re.search(r"\((0x[0-9a-fA-F]+)", lines[i])
        yield (hex(int(m.group(1), 16)) if m else "?"), lines[i + 1:j]


def main():
    names = load_names()
    groups = load_groups()
    descmap = {}
    for va, body in blocks(os.path.join(HERE, "_integ_dis_tf.u8.txt")):
        grp = groups.get(va, ("?", ""))[0]
        sig = groups.get(va, ("", ""))[1]
        if sig.startswith("String get_description"):
            strs = [re.search(r";=\s*(.+)$", l).group(1)
                    for l in body if ";=" in l and '"' in l]
            descmap.setdefault(grp, []).extend(strs)
    for va, body in blocks(os.path.join(HERE, "_integ_dis_tf.u8.txt")):
        if va not in groups:
            continue
        grp, sig = groups[va]
        if not sig.endswith("Transform(Object, Object)"):
            continue
        print("=" * 70)
        print(grp)
        for d in descmap.get(grp, []):
            print("  desc:", d)
        calls = []
        strs = []
        cmps = []
        for l in body:
            m = re.search(r"call (0x[0-9a-fA-F]+)", l)
            if m:
                a = m.group(1).lower()
                if a in PLUMBING:
                    continue
                nm = names.get(a[2:].lstrip("0"))
                calls.append("%s=%s" % (a, nm or "?"))
                continue
            m = re.search(r";=\s*(.+)$", l)
            if m:
                v = m.group(1)
                if '"' in v or v.startswith("TypeInfo:"):
                    strs.append(v)
                continue
            m = re.search(r"\bcmp\s+\w+, (0x[0-9a-f]+|-?[0-9]+)$", l.strip())
            if m:
                cmps.append(m.group(1))
        for c in dict.fromkeys(calls):
            print("  call:", c)
        for s in dict.fromkeys(strs):
            print("  str :", s)
        if cmps:
            print("  cmp :", sorted(set(cmps)))


if __name__ == "__main__":
    main()