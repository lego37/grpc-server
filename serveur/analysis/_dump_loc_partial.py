import os,re
root=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGame\Localization"
for d in sorted(os.listdir(root)):
    p=os.path.join(root,d)
    if not os.path.isdir(p): continue
    for loc in ['it-IT','nl-BE','pl-PL','ru-RU','sv-SE','zh-HK','pt-PT']:
        f=os.path.join(p,f'{d.replace("Localization","")}_{loc}.asset')
        # actual prefix varies; find file ending _loc.asset
        cand=[x for x in os.listdir(p) if x.endswith(f'_{loc}.asset')]
        if not cand: continue
        t=open(os.path.join(p,cand[0]),encoding='utf-8',errors='replace').read()
        n=t.count('  - m_Id:')
        if n: print(f'{d:34} {loc:6} {n}')
