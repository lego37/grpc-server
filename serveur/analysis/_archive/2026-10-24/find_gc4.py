import json
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]
pats = ["14StaticGameData","MenuStaticGameDataProvider","OnGameConfigUpdated","GameDataConverter"]
for m in d["methodDefinitions"]:
    nm = m.get("name") or ""
    sig = (m.get("dotNetSignature") or "")
    if ("OnGameConfigUpdated" in sig) or ("StaticGameData9FromProto" in nm) or ("MenuStaticGameDataProvider" in nm and ("GameConfig" in sig or "FromProto" in sig)):
        print(hex(int(m["virtualAddress"],16)), "|", nm[:120], "|", sig[:120])
