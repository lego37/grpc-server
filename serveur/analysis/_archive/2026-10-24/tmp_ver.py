import json
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]

PAT = ("VersionCheck", "SkipVersion", "skip_version", "VersionResponse", "check_version",
       "CheckClientVersion", "VersionAcceptable", "DoesVersionMatch", "BuildAllow",
       "MinBuildVersion", "ServiceApiVersion", "FrontConfig", "FrontClientConfig",
       "ClientConfig", "VerifyVersion", "Environment")
print("=== methodes (noms/dotNetSignature) contenant un motif version/config ===")
seen = set()
for m in d["methodDefinitions"]:
    n = m.get("dotNetSignature") or m.get("name") or ""
    g = m.get("group") or ""
    for p in PAT:
        if p in n:
            key = (m["virtualAddress"], n)
            if key in seen:
                continue
            seen.add(key)
            print("%-12s | %-55s | %s" % (m["virtualAddress"], g[:55], n[:120]))
            break
print()
print("=== strings contenant 'version' (insensible casse) ===")
for s in d["stringLiterals"]:
    t = s["string"]
    if "version" in t.lower() and len(t) < 120:
        print("%-12s | %s" % (s["virtualAddress"], t.replace("\n", "\\n")))
