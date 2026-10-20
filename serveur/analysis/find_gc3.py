import json
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]
for m in d["methodDefinitions"]:
    nm = m.get("name") or ""
    sig = (m.get("dotNetSignature") or "")
    if nm in ("FromProto","OnGameConfigUpdated","OnGameConfigUpdatedInternal") and ("GameConfig" in sig or "GlobalConfig" in sig):
        print(hex(int(m["virtualAddress"],16)), "|", sig[:170])
