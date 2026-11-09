"""Liste et inspecte les prefabs d'un bundle Addressables (UnityPy).

Usage : python -u _bundle_prefabs.py <bundle> [filtre_nom]
"""
import os
import sys

import UnityPy

BUNDLE = sys.argv[1] if len(sys.argv) > 1 else (
    r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data"
    r"\StreamingAssets\aa\StandaloneWindows64"
    r"\b482ef54130bbeff0b14ddaf99bf4498.bundle")
FILTER = sys.argv[2] if len(sys.argv) > 2 else "Hunter"


def main():
    env = UnityPy.load(BUNDLE)
    print("bundle:", os.path.basename(BUNDLE))
    print("objets:", len(env.objects))
    counts = {}
    prefabs = []
    for obj in env.objects:
        type_name = obj.type.name
        counts[type_name] = counts.get(type_name, 0) + 1
        if type_name != "GameObject":
            continue
        try:
            data = obj.read()
            name = getattr(data, "m_Name", "")
        except Exception as e:
            name = "<err:%s>" % e
        if FILTER.lower() in str(name).lower():
            # remonte au root du prefab (m_Transform -> m_Father == 0)
            prefabs.append((obj.path_id, name))
    print("types:", ", ".join("%s=%d" % kv for kv in
                              sorted(counts.items(), key=lambda kv: -kv[1])[:12]))
    print("GameObject contenant '%s': %d" % (FILTER, len(prefabs)))
    for pid, name in prefabs[:80]:
        print("  %-24s pathId=%d" % (name, pid))


if __name__ == "__main__":
    main()
