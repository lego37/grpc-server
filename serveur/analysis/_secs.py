import struct
DLL=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll"
DATA=open(DLL,"rb").read()
e=struct.unpack_from("<I",DATA,0x3C)[0]
nsec=struct.unpack_from("<H",DATA,e+6)[0]
so=struct.unpack_from("<H",DATA,e+20)[0]
opt=e+24
base=struct.unpack_from("<Q",DATA,opt+24)[0]
print("base",hex(base),"sections",nsec)
for i in range(nsec):
    b=DATA[opt+so+i*40:opt+so+(i+1)*40]
    nm=b[:8].rstrip(b"\0").decode("latin-1")
    vsz,va,rsz,ra=struct.unpack_from("<IIII",b,8)
    ch=struct.unpack_from("<I",b,36)[0]
    print("%-10s va=%08x vsz=%08x raw=%08x size=%08x chars=%08x"%(nm,va,vsz,ra,rsz,ch))
