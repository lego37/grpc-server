import os,re,collections
root=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGame\Localization"
stats=collections.defaultdict(lambda:[0,0])
for d in sorted(os.listdir(root)):
    p=os.path.join(root,d)
    if not os.path.isdir(p): continue
    for f in os.listdir(p):
        m=re.match(r'.+_([a-zA-Z]{2}-[a-zA-Z0-9]{2,3})\.asset$',f)
        if not m: continue
        t=open(os.path.join(p,f),encoding='utf-8',errors='replace').read()
        n=t.count('  - m_Id:')
        stats[m.group(1)][0]+=1
        stats[m.group(1)][1]+=n
for loc in sorted(stats):
    print(f'{loc:8} files={stats[loc][0]:2} entries={stats[loc][1]}')
