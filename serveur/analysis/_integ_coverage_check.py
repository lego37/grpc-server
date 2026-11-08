"""Verifie que chaque type LOT-21 hors namespaces auditables est documente.

Les namespaces `Uncapped.UI.Doozy.Runtime.Bindy*` et `Uncapped.OdinInspector`
sont couverts par `_audit_roadmap_types.py`. Ici on couvre les types des
namespaces `Uncapped` / `Uncapped.UI` (tween, convertisseurs, Doozy runtime,
WebView, TextAnimator).

Usage : python -u _integ_coverage_check.py
"""
import os
import re

DOC = r"E:\Battle Aces (Beta)\work\Documentation\integrations"

TYPES = {
    "Tween DOTween": [
        "IUITween", "IUITweenRunnerProvider", "UITween", "UITweenComponent",
        "UITweenRunner", "UITweenSequence", "SequenceList",
        "UITweenDataGeneric", "UITweenDataColor", "UITweenDataColorUsingTable",
        "UITweenDataFloat", "UITweenDataVector2", "UITweenDataVector3",
        "TweenTransformScale", "UITweenImageColor", "UITweenImageColorUsingTable",
        "UITweenRectTransformOffset", "UITweenRectTransformScale",
        "UITweenRectTransformSize", "UITweenTMPColor", "UITweenTMPColorUsingTable",
        "MaterialPropertyTween", "MaterialPropertyTweenDefinition",
        "MaterialPropertyTweenTable",
    ],
    "Convertisseurs": [
        "DoubleToStringConverter", "EnumArrayToAbstractEnumArrayConverter",
        "EnumValueToAbstractEnumConverter",
        "LocalizedStringArrayToStringArrayConverter",
        "LocalizedStringToSingleElementStringArrayConverter",
        "LocalizedStringToStringConverter",
        "StringToSingleElementStringArrayConverter", "UintToStringConverter",
        "UlongToStringConverter",
    ],
    "Doozy runtime": ["UncappedDoozyExtensions", "UISelectableColorAnimatorBindReceiver"],
    "WebView": ["KoreanComplianceDialogVM", "KRComplianceInjectedMessage"],
    "TextAnimator": ["EmoteDisplayVM"],
}


def corpus():
    chunks = []
    for dirpath, dirnames, filenames in os.walk(DOC):
        dirnames[:] = [d for d in dirnames if d != "__pycache__"]
        for name in filenames:
            if name.endswith(".md"):
                chunks.append(open(os.path.join(dirpath, name),
                                   encoding="utf-8").read())
    return "\n".join(chunks)


def main():
    text = corpus()
    total = missing = 0
    for group, names in TYPES.items():
        miss = [n for n in names if not re.search(r"\b%s\b" % re.escape(n), text)]
        total += len(names)
        missing += len(miss)
        print("%-20s %2d types  manquants: %s" % (group, len(names), miss or "0"))
    print("TOTAL %d types, %d absent(s)" % (total, missing))


if __name__ == "__main__":
    main()