import json, re, os, collections
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
out = r"E:\Battle Aces (Beta)\work\serveur\analysis"
d = json.load(open(p, encoding="utf-8"))["addressMap"]

TOPICS = ["replay", "offline", "training", "localhost", "127.0.0.1", "host", "server",
          "environment", "matchmak", "lobby", "steam", "auth", "login", "grpc",
          "frontconfig", "gameconfig", "local-namespace", "sim.dat", "network", "connect"]

def dump(name, rows, keyf):
    with open(os.path.join(out, name), "w", encoding="utf-8") as f:
        for r in rows:
            f.write(keyf(r) + "\n")
    print(name, len(rows))

# --- string literals by topic
lits = d["stringLiterals"]
for t in TOPICS:
    rows = [s for s in lits if t in s.get("string", "").lower()]
    if rows:
        dump(f"strings_{t}.txt", rows, lambda r: f'{r["virtualAddress"]} | {r["string"]}')

# --- methods by topic
meths = d["methodDefinitions"]
for t in TOPICS:
    rows = [m for m in meths if t in m.get("dotNetSignature", "").lower()]
    if rows:
        dump(f"methods_{t}.txt", rows, lambda r: f'{r["virtualAddress"]} | {r["group"]} | {r["dotNetSignature"]}')

# --- types by topic
types = d["typeInfoPointers"]
for t in TOPICS:
    rows = [x for x in types if t in (x.get("dotNetType","") + x.get("name","")).lower()]
    if rows:
        dump(f"types_{t}.txt", rows, lambda r: f'{r["virtualAddress"]} | {r["type"]} | {r["dotNetType"]}')
