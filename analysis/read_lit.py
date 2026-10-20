import struct
DLL=r"E:\Battle Aces (Beta)\Battle Aces (Beta)\GameAssembly.dll"
data=open(DLL,"rb").read()
e=struct.unpack_from("<I",data,0x3C)[0]
nsec=struct.unpack_from("<H",data,e+6)[0]
sizeopt=struct.unpack_from("<H",data,e+20)[0]
base=e+24+sizeopt
secs=[]
for i in range(nsec):
    b=data[base+i*40:base+(i+1)*40]
    secs.append((b[:8].rstrip(b"\0").decode(),struct.unpack_from("<I",b,12)[0],struct.unpack_from("<I",b,8)[0],struct.unpack_from("<I",b,20)[0],struct.unpack_from("<I",b,16)[0]))
def rva2off(rva):
    for nm,va,vs,pa,ps in secs:
        if va<=rva<va+max(vs,ps): return pa+(rva-va),nm
    return None,None
va=0x1856DBFF8
off,nm=rva2off(va-0x180000000)
print(hex(va),"section",nm,"off",hex(off) if off else None)
if off:
    print(data[off-32:off+96])
