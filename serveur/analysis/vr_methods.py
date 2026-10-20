import json
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d = json.load(open(p, encoding="utf-8"))["addressMap"]
for m in d["methodDefinitions"]:
    g = m.get("group","")
    if g.endswith("VariableRegister"):
        print(f'   {m["virtualAddress"]} | {m["dotNetSignature"]}')
