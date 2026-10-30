import os,re
root=r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets"
g='b0e7222a4cba37e4db5597f48c5ec133'
for dp,dn,fn in os.walk(root):
    for f in fn:
        if f.endswith('.meta'):
            p=os.path.join(dp,f)
            try: head=open(p,encoding='utf-8',errors='replace').read(300)
            except: continue
            if g in head: print(p[:-5])
