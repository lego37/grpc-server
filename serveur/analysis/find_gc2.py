import json
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]
want = {"StaticGameData":"FromProto","MenuStaticGameDataProvider":"OnGameConfigUpdated"}
for m in d["methodDefinitions"]:
    sig = (m.get("dotNetSignature") or "")
    for cls, meth in want.items():
        if sig.startswith(cls+".") and meth in sig:
            print(hex(int(m["virtualAddress"],16)), "|", sig[:150])
