import sys, collections
p = r"E:\Battle Aces (Beta)\work\serveur\analysis\names_index.tsv"
counts = collections.Counter()
names = collections.defaultdict(list)
for line in open(p, encoding="utf-8", errors="replace"):
    parts = line.rstrip("\n").split("\t")
    if len(parts) < 2:
        continue
    owner = parts[1]
    typ = owner.split(".")[0] if "." in owner else owner
    counts[typ] += 1
    names[typ].append(parts[1])
for t in sys.argv[1:]:
    print(t, counts.get(t, 0))
    print("  ", ", ".join(names.get(t, [])[:10]))
