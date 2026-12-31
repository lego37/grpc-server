import json
d=json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json",encoding="utf-8"))["addressMap"]
out=[]
for s in d["stringLiterals"]:
    t=s["string"]
    if "replay" in t.lower() and len(t)<120:
        out.append((int(s["virtualAddress"],16),t))
out.sort()
for a,t in out: print(hex(a),repr(t))
print("count",len(out))
json.dump([[hex(a),t] for a,t in out],open("_replay_literals.json","w"),indent=1)
