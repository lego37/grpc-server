"""Convertit les preuves audio (UTF-16 console) en UTF-8 `.u8.*`.

Le désassembleur et les extractions écrivent sur stdout ; PowerShell redirige
en UTF-16. Ce script produit les copies UTF-8 utilisées par la documentation.

Usage :
    python -u _audio_u8.py
"""
import glob
import os

BASE = os.path.dirname(os.path.abspath(__file__))
PATTERNS = ["_audio_*.txt", "_audio_*.md", "_dis_audio*.txt"]


def convert(path):
    if ".u8." in os.path.basename(path):
        return None
    raw = open(path, "rb").read()
    if raw[:2] not in (b"\xff\xfe", b"\xfe\xff"):
        return None
    text = raw.decode("utf-16", errors="replace").replace("\r", "")
    stem, ext = os.path.splitext(path)
    out = stem + ".u8" + ext
    open(out, "w", encoding="utf-8", newline="\n").write(text)
    return os.path.basename(out), len(text.splitlines())


def main():
    seen = set()
    for pattern in PATTERNS:
        for path in sorted(glob.glob(os.path.join(BASE, pattern))):
            if path in seen:
                continue
            seen.add(path)
            res = convert(path)
            if res:
                print("wrote", res[0], res[1], "lines")


if __name__ == "__main__":
    main()