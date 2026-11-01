import json
import UnityPy

path = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\c072a1a956f8f9f33c43dc30422eafb5.bundle"
env = UnityPy.load(path)

targets = []
for obj in env.objects:
    if obj.type.name == "MonoBehaviour":
        try:
            d = obj.read_typetree()
        except Exception as e:
            continue
        name = d.get("m_Name", "")
        if name in ("SG_UiBlur", "SG_UIHologram", "SG_UI_Portrait", "SG_UiMinimap"):
            targets.append((obj.path_id, name, d))

for pid, name, d in targets:
    print("==", name, pid, "keys", list(d.keys()))
    print("script", d.get("m_Script"))
    print("size", len(json.dumps(d)))
    for k, v in d.items():
        if isinstance(v, (str, int, float, bool)) or v is None:
            print(" ", k, "=", repr(v)[:120])
        elif isinstance(v, list):
            print(" ", k, "list", len(v), "first", repr(v[0])[:200] if v else "")
        elif isinstance(v, dict):
            print(" ", k, "dict keys", list(v.keys())[:20])
