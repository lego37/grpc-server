import os
roots=[r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0", r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2", r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6", r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1"]
g='b0e7222a4cba37e4db5597f48c5ec133'
for root in roots:
    hits=[]
    for dp,dn,fn in os.walk(root):
        for f in fn:
            p=os.path.join(dp,f)
            if os.path.getsize(p)>3_000_000: continue
            try: data=open(p,'rb').read()
            except: continue
            if g.encode() in data: hits.append(p)
    print('===',root,len(hits))
    for h in hits[:20]: print('  ',h)
