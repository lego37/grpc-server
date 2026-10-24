import pefile,capstone,re
PE=r'E:\Battle Aces (Beta)\default\GameAssembly.dll'; pe=pefile.PE(PE,fast_load=True); IB=pe.OPTIONAL_HEADER.ImageBase
secs=[(s.Name.decode(errors='replace').rstrip('\x00'),IB+s.VirtualAddress,s.Misc_VirtualSize,s.PointerToRawData,s.SizeOfRawData) for s in pe.sections]
def read(a,n):
 for name,va,vs,off,rs in secs:
  if va<=a<va+max(vs,rs): return pe.__data__[off+(a-va):off+(a-va)+n]
 return b''
labels={}
for line in open(r'E:\Battle Aces (Beta)\work\serveur\analysis\names_index.tsv',encoding='utf-8',errors='replace'):
 p=line.rstrip('\n').split('\t')
 if len(p)>=3:
  try: a=IB+int(p[0],16)
  except: continue
  labels.setdefault(a,p[1]+'.'+p[2])
md=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_64); md.detail=True
start=0x183DE6B00
insns=list(md.disasm(read(start,0x2a00),start))
print('count',len(insns))
for ins in insns:
 ann=''
 for op in ins.operands:
  if op.type==capstone.x86.X86_OP_MEM and op.mem.base==capstone.x86.X86_REG_RIP:
   t=ins.address+ins.size+op.mem.disp
   if labels.get(t): ann+=' ; '+labels[t]
  if op.type==capstone.x86.X86_OP_IMM and labels.get(op.imm): ann+=' ; '+labels[op.imm]
 if ann and (ins.mnemonic.startswith('call') or ins.mnemonic.startswith('jmp')):
  print(f'{ins.address:016X} {ins.mnemonic:<10} {ins.op_str}{ann}')
 if ins.mnemonic.startswith('ret') and ins.address>start+0x100: break
