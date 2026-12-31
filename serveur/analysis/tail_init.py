import pefile,capstone
p=r'E:\Battle Aces (Beta)\default\GameAssembly.dll'; pe=pefile.PE(p,fast_load=True); IB=pe.OPTIONAL_HEADER.ImageBase
secs=[(s.Name.decode(errors='replace').rstrip('\x00'),IB+s.VirtualAddress,s.Misc_VirtualSize,s.PointerToRawData,s.SizeOfRawData) for s in pe.sections]
def read(a,n):
 for name,va,vs,off,rs in secs:
  if va<=a<va+max(vs,rs): return pe.__data__[off+(a-va):off+(a-va)+n]
 return b''
md=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_64)
start=0x183DE8F50
for ins in md.disasm(read(start,0x300),start): print(f'{ins.address:016X} {ins.bytes.hex():<30} {ins.mnemonic:<10} {ins.op_str}')
