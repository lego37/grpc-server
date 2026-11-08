"""Verifie la parite des fences ``` dans la documentation Markdown.

Un fence Markdown impair (nombre de lignes commencant par ``` qui est impair)
signale un bloc de code non ferme : la suite du fichier est rendue comme du
code et les sections suivantes deviennent invisibles.

Usage :
    python _check_fences.py
    python _check_fences.py --root systems collections

Sortie : ``files N odd_fences M`` puis, pour chaque fichier fautif,
``FENCE <chemin> <nombre>``. Attendu : ``odd_fences 0``.
"""
import argparse
import os

analysis = os.path.dirname(os.path.abspath(__file__))
docroot = os.path.normpath(os.path.join(analysis, "..", "..", "Documentation"))

DEFAULT_ROOTS = [
    "vfx",
    "systems",
    "steam",
    "warpath",
    "cosmetiques",
    "deck_unite",
    "ui_menus",
    "LEDGER",
    "HDRP",
    "collections",
    "objectives",
    "animation",
    "audio",
    "entity_config",
    "fog_of_war",
    "ai_managed",
    "conditions",
    "ui_vm",
    "world_input",
    "quests_social",
    "replay",
    "assembly_csharp",
    "richfx",
    "fixed_point",
    "RGame",
    "reseau_et_steam",
    "IA_Navigation_Collisions",
]


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--root", nargs="+", default=None)
    args = parser.parse_args()

    roots = args.root if args.root else DEFAULT_ROOTS
    bad = 0
    count = 0
    for rel_root in roots:
        root = os.path.join(docroot, rel_root)
        if not os.path.isdir(root):
            print("root absent:", root)
            continue
        for dirpath, dirnames, filenames in os.walk(root):
            dirnames[:] = [d for d in dirnames if d not in (".git", "__pycache__")]
            for name in sorted(filenames):
                if not name.endswith(".md"):
                    continue
                path = os.path.join(dirpath, name)
                count += 1
                text = open(path, encoding="utf-8-sig", errors="replace").read()
                fences = sum(
                    1 for line in text.splitlines() if line.strip().startswith("```")
                )
                if fences % 2:
                    bad += 1
                    print("FENCE", path, fences)
    print("files", count, "odd_fences", bad)


if __name__ == "__main__":
    main()
