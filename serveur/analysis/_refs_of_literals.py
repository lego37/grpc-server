import json, struct, bisect, sys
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
pairs=json.load(open("_replay_literals.json",encoding="utf-8"))
targets={int(a,16):t for a,t in pairs}
hits={}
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
                if tgt in targets:
                    hits.setdefault(tgt,[]).append(base+va+i)
d=json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json",encoding="utf-8"))["addressMap"]
addrs=sorted(int(m["virtualAddress"],16) for m in d["methodDefinitions"])
names={int(m["virtualAddress"],16):(m.get("dotNetSignature") or m.get("name")) for m in d["methodDefinitions"]}
for tgt,ins in sorted(hits.items()):
    print("=== %s  %r  (%d refs)"%(hex(tgt),targets[tgt],len(ins)))
    seen=set()
    for h in sorted(ins):
        k=bisect.bisect_right(addrs,h)-1
        key=(addrs[k],names.get(addrs[k]))
        if key in seen: continue
        seen.add(key)
        print("   %s +%#x  %s"%(hex(addrs[k]),h-addrs[k],names.get(addrs[k])))
