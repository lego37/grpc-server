import UnityPy
from collections import Counter

path = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\c072a1a956f8f9f33c43dc30422eafb5.bundle"
env = UnityPy.load(path)
print("objects", len(env.objects))
print("containers", len(env.container))
for k in env.container:
    if any(s in k for s in ("SG_", "Shader", "shader")):
        print("C", k)
counts = Counter(obj.type.name for obj in env.objects)
print(counts.most_common(30))
for obj in env.objects:
    if obj.type.name in ("Shader", "MonoBehaviour"):
        try:
            name = obj.read().m_Name
        except Exception:
            name = "?"
        if any(s in str(name) for s in ("SG_", "UiBlur", "Hologram", "Portrait", "Minimap")):
            print("O", obj.type.name, obj.path_id, name)
