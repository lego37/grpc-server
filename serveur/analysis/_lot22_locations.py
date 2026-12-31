"""Localisation des usages tiers (LOT-22).

Lit `_audit_prefab_scripts.json` + `_catalog_guid_addr.tsv` et, pour chaque
package surveille, affiche :
  - les classes posees et leur nombre d'instances ;
  - les bundles qui les portent (nom de bundle = GUID Addressables) ;
  - des exemples de GameObject (`details`).

Les cles de `attached` sont `"assembly|classe"`.

Usage : python -u _lot22_locations.py [Package ...]
"""
import collections
import json
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))

TARGETS = ["MagicaClothV2", "Flexalon", "ALINE", "Animancer",
           "Febucci.TextAnimator.Runtime", "Febucci.TextAnimator.TMP.Runtime",
           "Tayx.Graphy", "SimpleFileBrowser.Runtime", "UltEvents",
           "Sirenix.Serialization.dll", "Sirenix.Serialization.Config.dll",
           "Sirenix.Utilities.dll", "VolumetricWarFogRuntime", "DoozyRuntime",
           "MEC", "CommandTerminal", "CsvUtil", "Tommy", "UnityUIExtensions",
           "AutoTranslateUI", "com.hextantstudios.utilities",
           "HonkPerf.NET.Core", "HonkPerf.NET.RefLinq", "UniversalRenameTool",
           "UI.Compass", "Vuplex.WebView", "Vuplex.WebViewDemos", "DOTween.dll",
           "GoogleApiFree", "Silk.NET.Maths", "Bugsnag",
           "Facepunch.Steamworks.Win64", "Assembly-CSharp"]


def load_catalog():
    m = {}
    p = os.path.join(HERE, "_catalog_guid_addr.tsv")
    if os.path.exists(p):
        for line in open(p, encoding="utf-8"):
            parts = line.rstrip("\n").split("\t")
            if len(parts) == 2:
                m[parts[0]] = parts[1]
    return m


def main():
    wanted = sys.argv[1:] or TARGETS
    d = json.load(open(os.path.join(HERE, "_audit_prefab_scripts.json"),
                       encoding="utf-8"))
    attached = d["attached"]
    sbc = d.get("sources_by_class", {})
    details = d.get("details", {})
    cat = load_catalog()

    by_asm = collections.defaultdict(list)
    for key, n in attached.items():
        if key.startswith("<"):
            continue
        asm, _, cls = key.partition("|")
        by_asm[asm].append((cls, n, key))

    for t in wanted:
        classes = by_asm.get(t)
        print("=" * 78)
        if not classes:
            print("%s : AUCUNE classe posee (0 instance)" % t)
            continue
        classes.sort(key=lambda kv: -kv[1])
        inst = sum(n for _, n, _ in classes)
        print("%s : %d classes, %d instances" % (t, len(classes), inst))
        for cls, n, key in classes[:20]:
            srcs = sbc.get(key, {})
            top = sorted(srcs.items(), key=lambda kv: -kv[1])[:3]
            locs = []
            for b, c in top:
                if b == "DATA":
                    locs.append("DATA(%d)" % c)
                else:
                    guid = b.replace(".bundle", "")
                    addr = cat.get(guid, "?")
                    locs.append("%s(%d) -> %s" % (b[:16] + "...", c, addr))
            gos = [e.get("go") for e in details.get(key, [])[:3]]
            print("   %6d  %s" % (n, cls))
            for l in locs:
                print("           %s" % l)
            if any(gos):
                print("           GO: %s" % ", ".join(str(g) for g in gos[:3]))


if __name__ == "__main__":
    main()