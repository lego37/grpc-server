import struct, re, sys

p = r'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\Simulation.dll'
d = open(p, 'rb').read()
pe = struct.unpack_from('<I', d, 0x3C)[0]
base = struct.unpack_from('<Q', d, pe + 24 + 24)[0]
ns = struct.unpack_from('<H', d, pe + 6)[0]
osz = struct.unpack_from('<H', d, pe + 20)[0]
secs = []
off = pe + 24 + osz
for i in range(ns):
    s = d[off + 40*i:off + 40*(i+1)]
    nm = s[:8].rstrip(b'\0').decode()
    vs, va, rs, rp = struct.unpack_from('<IIII', s, 8)
    secs.append((nm, va, vs, rp, rs))

def rva_of_off(o):
    for nm, va, vs, rp, rs in secs:
        if rp <= o < rp + rs:
            return va + (o - rp)
    return None

def sec_of_off(o):
    for nm, va, vs, rp, rs in secs:
        if rp <= o < rp + rs:
            return nm
    return None

# collect type descriptor names and their real TD rva
tds = {}
for m in re.finditer(rb'\.\?A[VU][ -~]{2,400}', d):
    name = m.group().split(b'\0')[0]
    rva = rva_of_off(m.start())
    if rva is None:
        continue
    tds.setdefault(rva - 0x10, name.decode('latin-1'))

# map td rva -> COL file offset: find dword == td_rva in .rdata/.data
by_td = {}
for td_rva in tds:
    needle = struct.pack('<I', td_rva & 0xFFFFFFFF)
    start = 0
    while True:
        i = d.find(needle, start)
        if i < 0:
            break
        start = i + 1
        if sec_of_off(i) not in ('.rdata', '.data'):
            continue
        col = i - 12
        if sec_of_off(col) not in ('.rdata', '.data'):
            continue
        if struct.unpack_from('<I', d, col)[0] != 1:
            continue
        by_td.setdefault(td_rva, []).append(col)

want = sys.argv[1] if len(sys.argv) > 1 else 'pool_handler'
for td_rva, name in sorted(tds.items()):
    if want not in name:
        continue
    for col in by_td.get(td_rva, []):
        col_va = base + rva_of_off(col)
        vt_va = col_va + 8
        print('COL=%X VT=%X %s' % (col_va, vt_va, name))
