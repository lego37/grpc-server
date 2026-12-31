"""Inventorie les types d'un ou plusieurs namespaces cibles de la feuille de route.

Sert a produire les listes de l'annexe ``LEDGER/09_roadmap_annexes/`` et a
verifier qu'un lot annonce dans la feuille de route correspond bien au code reel.

Usage :
    python -u _audit_roadmap_types.py
    python -u _audit_roadmap_types.py Uncapped.Systems Uncapped.Signals
    python -u _audit_roadmap_types.py Uncapped.ObjectiveFramework --full

Sortie : pour chaque namespace, nombre de fichiers, nombre de types, puis la
liste ``DOC`` (nom present dans la documentation hors ``LEDGER/``) ou ``-``.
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

DEFAULT = [
    "Uncapped.ObjectiveFramework",
    "Uncapped.Systems",
    "Uncapped.Systems.Settings",
    "Uncapped.Collections",
    "Uncapped.Collections.ComponentBuffers",
    "Uncapped.Signals",
    "Uncapped.AI",
    "Uncapped.FogOfWar",
    "Uncapped.UI.Signals",
    "Uncapped.UI.DragAndDrop",
    "Uncapped.Utils",
    "Uncapped.Lifecycle",
    "Uncapped.Extensions",
]


def doc_corpus():
    chunks = []
    for dirpath, dirnames, filenames in os.walk(DOCS):
        dirnames[:] = [d for d in dirnames if d != ".git"]
        for name in filenames:
            if not name.endswith(".md"):
                continue
            path = os.path.join(dirpath, name)
            rel = os.path.relpath(path, DOCS).replace("\\", "/")
            # Exclure la feuille de route : elle cite les types a documenter.
            # Le LEDGER est de la meta-documentation (journal, registre) : il
            # cite des types sans les documenter, et la feuille de route cite
            # ceux qu'elle doit faire documenter. L'exclure rend la mesure
            # stable et non auto-realisatrice.
            if rel.startswith("LEDGER/"):
                continue
            chunks.append(open(path, encoding="utf-8", errors="replace").read())
    return "\n".join(chunks)


def scan(targets):
    by_ns = collections.defaultdict(list)
    files = collections.Counter()
    for directory in os.listdir(DIFFABLE):
        if not (directory.startswith("RGame") or directory.startswith("Assembly-CSharp")):
            continue
        root = os.path.join(DIFFABLE, directory)
        for dirpath, _dn, filenames in os.walk(root):
            for name in filenames:
                if not name.endswith(".cs"):
                    continue
                path = os.path.join(dirpath, name)
                text = open(path, encoding="utf-8-sig", errors="replace").read()
                match = RX_NS.search(text)
                ns = match.group(1) if match else "(global)"
                if ns not in targets:
                    continue
                files[ns] += 1
                for tm in RX_TYPE.finditer(text):
                    by_ns[ns].append((tm.group(1), tm.group(2),
                                      os.path.relpath(path, DIFFABLE)))
    return by_ns, files


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("namespaces", nargs="*", default=None)
    parser.add_argument("--full", action="store_true",
                        help="liste aussi les types deja mentionnes")
    parser.add_argument("--types-file",
                        help="audite une liste explicite (nom<TAB>genre<TAB>chemin)")
    args = parser.parse_args()

    if args.types_file:
        rows = []
        for line in open(args.types_file, encoding="utf-8"):
            parts = line.rstrip("\n").split("\t")
            if len(parts) >= 3:
                rows.append(parts)
        corpus = doc_corpus()
        missing = [r for r in rows if r[0] not in corpus]
        print("=== %s : %d types, %d absents ===" % (
            os.path.basename(args.types_file), len(rows), len(missing)))
        for kind, name, path in [(r[1], r[0], r[2]) for r in missing]:
            print("   -  %-8s %-46s %s" % (kind, name, path))
        print("\nTOTAL %d types, %d absents de la documentation"
              % (len(rows), len(missing)))
        return

    targets = set(args.namespaces or DEFAULT)
    corpus = doc_corpus()
    by_ns, files = scan(targets)

    grand_total = grand_missing = 0
    for ns in (args.namespaces or DEFAULT):
        types = sorted(by_ns.get(ns, []), key=lambda x: (x[2], x[1]))
        missing = [t for t in types if t[1] not in corpus]
        grand_total += len(types)
        grand_missing += len(missing)
        print("\n=== %s : %d fichiers, %d types, %d absents ==="
              % (ns, files.get(ns, 0), len(types), len(missing)))
        for kind, name, path in types:
            if not args.full and name in corpus:
                continue
            mark = "DOC" if name in corpus else " - "
            print("  %s %-8s %-46s %s" % (mark, kind, name, path))

    print("\nTOTAL %d types, %d absents de la documentation"
          % (grand_total, grand_missing))


if __name__ == "__main__":
    main()