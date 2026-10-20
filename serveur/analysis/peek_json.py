import json, collections
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d = json.load(open(p, encoding="utf-8"))
print("top-level keys:", list(d.keys())[:40])
for k, v in d.items():
    if isinstance(v, list):
        print(f"  {k}: list[{len(v)}] sample={json.dumps(v[0])[:400] if v else None}")
    elif isinstance(v, dict):
        print(f"  {k}: dict keys={list(v.keys())[:20]}")
    else:
        print(f"  {k}: {str(v)[:200]}")
