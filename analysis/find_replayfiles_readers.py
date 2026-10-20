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
tva,tvs,tpa,tps=secs[".text"]
text=d[tpa:tpa+tps]
BASE=0x180000000
target=0x183B0A670
hits=[]
for i in range(len(text)-5):
    if text[i]==0xE8:
        rel=struct.unpack_from("<i",text,i+1)[0]
        src=BASE+tva+i
        if src+5+rel==target:
            win=text[i:i+60]
            for j in range(5,40):
                if win[j:j+3]==b"\x80\x02\x00" and win[j-2] in (0x88,0x90,0x98,0xA0,0xA8,0xB0,0xB8,0x80,0x8B) :
                    hits.append((src,win.hex()))
                    break
print(len(hits))
for s,w in hits[:40]:
    print(hex(s),w)
