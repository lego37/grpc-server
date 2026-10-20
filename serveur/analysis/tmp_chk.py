import json
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]
print("=== methodes dont le nom contient CheckVersion / CheckClient / ClientCheck ===")
for m in d["methodDefinitions"]:
    n = (m.get("dotNetSignature") or m.get("name") or "")
    if "CheckVersion" in n or "ClientCheck" in n or "CheckClient" in n:
        print(m["virtualAddress"], "|", (m.get("group") or "")[:60], "|", n[:130])
EOF
