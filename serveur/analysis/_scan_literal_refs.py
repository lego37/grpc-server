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
    name=b[:8].rstrip(b"\0").decode()
    vsz,va,rsz,ra=struct.unpack_from("<IIII",b,8)
    secs.append((name,va,vsz,ra,rsz))
text=[s for s in secs if s[0]==".text"][0]
name,va,vsz,ra,rsz=text
code=DATA[ra:ra+rsz]
print("text",hex(base+va),hex(vsz),len(code))
targets={0x186ac52a0,0x186ac52a8,0x186ac52b0,0x186ac52b8}
# lea r64,[rip+disp32] encodings
prefixes=[(0x48,[0x05,0x0d,0x15,0x1d,0x25,0x2d,0x35,0x3d]),(0x4c,[0x05,0x0d,0x15,0x1d,0x25,0x2d,0x35,0x3d])]
hits=[]
for pre,mods in prefixes:
    for m in mods:
        pat=bytes([pre,0x8d,m])
        start=0
        while True:
            i=code.find(pat,start)
            if i<0: break
            start=i+1
            disp=struct.unpack_from("<i",code,i+3)[0]
            insn_va=base+va+i
            tgt=insn_va+7+disp
            if tgt in targets:
                hits.append(insn_va)
print("hits",[hex(h) for h in hits])
d=json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json",encoding="utf-8"))["addressMap"]
addrs=sorted(int(m["virtualAddress"],16) for m in d["methodDefinitions"])
names={int(m["virtualAddress"],16):(m.get("dotNetSignature") or m.get("name")) for m in d["methodDefinitions"]}
for h in sorted(set(hits)):
    k=bisect.bisect_right(addrs,h)-1
    print(hex(h),"->",names.get(addrs[k]),"(+"+hex(h-addrs[k])+")")
