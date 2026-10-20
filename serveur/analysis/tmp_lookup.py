import json
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]

want = {0x183E3CB40, 0x183E3CB50, 0x18256E350, 0x183D73570, 0x183312920, 0x183E2AE60}
print("=== methodDefinitions ===")
for m in d["methodDefinitions"]:
    va = int(m["virtualAddress"], 16)
    if va in want:
        print(hex(va), "|", m.get("dotNetSignature"))
        print("        name=", m.get("name"), " sig=", m.get("signature"), " group=", m.get("group"))

print()
print("=== methodInfoPointers (un par delegate cree) ===")
for m in d.get("methodInfoPointers", []):
    va = int(m["virtualAddress"], 16)
    if va in (0x186AD14F8, 0x186AC4FD8, 0x186AC4FE8):
        print(hex(va), "|", json.dumps(m, ensure_ascii=False)[:300])

print()
print("=== fields : recherche de offset 0x90 ===")
n = 0
for f in d.get("fields", []):
    s = json.dumps(f, ensure_ascii=False)
    if "0x90" in s and ("FrontServer" in s or "Version" in s or "EnvVar" in s):
        print(s[:300]); n += 1
    if n > 40:
        break
print("(fin)")
print()
print("exemple de champ:", json.dumps(d["fields"][0], ensure_ascii=False)[:400] if d.get("fields") else "aucun")
