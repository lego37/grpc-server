import json
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]
for m in d["methodDefinitions"]:
    nm = m.get("name") or ""
    if "ProgressionState" in nm and ("get_Items" in nm or "C1Ev" in nm or "set_Items" in nm):
        print(hex(int(m["virtualAddress"],16)), "|", nm[:100])
