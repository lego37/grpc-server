import re, sys
names = {}
for line in open(r"E:\Battle Aces (Beta)\work\serveur\analysis\names_index.tsv", encoding="utf-8", errors="replace"):
    p = line.rstrip("\n").split("\t")
    if len(p) >= 2:
        names.setdefault(int(p[0], 16), p[1])
path = sys.argv[1]
raw = open(path, "rb").read()
enc = "utf-16" if raw[:2] in (b"\xff\xfe", b"\xfe\xff") else "utf-8"
for line in raw.decode(enc, "replace").splitlines():
    m = re.search(r"call 0x([0-9a-fA-F]+)", line)
    if m:
        va = int(m.group(1), 16)
        rva = va - 0x180000000 if va >= 0x180000000 else va
        print(line.split(":", 1)[0].strip(), hex(rva), names.get(rva, "?"))
