import json, os, collections
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
out = r"E:\Battle Aces (Beta)\work\serveur\analysis"
d = json.load(open(p, encoding="utf-8"))["addressMap"]
groups = collections.defaultdict(set)
for m in d["methodDefinitions"]:
    g = m.get("group","")
    parts = g.split("/")
    if len(parts) >= 3 and parts[0] == "RGame.Generated.dll":
        groups[parts[1]].add(parts[2].split("+")[0])
lines = []
for ns in sorted(groups):
    cl = sorted(c for c in groups[ns] if c and not c.startswith("<"))
    lines.append(f"### {ns}  ({len(cl)} types)")
    for c in cl: lines.append("   " + c)
    lines.append("")
open(os.path.join(out,"protobuf_catalog.txt"),"w",encoding="utf-8").write("\n".join(lines))
print({k: len(v) for k, v in sorted(groups.items())})
