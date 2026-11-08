"""Index propre des methodes LOT-21 (integrations tierces).

Parse il2cpp.json en streaming et garde les methodes dont le `group` appartient
a une liste de groupes exacts (namespace/classe), sans instanciations
generiques parasites (`+`, `[`).

Usage :
    python -u _integ_methods.py             # ecrit _integ_index.txt
    python -u _integ_methods.py <motif>     # filtre le group par sous-chaine
"""
import sys

JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"

# groupes exacts (suffixe apres le nom d'assembly)
GROUPS = [
    # DOTween / UI tween
    "Uncapped/IUITween",
    "Uncapped/IUITweenRunnerProvider",
    "Uncapped/UITween",
    "Uncapped/UITweenComponent",
    "Uncapped/UITweenRunner",
    "Uncapped/UITweenSequence",
    "Uncapped/UITweenSequence+SequenceList",
    "Uncapped/UITweenDataGeneric\u00601",
    "Uncapped/UITweenDataColor",
    "Uncapped/UITweenDataColorUsingTable",
    "Uncapped/UITweenDataFloat",
    "Uncapped/UITweenDataVector2",
    "Uncapped/UITweenDataVector3",
    "Uncapped/TweenTransformScale",
    "Uncapped/UITweenImageColor",
    "Uncapped/UITweenImageColorUsingTable",
    "Uncapped/UITweenRectTransformOffset",
    "Uncapped/UITweenRectTransformScale",
    "Uncapped/UITweenRectTransformSize",
    "Uncapped/UITweenTMPColor",
    "Uncapped/UITweenTMPColorUsingTable",
    "Uncapped/MaterialPropertyTween",
    "Uncapped/MaterialPropertyTweenDefinition",
    "Uncapped/MaterialPropertyTweenTable",
    # Bindy base
    "Uncapped/UI/Doozy/Runtime/Bindy/BindableExtensions",
    "Uncapped/UI/Doozy/Runtime/Bindy/Binding",
    "Uncapped/UI/Doozy/Runtime/Bindy/BindingCollection",
    "Uncapped/UI/Doozy/Runtime/Bindy/BindyValueExtensions",
    "Uncapped/UI/Doozy/Runtime/Bindy/ConnectionTypeExtensions",
    "Uncapped/UI/Doozy/Runtime/Bindy/IBindingCollectionSource",
    # Doozy runtime
    "Uncapped/UI/Doozy/Runtime/UncappedDoozyExtensions",
    "Uncapped/UI/Doozy/Runtime/UISelectableColorAnimatorBindReceiver",
    # WebView / TextAnimator / Odin
    "Uncapped/UI/KoreanComplianceDialogVM",
    "Uncapped/UI/KRComplianceInjectedMessage",
    "Uncapped/UI/EmoteDisplayVM",
    "Uncapped/OdinInspector/ToggleButtonsAttribute",
    "Uncapped/OdinInspector/TypeFilterAttributeExtensions",
    # convertisseurs Bindy (namespace Uncapped.UI)
    "Uncapped/UI/DoubleToStringConverter",
    "Uncapped/UI/EnumArrayToAbstractEnumArrayConverter",
    "Uncapped/UI/EnumValueToAbstractEnumConverter",
    "Uncapped/UI/LocalizedStringArrayToStringArrayConverter",
    "Uncapped/UI/LocalizedStringToSingleElementStringArrayConverter",
    "Uncapped/UI/LocalizedStringToStringConverter",
    "Uncapped/UI/StringToSingleElementStringArrayConverter",
    "Uncapped/UI/UintToStringConverter",
    "Uncapped/UI/UlongToStringConverter",
]

# groupes a prefixe (types generiques : le nom contient `[T]`)
PREFIXES = [
    "Uncapped/UITweenDataGeneric`1[",
    "Uncapped/UITweenSequence+SequenceList",
    "Uncapped/UI/Doozy/Runtime/Bindy/Transformers/BooleanToValueTransformer`1[",
    "Uncapped/UI/Doozy/Runtime/Bindy/Transformers/EnumToValueTransformer`1[",
    "Uncapped/UI/Doozy/Runtime/Bindy/Transformers/EnumFlagsToValueArrayTransformer`1[",
    "Uncapped/UI/Doozy/Runtime/Bindy/Transformers/IntKeyToValueTransformer`1[",
    "Uncapped/UI/Doozy/Runtime/Bindy/Transformers/IntToValueTransformer`1[",
]


def main():
    pat = sys.argv[1].lower() if len(sys.argv) > 1 else None
    want = {g.lower() for g in GROUPS}
    buf = []
    out = []
    with open(JSON, encoding="utf-8") as f:
        for line in f:
            s = line.strip()
            buf.append(s)
            if len(buf) > 9:
                buf.pop(0)
            if s.startswith('"group":'):
                grp = s.split(":", 1)[1].strip().strip(",").strip('"')
                grp = grp.replace("\\u002B", "+").replace("\\u0060", "`")
                # enlever l'assembly : "RGame.dll/Uncapped/..."
                short = grp.split(".dll/", 1)[1] if ".dll/" in grp else grp
                keep = short.lower() in want
                if not keep:
                    keep = any(short.startswith(p) for p in PREFIXES)
                if not keep:
                    # bases generiques : le nom contient un suffixe \u0060N / [T]
                    keep = ("/Bindy/Transformers/" in short and any(
                        b in short for b in (
                            "BooleanToValueTransformer",
                            "EnumToValueTransformer",
                            "EnumFlagsToValueArrayTransformer",
                            "IntKeyToValueTransformer",
                            "IntToValueTransformer")))
                if pat and pat in short.lower():
                    keep = keep or (
                        "transformers" in short.lower() and "+" not in short
                        and "[" not in short and "<" not in short)
                if not keep:
                    continue
                d = {}
                for b in buf:
                    if ":" in b and b.startswith('"'):
                        k, v = b.split(":", 1)
                        d[k.strip('"')] = v.strip().rstrip(",").strip('"')
                out.append(d)

    out.sort(key=lambda d: (d.get("group", ""), d.get("virtualAddress", "")))
    for d in out:
        print("%s\t%s\t%s" % (d.get("virtualAddress", "?"),
                              d.get("dotNetSignature", "?"),
                              d.get("group", "?")))
    print("--- %d methode(s) ---" % len(out))


if __name__ == "__main__":
    main()