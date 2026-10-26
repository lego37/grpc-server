import json
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]
print("=== methodInfoPointers mentionnant CheckClientVersion ===")
for m in d.get("methodInfoPointers", []):
    n = m.get("name") or ""
    s = m.get("dotNetSignature") or ""
    if "CheckClientVersion" in n or "CheckClientVersion" in s:
        print(json.dumps(m, ensure_ascii=False)[:260])
print()
print("=== methodInfoPointers mentionnant IsVersionAcceptable / DoesVersionMatch ===")
for m in d.get("methodInfoPointers", []):
    n = (m.get("name") or "") + (m.get("dotNetSignature") or "")
    if "IsVersionAcceptable" in n or "DoesVersionMatch" in n:
        print(json.dumps(m, ensure_ascii=False)[:300])
print()
print("=== cle methodInfoPointers (exemple) ===")
if d.get("methodInfoPointers"):
    print(json.dumps(d["methodInfoPointers"][0], ensure_ascii=False)[:300])
    print("total:", len(d["methodInfoPointers"]))
print()
print("=== methodes du groupe RGameTutorial01State ===")
for m in d["methodDefinitions"]:
    g = m.get("group") or ""
    if "RGameTutorial01State" in g:
        print(m["virtualAddress"], "|", (m.get("dotNetSignature") or "")[:110])
