"""check_paths.py - detecte les chemins absolus fragiles apres un deplacement.

    python analysis/check_paths.py            # rapport
    python analysis/check_paths.py --strict   # code de sortie 1 si probleme

Deux categories signalees :

  [STALE]   chemin absolu qui N'EXISTE PLUS (typiquement l'ancien emplacement
            du workspace : work\\frontemu, work\\analysis, ...)
  [LOCAL]   chemin absolu qui pointe DANS le depot : devrait etre relatif
            (paths.py / frida_common.mjs / %~dp0)

Les chemins externes valides (jeu, frida-node, LocalLow) sont toleres : ils
doivent simplement rester surchargeables par variable d'environnement.

Les dumps de chaines (.txt), les logs et les binaires sont ignores, ainsi que
les exemples d'aide contenant "..." .
"""
import os
import re
import sys

from paths import ROOT, GAME, FRIDA_HOME, LOCALLOW

SKIP_DIRS = {".git", "__pycache__", "node_modules", "disassembler metadata",
             "Il2CppInspector_output", "Il2CppInspectorRedux.CLI-win-x64",
             "battle_aces.rep", "test_2.rep", ".vs", ".vscode"}
TEXT_EXT = {".py", ".mjs", ".js", ".bat", ".md", ".json", ".toml"}
SKIP_FILES = {"check_paths.py"}     # ce fichier cite forcement des exemples

ALLOW_PREFIXES = tuple(p.lower() for p in (
    GAME, FRIDA_HOME, LOCALLOW,
    r"C:\Users\lego37\AppData\Local\Programs\Python",
))

# contenu d'une chaine entre guillemets (simples ou doubles)
RE_STR = re.compile(r"""["']([^"'\n]*)["']""")
RE_ABS = re.compile(r"^[A-Za-z]:[\\/]")


def walk():
    for base, dirs, files in os.walk(ROOT):
        dirs[:] = [d for d in dirs if d not in SKIP_DIRS]
        for f in files:
            if f in SKIP_FILES:
                continue
            if os.path.splitext(f)[1].lower() not in TEXT_EXT:
                continue
            yield os.path.join(base, f)


def candidates(line):
    """Chemins absolus plausibles d'une ligne de code."""
    out = []
    for m in RE_STR.finditer(line):
        s = m.group(1)
        if not RE_ABS.match(s):
            continue
        # Python/JSON : "E:\\dossier\\fichier" -> E:\dossier\fichier
        out.append(s.replace("\\\\", "\\"))
    # lignes .bat / .md non quotees : chemin en debut de ligne
    bare = line.strip().lstrip("`").strip()
    if RE_ABS.match(bare) and " " not in bare.split("(")[0]:
        out.append(bare.replace("\\\\", "\\"))
    return out


def main():
    strict = "--strict" in sys.argv
    rows = []
    for path in walk():
        try:
            with open(path, "r", encoding="utf-8", errors="replace") as f:
                lines = f.readlines()
        except OSError:
            continue
        for n, line in enumerate(lines, 1):
            for p in candidates(line):
                if len(p) < 7 or "..." in p:
                    continue
                low = p.lower()
                if low.startswith(ALLOW_PREFIXES):
                    continue
                if not os.path.exists(p):
                    cat = "STALE"
                elif low.startswith(ROOT.lower()):
                    cat = "LOCAL"
                else:
                    continue        # chemin externe valide : tolere
                rows.append((cat, os.path.relpath(path, ROOT), n, p))

    seen = set()
    for cat, f, n, p in rows:
        if (cat, f, p) in seen:
            continue
        seen.add((cat, f, p))
        print("[%s] %s:%d  %s" % (cat, f, n, p))

    n_stale = len({(f, p) for c, f, n, p in rows if c == "STALE"})
    n_local = len({(f, p) for c, f, n, p in rows if c == "LOCAL"})
    print()
    print("%d chemin(s) perime(s), %d chemin(s) absolu(s) dans le depot"
          % (n_stale, n_local))
    if n_stale:
        print("Remplace les [STALE] par paths.py (Python), "
              "frida_common.mjs (Node) ou %~dp0 (batch).")
    return 1 if (n_stale and strict) else 0


if __name__ == "__main__":
    sys.exit(main())
