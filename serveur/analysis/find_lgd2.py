import json
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]
for m in d["methodDefinitions"]:
    nm = m.get("name") or ""
    if "LoginResponse" in nm and ("LobbyGameData" in nm or "get_GameConfig" in nm):
        print(hex(int(m["virtualAddress"],16)), "|", nm[:110], "|", (m.get("dotNetSignature") or "")[:80])
