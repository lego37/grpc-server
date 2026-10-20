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
def read(va,n=64):
    rva=va-0x180000000
    for nm,sva,vs,pa,ps in secs:
        if sva<=rva<sva+max(vs,ps):
            o=pa+(rva-sva)
            return data[o:o+n]
    return None
for va in (0x186AE2300,0x186AE2350):
    b=read(va,0x20)
    print(hex(va), b.hex())
    for off in (0x0,0x8,0x10,0x18):
        p=struct.unpack_from("<Q",b,off)[0]
        if 0x180000000 <= p < 0x190000000:
            s=read(p,80)
            print("   +%#x -> %#x %r" % (off,p,s[:80]))
