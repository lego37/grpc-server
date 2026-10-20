import os, sys
roots = [r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data"]
pats = [b"Losing Bot", b"AIProfile", b"Proving Grounds Bot", b"Easy Bot"]
for root in roots:
    for dp, dn, fn in os.walk(root):
        for f in fn:
            p = os.path.join(dp, f)
            try:
                if os.path.getsize(p) > 200*1024*1024: continue
                data = open(p,"rb").read()
            except Exception:
                continue
            for pat in pats:
                i = data.find(pat)
                if i >= 0:
                    print(p, "|", pat.decode(), "| offset", i)
