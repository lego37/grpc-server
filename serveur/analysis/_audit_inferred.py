"""Audit : marqueurs d'inference / travail non prouve dans Documentation/.

Exclut LEDGER/ (journal) et les archives. Sort un TSV :
    fichier<TAB>ligne<TAB>marqueur<TAB>extrait

Usage : python -u _audit_inferred.py [--full]
"""
import os
import re
import sys

DOC = r"E:\Battle Aces (Beta)\work\Documentation"
OUT = os.path.join(r"E:\Battle Aces (Beta)\work\serveur\analysis",
                   "_audit_inferred.tsv")

PATTERNS = [
    (r"\binf[ée]r[ée]e?s?\b", "inferred"),
    (r"\bhypoth[èe]se\b", "hypothese"),
    (r"\bà v[ée]rifier\b", "a_verifier"),
    (r"\bTODO\b", "todo"),
    (r"\bFIXME\b", "fixme"),
    (r"\bà documenter\b", "a_documenter"),
    (r"\bnon document[ée]", "non_documente"),
    (r"\bpartiel\b", "partiel"),
    (r"\breconstruction\b", "reconstruction"),
    (r"\bprobablement\b", "probablement"),
    (r"\bsans doute\b", "sans_doute"),
    (r"\bdevrait [êe]tre\b", "devrait_etre"),
]

EXCLUDE = ("LEDGER", "_archive", "archive", "annexes")


def main():
    rows = []
    for dirpath, _dn, fn in os.walk(DOC):
        rel = os.path.relpath(dirpath, DOC)
        if any(x in rel.split(os.sep) for x in EXCLUDE):
            continue
        for f in fn:
            if not f.endswith(".md") or f == "05_audit_inference.md":
                continue
            path = os.path.join(dirpath, f)
            try:
                lines = open(path, encoding="utf-8").read().split("\n")
            except OSError:
                continue
            for i, line in enumerate(lines, 1):
                for pat, label in PATTERNS:
                    if re.search(pat, line, re.IGNORECASE):
                        rows.append((os.path.relpath(path, DOC), i, label,
                                     line.strip()[:160]))
    with open(OUT, "w", encoding="utf-8", newline="\n") as f:
        for r in rows:
            f.write("%s\t%d\t%s\t%s\n" % r)
    counts = {}
    for r in rows:
        counts[r[2]] = counts.get(r[2], 0) + 1
    print("# occurrences:", len(rows))
    for k, v in sorted(counts.items(), key=lambda kv: -kv[1]):
        print("%-16s %d" % (k, v))
    print("->", OUT)


if __name__ == "__main__":
    main()