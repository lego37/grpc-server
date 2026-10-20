import json
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d = json.load(open(p, encoding="utf-8"))["addressMap"]
groups = {}
for m in d["methodDefinitions"]:
    g = m.get("group","")
    if "Reflection" in g:
        groups.setdefault(g, []).append(m)
print("groupes Reflection:", len(groups))
for g in sorted(groups):
    print("###", g)
    for m in groups[g]:
        print(f'   {m["virtualAddress"]} | {m["dotNetSignature"]}')
