import glob, os, zlib, bz2, lzma, gzip, math, collections
r = os.path.expandvars(r"%USERPROFILE%\AppData\LocalLow\Uncapped Games\Battle Aces\AutoSaveReplays")
f = min(glob.glob(os.path.join(r, "*.rep")), key=os.path.getsize)
data = open(f, "rb").read()
print("fichier:", os.path.basename(f), len(data), "octets")
s = data[:4096]
c = collections.Counter(s)
H = -sum(v/len(s)*math.log2(v/len(s)) for v in c.values())
print("entropie (4096 premiers octets): %.2f bits/octet" % H)

def try_(name, fn, buf=data):
    try:
        out = fn(buf)
        print(f"  [OK ] {name}: {len(out)} octets -> {out[:48]!r}")
    except Exception as e:
        print(f"  [non] {name}: {type(e).__name__}")

print("tests de decompression (offset 0):")
try_("gzip", gzip.decompress)
try_("zlib", zlib.decompress)
try_("raw deflate", lambda d: zlib.decompress(d, -15))
try_("lzma FORMAT_ALONE", lambda d: lzma.decompress(d, format=lzma.FORMAT_ALONE))
try_("lzma RAW lzma1 1Mo", lambda d: lzma.decompress(d, format=lzma.FORMAT_RAW, filters=[{"id": lzma.FILTER_LZMA1, "dict_size": 1 << 20}]))
try_("bz2", bz2.decompress)
try:
    import brotli
    try_("brotli", brotli.decompress)
except ImportError:
    print("  [-- ] brotli: module python absent")

print("balayage d'offsets:")
for off in (4,8,12,16,32,64,128,256):
    for name, fn in (("raw-deflate", lambda d: zlib.decompress(d, -15)),
                     ("gzip", gzip.decompress),
                     ("lzma-alone", lambda d: lzma.decompress(d, format=lzma.FORMAT_ALONE))):
        try:
            out = fn(data[off:])
            print(f"  [OK ] offset {off} {name}: {len(out)} -> {out[:60]!r}")
        except Exception:
            pass
