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
print("text size",len(text))
n=0
for i in range(len(text)-5):
    if text[i]==0xE8:
        rel=struct.unpack_from("<i",text,i+1)[0]
        src=BASE+tva+i
        if src+5+rel==target:
            n+=1
            win=text[i:i+70]
            # cherche un disp32 = 0x280 apres le call
            for j in range(5,len(win)-4):
                if win[j:j+4]==b"\x80\x02\x00\x00":
                    print(hex(src), "->", win[max(0,j-3):j+8].hex())
                    break
print("calls",n)
