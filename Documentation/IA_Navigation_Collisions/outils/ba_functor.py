import struct, sys, re
import capstone

GAME = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64"

class PE:
    def __init__(self, path):
        self.d = open(path,'rb').read(); d=self.d
        pe=struct.unpack_from('<I',d,0x3C)[0]; self.pe=pe
        self.base=struct.unpack_from('<Q',d,pe+24+24)[0]
        nsec=struct.unpack_from('<H',d,pe+6)[0]; optsz=struct.unpack_from('<H',d,pe+20)[0]
        self.secs=[]; off=pe+24+optsz
        for i in range(nsec):
            s=d[off+40*i:off+40*(i+1)]
            name=s[:8].rstrip(b'\0').decode()
            vs,va,rs,rp=struct.unpack_from('<IIII',s,8)
            ch=struct.unpack_from('<I',s,36)[0]
            self.secs.append((name,va,vs,rp,rs,ch))
    def r2o(self,rva):
        for n,va,vs,rp,rs,ch in self.secs:
            if va<=rva<va+max(vs,rs):
                if rva-va>=rs: return None
                return rp+(rva-va)
    def o2r(self,off):
        for n,va,vs,rp,rs,ch in self.secs:
            if rp<=off<rp+rs: return va+(off-rp)
    def is_code(self,rva):
        for n,va,vs,rp,rs,ch in self.secs:
            if va<=rva<va+vs and (ch & 0x20000000 or n=='.text'): return True
        return False
    def cstr(self,rva):
        o=self.r2o(rva)
        if o is None: return None
        b=self.d[o:o+200].split(b'\0')[0]
        if len(b)>=2 and all(32<=c<127 for c in b): return b.decode('latin-1')
    def q(self,rva):
        o=self.r2o(rva); return struct.unpack_from('<Q',self.d,o)[0]
    def dword(self,rva):
        o=self.r2o(rva); return struct.unpack_from('<I',self.d,o)[0]

def exports(pe):
    d=pe.d; p=pe.pe
    exp_rva=struct.unpack_from('<I',d,p+24+112)[0]
    eo=pe.r2o(exp_rva); nfun=struct.unpack_from('<I',d,eo+20)[0]
    afun=pe.r2o(struct.unpack_from('<I',d,eo+28)[0]); anames=pe.r2o(struct.unpack_from('<I',d,eo+32)[0])
    out={}
    for i in range(nfun):
        frva=struct.unpack_from('<I',d,afun+4*i)[0]
        noff=struct.unpack_from('<I',d,anames+4*i)[0]
        nm=d[pe.r2o(noff):].split(b'\0')[0].decode()
        out[nm]=frva
    return out

def find_lea_functor(pe, rva, size=0x180):
    o=pe.r2o(rva); code=pe.d[o:o+size]
    md=capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_64)
    last=None
    for ins in md.disasm(code, pe.base+rva):
        if ins.mnemonic=='lea' and 'rip' in ins.op_str and ins.op_str.startswith('rax,'):
            m=re.search(r'\[rip \+ (0x[0-9a-f]+)\]', ins.op_str)
            if m:
                tgt=ins.address+ins.size+int(m.group(1),16)
                last=(tgt, ins.address)
        if ins.mnemonic=='call':
            if last:
                return last
    return None

def dump_obj(pe, va, n=0x60):
    rva=va-pe.base
    print(f"  object va=0x{va:X} rva=0x{rva:X}")
    for i in range(0,n,8):
        q=pe.q(rva+i)
        note=''
        if pe.is_code(q-pe.base):
            note='CODE'
        else:
            s=pe.cstr(q-pe.base)
            if s: note='str: '+s[:80]
        print(f"    +0x{i:02X}: 0x{q:016X} {note}")

def main():
    path=sys.argv[1]; name=sys.argv[2]
    pe=PE(path); ex=exports(pe); rva=ex[name]
    print(f"### {name} va=0x{pe.base+rva:X}")
    lf=find_lea_functor(pe,rva)
    if not lf:
        print('no functor lea found'); return
    tgt,insaddr=lf
    print(f"  functor lea at 0x{insaddr:X} -> 0x{tgt:X}")
    dump_obj(pe,tgt,0x50)
    # first code qword(s): disassemble small
    for i in range(0,0x50,8):
        q=pe.q(tgt-pe.base+i)
        if pe.is_code(q-pe.base):
            print(f"\n  --- code at obj+0x{i:X} = 0x{q:X} ---")
            o=pe.r2o(q-pe.base)
            md=capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_64)
            for j,ins in enumerate(md.disasm(pe.d[o:o+0x80], q)):
                print(f"    {ins.address:016X}: {ins.mnemonic:8} {ins.op_str}")
                if j>24: break
            break

main()
