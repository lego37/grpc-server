import pefile, capstone, re, sys
PE=r'E:\Battle Aces (Beta)\default\GameAssembly.dll'
pe=pefile.PE(PE, fast_load=True)
IB=pe.OPTIONAL_HEADER.ImageBase
secs=[]
for s in pe.sections:
    secs.append((s.Name.decode(errors='replace').rstrip('\x00'), IB+s.VirtualAddress, s.Misc_VirtualSize, s.PointerToRawData, s.SizeOfRawData))
def read(addr,n):
    for name,va,vs,off,rs in secs:
        if va<=addr<va+max(vs,rs):
            fo=off+(addr-va)
            return pe.__data__[fo:fo+n]
    return b''
labels={}
for fn in [r'E:\Battle Aces (Beta)\work\serveur\analysis\methods_RGameInit.txt',r'E:\Battle Aces (Beta)\work\serveur\analysis\methods_RGameSingleton.txt',r'E:\Battle Aces (Beta)\work\serveur\analysis\methods_login.txt',r'E:\Battle Aces (Beta)\work\serveur\analysis\methods_steam.txt']:
    try:
        for line in open(fn,encoding='utf-8',errors='replace'):
            m=re.match(r'(0x[0-9A-Fa-f]+) \| ([^|]+) \| (.+)',line.strip())
            if m: labels[int(m.group(1),16)]=(m.group(2).strip()+'::'+m.group(3).strip())
    except Exception as e: print('label file err',fn,e)
md=capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_64); md.detail=True
def dump(name,start,maxins=500):
    print('='*110); print(name,hex(start)); print('='*110)
    data=read(start,min(maxins*15,40000)); insns=list(md.disasm(data,start))
    for i,ins in enumerate(insns[:maxins]):
        ann=''
        for op in ins.operands:
            if op.type==capstone.x86.X86_OP_MEM and op.mem.base==capstone.x86.X86_REG_RIP:
                tgt=ins.address+ins.size+op.mem.disp
                if labels.get(tgt): ann += ' ; '+labels[tgt]
                else:
                    b=read(tgt,120)
                    if b:
                        st=b.split(b'\x00')[0]
                        try:
                            s=st.decode('utf-8')
                            if 3<=len(s)<=100 and all(c.isprintable() or c in '\r\n\t' for c in s): ann += ' ; STR '+repr(s)
                        except: pass
            if op.type==capstone.x86.X86_OP_IMM:
                t=op.imm
                if labels.get(t): ann += ' ; '+labels[t]
        print(f'{ins.address:016X}  {ins.bytes.hex():<32} {ins.mnemonic:<10} {ins.op_str}{ann}')
        if ins.mnemonic.startswith('ret') and i>2: break
addrs=[
('RGameSingleton.Awake',0x183DE5DC0,300),
('RGameSingleton.Init',0x183DE6B00,220),
('RGameSingleton.TryRunStartInitialState',0x183DE5AB0,250),
('RGameInitialState.TransitionIn',0x183DEC3C0,300),
('RGameInitialState.Update',0x183DEC5A0,300),
]
for n,a,m in addrs: dump(n,a,m)
