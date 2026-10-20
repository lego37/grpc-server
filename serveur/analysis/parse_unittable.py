import struct
d = open("UnitTable.asset.raw","rb").read()
o = 0x2C
n = struct.unpack_from("<i", d, o)[0]; o += 4
print("count", n)
rows = []
for i in range(n):
    uid = struct.unpack_from("<i", d, o)[0]; o += 4
    ln = struct.unpack_from("<i", d, o)[0]; o += 4
    name = d[o:o+ln].decode("latin-1"); o += (ln + 3) & ~3
    val = struct.unpack_from("<i", d, o)[0]; o += 4
    h = d[o:o+8].hex(); o += 8
    rows.append((uid, name, val, h))
for r in rows: print("%3d %-24s %6d %s" % r)
print("fin", hex(o), "reste", len(d)-o)
