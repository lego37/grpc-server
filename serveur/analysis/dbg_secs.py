import struct
DLL  = r"E:\Battle Aces (Beta)\Battle Aces (Beta)\GameAssembly.dll"
data=open(DLL,"rb").read()
print("size", len(data))
e=struct.unpack_from("<I",data,0x3C)[0]
nsec=struct.unpack_from("<H",data,e+6)[0]
sizeopt=struct.unpack_from("<H",data,e+20)[0]
base=e+24+sizeopt
for i in range(nsec):
    b=data[base+i*40:base+(i+1)*40]
    nm=b[:8].rstrip(b"\0").decode("ascii","replace")
    vs=struct.unpack_from("<I",b,8)[0]; va=struct.unpack_from("<I",b,12)[0]
    ps=struct.unpack_from("<I",b,16)[0]; pa=struct.unpack_from("<I",b,20)[0]
    print(nm, "VA",hex(va), "VSize",hex(vs), "PA",hex(pa), "PSize",hex(ps))
