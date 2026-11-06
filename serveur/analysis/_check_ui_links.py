"""Verifie les liens relatifs de la documentation des menus et du deck.

Parcourt recursivement ``work/Documentation/ui_menus/`` et
``work/Documentation/deck_unite/`` (y compris ``shaders/`` et ``services/``),
extrait chaque cible Markdown ``](...)`` et signale celles qui ne correspondent
a aucun fichier.

Usage :
    python _check_ui_links.py
    python _check_ui_links.py --root ui_menus
    python _check_ui_links.py --root ui_menus deck_unite

Sortie : ``checked N``, ``broken N`` puis, pour chaque lien casse,
``fichier -> cible | chemin``.
"""
import argparse
import os
import re

analysis = os.path.dirname(os.path.abspath(__file__))
docroot = os.path.normpath(os.path.join(analysis, "..", "..", "Documentation"))


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--root", nargs="+", default=["ui_menus", "deck_unite"])
    args = parser.parse_args()

    bad = []
    checked = 0
    for rel_root in args.root:
        root = os.path.join(docroot, rel_root)
        if not os.path.isdir(root):
            print("root absent:", root)
            continue
        for dirpath, _dirnames, filenames in os.walk(root):
            for name in sorted(filenames):
                if not name.endswith(".md"):
                    continue
                path = os.path.join(dirpath, name)
                rel_doc = os.path.relpath(path, docroot)
                text = open(path, encoding="utf-8").read()
                for m in re.finditer(r"\]\(([^)]+)\)", text):
                    target = m.group(1).strip()
                    if target.startswith(("http://", "https://", "mailto:", "#")):
                        continue
                    target = target.split("#", 1)[0]
                    if not target:
                        continue
                    checked += 1
                    full = os.path.normpath(os.path.join(dirpath, target))
                    if not os.path.exists(full):
                        bad.append((rel_doc, target, full))

    print("checked", checked)
    print("broken", len(bad))
    for b in bad:
        print(b[0], "->", b[1], "|", b[2])


if __name__ == "__main__":
    main()