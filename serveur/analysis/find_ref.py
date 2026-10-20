import struct, json
from bisect import bisect_right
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
    secs.append((b[:8].rstrip(b"\0").decode(),struct.unpack_from("<I",b,12)[0],struct.unpack_from("<I",b,8)[0],struct.unpack_from("<I",b,20)[0],struct.unpack_from("<I",b,16)[0]))
JSON=r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d=json.load(open(JSON,encoding="utf-8"))["addressMap"]
NAMES={}
for m in d["methodDefinitions"]: NAMES.setdefault(int(m["virtualAddress"],16), m.get("dotNetSignature") or m.get("name"))
A=sorted(NAMES)
def owner(va):
    i=bisect_right(A,va)-1
    return hex(A[i]),NAMES[A[i]]
targets=[0x186ad6370]
for nm,va,vs,pa,ps in secs:
    if nm!="il2cpp": continue
    blob=data[pa:pa+ps]
    for off in range(len(blob)-4):
        d32=struct.unpack_from("<i",blob,off)[0]
        tgt=BASE+va+off+4+d32
        if tgt in targets:
            va_ins=BASE+va+off-3
            print("ref a",hex(va_ins),"-> ",hex(tgt), owner(va_ins))
