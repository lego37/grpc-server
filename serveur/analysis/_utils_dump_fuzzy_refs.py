"""Résout les références d'un AIArmyDebug et dumpe les filtres/collections liés.

Prouve la sérialisation des champs `[SerializeField]` des classes
`RuleNameCollection<T>` et `FuzzyRuleFilter<T,OutputType>` : listes de noms
d'enums, listes d'assets de règles, etc.

Usage :
    python -u _utils_dump_fuzzy_refs.py
"""
import json
import os

import UnityPy

B = (r"E:\Battle Aces (Beta)\Battle Aces_Data".replace(
    "Battle Aces_Data", "Battle Aces (Beta)\\Battle Aces_Data")
     + r"\StreamingAssets\aa\StandaloneWindows64"
     r"\22afcd27e427dc74c718d35a50f695e4.bundle")
OUT = os.path.dirname(os.path.abspath(__file__))

env = UnityPy.load(B)
by_id = {o.path_id: o for o in env.objects}

root = None
for path, pptr in sorted(env.container.items(), key=lambda kv: kv[0]):
    if path.endswith("AIArmyDebug_Army_1.asset"):
        root = pptr.read()
        break
if root is None:
    raise SystemExit("AIArmyDebug_Army_1 introuvable")

tree = root.read_typetree()
fields = ["HQInputFilter", "HQOutputFilter", "HQRuleFilter",
          "TacticalGroupInputFilter", "TacticalGroupOutputFilter",
          "TacticalGroupRuleFilter"]


def dump(obj, label):
    print("=" * 100)
    print(label, "path_id", obj.path_id)
    try:
        t = obj.read_typetree()
    except Exception as exc:  # noqa: BLE001
        print("typetree KO:", exc)
        raw = obj.get_raw_data()
        print("raw", len(raw), raw[:400].hex(" "))
        return
    print(json.dumps(t, indent=1, ensure_ascii=False, default=str)[:8000])
    raw = obj.get_raw_data()
    print("raw", len(raw), ":", raw[:600].hex(" "))


for field in fields:
    pptr = tree.get(field)
    print("\n###", field, "->", pptr)
    if pptr is None:
        continue
    path_id = getattr(pptr, "m_PathID", 0)
    if not path_id:
        print("  (reference nulle)")
        continue
    target = by_id.get(path_id)
    if target is None:
        print("  path_id absent du fichier")
        continue
    dump(target, field)
