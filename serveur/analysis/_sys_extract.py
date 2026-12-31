"""Extrait le desassemblage annote de toutes les methodes d'une classe.

Sert a documenter un systeme/service dont le corps managE est un stub : le
comportement reel est dans ``GameAssembly.dll``.

Usage :
    python -u _sys_extract.py FundSystem
    python -u _sys_extract.py FundSystem --full      (garde toutes les lignes)
    python -u _sys_extract.py FundSystem --out-dir _extract

Sortie : ``_extract/<Classe>.dis.txt`` (brut) et ``_extract/<Classe>.skel.txt``
(en-tetes + lignes annotees ``;=`` uniquement).
"""
import argparse
import os
import subprocess
import sys

ANALYSIS = os.path.dirname(os.path.abspath(__file__))
INDEX = os.path.join(ANALYSIS, "names_index.tsv")
DISASM = os.path.join(ANALYSIS, "il2cpp_disasm.py")
BASE = 0x180000000


def methods_for(prefix):
    rows = []
    with open(INDEX, encoding="utf-8", errors="replace") as fh:
        for line in fh:
            parts = line.rstrip("\n").split("\t")
            if len(parts) >= 3 and parts[1].startswith(prefix + "."):
                rows.append((parts[0], parts[1], parts[2]))
    return rows


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("classname")
    parser.add_argument("--full", action="store_true")
    parser.add_argument("--out-dir", default="_extract")
    args = parser.parse_args()

    rows = methods_for(args.classname)
    if not rows:
        raise SystemExit("aucune methode pour %s" % args.classname)
    vas = ["0x%x" % (BASE + int(rva, 16)) for rva, _n, _s in rows]

    proc = subprocess.run([sys.executable, "-u", DISASM] + vas,
                          cwd=ANALYSIS, capture_output=True)
    text = proc.stdout.decode("utf-8", errors="replace")
    if not text.strip():
        text = proc.stdout.decode("cp1252", errors="replace")

    outdir = os.path.join(ANALYSIS, args.out_dir)
    os.makedirs(outdir, exist_ok=True)
    raw_path = os.path.join(outdir, "%s.dis.txt" % args.classname)
    with open(raw_path, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(text)

    lines = [l.rstrip() for l in text.splitlines() if l.strip()]
    skel = []
    for line in lines:
        if line.startswith("### ") or line.startswith("    ;") or ";=" in line:
            skel.append(line)
    skel_path = os.path.join(outdir, "%s.skel.txt" % args.classname)
    with open(skel_path, "w", encoding="utf-8", newline="\n") as fh:
        fh.write("\n".join(skel))

    print("%s : %d methodes, %d lignes brutes, %d lignes annotees"
          % (args.classname, len(rows), len(lines), len(skel)))
    for rva, name, sig in rows:
        print("   %-10s  %s" % (rva, sig))


if __name__ == "__main__":
    main()