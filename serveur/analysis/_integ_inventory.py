"""Inventaire des points d'integration tiers dans les assemblies de jeu (LOT-21).

Scanne uniquement les assemblies de jeu (RGame*, Assembly-CSharp*) et cherche
des preuves *textuelles* d'utilisation d'une bibliotheque tierce :
  - directive `using <root>` ;
  - type qualifie `<root>.` ;
  - noms de types emblematiques.

Sortie TSV : root <TAB> relative/path.cs <TAB> preuve

Usage : python -u _integ_inventory.py [root ...]
"""
import os
import re
import sys

DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"

# motif -> racines textuelles a chercher (sensible a la casse)
ROOTS = {
    "DOTween": [r"\bDG\.Tweening\b", r"\bDOTween\b", r"\bDOGetter\b", r"\bDOSetter\b"],
    "Animancer": [r"\bAnimancer\b"],
    "Doozy/Bindy": [r"\bDoozy\b", r"\bBindy\b", r"\bIBindingCollectionSource\b"],
    "Vuplex.WebView": [r"\bVuplex\b"],
    "Febucci.TextAnimator": [r"\bFebucci\b"],
    "Sirenix.Odin": [r"\bSirenix\b"],
    "MEC": [r"\busing MEC\b", r"\bMEC\.Timing\b", r"\bTiming\.RunCoroutine\b"],
    "CommandTerminal": [r"\bCommandTerminal\b"],
    "Bugsnag": [r"\bBugsnag\b"],
    "Steamworks": [r"\bSteamworks\b"],
    "gRPC/Protobuf": [r"\bGrpc\.", r"\bGoogle\.Protobuf\b"],
    "Newtonsoft.Json": [r"\bNewtonsoft\.Json\b"],
    "CsvUtil": [r"\bCsvUtil\b"],
    "Hextant": [r"\bHextant\b"],
    "UltEvents": [r"\bUltEvents\b"],
    "Graphy": [r"\bTayx\.Graphy\b", r"\bGraphy\b"],
    "SimpleFileBrowser": [r"\bSimpleFileBrowser\b"],
    "AutoTranslateUI": [r"\bAutoTranslateUI\b"],
    "UniversalRenameTool": [r"\bUniversalRenameTool\b"],
    "ALINE": [r"\bALINE\b", r"\bDrawing\.Draw\b"],
    "Flexalon": [r"\bFlexalon\b"],
    "MagicaCloth": [r"\bMagicaCloth"],
    "VolumetricWarFog": [r"\bVolumetricWarFog"],
    "HonkPerf": [r"\bHonkPerf\b"],
    "Silk.NET": [r"\bSilk\.NET\b"],
    "Tommy": [r"\bTommy\b"],
    "UnityUIExtensions": [r"\bUnityEngine\.UI\.Extensions\b"],
}


def game_files():
    for base in sorted(os.listdir(DIFF)):
        if not (base.startswith("RGame") or base.startswith("Assembly-CSharp")):
            continue
        top = os.path.join(DIFF, base)
        for dirpath, dirnames, filenames in os.walk(top):
            dirnames[:] = [d for d in dirnames if d != "__pycache__"]
            for name in filenames:
                if name.endswith(".cs"):
                    yield os.path.join(dirpath, name)


def main():
    wanted = sys.argv[1:] or list(ROOTS)
    counts = {}
    for path in game_files():
        try:
            text = open(path, encoding="utf-8-sig", errors="replace").read()
        except OSError:
            continue
        rel = os.path.relpath(path, DIFF).replace("\\", "/")
        for root in wanted:
            for pat in ROOTS.get(root, []):
                m = re.search(pat, text)
                if m:
                    counts[root] = counts.get(root, 0) + 1
                    print("%s\t%s\t%s" % (root, rel, m.group(0)))
                    break
    print("#" * 60)
    for root in wanted:
        print("%-24s %d" % (root, counts.get(root, 0)))


if __name__ == "__main__":
    main()