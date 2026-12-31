import json
d=json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json",encoding="utf-8"))["addressMap"]
want={0x181278E50,0x181278D10,0x1812790D0,0x181278E50,0x180601AA0,0x1806016F0,0x180600DA0,0x180010110,0x180010080,0x1856F5080,0x186E64EC0}
for m in d["methodDefinitions"]:
    va=int(m["virtualAddress"],16)
    if va in want:
        print(hex(va),m.get("dotNetSignature") or m.get("name"))
