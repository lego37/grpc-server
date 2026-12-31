"""Parse le catalogue Addressables retail et resout une cle -> asset.

Format `catalog.json` (Addressables) :
  m_KeyDataString  : table d'octets : [int32 len][len octets] repetes (cles)
  m_BucketDataString : int32 bucketCount ; par bucket : int32 offsetCle (dans
      m_KeyDataString), int32 entryCount, int32[] entryIndices
  m_EntryDataString : int32 entryCount ; par entree : int32 internalIdIndex,
      int32 providerIdIndex, int32 dependencyKeyIndex, int32 depHash,
      int32 dependencyCount, int32 dataIndex
  m_InternalIds    : liste de chaines (bundle ou chemin)
  m_ProviderIds    : liste de chaines (provider)
  m_ExtraDataString: donnees provider (offset par entree)

Usage : python -u _catalog_parse.py <cle> [<cle> ...]
         (cle = adresse OU guid 32-hex, insensible a la casse)
"""
import base64
import json
import struct
import sys

CAT = (r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data"
       r"\StreamingAssets\aa\catalog.json")


def read_keys(blob):
    """[int32 count] puis [byte type][int32 len][len bytes] repetes."""
    keys = {}
    count = struct.unpack_from("<i", blob, 0)[0]
    i = 4
    for _ in range(count):
        if i + 5 > len(blob):
            break
        i += 1                                   # byte type (0 = string)
        ln = struct.unpack_from("<i", blob, i)[0]
        i += 4
        if ln < 0 or i + ln > len(blob):
            break
        keys[i] = (blob[i:i + ln].decode("utf-8", "replace"),
                   i - 5, i - 4)           # (valeur, offset type, offset len)
        i += ln
    return keys


def read_buckets(blob):
    count = struct.unpack_from("<i", blob, 0)[0]
    buckets = []
    i = 4
    for _ in range(count):
        off, cnt = struct.unpack_from("<ii", blob, i)
        i += 8
        entries = list(struct.unpack_from("<%di" % cnt, blob, i)) if cnt else []
        i += 4 * cnt
        buckets.append((off, entries))
    return buckets


def read_entries(blob):
    """[int32 count] puis 7 int32 par entree."""
    count = struct.unpack_from("<i", blob, 0)[0]
    entries = []
    i = 4
    for _ in range(count):
        internal, provider, dep_key, dep_hash, a, b, c = \
            struct.unpack_from("<7i", blob, i)
        i += 28
        entries.append((internal, provider, dep_key, dep_hash, a, b, c))
    return entries


def main():
    cat = json.load(open(CAT, encoding="utf-8"))
    keys = read_keys(base64.b64decode(cat["m_KeyDataString"]))
    by_off = {v[1]: v[0] for v in keys.values()}
    by_off.update({v[2]: v[0] for v in keys.values()})
    buckets = read_buckets(base64.b64decode(cat["m_BucketDataString"]))
    entries = read_entries(base64.b64decode(cat["m_EntryDataString"]))
    internal = cat["m_InternalIds"]
    providers = cat["m_ProviderIds"]
    print("# cles=%d buckets=%d entrees=%d internalIds=%d"
          % (len(keys), len(buckets), len(entries), len(internal)))

    # index cle (insensible a la casse) -> entrees
    by_key = {}
    for off, ents in buckets:
        name = by_off.get(off)
        if name is None:
            continue
        by_key.setdefault(name.lower(), []).extend(ents)

    for want in sys.argv[1:]:
        ents = by_key.get(want.lower())
        print("\n== %s ==" % want)
        if not ents:
            print("  (cle absente du catalogue)")
            continue
        for e in sorted(set(ents)):
            internal_id, provider_id, _dk, _dh, _a, _b, _c = entries[e]
            path = internal[internal_id] if 0 <= internal_id < len(internal) \
                else "?"
            prov = providers[provider_id] if 0 <= provider_id < len(providers) \
                else "?%d" % provider_id
            print("  entry=%d provider=%s" % (e, prov.split(".")[-1]))
            print("    internalId[%d] = %s" % (internal_id, path))


if __name__ == "__main__":
    main()
