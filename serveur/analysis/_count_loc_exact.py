import os,re
root=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGame\Localization"
keys=0; entries=0; colls=0; locales=set()
for d in sorted(os.listdir(root)):
    p=os.path.join(root,d)
    if not os.path.isdir(p): continue
    shared=[f for f in os.listdir(p) if 'Shared Data' in f and f.endswith('.asset')]
    if shared:
        t=open(os.path.join(p,shared[0]),encoding='utf-8',errors='replace').read()
        keys+=t.count('  - m_Id:')
        colls+=1
    for f in os.listdir(p):
        m=re.search(r'_([a-zA-Z]{2}-[a-zA-Z0-9]{2,3})\.asset$',f)
        if not m: continue
        locales.add(m.group(1))
        t=open(os.path.join(p,f),encoding='utf-8',errors='replace').read()
        entries+=t.count('  - m_Id:')
print('collections',colls,'keys',keys,'locales',len(locales),'entries',entries)
print(sorted(locales))
