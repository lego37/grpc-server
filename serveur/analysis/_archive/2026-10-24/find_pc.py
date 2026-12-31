import json
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]
for m in d["methodDefinitions"]:
    nm = m.get("name") or ""
    if "ProgressionConfig" in nm and ("C1Ev" in nm or "get_" in nm):
        print(hex(int(m["virtualAddress"],16)), "|", nm[:90])
