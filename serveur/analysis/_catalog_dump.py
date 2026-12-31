"""Regenere la correspondance GUID -> asset depuis le catalogue Addressables.

Remplace `_catalog_guid_addr.tsv` (produit par une regex approximative qui
decale les paires adresse/guid : voir LEDGER/02_erreurs).

Sortie : `_catalog_guid_path.tsv` (guid<TAB>chemin) + resume.

Usage : python -u _catalog_dump.py
"""
import base64
import json
import os
import re
import struct

A = os.path.dirname(os.path.abspath(__file__))
CAT = (r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data"
       r"\StreamingAssets\aa\catalog.json")
OUT = os.path.join(A, "_catalog_guid_path.tsv")
HEX32 = re.compile(r"^[0-9a-f]{32}$")


def read_keys(blob):
    """[int32 count] puis [byte type][int32 len][len octets] repetes."""
    keys = {}
    count = struct.unpack_from("<i", blob, 0)[0]
    i = 4
    for _ in range(count):
        if i + 5 > len(blob):
            break
        i += 1
        ln = struct.unpack_from("<i", blob, i)[0]
        i += 4
        if ln < 0 or i + ln > len(blob):
            break
        keys[i - 5] = blob[i:i + ln].decode("utf-8", "replace")
        i += ln
    return keys


def read_buckets(blob):
    """int32 count ; par bucket : int32 offsetCle, int32 n, int32[] entrees."""
    count = struct.unpack_from("<i", blob, 0)[0]
    out = []
    i = 4
    for _ in range(count):
        off, cnt = struct.unpack_from("<ii", blob, i)
        i += 8
        ents = struct.unpack_from("<%di" % cnt, blob, i) if cnt else ()
        i += 4 * cnt
        out.append((off, ents))
    return out


def entry_internal_id(ed, index):
    """m_EntryDataString : int32 count ; 7 int32 par entree ; [0]=internalId."""
    return struct.unpack_from("<i", ed, 4 + 28 * index)[0]


def main():
    cat = json.load(open(CAT, encoding="utf-8"))
    keys = read_keys(base64.b64decode(cat["m_KeyDataString"]))
    buckets = read_buckets(base64.b64decode(cat["m_BucketDataString"]))
    ed = base64.b64decode(cat["m_EntryDataString"])
    internal = cat["m_InternalIds"]

    rows = []
    for off, ents in buckets:
        key = keys.get(off, "")
        if not HEX32.match(key):
            continue
        for e in ents:
            iid = entry_internal_id(ed, e)
            path = internal[iid] if 0 <= iid < len(internal) else "?"
            rows.append((key, path))

    with open(OUT, "w", encoding="utf-8", newline="\n") as f:
        for guid, path in sorted(rows):
            f.write("%s\t%s\n" % (guid, path))
    print("# %d associations GUID -> chemin (%d cles GUID) -> %s"
          % (len(rows), len(set(g for g, _ in rows)), OUT))


if __name__ == "__main__":
    main()
