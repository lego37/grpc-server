import json, struct, bisect
DLL=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll"
DATA=open(DLL,"rb").read()
e=struct.unpack_from("<I",DATA,0x3C)[0]; nsec=struct.unpack_from("<H",DATA,e+6)[0]; so=struct.unpack_from("<H",DATA,e+20)[0]; opt=e+24
base=struct.unpack_from("<Q",DATA,opt+24)[0]
secs=[]
for i in range(nsec):
    b=DATA[opt+so+i*40:opt+so+(i+1)*40]
    nm=b[:8].rstrip(b"\0").decode("latin-1")
    vsz,va,rsz,ra=struct.unpack_from("<IIII",b,8)
    secs.append((nm,va,vsz,ra,rsz))
TARGETS=[0x183DEA120]
hits=[]
for nm,va,vsz,ra,rsz in secs:
    if nm not in (".text","il2cpp"): continue
    code=DATA[ra:ra+rsz]
    for i in range(len(code)-5):
        if code[i]!=0xE8: continue
        rel=struct.unpack_from("<i",code,i+1)[0]
        tgt=base+va+i+5+rel
        if tgt in TARGETS: hits.append((base+va+i,tgt))
d=json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json",encoding="utf-8"))["addressMap"]
addrs=sorted(int(m["virtualAddress"],16) for m in d["methodDefinitions"])
names={int(m["virtualAddress"],16):(m.get("dotNetSignature") or m.get("name")) for m in d["methodDefinitions"]}
print("callers",len(hits))
for h,t in hits:
    k=bisect.bisect_right(addrs,h)-1
    print(hex(h),"in",hex(addrs[k]),names.get(addrs[k]))
