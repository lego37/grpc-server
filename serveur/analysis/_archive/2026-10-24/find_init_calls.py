import pefile,capstone
p=r'E:\Battle Aces (Beta)\default\GameAssembly.dll'; pe=pefile.PE(p,fast_load=True); IB=pe.OPTIONAL_HEADER.ImageBase
secs=[(s.Name.decode(errors='replace').rstrip('\x00'),IB+s.VirtualAddress,s.Misc_VirtualSize,s.PointerToRawData,s.SizeOfRawData) for s in pe.sections]
text=None
for n,va,vs,off,rs in secs:
 if n=='.il2cpp': text=(va,pe.__data__[off:off+rs])
data=text[1]; base=text[0]
target=0x183DE6B00
needle=(0xE8).to_bytes(1,'little')
hits=[]
for i in range(len(data)-5):
 if data[i]==0xE8:
  rel=int.from_bytes(data[i+1:i+5],'little',signed=True)
  if base+i+5+rel==target: hits.append(base+i)
print('call hits',len(hits),[hex(x) for x in hits[:40]])
