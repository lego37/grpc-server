import json
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d = json.load(open(p, encoding="utf-8"))["addressMap"]
for m in d["methodDefinitions"]:
    g = m.get("group","")
    if "CommonServiceDataPbReflection" in g or "BiServerCommonPbReflection" in g:
        print(m["virtualAddress"], "|", m["dotNetSignature"])
