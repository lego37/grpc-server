import json
import sys

P = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
keys = {}
n = 0
sample = None
for line in open(P, encoding="utf-8"):
    s = line.strip()
    if s.startswith('"') and '":' in s:
        k = s.split('":', 1)[0][1:]
        keys[k] = keys.get(k, 0) + 1
    n += 1
    if n > 3000000:
        break
print("lines", n)
for k, v in sorted(keys.items(), key=lambda kv: -kv[1])[:40]:
    print("%8d  %s" % (v, k))
