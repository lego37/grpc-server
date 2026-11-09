"""Verifie que chaque fichier Markdown de Documentation/ a un nombre PAIR de
fences ``` (sinon un bloc de code n'est jamais ferme et casse le rendu).

Usage : python -u _check_fences.py
Sortie : "files N odd_fences M" ; liste les fichiers fautifs.
"""
import os

ROOT = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(
    os.path.abspath(__file__)))), "Documentation")


def main():
    bad = 0
    count = 0
    for dirpath, dirnames, filenames in os.walk(ROOT):
        dirnames[:] = [d for d in dirnames if d not in (".git", "__pycache__")]
        for name in sorted(filenames):
            if not name.endswith(".md"):
                continue
            path = os.path.join(dirpath, name)
            count += 1
            text = open(path, encoding="utf-8-sig", errors="replace").read()
            fences = sum(1 for ln in text.splitlines()
                         if ln.strip().startswith("```"))
            if fences % 2:
                bad += 1
                print("FENCE %s (%d)" % (os.path.relpath(path, ROOT), fences))
    print("files %d odd_fences %d" % (count, bad))
    return 1 if bad else 0


if __name__ == "__main__":
    raise SystemExit(main())