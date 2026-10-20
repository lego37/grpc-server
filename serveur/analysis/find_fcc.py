import json
d=json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json",encoding="utf-8"))["addressMap"]
print("=== FrontClientConsumer : proprietes get_* ===")
for m in d["methodDefinitions"]:
    nm=m.get("name") or ""
    if "FrontClientConsumer" in nm and "get_" in nm:
        print(hex(int(m["virtualAddress"],16)),"|",nm)
print()
print("=== FrontClientMessagesCase (enum) ===")
for m in d["methodDefinitions"]:
    nm=m.get("name") or ""
    if "FrontClientMessagesCase" in nm:
        print(hex(int(m["virtualAddress"],16)),"|",nm)
