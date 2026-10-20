"""Desassemble une plage de simulation.dll (ou tout PE) a partir d'une RVA.

Usage : python dis_sim.py 0x9a203 [taille_octets] [fichier.dll]
       python dis_sim.py --func 0x9a203   (remonte jusqu'a l'entete de fonction)
"""
import struct
import sys

import capstone

DLL = (r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data"
       r"\Plugins\x86_64\simulation.dll")


def load(path):
    data = open(path, "rb").read()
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


def rva2off(secs, rva):
    for name, vaddr, vsize, rawptr, rawsize in secs:
        if vaddr <= rva < vaddr + max(vsize, rawsize):
            return rawptr + (rva - vaddr), name
    raise SystemExit("RVA 0x%x hors sections" % rva)


def main():
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    func = "--func" in sys.argv
    rva = int(args[0], 16) if args[0].startswith("0x") else int(args[0])
    size = int(args[1], 16) if len(args) > 1 else 0x180
    path = args[2] if len(args) > 2 else DLL
    data, base, secs = load(path)
    off, secname = rva2off(secs, rva)
    print("base=0x%X section=%s rva=0x%X va=0x%X off=0x%X"
          % (base, secname, rva, base + rva, off))
    start_rva = rva
    start_off = off
    if func:
        # remonte jusqu'a une sequence d'entree de fonction plausible
        best = rva
        for back in range(0, 0x400, 1):
            r = rva - back
            try:
                o, _ = rva2off(secs, r)
            except SystemExit:
                break
            if data[o:o + 1] in (b"\xcc", b"\xc3") and back > 8:
                best = r + 1
                break
        start_rva = best
        start_off, _ = rva2off(secs, best)
        size = (rva - best) + size
    md = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_64)
    md.detail = True
    code = data[start_off:start_off + size]
    for ins in md.disasm(code, base + start_rva):
        mark = "  <<<<< ICI" if ins.address == base + rva else ""
        print("0x%X: %-24s %s%s" % (ins.address, ins.bytes.hex(), ins.mnemonic + " " + ins.op_str, mark))


if __name__ == "__main__":
    main()
