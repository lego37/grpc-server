"""Genere Documentation/stack/05_audit_inference.md a partir de l'audit.

Classe chaque occurrence de « inféré » (et formes proches) en :
  - methode  : la phrase parle de la methode / des niveaux de preuve, ou c'est
               une legende de tableau (« | **inféré** | ... | ») ;
  - limite   : elle porte sur du natif sans symboles / du bytecode / un backend
               non livre / un stub ;
  - claim    : a traiter (affirmation non prouvee).

Regles :
  - l'identifiant `randomInferencePower` n'est PAS une mention d'inference ;
  - la classification se fait sur la SEULE ligne courante (pas la precedente).

Usage : python -u _audit_inference_doc.py
"""
import os
import re

DOC = r"E:\Battle Aces (Beta)\work\Documentation"
OUT = os.path.join(DOC, "stack", "05_audit_inference.md")
PAT = re.compile(r"inf[ée]r[ée]", re.IGNORECASE)
EXCLUDE = ("LEDGER", "_archive", "archive")
SKIP_FILES = ("05_audit_inference.md",)

# Legendes de niveaux de preuve, regles de methode, identifiants, notes meta.
METHOD = (
    "randominference", "prouv\u00e9 / observ\u00e9", "prouv\u00e9, observ",
    "prouv\u00e9 / observ", "prouv\u00e9 / mesur", "niveau",
    "d\u00e9duit sans", "d\u00e9duction sans", "d\u00e9duit de plusieurs faits",
    "d\u00e9duit d'un ensemble", "d\u00e9duit, marqu", "aucune affirmation",
    "n'est \u00ab inf\u00e9r\u00e9e", "marqu\u00e9e \u00ab inf\u00e9r\u00e9e",
    "aucune affirmation inf\u00e9r\u00e9e", "affirmation inf\u00e9r\u00e9e",
    "affirmation \u00ab inf\u00e9r\u00e9e \u00bb", "marquer **inf\u00e9r\u00e9",
    "marquer **Inf\u00e9r\u00e9", "doit le marquer", "doit \u00eatre marqu\u00e9",
    "doit \u00eatre converti", "**r\u00e8gle**", "r\u00e8gle :", "regle :",
    "note de preuve", "remplacent \u00ab inf\u00e9r\u00e9 \u00bb",
    "autrefois", "ancienne note", "est donc lev\u00e9e", "est donc lev\u00e9",
    "sans inf\u00e9rence", "plus d'inf\u00e9rence", "d\u00e9cod\u00e9 par IL",
    "journal vivant", "tracker", "audit", "les fiches signalent",
    "le mot \u00ab inf\u00e9r\u00e9 \u00bb", "n'appara\u00eet", "aucun point de documentation",
    "prouv\u00e9 / observ\u00e9 / inf\u00e9r\u00e9 / reconstruction",
    # legendes de tableau (cellule definissant le mot « inféré ») :
    "| **inf\u00e9r\u00e9** |", "| **Inf\u00e9r\u00e9** |", "| **inf\u00e9r\u00e9** ",
    "| **Inf\u00e9r\u00e9** ",
    # corrections resolues, titres de section, regles, legendes inline :
    "r\u00e9solu", "~~", "`inf\u00e9r\u00e9` =", "`inf\u00e9r\u00e9s` =",
    "`inf\u00e9r\u00e9es` =", "ce qui reste inf", "r\u00f4le inf\u00e9r\u00e9",
    "chemins inf", "encore inf", "plus des inf", "plus une inf\u00e9rence",
    "une inf\u00e9rence qui devient", "aucun fait marqu", "marquer chaque",
    "points marqu", "marqu\u00e9s \u00ab inf", "prouv\u00e9s ou inf",
    "aucune mention inf", "pas d'inf", "pas d\u2019inf",
)
LIMIT = (
    "limite", "sans symbole", "stub", "bytecode", "non lisible", "natif",
    "dxbc", "non r\u00e9cup\u00e9rable", "stripp", "backend non livr\u00e9",
    "backend retail",
)


def classify(line):
    low = line.lower()
    if any(k in low for k in METHOD):
        return "methode"
    if any(k in low for k in LIMIT):
        return "limite"
    return "claim"


def main():
    rows = []
    for dp, _dn, fn in os.walk(DOC):
        rel = os.path.relpath(dp, DOC)
        if any(x in rel.split(os.sep) for x in EXCLUDE):
            continue
        for f in fn:
            if not f.endswith(".md") or f in SKIP_FILES:
                continue
            p = os.path.join(dp, f)
            try:
                lines = open(p, encoding="utf-8").read().split("\n")
            except OSError:
                continue
            for i, line in enumerate(lines, 1):
                if PAT.search(line):
                    rows.append((os.path.relpath(p, DOC), i, classify(line),
                                 line.strip()[:200]))
    counts = {"claim": 0, "limite": 0, "methode": 0}
    for r in rows:
        counts[r[2]] += 1

    out = ["# 05 \u2014 Audit des mentions \u00ab inf\u00e9r\u00e9 \u00bb", "",
           "**R\u00f4le** : recenser **toutes** les occurrences de \u00ab inf\u00e9r\u00e9 \u00bb "
           "dans `Documentation/` (hors `LEDGER/`) et les classer.", "",
           "G\u00e9n\u00e9r\u00e9 par `serveur/analysis/_audit_inference_doc.py`. "
           "Reg\u00e9n\u00e9rer apr\u00e8s chaque correction.", "",
           "| Classe | Nombre | Sens |",
           "|---|---:|---|",
           "| `claim` | %d | affirmation non prouv\u00e9e \u2014 **\u00e0 traiter** |" % counts["claim"],
           "| `limite` | %d | s\u00e9mantique native/backend non livr\u00e9 : "
           "**limite prouv\u00e9e par \u00e9puisement** (`LEDGER/04` \u00a72, \u00a73.12\u201313) |"
           % counts["limite"],
           "| `methode` | %d | la phrase d\u00e9crit la **m\u00e9thode** (niveaux de preuve) |"
           % counts["methode"], ""]

    for cls, title in (("claim", "1. Affirmations \u00e0 traiter"),
                       ("limite", "2. Limites de m\u00e9thode (prouv\u00e9es par \u00e9puisement)"),
                       ("methode", "3. M\u00e9thode (r\u00e9f\u00e9rence)")):
        out.append("## " + title)
        out.append("")
        sel = [r for r in rows if r[2] == cls]
        if not sel:
            out.append("_aucune_")
            out.append("")
            continue
        out.append("| Fichier | Ligne | Extrait |")
        out.append("|---|---:|---|")
        for path, line, _c, text in sel:
            out.append("| `%s` | %d | %s |" % (
                path.replace("\\", "/"), line,
                text.replace("|", "\\|").replace("[", "&#91;").replace("]", "&#93;")))
        out.append("")

    open(OUT, "w", encoding="utf-8", newline="\n").write("\n".join(out) + "\n")
    print("# claim=%d limite=%d methode=%d -> %s"
          % (counts["claim"], counts["limite"], counts["methode"], OUT))


if __name__ == "__main__":
    main()
