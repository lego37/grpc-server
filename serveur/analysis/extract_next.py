import json, os
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
out = r"E:\Battle Aces (Beta)\work\serveur\analysis"
d = json.load(open(p, encoding="utf-8"))["addressMap"]
lits, meths, types = d["stringLiterals"], d["methodDefinitions"], d["typeInfoPointers"]

def w(name, rows):
    with open(os.path.join(out, name), "w", encoding="utf-8") as f:
        for r in rows: f.write(r + "\n")
    print(name, len(rows))

# 1) CLI-ish strings
cli = [f'{s["virtualAddress"]} | {s["string"]}' for s in lits
       if s["string"].startswith("-") and len(s["string"]) < 60]
w("strings_starting_dash.txt", cli)

# 2) all methods of interesting classes
for cls in ["RGameSingleton", "FrontServerIntegration", "GlobalConfig", "ClientGlobalConfig",
            "AccountService", "SignalRouter", "GameServerIntegration", "Simulation",
            "RGameStartup", "RGameInit", "Environment", "AIManager", "TrainingMode", "Bot"]:
    rows = [f'{m["virtualAddress"]} | {m["group"]} | {m["dotNetSignature"]}'
            for m in meths if cls in m.get("dotNetSignature","") or cls in m.get("group","")]
    w(f"methods_{cls}.txt", rows)

# 3) types of interest
for cls in ["Environment", "GlobalConfig", "Config", "Replay", "Training"]:
    rows = [f'{x["virtualAddress"]} | {x["type"]} | {x["dotNetType"]}' for x in types
            if cls.lower() in (x.get("dotNetType","") + " " + x.get("name","")).lower()]
    w(f"types_{cls}.txt", rows)
