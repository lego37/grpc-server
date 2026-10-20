# Retrouve la methode il2cpp correspondant a une adresse (ou l'inverse).
#   python find_addr.py 0x183BD60F0
#   python find_addr.py 183BD60F0
# Scan lineaire du JSON prettifie : la methode tient sur 7-9 lignes.
import sys

JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"


def norm(a):
    a = a.strip().lower().replace("0x", "")
    return a.zfill(16)


def main():
    want = norm(sys.argv[1])
    buf = []
    found = 0
    with open(JSON, encoding="utf-8") as f:
        for line in f:
            s = line.strip()
            buf.append(s)
            if len(buf) > 9:
                buf.pop(0)
            if not s.startswith('"group":'):
                continue
            d = {}
            for b in buf:
                if b.startswith('"') and ":" in b:
                    k, v = b.split(":", 1)
                    d[k.strip('"')] = v.strip().rstrip(",").strip('"')
            va = d.get("virtualAddress", "")
            if norm(va) == want:
                found += 1
                print("%s\n  nom      : %s\n  signature: %s\n  groupe   : %s" % (
                    va, d.get("name", "?"), d.get("signature", "?"),
                    d.get("group", "?").replace("\\u002B", "+")))
    if not found:
        print("aucune methode a l'adresse %s" % sys.argv[1])


main()
