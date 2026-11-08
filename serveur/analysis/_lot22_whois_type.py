import sys

P = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
names = set(sys.argv[1:]) or {"CommandBuilder", "Draw", "PersistentArgument",
                               "TimeSpan", "RenderData", "Directions", "Plane",
                               "Stat", "Image"}
seen = set()
for line in open(P, encoding="utf-8"):
    if '"group":' not in line:
        continue
    grp = line.split('":', 1)[1].strip().rstrip(",").strip('"')
    if "/" not in grp:
        continue
    typ = grp.split("/")[-1].split("+")[0].split("`")[0].split("[")[0]
    if typ in names and grp not in seen:
        seen.add(grp)
        print(typ, "->", grp)
