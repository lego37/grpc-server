"""Verifie l'EntitlementKey retail d'une CosmeticDefinition (bundle 37822).

Lit le MonoBehaviour nomme `m_Name` dans le bundle, affiche les 0xA0 premiers
octets apres l'en-tete et cherche la valeur d'entitlement attendue.

Usage : python -u _retail_cosmetic_ent.py <Cosmetic_Army_002_Corona> [expected]
"""
import json
import os
import struct
import sys

import UnityPy

A = r"E:\Battle Aces (Beta)\work\serveur\analysis"
AA = (r"E:\Battle Aces (Beta)\default\Battle Aces_Data"
      r"\StreamingAssets\aa\StandaloneWindows64")


def main():
    name = sys.argv[1] if len(sys.argv) > 1 else "Cosmetic_Army_002_Corona"
    expected = int(sys.argv[2]) if len(sys.argv) > 2 else 39
    amap = json.load(open(os.path.join(A, "assets_map.json"), encoding="utf-8"))
    hit = None
    for k, v in amap.items():
        if k.endswith("/%s.asset" % name):
            hit = (k, v)
            break
    print("asset:", hit)
    if not hit:
        return
    bundle = os.path.join(AA, hit[1])
    env = UnityPy.load(bundle)
    for o in env.objects:
        if o.type.name != "MonoBehaviour":
            continue
        try:
            d = o.read()
        except Exception:
            continue
        if getattr(d, "m_Name", None) != name:
            continue
        raw = o.get_raw_data()
        print("MB", o.path_id, "len", len(raw))
        hdr = raw[:0x1C]
        body = raw[0x1C:0x1C + 0xB0]
        print("body hex:", body.hex())
        found = []
        for off in range(0, len(raw) - 4, 4):
            v = struct.unpack_from("<I", raw, off)[0]
            if v == expected:
                found.append(hex(off))
        print("uint32 == %d aux offsets :" % expected, found)
        return


if __name__ == "__main__":
    main()