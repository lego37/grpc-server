import re
d=open("CosmeticItems_fr-FR.asset.raw","rb").read()
for m in re.finditer(rb"[\x20-\x7e\xc0-\xff]{2,200}", d):
    try:
        s=m.group().decode("utf-8")
    except Exception:
        continue
    print("%04x %r" % (m.start(), s))
