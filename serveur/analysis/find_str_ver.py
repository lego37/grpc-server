import json
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]
print("=== string literals contenant 'applicable game server' / 'game API version' ===")
for s in d["stringLiterals"]:
    t = s.get("string") or ""
    if "applicable game server" in t or "game API version" in t or "Cannot start games" in t:
        print(hex(int(s["virtualAddress"],16)), "|", repr(t))
