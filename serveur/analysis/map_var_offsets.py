import re

raw = open(r"E:\Battle Aces (Beta)\work\serveur\analysis\d_vrctor.txt", "rb").read()
try:
    txt = raw.decode("utf-16")
except UnicodeDecodeError:
    txt = raw.decode("utf-8", "replace")
lines = [l.rstrip() for l in txt.splitlines()]

cur = None
off = None
out = []
for l in lines:
    m = re.search(r';= "([^"]+)"', l)
    if m:
        if "mov r8" in l:
            cur = m.group(1)
            off = None
    m2 = re.search(r'lea r8, \[rsi \+ (0x[0-9a-f]+)\]', l)
    if m2:
        off = int(m2.group(1), 16)
    if off is not None and cur and re.search(r'mov qword ptr \[r8\], r', l):
        out.append((off, cur))
        cur = None
        off = None

for o, n in out:
    if "Replay" in n or "Smoke" in n:
        print(hex(o), n)
print("total", len(out))
print("--- autour de 0x280 ---")
for o, n in out:
    if 0x270 <= o <= 0x2b0:
        print(hex(o), n)
