"""Decode le corps serialise brut des ScriptableObjects fuzzy.

Layout MonoBehaviour : m_GameObject(PPtr) m_Enabled(int32) m_Script(PPtr)
m_Name(string) puis champs de la classe, alignes sur 4.

On lit les listes : int32 count, puis count elements (string = int32 len +
chars aligne 4 ; PPtr = int32 fileID + int64 pathID = 12 octets).

Usage : python -u _utils_decode_fuzzy.py
"""
import os
import struct

import UnityPy

B = os.environ.get("BA_BUNDLE", (
    r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data"
    r"\StreamingAssets\aa\StandaloneWindows64"
    r"\22afcd27e427dc74c718d35a50f695e4.bundle"))
TARGETS = [
    "HQRuleFilter.asset",
    "TacticalGroupRuleFilter.asset",
    "TacticalGroupRuleFilterAirDefenselessOnly.asset",
    "RuleNameCollectionHQInput.asset",
    "RuleNameCollectionHQOutput.asset",
    "RuleNameCollectionTacticalGroupInput.asset",
    "RuleNameCollectionTacticalGroupOutput.asset",
]


def align4(o):
    return (o + 3) & ~3


def read_string(raw, o):
    n = struct.unpack_from("<i", raw, o)[0]
    o += 4
    s = raw[o:o + n].decode("utf-8", "replace")
    return s, align4(o + n)


env = UnityPy.load(B)
for want in TARGETS:
    obj = None
    for path, pptr in sorted(env.container.items(), key=lambda kv: kv[0]):
        if path.endswith(want):
            obj = pptr.read()
            break
    print("=" * 90)
    if obj is None:
        print("ABSENT", want)
        continue
    raw = obj.object_reader.get_raw_data()
    o = 0
    o += 12            # m_GameObject
    o += 4             # m_Enabled
    o += 12            # m_Script
    name, o = read_string(raw, o)
    print("ASSET", want, "name=", name, "taille=", len(raw), "offset_apres_nom=", o)
    # heuristique : lire jusqu'a epuisement
    while o + 4 <= len(raw):
        pos = o
        cnt = struct.unpack_from("<i", raw, o)[0]
        if cnt < 0 or cnt > 10000:
            print("  @%d count invalide %d, reste %d octets" % (pos, cnt, len(raw) - pos))
            break
        o += 4
        rem = len(raw) - o
        # essaie d'abord une liste de string
        oo = o
        names = []
        ok = True
        for _ in range(cnt):
            if oo + 4 > len(raw):
                ok = False
                break
            n = struct.unpack_from("<i", raw, oo)[0]
            if n < 0 or oo + 4 + n > len(raw):
                ok = False
                break
            names.append(raw[oo + 4:oo + 4 + n].decode("utf-8", "replace"))
            oo = align4(oo + 4 + n)
        if ok and oo <= len(raw):
            print("  @%d LISTE-String count=%d -> %s" % (pos, cnt, names))
            o = oo
            continue
        # sinon liste de PPtr
        if cnt * 12 <= rem:
            ptrs = [struct.unpack_from("<iq", raw, o + 12 * i) for i in range(cnt)]
            print("  @%d LISTE-PPtr count=%d premiers=%s derniers=%s" %
                  (pos, cnt, ptrs[:3], ptrs[-2:]))
            o += cnt * 12
            continue
        print("  @%d indetermine count=%d (reste %d)" % (pos, cnt, len(raw) - pos))
        break
