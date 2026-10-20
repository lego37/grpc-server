"""Identifie ce qu'il y a autour d'une RVA dans simulation.dll :
exports les plus proches, chaine de build (PDB), et chaines ASCII proches.
"""
import struct
import sys

DLL = (r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data"
       r"\Plugins\x86_64\simulation.dll")


def sections(data):
    pe = struct.unpack_from("<I", data, 0x3C)[0]
    nsec = struct.unpack_from("<H", data, pe + 6)[0]
    optsz = struct.unpack_from("<H", data, pe + 20)[0]
    base = struct.unpack_from("<Q", data, pe + 24 + 24)[0]
    out = []
    off = pe + 24 + optsz
    for i in range(nsec):
        s = data[off + 40 * i: off + 40 * (i + 1)]
        name = s[:8].rstrip(b"\0").decode(errors="replace")
        vsize, vaddr, rawsize, rawptr = struct.unpack_from("<IIII", s, 8)
        out.append((name, vaddr, vsize, rawptr, rawsize))
    return pe, base, out


def exports(data, pe, secs):
    magic = struct.unpack_from("<H", data, pe + 24)[0]
    dd = pe + 24 + (112 if magic == 0x20B else 96)
    erva, esz = struct.unpack_from("<II", data, dd + 0)
    if erva == 0:
        return []
    off = None
    for name, vaddr, vsize, rawptr, rawsize in secs:
        if vaddr <= erva < vaddr + max(vsize, rawsize):
            off = rawptr + (erva - vaddr)
            break
    if off is None:
        return []
    nfun, nnam = struct.unpack_from("<II", data, off + 20)
    aof, aon, aoo = struct.unpack_from("<III", data, off + 28)
    out = []
    for i in range(nnam):
        o = None
        for name, vaddr, vsize, rawptr, rawsize in secs:
            r = aon + 4 * i
            if vaddr <= r < vaddr + max(vsize, rawsize):
                o = rawptr + (r - vaddr)
                break
        if o is None:
            continue
        nrva = struct.unpack_from("<I", data, o)[0]
        no = None
        for name, vaddr, vsize, rawptr, rawsize in secs:
            if vaddr <= nrva < vaddr + max(vsize, rawsize):
                no = rawptr + (nrva - vaddr)
                break
        if no is None:
            continue
        end = data.index(b"\0", no)
        nm = data[no:end].decode(errors="replace")
        oi = None
        for name, vaddr, vsize, rawptr, rawsize in secs:
            r = aoo + 4 * i
            if vaddr <= r < vaddr + max(vsize, rawsize):
                oi = rawptr + (r - vaddr)
                break
        frva = struct.unpack_from("<I", data, oi)[0] if oi is not None else 0
        out.append((frva, nm))
    return out


def main():
    rva = int(sys.argv[1], 16) if len(sys.argv) > 1 and sys.argv[1].startswith("0x") \
        else int(sys.argv[1]) if len(sys.argv) > 1 else 0x9A203
    data = open(DLL, "rb").read()
    pe, base, secs = sections(data)
    ex = exports(data, pe, secs)
    print("base=0x%X  exports=%d" % (base, len(ex)))
    before = [e for e in ex if e[0] <= rva]
    after = [e for e in ex if e[0] > rva]
    before.sort()
    after.sort()
    for f, n in before[-8:]:
        print("  0x%06X  %s   (-0x%X)" % (f, n, rva - f))
    print("  >>> 0x%06X  <<<" % rva)
    for f, n in after[:8]:
        print("  0x%06X  %s   (+0x%X)" % (f, n, f - rva))
    pdb = data.find(b"RSDS")
    if pdb > 0:
        print("\nPDB:", data[pdb + 24:pdb + 24 + 120].split(b"\0")[0].decode(errors="replace"))


if __name__ == "__main__":
    main()
