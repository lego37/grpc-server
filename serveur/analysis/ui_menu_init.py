import pefile,capstone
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
for name,start,size in [('UIMenuController.Initialize',0x183D502F0,0x320),('RGameMainMenuState.TransitionIn',0x183DECF20,0x600),('ShowUIObject.Show',0x183D628C0,0x200)]:
 print('='*100); print(name)
 for ins in md.disasm(read(start,size),start):
  ann=''
  for op in ins.operands:
   if op.type==capstone.x86.X86_OP_MEM and op.mem.base==capstone.x86.X86_REG_RIP:
    t=ins.address+ins.size+op.mem.disp
    if labels.get(t): ann+=' ; '+labels[t]
    else:
     b=read(t,120)
     if b:
      st=b.split(b'\x00')[0]
      try:
       s=st.decode('utf-8')
       if 3<=len(s)<=120 and all(c.isprintable() or c in '\r\n\t' for c in s): ann+=' ; STR '+repr(s)
      except: pass
   if op.type==capstone.x86.X86_OP_IMM and labels.get(op.imm): ann+=' ; '+labels[op.imm]
  print(f'{ins.address:016X} {ins.mnemonic:<10} {ins.op_str}{ann}')
  if ins.mnemonic.startswith('ret') and ins.address>start+0x20: break
