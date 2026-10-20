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
    print(nm, hex(va), hex(vs), hex(pa), hex(ps))
tva,tvs,tpa,tps=secs[".text"]
BASE=0x180000000
src=0x183DF4954
off=tpa + (src-BASE-tva)
print("offset",hex(off), d[off:off+5].hex())
rel=struct.unpack_from("<i",d,off+1)[0]
print("target", hex(src+5+rel))
