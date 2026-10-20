"""Resout les references RIP-relatives (chaines, vtables...) dans une plage de
simulation.dll : permet d'identifier une fonction sans symboles.
"""
import struct
import sys

import capstone

DLL = (r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data"
       r"\Plugins\x86_64\simulation.dll")


def load():
    data = open(DLL, "rb").read()
    pe = struct.unpack_from("<I", data, 0x3C)[0]
    nsec = struct.unpack_from("<H", data, pe + 6)[0]
    optsz = struct.unpack_from("<H", data, pe + 20)[0]
    base = struct.unpack_from("<Q", data, pe + 24 + 24)[0]
    secs = []
    off = pe + 24 + optsz
    for i in range(nsec):
        s = data[off + 40 * i: off + 40 * (i + 1)]
        name = s[:8].rstrip(b"\0").decode(errors="replace")
        vsize, vaddr, rawsize, rawptr = struct.unpack_from("<IIII", s, 8)
        secs.append((name, vaddr, vsize, rawptr, rawsize))
    return data, base, secs


def r2o(secs, rva):
    for name, vaddr, vsize, rawptr, rawsize in secs:
        if vaddr <= rva < vaddr + max(vsize, rawsize):
            return rawptr + (rva - vaddr)
    return None


def cstr(data, off, n=90):
    if off is None or off >= len(data):
        return None
    end = data.find(b"\0", off, off + n)
    if end < off:
        return None
    raw = data[off:end]
    if len(raw) < 4:
        return None
    try:
        s = raw.decode("utf-8")
    except UnicodeDecodeError:
        return None
    if not all(32 <= ord(c) < 127 for c in s):
        return None
    return s


def main():
    start = int(sys.argv[1], 0)
    size = int(sys.argv[2], 0) if len(sys.argv) > 2 else 0x800
    data, base, secs = load()
    o = r2o(secs, start)
    md = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_64)
    seen = set()
    for ins in md.disasm(data[o:o + size], base + start):
        op = ins.op_str
        if "rip +" not in op:
            continue
        try:
            disp = ins.operands[-1].mem.disp
        except Exception:
            continue
        nxt = ins.address + ins.size
        tgt = (nxt + disp) & 0xFFFFFFFFFFFFFFFF
        rva = tgt - base
        if rva < 0:
            continue
        off = r2o(secs, rva)
        if off is None:
            continue
        s = cstr(data, off)
        if s and (s, rva) not in seen:
            seen.add((s, rva))
            print("0x%X  -> 0x%X  %r" % (ins.address, rva, s))


if __name__ == "__main__":
    main()
