import json, struct
from bisect import bisect_right
DLL  = r"E:\Battle Aces (Beta)\Battle Aces (Beta)\GameAssembly.dll"
BASE = 0x180000000
data=open(DLL,"rb").read()
e=struct.unpack_from("<I",data,0x3C)[0]
nsec=struct.unpack_from("<H",data,e+6)[0]
sizeopt=struct.unpack_from("<H",data,e+20)[0]
secbase=e+24+sizeopt
secs=[]
for i in range(nsec):
    b=data[secbase+i*40:secbase+(i+1)*40]
    secs.append((b[:8].rstrip(b"\0").decode(),struct.unpack_from("<I",b,12)[0],struct.unpack_from("<I",b,8)[0],struct.unpack_from("<I",b,20)[0],struct.unpack_from("<I",b,16)[0]))
JSON=r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d=json.load(open(JSON,encoding="utf-8"))["addressMap"]
NAMES={}
for m in d["methodDefinitions"]: NAMES.setdefault(int(m["virtualAddress"],16), m.get("dotNetSignature") or m.get("name"))
ADDRS=sorted(NAMES)
def owner(va):
    i=bisect_right(ADDRS,va)-1
    return NAMES[ADDRS[i]]
TARGETS={0x1838d0230:"set_LobbyGameDataHash",0x183e36410:"UpdateLobbyGameData",0x183dc97d0:"BuildBaseStaticGameConfig",0x183dc9840:"BuildStaticGameConfig",0x183dc91e0:"BuildStaticGameData",0x183e6fc70:"RegisterToGameConfigUpdated",0x180715c80:"get_LobbyGameData"}
import sys
for nm,va,vs,pa,ps in secs:
    if nm not in ("il2cpp",".text"): continue
    blob=data[pa:pa+ps]
    for off in range(len(blob)-5):
        if blob[off]==0xE8:
            rel=struct.unpack_from("<i",blob,off+1)[0]
            src=va+off
            tgt=BASE+src+5+rel
            if tgt in TARGETS:
                print(TARGETS[tgt], "call at",hex(BASE+src), "in", owner(BASE+src))
