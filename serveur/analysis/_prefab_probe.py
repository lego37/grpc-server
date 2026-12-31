"""Probe: dump the MonoBehaviour script class names from one Addressables bundle."""
import sys
import UnityPy

B = sys.argv[1] if len(sys.argv) > 1 else (
    r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data"
    r"\StreamingAssets\aa\StandaloneWindows64\b4db037eef029a3807aada7f12f1ecdc.bundle"
)

env = UnityPy.load(B)
mono = {}          # path_id -> class name
for o in env.objects:
    if o.type.name == "MonoScript":
        try:
            d = o.read()
            mono[o.path_id] = getattr(d, "m_ClassName", "?")
        except Exception as e:
            mono[o.path_id] = "ERR:%s" % e

print("MonoScript in bundle:", len(mono))
for k, v in list(mono.items())[:40]:
    print("  script", k, v)

n = 0
for o in env.objects:
    if o.type.name != "MonoBehaviour":
        continue
    try:
        d = o.read()
    except Exception as e:
        print("MB read error", o.path_id, e)
        continue
    sp = getattr(d, "m_Script", None)
    name = None
    if sp is not None:
        pid = getattr(sp, "m_PathID", None)
        name = mono.get(pid)
    n += 1
    if n <= 20:
        print("MB", o.path_id, "script", getattr(sp, "m_PathID", None),
              getattr(sp, "m_FileID", None), "->", name)
print("MonoBehaviour count:", n)
