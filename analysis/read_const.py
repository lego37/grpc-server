import struct
DLL=r"E:\Battle Aces (Beta)\Battle Aces (Beta)\GameAssembly.dll"
d=open(DLL,"rb").read()
e=struct.unpack_from("<I",d,0x3C)[0]; nsec=struct.unpack_from("<H",d,e+6)[0]; so=struct.unpack_from("<H",d,e+20)[0]
base=e+24+so
secs={}
for i in range(nsec):
    b=d[base+i*40:base+(i+1)*40]
    secs[b[:8].rstrip(b"\0").decode()]=(struct.unpack_from("<I",b,12)[0],struct.unpack_from("<I",b,8)[0],struct.unpack_from("<I",b,20)[0],struct.unpack_from("<I",b,16)[0])
rva=0x64E44C8
for nm,(va,vs,pa,ps) in secs.items():
    if va<=rva<va+vs:
        off=pa+(rva-va)
        print(nm, hex(off), d[off:off+16].hex(), struct.unpack_from("<f",d,off)[0])
