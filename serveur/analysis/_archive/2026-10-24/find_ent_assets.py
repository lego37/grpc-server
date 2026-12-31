import json, struct, re
m = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\analysis\assets_map.json", encoding="utf-8"))
for k in sorted(m):
    if re.search(r"Entitlement|UnitTypeTable|Unit.*Table|Shop|Currency|Store", k, re.I):
        print(k, "->", m[k])
