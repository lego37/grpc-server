"""Verifie les liens relatifs de la documentation des menus UI.

Parcourt recursivement ``work/Documentation/ui_menus/`` (y compris ``shaders/``
et ``services/``), extrait chaque cible Markdown ``](...)`` et signale celles
qui ne correspondent a aucun fichier.

Sortie : ``broken N`` puis, pour chaque lien casse, ``fichier -> cible | chemin``.
"""
import os
import re

analysis = os.path.dirname(os.path.abspath(__file__))
root = os.path.normpath(os.path.join(analysis, "..", "..", "Documentation", "ui_menus"))

bad = []
checked = 0
for dirpath, _dirnames, filenames in os.walk(root):
    for name in sorted(filenames):
        if not name.endswith(".md"):
            continue
        path = os.path.join(dirpath, name)
        rel_doc = os.path.relpath(path, root)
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
