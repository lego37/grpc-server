import re
for fn in ("CBT2FreeBattlePassDefinition.asset.raw","CBT2PaidBattlePassDefinition.asset.raw","Battlepass_fr-FR.asset.raw"):
    d=open(fn,"rb").read()
    out=open(fn+".txt","w",encoding="utf-8")
    out.write("=== %s (%d)\n" % (fn,len(d)))
    for off in range(0,len(d),16):
        b=d[off:off+16]
        out.write("%04x  %-47s  %s\n" % (off," ".join("%02x"%x for x in b),"".join(chr(x) if 32<=x<127 else "." for x in b)))
    out.write("\n--- chaines ---\n")
    for m in re.finditer(rb"[\x20-\x7e\xc0-\xff]{3,200}", d):
        try: s=m.group().decode("utf-8")
        except Exception: continue
        out.write("%04x %r\n" % (m.start(), s))
    out.close()
print("ok")
