import json, sys

d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]

pats = sys.argv[1:] or ["/Replay"]
rows = []
for m in d["methodDefinitions"]:
    gr = m.get("group") or ""
    if any(p in gr for p in pats):
        va = int(m["virtualAddress"], 16)
        sig = m.get("dotNetSignature") or ""
        rows.append((va, gr, sig))

seen = set()
for va, gr, sig in sorted(rows):
    if sig.startswith("<") or "MoveNext" in sig:
        continue
    k = (va, sig)
    if k in seen:
        continue
    seen.add(k)
    print("%-12s | %-58s | %s" % (hex(va), gr.replace("BattleAces.", "")[-58:], sig[:110]))
