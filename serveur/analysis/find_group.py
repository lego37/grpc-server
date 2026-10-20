# Liste les methodes d'un type donne, sans charger les 298 Mo de il2cpp.json.
#   python find_group.py SimPlayerHandle
#   python find_group.py "RGame.dll/Uncapped/SimPlayersBuffer"
# Grep lineaire sur le JSON prettifie : chaque methode tient sur 7 lignes, on
# garde un petit tampon et on filtre sur la ligne "group".
import sys

JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"

pat = sys.argv[1] if len(sys.argv) > 1 else ""
want_addr = [a.lower().replace("0x", "") for a in sys.argv[2:]]

buf = []
out = []
with open(JSON, encoding="utf-8") as f:
    for line in f:
        s = line.strip()
        buf.append(s)
        if len(buf) > 9:
            buf.pop(0)
        if s.startswith('"group":'):
            grp = s.split(":", 1)[1].strip().strip(",").strip('"')
            grp = grp.replace("\\u002B", "+")
            if pat.lower() in grp.lower():
                d = {}
                for b in buf:
                    if ":" in b and b.startswith('"'):
                        k, v = b.split(":", 1)
                        d[k.strip('"')] = v.strip().rstrip(",").strip('"')
                out.append(d)

for d in out:
    print("%s | %-70s | %s" % (d.get("virtualAddress", "?"),
                               d.get("dotNetSignature", "?"),
                               d.get("group", "?")))
print("--- %d methode(s) pour '%s'" % (len(out), pat))
