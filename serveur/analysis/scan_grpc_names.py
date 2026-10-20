import json, re
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d = json.load(open(p, encoding="utf-8"))["addressMap"]
lits = d["stringLiterals"]
KW = ["FrontService","FrontConnection","GameConnection","GameService","GameServerConsumer",
      "GameClientConsumer","GameManagerInternal","_pb.","_pb/","front_pb","game_pb","matchmaking",
      "Matchmaking","Discovery","PartyService","AccountService","ServiceName"]
print("=== chaines de service / methode gRPC ===")
seen = set()
for s in lits:
    t = s["string"]
    if len(t) > 120: continue
    for k in KW:
        if k in t:
            if t not in seen:
                seen.add(t)
                print(f'  {s["virtualAddress"]} | {t}')
            break
print()
print("=== litteraux base64 candidats (descripteurs) ===")
c = [(s["virtualAddress"], len(s["string"]), s["string"]) for s in lits
     if re.fullmatch(r"[A-Za-z0-9+/]+={0,2}", s["string"] or "") and len(s["string"]) >= 60]
print("nombre:", len(c))
for a, l, t in c[:15]:
    print(f"  {a} | len={l} | {t[:70]}...")
