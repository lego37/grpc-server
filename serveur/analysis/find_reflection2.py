import json
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d = json.load(open(p, encoding="utf-8"))["addressMap"]
res = {}
for m in d["methodDefinitions"]:
    g = m.get("group","")
    parts = g.split("/")
    if len(parts) >= 3 and parts[1].endswith("Pb") and parts[2].endswith("Reflection"):
        res.setdefault(g, []).append(m)
print("classes Reflection protobuf:", len(res))
for g in sorted(res):
    print("###", g)
    for m in res[g]:
        print(f'   {m["virtualAddress"]} | {m["dotNetSignature"]}')
