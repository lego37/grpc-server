"""Dump cible d'une zone de parameter blob SSU."""
import struct

import lz4.block
import UnityPy

BUNDLE = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\2fa2b6e70fed51f3d26c422052c7443a.bundle"
SHADER = "Sprite Shaders Ultimate/GUI SSU"

env = UnityPy.load(BUNDLE)
for obj in env.objects:
    if obj.type.name != "Shader":
        continue
    d = obj.read_typetree()
    pf = d.get("m_ParsedForm") or {}
    if pf.get("m_Name") != SHADER:
        continue
    raw = lz4.block.decompress(bytes(d["compressedBlob"]), uncompressed_size=int(d["decompressedLengths"][0][0]))
    n = struct.unpack_from("<I", raw, 0)[0]
    ents = [struct.unpack_from("<III", raw, 4 + 12 * i)[:2] for i in range(n)]
    for idx, start, end in ((71, 0x1d0, 0x2a0), (84, 0x50, 0x90), (77, 0x600, 0x680)):
        off, size = ents[idx]
        data = raw[off:off + size]
        print("=====", idx, "size", size)
        for i in range(start, min(end, len(data)), 4):
            word = struct.unpack_from("<I", data, i)[0]
            asc = "".join(chr(b) if 32 <= b < 127 else "." for b in data[i:i + 4])
            print("%04x %10d %s" % (i, word, asc))
    break
