import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGameManagers.unity"
txt=open(p,encoding='utf-8',errors='replace').read()
objs={}
for m in re.finditer(r'^--- !u!(\d+) &(\d+)\n(.*?)(?=^--- |\Z)',txt,re.M|re.S):
    objs[m.group(2)]=(int(m.group(1)),m.group(3))
gos={}
for oid,(cls,b) in objs.items():
    if cls!=1: continue
    nm=re.search(r'^  m_Name: (.*)$',b,re.M)
    act=re.search(r'^  m_IsActive: (\d)$',b,re.M)
    gos[oid]={'name':nm.group(1).strip() if nm else '?','active':act.group(1) if act else '?','comps':re.findall(r'- component: \{fileID: (\d+)\}',b)}
def f(b,k):
    m=re.search(r'^  '+re.escape(k)+r': (.*)$',b,re.M); return m.group(1).strip() if m else None
print('GO',len(gos))
for oid,g in gos.items():
    canv=[c for c in g['comps'] if c in objs and objs[c][0] in (223,224)]
    if not canv and g['name'] not in ('MainCanvas',): continue
    print('='*80); print('GO',oid,g['name'],'active',g['active'])
    for c in g['comps']:
        cls,b=objs.get(c,(0,''))
        s=re.search(r'm_Script: \{fileID: (-?\d+)',b)
        keys=[k for k in re.findall(r'^  ([A-Za-z_][A-Za-z0-9_<>`]*):',b,re.M) if not k.startswith('m_')]
        if cls in (223,224) or s:
            print('  comp',c,'class',cls,'script',s.group(1) if s else '?','keys',keys[:8])
            if cls==223:
                print('     render',f(b,'m_RenderMode'),'pos',f(b,'m_Position'),'size',f(b,'m_SizeDelta'),'scale',f(b,'m_ScaleFactor'))
            if cls==224:
                print('     rect size',f(b,'m_SizeDelta'),'scale',f(b,'m_LocalScale'))
