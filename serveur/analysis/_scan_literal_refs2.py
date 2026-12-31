import json, struct, bisect
DLL=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll"
DATA=open(DLL,"rb").read()
e=struct.unpack_from("<I",DATA,0x3C)[0]
nsec=struct.unpack_from("<H",DATA,e+6)[0]
so=struct.unpack_from("<H",DATA,e+20)[0]
opt=e+24
base=struct.unpack_from("<Q",DATA,opt+24)[0]
secs=[]
for i in range(nsec):
    b=DATA[opt+so+i*40:opt+so+(i+1)*40]
    nm=b[:8].rstrip(b"\0").decode("latin-1")
    vsz,va,rsz,ra=struct.unpack_from("<IIII",b,8)
    secs.append((nm,va,vsz,ra,rsz))
targets={0x186ac52a0,0x186ac52a8,0x186ac52b0,0x186ac52b8}
hits=[]
for nm,va,vsz,ra,rsz in secs:
    if nm not in (".text","il2cpp"): continue
    code=DATA[ra:ra+rsz]
    for pre in (0x48,0x4c):
        for m in (0x05,0x0d,0x15,0x1d,0x25,0x2d,0x35,0x3d):
            pat=bytes([pre,0x8d,m]); start=0
            while True:
                i=code.find(pat,start)
                if i<0: break
                start=i+1
                disp=struct.unpack_from("<i",code,i+3)[0]
                tgt=base+va+i+7+disp
                if tgt in targets: hits.append(base+va+i)
print("hits",len(hits),[hex(h) for h in hits])
d=json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json",encoding="utf-8"))["addressMap"]
addrs=sorted(int(m["virtualAddress"],16) for m in d["methodDefinitions"])
names={int(m["virtualAddress"],16):(m.get("dotNetSignature") or m.get("name")) for m in d["methodDefinitions"]}
seen=set()
for h in sorted(set(hits)):
    k=bisect.bisect_right(addrs,h)-1
    if k in seen: continue
    seen.add(k)
    print(hex(addrs[k]),"+%#x"% (h-addrs[k]),"->",names.get(addrs[k]))
