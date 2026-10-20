# Genere une liste de hooks pour le traceur ASM (mode "ratissage" sans Stalker).
#
#   python analysis/make_asm_hooks.py --type Unit --type UnitManager --max 150
#   python analysis/make_asm_hooks.py --match "Replay|ReplayFile" --max 60
#   python analysis/make_asm_hooks.py --type AccountService --out frontemu/asm_hooks_auto.json
#
# Pourquoi : le Stalker (sommaire de tous les appels) fait planter le jeu
# (exception single-step). La facon sure d'obtenir une vue large est d'attacher
# N hooks Interceptor aux methodes du/des types qui nous interessent. Chaque
# methode instrumentee produit une ligne ASM horodatee a la ms.
#
# Lit analysis/names_index.tsv (cf. build_names_index.py). 414k methodes.
#
# Options :
#   --type T      garder les methodes dont le TYPE est exactement T (repetable)
#   --match R     garder les noms complets qui matchent la regex R (repetable)
#   --exclude R   retirer les noms qui matchent R (defaut : lambdas/compilateur)
#   --max N       nombre maximum de hooks (defaut 200)
#   --accessors   garder get_/set_ (par defaut ecartes : bruit)
#   --ret R       type de retour a journaliser (defaut int ; "none" = rien)
#   --out F       fichier JSON (defaut frontemu/asm_hooks_auto.json)
import argparse
import json
import os
import re
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
INDEX = os.path.join(ICI, "names_index.tsv")
DEFAUT_SORTIE = os.path.join(os.path.dirname(ICI), "frontemu", "asm_hooks_auto.json")
BASE = 0x180000000
BRUIT = r"[<>]|__c|__F|b__"


def lit_index():
    with open(INDEX, encoding="utf-8") as f:
        for ligne in f:
            p = ligne.rstrip("\n").split("\t")
            if len(p) < 2:
                continue
            yield p[0], p[1], (p[2] if len(p) > 2 else "")


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--type", action="append", default=[])
    ap.add_argument("--match", action="append", default=[])
    ap.add_argument("--exclude", action="append", default=[])
    ap.add_argument("--max", type=int, default=200)
    ap.add_argument("--accessors", action="store_true")
    ap.add_argument("--ret", default="int")
    ap.add_argument("--out", default=DEFAUT_SORTIE)
    a = ap.parse_args()

    if not (a.type or a.match):
        sys.exit("donne au moins --type ou --match")

    types = set(a.type)
    matchs = [re.compile(m, re.I) for m in a.match]
    exclus = [re.compile(x) for x in a.exclude] or [re.compile(BRUIT)]

    gardes = []
    vus = set()
    for rva, nom, sig in lit_index():
        if "." not in nom:
            continue
        typ, _, meth = nom.partition(".")
        ok = (typ in types) if types else False
        if not ok and matchs:
            ok = any(m.search(nom) for m in matchs)
        if not ok:
            continue
        if any(x.search(nom) for x in exclus):
            continue
        if not a.accessors and (meth.startswith("get_") or meth.startswith("set_")):
            continue
        if rva in vus:
            continue
        vus.add(rva)
        gardes.append((nom, rva, sig))

    if not gardes:
        sys.exit("aucune methode ne correspond")
    gardes.sort()
    total = len(gardes)
    gardes = gardes[: a.max]

    hooks = []
    for nom, rva, sig in gardes:
        hooks.append({
            "va": "0x%X" % (BASE + int(rva, 16)),
            "name": nom,
            "ret": a.ret,
            "args": 2,
        })

    doc = {
        "_comment": [
            "Genere par analysis/make_asm_hooks.py (%d methodes correspondent, %d gardees)."
            % (total, len(hooks)),
            "Mode HOOKS du traceur ASM (pas de Stalker : il fait planter le jeu).",
            "Chaque entree = une ligne ASM horodatee a la ms a chaque appel.",
        ],
        "hooks": hooks,
        "stalker": False,
    }
    with open(a.out, "w", encoding="utf-8", newline="\n") as f:
        json.dump(doc, f, indent=1, ensure_ascii=False)
        f.write("\n")
    print("%d methodes correspondent, %d hooks -> %s"
          % (total, len(hooks), a.out))
    for h in hooks[:20]:
        print("  %s  %s" % (h["va"], h["name"]))
    if len(hooks) > 20:
        print("  ... (%d de plus)" % (len(hooks) - 20))


if __name__ == "__main__":
    main()
