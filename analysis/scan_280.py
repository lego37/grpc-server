import struct
DLL=r"E:\Battle Aces (Beta)\Battle Aces (Beta)\GameAssembly.dll"
d=open(DLL,"rb").read()
e=struct.unpack_from("<I",d,0x3C)[0]
nsec=struct.unpack_from("<H",d,e+6)[0]
sizeopt=struct.unpack_from("<H",d,e+20)[0]
base=e+24+sizeopt
secs={}
for i in range(nsec):
    b=d[base+i*40:base+(i+1)*40]
    nm=b[:8].rstrip(b"\0").decode()
    vs=struct.unpack_from("<I",b,8)[0]; va=struct.unpack_from("<I",b,12)[0]
    ps=struct.unpack_from("<I",b,16)[0]; pa=struct.unpack_from("<I",b,20)[0]
    secs[nm]=(va,vs,pa,ps)
tva,tvs,tpa,tps=secs["il2cpp"]
blob=d[tpa:tpa+tps]
BASE=0x180000000
def find_calls(target):
    out=[]
    pos=blob.find(b"\xe8")
    while pos>=0:
        if pos+5<=len(blob):
            rel=struct.unpack_from("<i",blob,pos+1)[0]
            if BASE+tva+pos+5+rel==target:
                out.append(pos)
        pos=blob.find(b"\xe8",pos+1)
    return out
calls=find_calls(0x183B0A670)
print("appels get_Instance:",len(calls))
# pour chaque appel, regarder 100 octets apres: y a-t-il un disp32 0x280 ?
res=[]
for c in calls:
    win=blob[c:c+120]
    idx=win.find(b"\x80\x02\x00\x00")
    if idx>0:
        res.append((c,idx,win[max(0,idx-6):idx+4].hex()))
print("avec 0x280 apres:",len(res))
for c,idx,h in res[:30]:
    print(hex(BASE+tva+c), "disp a +",idx, h)
