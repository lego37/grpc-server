"""Dump les ScriptableObjects de debug fuzzy (AIArmyDebug, filtres, collections).

Preuve de sérialisation : les champs `[SerializeField]` du code managé doivent
se retrouver dans le typetree Unity, et les listes doivent contenir les noms
d'enums attendus.

Usage :
    python -u _utils_dump_fuzzy.py
"""
import json
import os

import UnityPy

B = (r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data"
     r"\StreamingAssets\aa\StandaloneWindows64"
     r"\22afcd27e427dc74c718d35a50f695e4.bundle")
OUT = os.path.dirname(os.path.abspath(__file__))
WANT = ("AIArmyDebug", "RuleFilter", "RuleNameCollection")

env = UnityPy.load(B)
found = 0
for path, pptr in sorted(env.container.items(), key=lambda kv: kv[0]):
    if not any(w in path for w in WANT):
        continue
    obj = pptr.read()
    found += 1
    try:
        tree = obj.read_typetree()
    except Exception:  # noqa: BLE001 - certains objets sont deja deserialises
        tree = {k: v for k, v in vars(obj).items() if not k.startswith("_")}
    if not isinstance(tree, dict):
        tree = {"value": str(tree)}
    name = tree.get("m_Name", "?")
    print("=" * 100)
    print("ASSET", path)
    print("NAME", name)
    print("SCRIPT", tree.get("m_Script", {}))
    print(json.dumps(tree, indent=1, ensure_ascii=False, default=str)[:6000])
print("total", found)
