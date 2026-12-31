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
def fit(va,n=8):
    rva=va-base
    for nm,va0,vsz,ra,rsz in secs:
        if va0<=rva<va0+vsz: return DATA[ra+rva-va0:ra+rva-va0+n]
    return b""
def rdstr(slot):
    p=struct.unpack("<Q",fit(slot))[0]
    if p==0: return None
    hdr=fit(p,0x18)
    ln=struct.unpack_from("<i",hdr,0x10)[0]
    data=fit(p+0x14,ln*2)
    return data.decode("utf-16-le","replace")
for s in (0x186ACB1A0,0x186ACB228,0x186AFFCD8,0x186AC5C20,0x186ACDCE8,0x186ACDC28,0x186ADEEC8,0x186ACB378):
    try:
        print(hex(s),"->",repr(rdstr(s)))
    except Exception as ex:
        print(hex(s),"ERR",ex)
