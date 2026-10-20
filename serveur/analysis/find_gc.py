import json
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]
targets = ["GlobalConfig.FromProto","StaticGameData.FromProto","MenuStaticGameDataProvider.OnGameConfigUpdated","GlobalConfig","StaticGameData.FromProto"]
for m in d["methodDefinitions"]:
    sig = (m.get("dotNetSignature") or "")
    nm = m.get("name") or ""
    for t in targets:
        if t in sig or nm == "FromProto" or nm=="OnGameConfigUpdated":
            print(hex(int(m["virtualAddress"],16)), "|", nm, "|", sig[:160])
            break
