"""Preuve d'usage C# d'un assembly tiers depuis les assemblies de jeu (LOT-22).

Pour chaque assembly cible, lit `il2cpp.json` et collecte les noms courts de
types dont le `group` appartient a cet assembly. Puis cherche ces noms (mot
entier) dans les sources de jeu `DiffableCs/RGame*` et
`DiffableCs/Assembly-CSharp*` (jamais dans le dossier de l'assembly cible).

Un nom de type repris dans une signature/field/corps de jeu prouve une
reference compilee (les `using` sont perdus par la decompilation, pas les
types).

Usage : python -u _lot22_asm_refs.py [Assembly ...]
"""
import collections
import json
import os
import re
import sys

JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"

DEFAULT = ["MEC", "Tommy", "HonkPerf.NET.Core", "HonkPerf.NET.RefLinq",
           "Silk.NET.Maths", "GoogleApiFree", "Bolt", "Unity.Recorder",
           "Unity.MemoryProfiler", "UltEvents", "ALINE", "CsvUtil",
           "com.hextantstudios.utilities", "UniversalRenameTool",
           "AutoTranslateUI", "Bugsnag", "SimpleInterfaceTranslateApi",
           "UI.Compass", "Tayx.Graphy", "SimpleFileBrowser.Runtime",
           "CommandTerminal", "Facepunch.Steamworks.Win64", "MagicaClothV2",
           "Flexalon", "VolumetricWarFogRuntime", "DoozyRuntime"]

# noms de types trop generiques pour etre une preuve
STOP = {"Config", "Utils", "Extensions", "Settings", "Manager", "Manager",
        "Attribute", "Behaviour", "Component", "Data", "Item", "Node", "Base",
        "Drawing", "Colors", "Timing", "SaveSystem", "PathFinder", "Utility"}


def types_of(wanted):
    got = collections.defaultdict(set)
    n = 0
    for line in open(JSON, encoding="utf-8"):
        if '"group":' not in line:
            continue
        grp = line.split('":', 1)[1].strip().rstrip(",").strip('"')
        if "/" not in grp:
            continue
        asm = grp.split(".dll/", 1)[0] if ".dll/" in grp else grp.split("/", 1)[0]
        if asm.endswith(".dll"):
            asm = asm[:-4]
        if asm not in wanted:
            continue
        rest = grp.split(".dll/", 1)[1] if ".dll/" in grp else grp
        typ = rest.split("/")[-1].split("+")[0].split("`")[0].split("[")[0]
        if typ and typ not in STOP and not typ.startswith("<"):
            got[asm].add(typ)
    return got


GAME_DIRS = ("RGame", "Assembly-CSharp", "Assembly-GraphicMaterialOverride",
             "UnityEngineExtensions", "__Generated")


def game_text():
    chunks = []
    for base in sorted(os.listdir(DIFF)):
        if not base.startswith(GAME_DIRS):
            continue
        for dp, dn, fn in os.walk(os.path.join(DIFF, base)):
            for f in fn:
                if not f.endswith(".cs"):
                    continue
                if "UnitySourceGeneratedAssemblyMonoScriptTypes" in f:
                    continue
                p = os.path.join(dp, f)
                try:
                    chunks.append((p, open(p, encoding="utf-8-sig",
                                           errors="replace").read()))
                except OSError:
                    pass
    return chunks


def main():
    wanted = set(sys.argv[1:] or DEFAULT)
    tmap = types_of(wanted)
    files = game_text()
    print("fichiers de jeu scannes :", len(files))
    for asm in sorted(wanted):
        types = tmap.get(asm, set())
        if not types:
            print("\n%-32s AUCUN type (assembly absent d'il2cpp.json)" % asm)
            continue
        hits = {}
        for typ in types:
            if typ.endswith("Attribute"):
                continue
            rx = re.compile(r"\b%s\b" % re.escape(typ))
            for p, t in files:
                if rx.search(t):
                    hits.setdefault(typ, []).append(p)
        if hits:
            print("\n%-32s %d/%d types references dans le jeu"
                  % (asm, len(hits), len(types)))
            for typ in sorted(hits, key=lambda k: -len(hits[k]))[:15]:
                paths = [os.path.relpath(p, DIFF) for p in hits[typ][:2]]
                print("     %-28s (%d) %s" % (typ, len(hits[typ]),
                                               ", ".join(paths)))
        else:
            print("\n%-32s AUCUNE reference de type dans le jeu (%d types)"
                  % (asm, len(types)))


if __name__ == "__main__":
    main()
