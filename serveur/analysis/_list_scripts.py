import os, glob
for p in sorted(glob.glob('_*.py')):
    lines = open(p, encoding='utf-8', errors='replace').read().splitlines()
    head = []
    for l in lines[:6]:
        l = l.strip()
        if l:
            head.append(l)
        if len(head) == 2:
            break
    print(f"{p}\t{os.path.getsize(p)}\t{' | '.join(head)[:160]}")
