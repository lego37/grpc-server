import json
m = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\analysis\assets_map.json", encoding="utf-8"))
names = sorted(set(k.split("/")[-1] for k in m if k.endswith(".asset")))
for n in names:
    if any(s in n for s in ("Static", "GlobalConfig", "GameData", "UnitDefinition", "ClientGlobal", "Simulation")):
        print(n)
