import json, struct, bisect
J=r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d=json.load(open(J,encoding="utf-8"))["addressMap"]
want={}
for s in d["stringLiterals"]:
    t=s["string"]
    if any(k in t for k in ("-replayendframe","-replaystartframe","Replay Crash","value following it")):
        want[int(s["virtualAddress"],16)]=t
for k,v in want.items(): print(hex(k), repr(v))
json.dump({hex(k):v for k,v in want.items()},open("_replay_literal_addrs.json","w"),indent=1)
