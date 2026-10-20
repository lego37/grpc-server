import json
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]

for g in ("/GameServerIntegration", "/GameServer"):
    print("=" * 100)
    print("groupe contenant", g)
    rows = []
    for m in d["methodDefinitions"]:
        gr = m.get("group") or ""
        if g in gr:
            rows.append((int(m["virtualAddress"], 16), gr, m.get("dotNetSignature") or ""))
    for va, gr, sig in sorted(set(rows)):
        if sig.startswith("<") or ".ctor" in sig or "MoveNext" in sig or "Reset" in sig:
            continue
        print("%-12s | %-42s | %s" % (hex(va), gr.split("/")[-1][:42], sig[:105]))
