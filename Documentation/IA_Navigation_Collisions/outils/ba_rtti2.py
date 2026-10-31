import struct, sys, re
import capstone

class PE:
    def __init__(self, path):
        self.d = open(path,'rb').read(); d=self.d
        pe=struct.unpack_from('<I',d,0x3C)[0]; self.pe=pe
        self.base=struct.unpack_from('<Q',d,pe+24+24)[0]
        ns=struct.unpack_from('<H',d,pe+6)[0]; osz=struct.unpack_from('<H',d,pe+20)[0]
        self.secs=[]; off=pe+24+osz
        for i in range(ns):
            s=d[off+40*i:off+40*(i+1)]
            name=s[:8].rstrip(b'\0').decode()
            vs,va,rs,rp=struct.unpack_from('<IIII',s,8)
            self.secs.append((name,va,vs,rp,rs))
    def off(self,rva):
        for n,va,vs,rp,rs in self.secs:
            if va<=rva<va+rs: return rp+rva-va
        return None
    def u32(self,rva): return struct.unpack_from('<I',self.d,self.off(rva))[0]
    def u64(self,rva): return struct.unpack_from('<Q',self.d,self.off(rva))[0]
    def cstr(self,rva):
        o=self.off(rva)
        if o is None: return None
        return self.d[o:o+512].split(b'\0')[0].decode('latin-1')

def rtti_name(pe, col_va):
    try:
        td = pe.u32(col_va-pe.base+12)
        if td == 0: return None
        return pe.cstr(td+0x10)
    except Exception:
        return None

def scan_vtables(pe):
    """Find qwords pointing to RTTI COLs; decode class name."""
    out=[]
    for n,va,vs,rp,rs in pe.secs:
        if n not in ('.rdata','.data'): continue
        for off in range(0, rs-8, 8):
            q=struct.unpack_from('<Q',pe.d,rp+off)[0]
            if pe.base <= q < pe.base+0x500000:
                try:
                    sig=pe.u32(q-pe.base)
                except Exception:
                    continue
                if sig != 1: continue
                nm=rtti_name(pe,q)
                if nm: out.append((va+off, q, nm))
    return out

def find_lea_refs(pe, targets):
    """Disassemble .text and find lea rip-relative references to target VAs."""
    md=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_64); md.detail=True
    text=[s for s in pe.secs if s[0]=='.text'][0]
    n,va,vs,rp,rs=text
    code=pe.d[rp:rp+rs]
    refs={t:[] for t in targets}
    for ins in md.disasm(code, pe.base+va):
        if ins.mnemonic!='lea' or len(ins.operands)<2: continue
        op=ins.operands[1]
        if op.type==capstone.x86.X86_OP_MEM and op.mem.base==capstone.x86.X86_REG_RIP:
            tgt=ins.address+ins.size+op.mem.disp
            if tgt in refs:
                refs[tgt].append(ins.address)
    return refs

if __name__=='__main__':
    pe=PE(sys.argv[1])
    vt=scan_vtables(pe)
    seen={}
    for loc,col,nm in vt:
        seen.setdefault(nm,[]).append(loc)
    pat=re.compile(sys.argv[2] if len(sys.argv)>2 else r'System|PathfindService|MapFrameBuilder|MapRaycaster|ClearanceCollector')
    for nm in sorted(seen):
        if pat.search(nm):
            print(nm)
            for loc in seen[nm]:
                # loc is the qword that points to the RTTI COL, i.e. vtable-8.
                print('    COL-ref 0x%X  => vtable 0x%X' % (loc, loc+8))
