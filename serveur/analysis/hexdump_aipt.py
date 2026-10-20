import struct
d = open(r"E:\Battle Aces (Beta)\work\serveur\analysis\AIProfileTable.raw","rb").read()
print("len", len(d))
def hexdump(start, end):
    for off in range(start, end, 16):
        chunk = d[off:off+16]
        hx = " ".join("%02x" % b for b in chunk)
        asc = "".join(chr(b) if 32 <= b < 127 else "." for b in chunk)
        print("%04x  %-47s  %s" % (off, hx, asc))
hexdump(0, 0x200)
