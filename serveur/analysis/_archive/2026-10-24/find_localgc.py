import json
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]
for m in d["methodDefinitions"]:
    nm = m.get("name") or ""
    if "GetLocalGameConfig" in nm or "UpdateLobbyGameData" in nm:
        print(hex(int(m["virtualAddress"],16)), "|", nm[:110])
