import json, base64, re, collections
JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d = json.load(open(JSON, encoding="utf-8"))["addressMap"]

cands = []
lens = collections.Counter()
for s in d["stringLiterals"]:
    t = s["string"] or ""
    if len(t) % 4 == 0 and re.fullmatch(r"[A-Za-z0-9+/]+={0,2}", t) and 20 <= len(t) <= 200:
        cands.append((int(s["virtualAddress"], 16), t))
        lens[len(t)] += 1
print("longueurs des candidats:", lens.most_common(12))
cands.sort()
sel = [(a, t) for a, t in cands if len(t) == 60]
print("chunks 60 car.:", len(sel), "| total", len(cands))
buf = b"".join(base64.b64decode(t) for _, t in sel)
open(r"E:\Battle Aces (Beta)\work\serveur\analysis\proto_blob.bin", "wb").write(buf)
print("blob:", len(buf), "octets -> analysis\\proto_blob.bin")
print("occurrences '.proto':", len(re.findall(rb"[\x20-\x7e]{4,40}\.proto", buf)))
for m in list(re.finditer(rb"[\x20-\x7e]{4,40}\.proto", buf))[:25]:
    print("   @%7d %s" % (m.start(), m.group(0).decode()))
print("--- 900 premiers octets ---")
print(repr(buf[:900]))
