"""Rapport LOT-22 : usage reel des packages, agrege par assembly.

Lit `_audit_prefab_scripts.json` (produit par `_audit_prefab_scripts.py`).
Les cles de `attached` sont desormais `"assembly|classe"` : l'attribution est
faite a la resolution du `MonoScript`, ce qui leve les homonymes de classe
(`NonDrawingGraphic`, `Bloom`, `Unit`, ...).

Usage : python -u _lot22_report.py
"""
import collections
import json
import os

HERE = os.path.dirname(os.path.abspath(__file__))
J = os.path.join(HERE, "_audit_prefab_scripts.json")

TARGETS = ["MagicaClothV2", "Flexalon", "ALINE", "Animancer",
           "Febucci.TextAnimator.Runtime", "Febucci.TextAnimator.TMP.Runtime",
           "Tayx.Graphy", "SimpleFileBrowser.Runtime", "UltEvents",
           "Sirenix.Serialization.dll", "Sirenix.Utilities.dll",
           "Sirenix.Serialization.Config.dll",
           "VolumetricWarFogRuntime", "DoozyRuntime", "MEC",
           "CommandTerminal", "CsvUtil", "Tommy", "UnityUIExtensions",
           "AutoTranslateUI", "com.hextantstudios.utilities",
           "HonkPerf.NET.Core", "HonkPerf.NET.RefLinq", "UniversalRenameTool",
           "UI.Compass", "Vuplex.WebView", "Vuplex.WebViewDemos", "DOTween.dll",
           "GoogleApiFree", "Silk.NET.Maths", "Bugsnag",
           "Facepunch.Steamworks.Win64", "Assembly-CSharp"]


def split(key):
    asm, _, cls = key.partition("|")
    return asm, cls


def main():
    d = json.load(open(J, encoding="utf-8"))
    attached = d["attached"]

    per_asm_classes = collections.defaultdict(set)
    per_asm_inst = collections.Counter()
    unknown = collections.Counter()
    for key, n in attached.items():
        if key.startswith("<"):
            unknown[key] = n
            continue
        asm, cls = split(key)
        per_asm_classes[asm].add(cls)
        per_asm_inst[asm] += n

    print("== assemblies presents sur des assets (par instances) ==")
    for asm, inst in per_asm_inst.most_common():
        print("  %6d inst  %4d classes  %s" % (inst, len(per_asm_classes[asm]), asm))

    print("\n== assemblies SANS aucune classe posee (parmi la table MonoScript) ==")
    all_asm = collections.Counter(d["tables"].values())
    used = set(per_asm_classes)
    for asm, n in sorted(all_asm.items()):
        if asm in used:
            continue
        print("  %4d scripts  %s" % (n, asm))

    print("\n== non resolus ==")
    for k, v in unknown.most_common(10):
        print("  %6d  %s" % (v, k))

    print("\n== details cibles ==")
    for t in TARGETS:
        classes = per_asm_classes.get(t)
        if classes:
            items = []
            for c in classes:
                items.append((c, attached.get("%s|%s" % (t, c), 0)))
            items.sort(key=lambda kv: -kv[1])
            print("\n%s : %d classes, %d instances"
                  % (t, len(classes), per_asm_inst[t]))
            for c, n in items[:30]:
                print("    %6d  %s" % (n, c))
        else:
            print("\n%s : AUCUNE classe posee" % t)


if __name__ == "__main__":
    main()