import json
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d = json.load(open(p, encoding="utf-8"))["addressMap"]
print("=== getters de LoginResponse ===")
for m in d["methodDefinitions"]:
    g = m.get("group","")
    if g.endswith("/LoginResponse") and m["dotNetSignature"].startswith("get_"):
        print("   %s | %s" % (m["virtualAddress"], m["dotNetSignature"]))
print()
print("=== getters de ProfileData ===")
for m in d["methodDefinitions"]:
    g = m.get("group","")
    if g.endswith("/ProfileData") and m["dotNetSignature"].startswith("get_"):
        print("   %s | %s" % (m["virtualAddress"], m["dotNetSignature"]))
