# -*- coding: utf-8 -*-
"""LOT-28 : audit de completude des domaines de Documentation/ vs le contrat.

Pour chaque dossier de domaine, verifie la presence (au moins une occurrence
dans le dossier, hors LEDGER) des themes du contrat LEDGER/00 :
  identite/sources, role, cartographie, flux, dependances, points d'entree,
  contraintes, exemples techniques, recettes, preuves/etat.
Verifie aussi `services/README.md` et `fonctions/README.md` quand le domaine
en declare (fichiers de service/fonction).

Sortie : TSV `domaine<TAB>theme<TAB>OK/--<TAB>detail`.
"""
import os
import re
import sys

DOC = r"E:\Battle Aces (Beta)\work\Documentation"
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)),
                   "_lot28_audit.tsv")

# themes : (cle, regex)
THEMES = [
    ("identite", r"\*\*Identit|Sources|\bBuild Version\b|\bSHA-?256|build\s*#?\d"),
    ("role", r"R[o\u00f4]le|fronti[e\u00e8]re|Ce que .* poss[e\u00e8]de"),
    ("cartographie", r"[Cc]artographie|Cartographie de la stack"),
    ("flux", r"[Ff]lux d.ex[e\u00e9]cution|[Ff]lux\b"),
    ("dependances", r"[Dd][e\u00e9]pendances?\b|D[e\u00e9]pend de"),
    ("points_entree", r"[Pp]oints? d.entr[e\u00e9]e|Points d'entr[e\u00e9]e|o[u\u00f9] intervenir"),
    ("contraintes", r"[Cc]ontraintes?\b|Contraintes"),
    ("exemples", r"[Ee]xemples? techniques?|```(csharp|cs|hlsl|protobuf|text)?"),
    ("recettes", r"[Rr]ecettes?|Proc[e\u00e9]dure reproductible|[Pp]as [a\u00e0] pas"),
    ("preuves", r"[Pp]reuves?|Niveau\s*:|[Pp]rouv[e\u00e9]"),
]

# dossiers de domaine (les 23 lots + domaines transverses hors LEDGER/stack)
EXCLUDE = ("LEDGER", "_archive", "archive")


def theme_hits(docs):
    found = {k: [] for k, _ in THEMES}
    for path, text in docs:
        for key, pat in THEMES:
            if re.search(pat, text, re.IGNORECASE) and len(found[key]) < 3:
                found[key].append(os.path.basename(path))
    return found


def main():
    rows = []
    domains = []
    for name in sorted(os.listdir(DOC)):
        p = os.path.join(DOC, name)
        if not os.path.isdir(p) or name in EXCLUDE:
            continue
        docs = []
        for dp, _dn, fn in os.walk(p):
            if "_archive" in dp:
                continue
            for f in fn:
                if f == "05_audit_inference.md":
                    continue
                if f.endswith(".md"):
                    fp = os.path.join(dp, f)
                    try:
                        docs.append((fp, open(fp, encoding="utf-8").read()))
                    except OSError:
                        pass
        if not docs:
            continue
        domains.append(name)
        hits = theme_hits(docs)
        for key, _pat in THEMES:
            ok = bool(hits[key])
            rows.append((name, key, "OK" if ok else "--",
                         ",".join(hits[key])))
        # sous-dossiers services / fonctions
        for sub in ("services", "fonctions"):
            rp = os.path.join(p, sub, "README.md")
            rows.append((name, sub,
                         "OK" if os.path.isfile(rp) else "--",
                         "README.md" if os.path.isfile(rp) else ""))
    with open(OUT, "w", encoding="utf-8", newline="\n") as f:
        for r in rows:
            f.write("%s\t%s\t%s\t%s\n" % r)
    # resume (les sous-dossiers services/fonctions sont informatifs)
    print("# domaines: %d" % len(domains))
    missing = {}
    for d, k, s, det in rows:
        if s == "--" and k in dict(THEMES):
            missing.setdefault(d, []).append(k)
    for d in domains:
        m = missing.get(d, [])
        print("%-28s %s" % (d, ("OK" if not m else "MANQUE " + ",".join(m))))
    print("-> %s" % OUT)


if __name__ == "__main__":
    main()