import json
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d = json.load(open(p, encoding="utf-8"))["addressMap"]
for kw in ["FrontOverride","frontoverride","smoke","Smoke","CommandLine","String[] args"]:
    hits = []
    for m in d["methodDefinitions"]:
        s = m.get("dotNetSignature","") + m.get("group","")
        if kw.lower() in s.lower(): hits.append(f'  M {m["virtualAddress"]} | {m["group"]} | {m["dotNetSignature"]}')
    for s in d["stringLiterals"]:
        if kw.lower() in s["string"].lower() and len(s["string"]) < 200:
            hits.append(f'  S {s["virtualAddress"]} | {s["string"]}')
    print(f"===== {kw} ({len(hits)})")
    print("\n".join(hits[:25]))
