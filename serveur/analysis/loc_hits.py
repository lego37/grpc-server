import re
out=open("loc_hits.txt","w",encoding="utf-8")
for fn in ("Units_fr-FR.asset.raw","CosmeticItems_fr-FR.asset.raw"):
    d=open(fn,"rb").read()
    out.write("=== %s\n"%fn)
    for m in re.finditer(rb"[\x20-\x7e\xc0-\xff]{3,160}", d):
        s=m.group().decode("utf-8","replace")
        if re.search(r"ultra|ultime|QG|command|78", s, re.I):
            out.write("%s %r\n" % (hex(m.start()), s))
out.close()
