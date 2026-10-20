import struct
d = open(r"E:\Battle Aces (Beta)\work\serveur\analysis\UnitTable.asset.raw","rb").read()
for off in range(0, 0x120, 16):
    chunk = d[off:off+16]
    hx = " ".join("%02x" % b for b in chunk)
    asc = "".join(chr(b) if 32 <= b < 127 else "." for b in chunk)
    print("%04x  %-47s  %s" % (off, hx, asc))
