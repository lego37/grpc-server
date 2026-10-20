import glob, os, zlib, sys

def rdvarint(b, i):
    s, r = 0, 0
    while True:
        x = b[i]; i += 1
        r |= (x & 0x7f) << s
        if not x & 0x80: return r, i
        s += 7

def walk(b, depth=0, path="", maxdepth=3, out=None):
    i = 0
    while i < len(b):
        try:
            key, i = rdvarint(b, i)
            f, wt = key >> 3, key & 7
            if wt == 0:
                v, i = rdvarint(b, i)
                out.append("  "*depth + f"#{path}{f} varint {v}")
            elif wt == 2:
                ln, i = rdvarint(b, i)
                sub = b[i:i+ln]; i += ln
                printable = all(32 <= c < 127 for c in sub) and 0 < len(sub) <= 80
                note = f' str={sub.decode()!r}' if printable else ""
                out.append("  "*depth + f"#{path}{f} bytes[{ln}]{note}")
                if depth < maxdepth and not printable:
                    walk(sub, depth+1, f"{path}{f}.", maxdepth, out)
            elif wt == 5:
                out.append("  "*depth + f"#{path}{f} fixed32"); i += 4
            elif wt == 1:
                out.append("  "*depth + f"#{path}{f} fixed64"); i += 8
            else:
                out.append("  "*depth + f"#{path}{f} wiretype {wt} (stop)"); return
        except Exception as e:
            out.append("  "*depth + f"<fin {type(e).__name__}>")
            return

r = os.path.expandvars(r"%USERPROFILE%\AppData\LocalLow\Uncapped Games\Battle Aces\AutoSaveReplays")
f = min(glob.glob(os.path.join(r, "*.rep")), key=os.path.getsize)
raw = zlib.decompress(open(f, "rb").read(), -15)
print("replay:", os.path.basename(f))
print("apres inflate:", len(raw), "octets")
print("premiers 64 octets du protobuf:", raw[:64].hex(" "))
out = []
walk(raw, maxdepth=2, out=out)
print("\n".join(out[:70]))
print("...")
print("nb de champs top-level listes:", len(out))
