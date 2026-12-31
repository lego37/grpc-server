"""Inventaire final des packages tiers (LOT-22).

Croise :
  - la table `MonoScript` du joueur (classes par assembly) ;
  - `attached` (cle "assembly|classe" -> instances posees sur des assets) ;
  - les versions lues dans les DLL de `Assets/Plugins` (indicatives) ;
  - le verdict d'usage code (issu de `_lot22_asm_refs.py`, verifie a la main).

Sortie TSV : assembly <TAB> version <TAB> #scripts <TAB> #classes_posees <TAB>
             #instances <TAB> verdict

Usage : python -u _lot22_inventory.py > _lot22_inventory.tsv
"""
import collections
import json
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
JSON = os.path.join(HERE, "_audit_prefab_scripts.json")
PLUGINS = r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\Plugins"

CODE = {
    "DoozyRuntime": "code+assets",
    "Facepunch.Steamworks.Win64": "code",
    "MEC": "code",
    "Tommy": "code",
    "ALINE": "code",
    "UltEvents": "code (champ isole)",
    "CommandTerminal": "code+assets",
    "VolumetricWarFogRuntime": "code+assets",
    "UI.Compass": "code+assets",
    "Animancer": "assets",
    "Flexalon": "assets",
    "MagicaClothV2": "assets",
    "Febucci.TextAnimator.Runtime": "assets",
    "Febucci.TextAnimator.TMP.Runtime": "assets",
    "Tayx.Graphy": "assets",
    "SimpleFileBrowser.Runtime": "assets (Resources)",
    "UnityUIExtensions": "assets",
    "Bugsnag": "assets (config)",
    "Sirenix.Serialization.Config.dll": "assets (config)",
    "DOTween.dll": "assets (config)",
    "Vuplex.WebView": "assets",
    "Vuplex.WebViewDemos": "assets (demo)",
    "Sirenix.Serialization.dll": "non",
    "Sirenix.Utilities.dll": "non",
    "HonkPerf.NET.Core": "non",
    "HonkPerf.NET.RefLinq": "non",
    "GoogleApiFree": "non",
    "CsvUtil": "non",
    "com.hextantstudios.utilities": "non",
    "UniversalRenameTool": "non",
    "AutoTranslateUI": "non",
    "SimpleInterfaceTranslateApi": "non",
    "Silk.NET.Maths": "indirect (Unity)",
    "Autodesk.Fbx": "editor (Unity)",
    "Unity.Formats.Fbx.Runtime": "editor (Unity)",
    "Unity.MemoryProfiler": "editor (Unity)",
    "Unity.Recorder": "editor (Unity)",
    "Unity.ScriptableBuildPipeline": "build",
    "Assembly-CSharp-firstpass": "samples",
    "FbxBuildTestAssets": "samples",
}

VERSION_PAT = re.compile(rb"(?:[0-9]+\.){1,3}[0-9]+")


def plugins_versions():
    out = {}
    if not os.path.isdir(PLUGINS):
        return out
    for f in os.listdir(PLUGINS):
        if not f.endswith(".dll"):
            continue
        try:
            b = open(os.path.join(PLUGINS, f), "rb").read()
        except OSError:
            continue
        cands = [m.group(0).decode() for m in VERSION_PAT.finditer(b)]
        cands = [c for c in cands if c not in ("4.0.30319", "0.0.0.0")
                 and not c.startswith("2018.")]
        out[f[:-4]] = cands[-1] if cands else ""
    return out


def main():
    d = json.load(open(JSON, encoding="utf-8"))
    att = d["attached"]
    tab = d["tables"]
    ver = plugins_versions()

    n_scripts = collections.Counter(tab.values())
    n_classes = collections.defaultdict(set)
    n_inst = collections.Counter()
    for key, n in att.items():
        if key.startswith("<"):
            continue
        asm, _, cls = key.partition("|")
        n_classes[asm].add(cls)
        n_inst[asm] += n

    assemblies = set(n_scripts) | set(n_classes)
    for asm in sorted(assemblies):
        print("%s\t%s\t%d\t%d\t%d\t%s" % (
            asm, ver.get(asm, ""), n_scripts.get(asm, 0),
            len(n_classes.get(asm, ())), n_inst.get(asm, 0),
            CODE.get(asm, "?")))


if __name__ == "__main__":
    main()