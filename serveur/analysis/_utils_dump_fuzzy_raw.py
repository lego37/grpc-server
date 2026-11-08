"""Dump brut (hex + chaines) des ScriptableObjects de debug fuzzy.

Objectif : prouver le contenu serialise des champs `[SerializeField]` des
`RuleNameCollection<T>` et `FuzzyRuleFilter<T,OutputType>` quand UnityPy ne
resout pas le typetree (script non present dans le bundle).

Usage :
    python -u _utils_dump_fuzzy_raw.py [suffixes...]
"""
import os
import re
import sys

import UnityPy

B = os.environ.get("BA_BUNDLE", (
    r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data"
    r"\StreamingAssets\aa\StandaloneWindows64"
    r"\22afcd27e427dc74c718d35a50f695e4.bundle"))
OUT = os.path.dirname(os.path.abspath(__file__))
WANT = sys.argv[1:] or [
    "HQRuleFilter.asset",
    "TacticalGroupRuleFilter.asset",
    "RuleNameCollectionHQInput.asset",
    "RuleNameCollectionHQOutput.asset",
    "RuleNameCollectionTacticalGroupInput.asset",
    "RuleNameCollectionTacticalGroupOutput.asset",
    "TacticalGroupRuleFilterAirDefenselessOnly.asset",
]

env = UnityPy.load(B)
for want in WANT:
    obj = None
    for path, pptr in sorted(env.container.items(), key=lambda kv: kv[0]):
        if path.endswith(want):
            obj = pptr.read()
            break
    print("=" * 100)
    if obj is None:
        print("ABSENT:", want)
        continue
    reader = getattr(obj, "object_reader", obj)
    raw = reader.get_raw_data()
    print("ASSET", want, "class", obj.__class__.__name__, "path_id", reader.path_id,
          "bytes", len(raw))
    print("ATTRS", {k: str(v) for k, v in vars(obj).items()
                    if not k.startswith("_") and k != "object_reader"})
    for m in re.finditer(rb"[\x20-\x7e]{3,}", raw):
        print("  str @%-4d %s" % (m.start(), m.group().decode("ascii")))
    print("  hex  :", raw[:320].hex(" "))
    print("  hex+  :", raw[320:640].hex(" "))
