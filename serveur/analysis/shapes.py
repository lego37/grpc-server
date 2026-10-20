import json
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d = json.load(open(p, encoding="utf-8"))["addressMap"]
for k in ["methodDefinitions","stringLiterals","typeMetadata","functionMetadata","fields","apis","exports","symbols","typeInfoPointers"]:
    v = d[k]
    print("=====", k, type(v).__name__, len(v))
    if isinstance(v, dict):
        items = list(v.items())[:2]
        for kk, vv in items:
            print("   ", repr(kk)[:80], "->", json.dumps(vv)[:300])
    else:
        print("   ", json.dumps(v[:2])[:400])
