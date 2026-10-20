import json, base64, re, collections
JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d = json.load(open(JSON, encoding="utf-8"))["addressMap"]

cands = []
for s in d["stringLiterals"]:
    t = s["string"] or ""
    if len(t) % 4 == 0 and re.fullmatch(r"[A-Za-z0-9+/]+={0,2}", t) and 8 <= len(t) <= 200:
        cands.append((int(s["virtualAddress"], 16), t))
cands.sort()
print("candidats:", len(cands))
buf = b"".join(base64.b64decode(t) for _, t in cands)
open(r"E:\Battle Aces (Beta)\work\serveur\analysis\proto_blob_all.bin", "wb").write(buf)
print("blob total:", len(buf))

names = [m.group(0).decode() for m in re.finditer(rb"[A-Za-z0-9_/.\-]{4,48}\.proto", buf)]
print("noms .proto trouves:", len(names))
ok = [n for n in names if re.fullmatch(r"[a-z0-9_]+(_pb)?\.proto", n)]
print("noms plausibles (non tronques):", len(ok), "/", len(names))
print("exemples:", sorted(set(names))[:30])
print()
print("--- 700 premiers octets ---")
print(repr(buf[:700]))
