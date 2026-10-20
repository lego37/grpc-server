import struct, json
d = open(r"E:\Battle Aces (Beta)\work\serveur\analysis\AIProfileTable.raw","rb").read()
pos = 0x30
count = struct.unpack_from("<i", d, pos)[0]; pos += 4
print("count =", count)
def rd_str(p):
    n = struct.unpack_from("<i", d, p)[0]; p += 4
    s = d[p:p+n].decode("utf-8", "replace"); p += n
    p = (p + 3) & ~3
    return s, p
rows = []
for i in range(count):
    key, enable, gmode = struct.unpack_from("<iii", d, pos); pos += 12
    name, pos = rd_str(pos)
    f1, p1 = struct.unpack_from("<iq", d, pos); pos += 12
    f2, p2 = struct.unpack_from("<iq", d, pos); pos += 12
    rows.append(dict(key=key, enable=enable, game_mode=gmode, name=name,
                     config=("%d:%d" % (f1, p1 & 0xFFFFFFFFFFFFFFFF)),
                     tuning=("%d:%d" % (f2, p2 & 0xFFFFFFFFFFFFFFFF))))
print("lus:", len(rows), "| reste:", len(d)-pos)
for r in rows:
    print("%4d  gm=%-2d en=%d  %-45s  cfg=%-22s tun=%s" %
          (r["key"], r["game_mode"], r["enable"], r["name"], r["config"],
           r["tuning"] if r["tuning"].endswith("0") else r["tuning"]))
json.dump(rows, open(r"E:\Battle Aces (Beta)\work\serveur\analysis\ai_profiles.json","w",encoding="utf-8"), indent=1)
