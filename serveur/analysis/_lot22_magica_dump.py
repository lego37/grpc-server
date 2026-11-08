"""Dump compact des composants MagicaCloth2 d'un bundle (LOT-22).

Usage : python -u _lot22_magica_dump.py
"""
import struct

import UnityPy

B = (r"E:\Battle Aces (Beta)\default\Battle Aces_Data\StreamingAssets\aa"
     r"\StandaloneWindows64\7109ff765ba1e87e7028140b1bca99c6.bundle")

WANT = ("MagicaCloth", "MagicaSettings", "MagicaWindZone",
        "MagicaCapsuleCollider", "MagicaSphereCollider")


def walk(d, depth=0, maxd=2, out=None):
    for k, v in vars(d).items():
        if k.startswith("m_") or k == "object_reader" or k == "__node__":
            continue
        if hasattr(v, "__dict__") and not isinstance(v, (str, bytes)):
            if depth < maxd:
                out.append("  " * depth + "%s:" % k)
                walk(v, depth + 1, maxd, out)
        else:
            s = str(v)
            out.append("  " * depth + "%s = %s" % (k, s[:90]))


def main():
    env = UnityPy.load(B)
    sm = {o.path_id: getattr(o.read(), "m_ClassName", None)
          for o in env.objects if o.type.name == "MonoScript"}
    seen = set()
    for o in env.objects:
        if o.type.name != "MonoBehaviour":
            continue
        raw = o.get_raw_data()
        pid = struct.unpack_from("<q", raw, 20)[0]
        cls = sm.get(pid)
        if cls not in WANT or cls in seen:
            continue
        seen.add(cls)
        d = o.read()
        print("=" * 70)
        print(cls, "(MB path", o.path_id, ")")
        out = []
        for field in ("serializeData", "serializeData2"):
            if hasattr(d, field):
                out.append("-- " + field)
                walk(getattr(d, field), 0, 2, out)
        print("\n".join(out[:60]))


if __name__ == "__main__":
    main()
