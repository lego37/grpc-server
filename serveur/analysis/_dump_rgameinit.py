import re
for p in [r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGame\Scenes\System\RGameInit.unity"]:
    print('='*90); print(p)
    txt=open(p,encoding='utf-8',errors='replace').read()
    gos={}
    for m in re.finditer(r'^--- !u!1 &(\d+)\n(.*?)(?=^--- )',txt,re.M|re.S):
        nm=re.search(r'^  m_Name: (.*)$',m.group(2),re.M)
        act=re.search(r'^  m_IsActive: (\d)$',m.group(2),re.M)
        comps=re.findall(r'- component: \{fileID: (\d+)\}',m.group(2))
        gos[m.group(1)]={'name':nm.group(1).strip() if nm else '?','active':act.group(1) if act else '?','comps':comps}
    for oid,g in gos.items():
        print('GO',oid,g['name'],'active',g['active'])
        for c in g['comps']:
            cm=re.search(r'^--- !u!(\d+) &'+c+r'\n(.*?)(?=^--- )',txt,re.M|re.S)
            if not cm: continue
            cls=int(cm.group(1)); b=cm.group(2)
            s=re.search(r'm_Script: \{fileID: (-?\d+), guid: ([0-9a-f]+)',b)
            keys=[k for k in re.findall(r'^  ([A-Za-z_][A-Za-z0-9_<>`]*):',b,re.M) if not k.startswith('m_')]
            if keys or s:
                print('   comp',c,'class',cls,'script',s.group(1) if s else None,'keys',keys[:12])
