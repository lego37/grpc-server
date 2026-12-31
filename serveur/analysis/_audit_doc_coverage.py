"""Mesure la couverture documentaire des assemblies de jeu.

Parcourt ``work/DiffableCs`` (dossiers ``RGame*`` et ``Assembly-CSharp*``),
extrait le namespace et les types declares de chaque fichier ``.cs``, puis
compte, pour chaque namespace, combien de noms de types apparaissent au moins
une fois dans ``work/Documentation`` **hors ``LEDGER/``** (le LEDGER cite des
types sans les documenter : l'inclure rendrait la mesure instable et
auto-realisatrice).

Cette mesure est un **majorant** de la couverture : un type seulement cite
dans un tableau est compte comme « mentionne », pas comme documente.
Elle sert a prioriser, pas a certifier.

Usage :
    python -u _audit_doc_coverage.py
    python -u _audit_doc_coverage.py --top 60
    python -u _audit_doc_coverage.py --missing Uncapped.Signals
    python -u _audit_doc_coverage.py --missing Uncapped.Systems --limit 200

Sortie : tableau ``files types inDoc %`` puis, avec ``--missing``, la liste des
types du namespace absent de la documentation.
"""
import argparse
import collections
import os
import re

ANALYSIS = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(ANALYSIS))
DIFFABLE = os.path.join(REPO, "DiffableCs")
DOCS = os.path.join(REPO, "Documentation")

RX_NS = re.compile(r"^\s*namespace\s+([A-Za-z0-9_.`]+)", re.M)
RX_TYPE = re.compile(
    r"^\s*(?:public|internal|private|protected)?\s*"
    r"(?:static\s+|sealed\s+|abstract\s+|partial\s+|readonly\s+|ref\s+)*"
    r"(class|struct|interface|enum)\s+([A-Za-z0-9_`]+)", re.M)


def game_dirs():
    return [d for d in os.listdir(DIFFABLE)
            if d.startswith("RGame") or d.startswith("Assembly-CSharp")]


def doc_corpus():
    chunks = []
    for dirpath, dirnames, filenames in os.walk(DOCS):
        dirnames[:] = [d for d in dirnames if d != ".git"]
        for name in filenames:
            if not name.endswith(".md"):
                continue
            path = os.path.join(dirpath, name)
            rel = os.path.relpath(path, DOCS).replace("\\", "/")
            # La feuille de route cite les types qu'elle doit faire documenter :
            # l'inclure rendrait la mesure auto-realisante.
            # Le LEDGER est de la meta-documentation (journal, registre) : il
            # cite des types sans les documenter, et la feuille de route cite
            # ceux qu'elle doit faire documenter. L'exclure rend la mesure
            # stable et non auto-realisatrice.
            if rel.startswith("LEDGER/"):
                continue
            chunks.append(open(path, encoding="utf-8", errors="replace").read())
    return "\n".join(chunks)


def scan():
    """Retourne {namespace: {'files': int, 'types': [(kind, name, path)]}}."""
    out = collections.defaultdict(lambda: {"files": 0, "types": []})
    for directory in game_dirs():
        root = os.path.join(DIFFABLE, directory)
        for dirpath, _dirnames, filenames in os.walk(root):
            for name in filenames:
                if not name.endswith(".cs"):
                    continue
                path = os.path.join(dirpath, name)
                text = open(path, encoding="utf-8-sig", errors="replace").read()
                match = RX_NS.search(text)
                ns = match.group(1) if match else "(global)"
                out[ns]["files"] += 1
                for tm in RX_TYPE.finditer(text):
                    out[ns]["types"].append(
                        (tm.group(1), tm.group(2), os.path.relpath(path, DIFFABLE)))
    return out


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--top", type=int, default=45)
    parser.add_argument("--missing", default=None)
    parser.add_argument("--limit", type=int, default=0)
    args = parser.parse_args()

    corpus = doc_corpus()
    data = scan()

    if args.missing:
        if args.missing not in data:
            raise SystemExit("namespace inconnu: %s" % args.missing)
        types = sorted(data[args.missing]["types"], key=lambda x: x[2])
        missing = [t for t in types if t[1] not in corpus]
        print("%s : %d types, %d absents de la documentation"
              % (args.missing, len(types), len(missing)))
        for kind, name, path in (missing[:args.limit] if args.limit else missing):
            print("  %-8s %-46s %s" % (kind, name, path))
        return

    rows = []
    for ns, st in data.items():
        total = len(st["types"])
        mentioned = sum(1 for _k, n, _p in st["types"] if n in corpus)
        rows.append((total, mentioned, st["files"], ns))
    rows.sort(reverse=True)

    print("%-52s %6s %6s %6s %6s" % ("namespace", "files", "types", "inDoc", "%"))
    shown = rows[:args.top]
    for total, mentioned, files, ns in shown:
        pct = 100.0 * mentioned / total if total else 0.0
        print("%-52s %6d %6d %6d %5.0f%%" % (ns, files, total, mentioned, pct))

    grand_t = sum(r[0] for r in rows)
    grand_m = sum(r[1] for r in rows)
    print("\n%d namespaces de jeu, %d types, %d mentionnes (%.0f%%)"
          % (len(rows), grand_t, grand_m, 100.0 * grand_m / grand_t))


if __name__ == "__main__":
    main()