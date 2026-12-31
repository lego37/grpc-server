import json
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d = json.load(open(p, encoding="utf-8"))["addressMap"]
for k in ("typeMetadata", "fields", "fieldRvas", "typeInfoPointers", "methodDefinitions", "symbols"):
    v = d[k]
    print(k, type(v).__name__, len(v))
    if isinstance(v, list):
        print(json.dumps(v[0], ensure_ascii=False)[:800])
    elif isinstance(v, dict):
        print(list(v.keys())[:10])
