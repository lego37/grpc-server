import struct,sys
import capstone
GAME=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64"
class PE:
    def __init__(self,path):
        self.d=open(path,'rb').read(); d=self.d; pe=struct.unpack_from('<I',d,0x3C)[0]; self.pe=pe
        self.base=struct.unpack_from('<Q',d,pe+24+24)[0]
        ns=struct.unpack_from('<H',d,pe+6)[0]; osz=struct.unpack_from('<H',d,pe+20)[0]
        self.secs=[]; off=pe+24+osz
        for i in range(ns):
            s=d[off+40*i:off+40*(i+1)]; nm=s[:8].rstrip(b'\0').decode(); vs,va,rs,rp=struct.unpack_from('<IIII',s,8); ch=struct.unpack_from('<I',s,36)[0]
            self.secs.append((nm,va,vs,rp,rs,ch))
    def r2o(self,rva):
        for n,va,vs,rp,rs,ch in self.secs:
            if va<=rva<va+max(vs,rs):
                if rva-va<rs: return rp+rva-va
    def cstr(self,rva):
        o=self.r2o(rva)
        if o is None: return None
        b=self.d[o:o+200].split(b'\0')[0]
        if len(b)>2 and all(32<=c<127 for c in b): return b.decode('latin-1')
    def dis(self,va,count=400):
        o=self.r2o(va-self.base); md=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_64); md.detail=True
        for i,ins in enumerate(md.disasm(self.d[o:o+count*8],va)):
            line=f"{ins.address:016X}: {ins.mnemonic:8} {ins.op_str}"
            for op in ins.operands:
                if op.type==capstone.x86.X86_OP_MEM and op.mem.base==capstone.x86.X86_REG_RIP:
                    tgt=ins.address+ins.size+op.mem.disp
                    s=self.cstr(tgt-self.base)
                    line += f'  ;= 0x{tgt:X}' + (f' "{s[:90]}"' if s else '')
                if op.type==capstone.x86.X86_OP_IMM and ins.mnemonic in ('call','jmp'):
                    tgt=op.imm
                    s=self.cstr(tgt-self.base)
                    if s: line += f'  ;= "{s[:90]}"'
            print(line)

pe=PE(sys.argv[1])
for a in sys.argv[2:]:
    print('='*20,hex(int(a,16)))
    pe.dis(int(a,16), int(sys.argv[0] and 500))
