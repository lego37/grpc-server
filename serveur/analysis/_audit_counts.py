import os, re, sys
BASE = r"E:\Battle Aces (Beta)\work\DiffableCs"

def count_public_methods(path):
    src = open(path, encoding="utf-8-sig").read()
    # method declarations at class level: public [modifiers] Return Name(
    # exclude properties/fields/events/constructors/operators
    rx = re.compile(r"^\s*public\s+(?!class\b|struct\b|enum\b|interface\b|delegate\b|event\b|const\b|readonly\b|static\s+readonly\b)(?:[\w<>,\[\]\.\?]+\s+)+([A-Za-z_]\w*)\s*\(", re.M)
    names = []
    for m in rx.finditer(src):
        name = m.group(1)
        if name in ("if", "for", "while", "switch", "catch"):
            continue
        names.append(name)
    return names

def count_props(path):
    src = open(path, encoding="utf-8-sig").read()
    rx = re.compile(r"^\s*public\s+(?:[\w<>,\[\]\.\?]+\s+)+([A-Za-z_]\w*)\s*(?:\{|=>)", re.M)
    return [m.group(1) for m in rx.finditer(src)]

targets = sys.argv[1:]
for t in targets:
    p = os.path.join(BASE, t)
    if not os.path.exists(p):
        print("MISSING", t)
        continue
    ms = count_public_methods(p)
    ps = count_props(p)
    print(f"{t}: public_methods={len(ms)} props={len(ps)}")
    print("  methods:", ", ".join(ms[:40]))
    print("  props:", ", ".join(ps[:40]))
