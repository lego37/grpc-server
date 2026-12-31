import struct
DLL=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll"
DATA=open(DLL,"rb").read()
e=struct.unpack_from("<I",DATA,0x3C)[0]; nsec=struct.unpack_from("<H",DATA,e+6)[0]; so=struct.unpack_from("<H",DATA,e+20)[0]; opt=e+24
base=struct.unpack_from("<Q",DATA,opt+24)[0]
secs=[]
for i in range(nsec):
    b=DATA[opt+so+i*40:opt+so+(i+1)*40]
    nm=b[:8].rstrip(b"\0").decode("latin-1")
    vsz,va,rsz,ra=struct.unpack_from("<IIII",b,8)
    secs.append((nm,va,vsz,ra,rsz))
print(base, hex(len(DATA)))
def fit(va,n=8):
    rva=va-base
    for nm,va0,vsz,ra,rsz in secs:
        if va0<=rva<va0+vsz:
            off=ra+rva-va0
            return DATA[off:off+n],nm,off
    return b"",None,None
for s in (0x186ACB1A0,0x186ACB228,0x186AFFCD8,0x186AC5C20):
    b,nm,off=fit(s)
    print(hex(s),nm,hex(off) if off else None,b.hex())
