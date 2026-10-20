"""Compare deux GameData servis par FrontEmu (dumps de `gamedata_dumps/`).

But : tester l'hypothese « quelque chose est initialise trop tard cote serveur,
et ne prend effet qu'a la partie suivante » (1re partie d'une session = QG
jamais pose, 2e = pose immediate). On compare le GameData de la 1re partie a
celui de la 2e : si les deux sont identiques, la cause n'est pas la-dedans.

Usage :
    python analysis\\diff_gamedata.py <a.json|a.pb> <b.json|b.pb> [--max 40]
                                      [--ignore rng_seed_value,...]

Sortie : chemins ajoutes / retires / modifies, avec valeurs tronquees. Les
listes sont comparees element par element (index dans le chemin), donc un
`initial_actions[3].actions[0]` different saute aux yeux.
"""
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, os.path.join(os.path.dirname(os.path.dirname(
    os.path.abspath(__file__))), "frontemu"))


def charger(chemin):
    """Charge un dump : JSON tel quel, .pb via le protobuf GameData du serveur."""
    if chemin.lower().endswith(".json"):
        with open(chemin, encoding="utf-8") as f:
            return json.load(f)
    import game_pb                       # module genere (frontemu/proto)
    from google.protobuf.json_format import MessageToDict
    gd = game_pb.GameData()
    with open(chemin, "rb") as f:
        gd.ParseFromString(f.read())
    return MessageToDict(gd)


def aplatir(obj, prefixe="", out=None):
    """dict { chemin: valeur scalaire } ; les listes gardent leur index."""
    if out is None:
        out = {}
    if isinstance(obj, dict):
        if not obj:
            out[prefixe] = {}
        for k in sorted(obj):
            aplatir(obj[k], "%s.%s" % (prefixe, k) if prefixe else k, out)
    elif isinstance(obj, list):
        if not obj:
            out[prefixe] = []
        for i, v in enumerate(obj):
            aplatir(v, "%s[%d]" % (prefixe, i), out)
    else:
        out[prefixe] = obj
    return out


def court(v, n=90):
    s = json.dumps(v, ensure_ascii=False) if not isinstance(v, str) else v
    return s if len(s) <= n else s[:n] + "…"


def main(argv):
    args = [a for a in argv[1:] if not a.startswith("--")]
    if len(args) < 2:
        print(__doc__)
        return 2
    maxi = 40
    ignore = set()
    for a in argv[1:]:
        if a.startswith("--max"):
            maxi = int(a.split("=", 1)[1]) if "=" in a else maxi
        if a.startswith("--ignore"):
            ignore |= {x for x in a.split("=", 1)[1].split(",") if x}

    a = aplatir(charger(args[0]))
    b = aplatir(charger(args[1]))
    print("A : %s (%d feuilles)" % (os.path.basename(args[0]), len(a)))
    print("B : %s (%d feuilles)" % (os.path.basename(args[1]), len(b)))

    def ignore_ok(chemin):
        return any(m in chemin for m in ignore) if ignore else False

    seulement_a = [k for k in a if k not in b and not ignore_ok(k)]
    seulement_b = [k for k in b if k not in a and not ignore_ok(k)]
    changes = [(k, a[k], b[k]) for k in a
               if k in b and a[k] != b[k] and not ignore_ok(k)]

    print("\najoutes dans B : %d" % len(seulement_b))
    for k in seulement_b[:maxi]:
        print("   + %s = %s" % (k, court(b[k])))
    print("\nretires (dans A seulement) : %d" % len(seulement_a))
    for k in seulement_a[:maxi]:
        print("   - %s = %s" % (k, court(a[k])))
    print("\nvaleurs differentes : %d" % len(changes))
    for k, va, vb in changes[:maxi]:
        print("   ~ %s\n       A: %s\n       B: %s" % (k, court(va), court(vb)))
    if len(changes) > maxi:
        print("   … %d autres (--max pour en voir plus)" % (len(changes) - maxi))
    total = len(seulement_a) + len(seulement_b) + len(changes)
    print("\n%s" % ("GAMEDATA IDENTIQUE (hors champs ignores)"
                    if total == 0 else
                    "TOTAL : %d difference(s)" % total))
    return 0 if total == 0 else 1


if __name__ == "__main__":
    sys.exit(main(sys.argv))
