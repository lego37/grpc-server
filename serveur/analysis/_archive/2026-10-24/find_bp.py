import json
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]
for m in d["methodDefinitions"]:
    nm = m.get("name") or ""
    if ("BattlePassRuntime9FromProto" in nm or "SeasonRuntime9FromProto" in nm or "BattlePassRuntime" in nm and "FromProto" in nm):
        print(hex(int(m["virtualAddress"],16)), "|", nm[:110], "|", (m.get("dotNetSignature") or "")[:110])
