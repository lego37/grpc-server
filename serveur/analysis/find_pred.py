import json
d=json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json",encoding="utf-8"))["addressMap"]
want={0x18256E350,0x183E3CB40,0x183E3CB70}
print("=== methodes aux adresses observees (et voisines de 0x183E3CB40) ===")
near=[]
for m in d["methodDefinitions"]:
    va=int(m["virtualAddress"],16)
    if va in want:
        print(hex(va),"|",m.get("dotNetSignature") or m.get("name"))
    if 0x183E3CB00 <= va <= 0x183E3CC00:
        near.append((va,m.get("dotNetSignature") or m.get("name")))
for va,s in sorted(near):
    print("   ",hex(va),"|",s[:120])
