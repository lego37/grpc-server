import json, struct
DLL=r"E:\Battle Aces (Beta)\Battle Aces (Beta)\GameAssembly.dll"
BASE=0x180000000
data=open(DLL,"rb").read()
e=struct.unpack_from("<I",data,0x3C)[0]
nsec=struct.unpack_from("<H",data,e+6)[0]
so=struct.unpack_from("<H",data,e+20)[0]
sb=e+24+so
secs=[]
for i in range(nsec):
    b=data[sb+i*40:sb+(i+1)*40]
    nm=b[:8].rstrip(b"\0").decode()
    vsize=struct.unpack_from("<I",b,8)[0]; va=struct.unpack_from("<I",b,12)[0]
    rawsz=struct.unpack_from("<I",b,16)[0]; praw=struct.unpack_from("<I",b,20)[0]
    secs.append((nm,va,vsize,rawsz,praw))
def va2pa(va):
    for nm,v,vs,z,r in secs:
        if BASE+v<=va<BASE+v+vs: return r+(va-(BASE+v))
    return None
d=json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json",encoding="utf-8"))["addressMap"]
lits={int(s["virtualAddress"],16): s.get("string") for s in d["stringLiterals"]}
NAMES={}
for m in d["methodDefinitions"]:
    NAMES.setdefault(int(m["virtualAddress"],16), m.get("dotNetSignature") or m.get("name"))
from bisect import bisect_right
A=sorted(NAMES)
def owner(va):
    i=bisect_right(A,va)-1
    return hex(A[i]),NAMES[A[i]]
# 1) qui loggue "requesting game versions from front."
targets={}
for va,t in lits.items():
    if t in ("[Front] requesting game versions from front.","[Front] Game server of major API ","[Front] No game API version match with client's v"):
        targets[va]=t
print("=== refs aux logs de versions ===")
for nm,v,vs,z,r in secs:
    if nm!="il2cpp": continue
    blob=data[r:r+z]
    for off in range(len(blob)-4):
        rel=struct.unpack_from("<i",blob,off)[0]
        tgt=BASE+v+off+4+rel
        if tgt in targets:
            print("  ",repr(targets[tgt])[:52],"|",owner(BASE+v+off-3))
# 2) methodes liees au tutoriel / version de jeu
print()
print("=== methodes Tutorial / GameVersion ===")
seen=set()
for m in d["methodDefinitions"]:
    nm=m.get("name") or ""
    sig=(m.get("dotNetSignature") or "")
    if ("Tutorial" in nm or "FTUE" in nm or "Ftue" in nm) and ("Start" in nm or "Sequence" in nm or "Begin" in nm or "Enter" in nm or "Play" in nm):
        print(hex(int(m["virtualAddress"],16)),"|",sig[:110])
