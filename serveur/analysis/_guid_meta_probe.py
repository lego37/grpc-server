import re,os
root=r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets"
# find .cs.meta with guid dd44eea2 or metas whose guid matches; also list files by guid
g2f={}
for dp,dn,fn in os.walk(root):
    for f in fn:
        if f.endswith('.meta'):
            p=os.path.join(dp,f)
            try: head=open(p,encoding='utf-8',errors='replace').read(400)
            except: continue
            m=re.search(r'guid: ([0-9a-f]{32})',head)
            if m: g2f.setdefault(m.group(1),[]).append(p[:-5])
for g in ('dd44eea2348736c5433002f2f1066f5a','d3e719b59ab71ba3f6b398058c866280','647b9a97cc0dcdc04e735344a7d7d8b3','6eb707c38b47581331543c5818683537'):
    print(g,'->',len(g2f.get(g,[])))
    for p in g2f.get(g,[])[:10]: print('   ',p)
