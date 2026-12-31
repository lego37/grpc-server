import pefile, capstone, re, sys, struct
PE=r'E:\Battle Aces (Beta)\default\GameAssembly.dll'
pe=pefile.PE(PE, fast_load=True)
IB=pe.OPTIONAL_HEADER.ImageBase
secs=[]
for s in pe.sections:
    secs.append((s.Name.decode(errors='replace').rstrip('\x00'), IB+s.VirtualAddress, s.Misc_VirtualSize, s.PointerToRawData, s.SizeOfRawData))
def read(addr,n):
    rva=addr-IB
    for name,va,vs,off,rs in secs:
        if va<=addr<va+max(vs,rs):
            fo=off+(addr-va)
            return pe.__data__[fo:fo+n]
    return b''
# parse method labels
labels={}
for line in open(r'E:\Battle Aces (Beta)\work\serveur\analysis\methods_RGameInit.txt',encoding='utf-8',errors='replace'):
    m=re.match(r'(0x[0-9A-Fa-f]+) \| ([^|]+) \| (.+)',line.strip())
    if m: labels[int(m.group(1),16)]=(m.group(2).strip()+'::'+m.group(3).strip())
def label(addr):
    return labels.get(addr, '')
md=capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_64)
md.detail=True
def dump(name,start,maxins=900):
    print('='*100); print(name,hex(start)); print('='*100)
    data=read(start,min(maxins*15,20000))
    insns=list(md.disasm(data,start))
    for i,ins in enumerate(insns[:maxins]):
        ann=''
        # resolve rip-relative target for all operands
        for op in ins.operands:
            if op.type==capstone.x86.X86_OP_MEM and op.mem.base==capstone.x86.X86_REG_RIP:
                tgt=ins.address+ins.size+op.mem.disp
                if labels.get(tgt): ann += ' ; '+labels[tgt]
                else:
                    b=read(tgt,80)
                    if b:
                        # printable string
                        st=b.split(b'\x00')[0]
                        try:
                            s=st.decode('utf-8')
                            if len(s)>=3 and all(c.isprintable() or c in '\r\n\t' for c in s): ann += ' ; STR '+repr(s[:100])
                        except: pass
            if op.type==capstone.x86.X86_OP_IMM:
                t=op.imm
                if labels.get(t): ann += ' ; '+labels[t]
                else: ann += ''
        print(f'{ins.address:016X}  {ins.bytes.hex():<30} {ins.mnemonic:<10} {ins.op_str}{ann}')
        if ins.mnemonic in ('ret','retn') and i>4: break
for name,addr in [('RGameInit.Start',0x183DFCC50),('RGameInit.<Start>d__20.MoveNext',0x183DFE460),('RGameInit.TryToTransit.MoveNext',0x183DFF590),('RGameInit.TriggerUIFinish',0x183DFCED0),('RGameInit.Awake',0x183DFC930)]:
    dump(name,addr)
