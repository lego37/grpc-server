import struct, sys
p = r'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\Simulation.dll'
d = open(p, 'rb').read()
pe = struct.unpack_from('<I', d, 0x3C)[0]
base = struct.unpack_from('<Q', d, pe + 24 + 24)[0]
ns = struct.unpack_from('<H', d, pe + 6)[0]
osz = struct.unpack_from('<H', d, pe + 20)[0]
secs = []
off = pe + 24 + osz
for i in range(ns):
    s = d[off + 40 * i:off + 40 * (i + 1)]
    nm = s[:8].rstrip(b'\0').decode()
    vs, va, rs, rp = struct.unpack_from('<IIII', s, 8)
    secs.append((nm, va, vs, rp, rs))

def sec(name):
    for n, va, vs, rp, rs in secs:
        if n == name:
            return va, vs, rp, rs

pva, pvs, prp, prs = sec('.pdata')
funcs = []
for i in range(0, prs, 12):
    b, e, u = struct.unpack_from('<III', d, prp + i)
    if b == 0:
        continue
    funcs.append((base + b, base + e))
funcs.sort()
addrs = [int(x, 16) for x in sys.argv[1:]] or [0x1801716A1, 0x180171E62, 0x180172172, 0x18017239D, 0x180173476, 0x18016C880]
for a in addrs:
    hit = None
    for b, e in funcs:
        if b <= a < e:
            hit = (b, e)
            break
    print('%X -> %s' % (a, ('%X..%X (%X)' % (hit[0], hit[1], hit[1]-hit[0])) if hit else 'none'))
