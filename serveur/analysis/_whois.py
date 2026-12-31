import json
d=json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json",encoding="utf-8"))["addressMap"]
for m in d["methodDefinitions"]:
    va=int(m["virtualAddress"],16)
    if va in (0x183df8d30,0x183dea020,0x183df4bd0,0x183df4f40,0x183df48b0,0x183df4b10,0x183b0a7c0):
        print(hex(va), {k:v for k,v in m.items() if k in ("name","dotNetSignature","type","declaringType","namespace","dotNetType","methodIndex","token")})
