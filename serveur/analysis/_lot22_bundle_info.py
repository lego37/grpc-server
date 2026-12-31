"""Contenu des bundles qui portent les packages surveilles (LOT-22).

Pour chaque bundle cite dans `sources_by_class` d'une classe d'un package
surveille, lit l'objet `AssetBundle` (dans le `sharedAssets` du bundle) et
affiche `m_AssetBundleName` + les chemins d'assets de `m_Container`.

Usage : python -u _lot22_bundle_info.py
"""
import collections
import json
import os
import re

import UnityPy

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = r"E:\Battle Aces (Beta)\default\Battle Aces_Data"
AA = os.path.join(ROOT, "StreamingAssets", "aa", "StandaloneWindows64")

WATCH_ASM = ("MagicaClothV2", "Flexalon", "ALINE", "VolumetricWarFogRuntime",
             "CommandTerminal", "Tayx.Graphy", "SimpleFileBrowser.Runtime",
             "UnityUIExtensions", "UI.Compass", "Assembly-CSharp",
             "Vuplex.WebViewDemos", "Sirenix.Serialization.Config.dll",
             "Bugsnag", "UltEvents", "Tommy", "CsvUtil", "Hextant",
             "AutoTranslateUI", "UniversalRenameTool")


def main():
    d = json.load(open(os.path.join(HERE, "_audit_prefab_scripts.json"),
                       encoding="utf-8"))
    sbc = d["sources_by_class"]
    bundles = collections.defaultdict(set)   # bundle -> asm set
    for key, srcs in sbc.items():
        asm, _, _cls = key.partition("|")
        if asm not in WATCH_ASM:
            continue
        for b in srcs:
            if b.endswith(".bundle"):
                bundles[b].add(asm)

    for b in sorted(bundles):
        p = os.path.join(AA, b)
        try:
            env = UnityPy.load(p)
        except Exception as e:
            print("== %s : ERREUR %s" % (b, e))
            continue
        print("== %s  [%s]" % (b, ", ".join(sorted(bundles[b]))))
        for o in env.objects:
            if o.type.name != "AssetBundle":
                continue
            try:
                ab = o.read()
            except Exception:
                continue
            name = getattr(ab, "m_AssetBundleName", "?")
            cont = getattr(ab, "m_Container", None) or []
            print("   AssetBundle.name = %s (%d assets)" % (name, len(cont)))
            for c in cont:
                try:
                    key = c[0]
                except Exception:
                    key = str(c)
                print("      %s" % key)


if __name__ == "__main__":
    main()
