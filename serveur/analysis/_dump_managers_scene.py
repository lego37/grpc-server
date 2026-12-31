import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\RGameManagers.unity"
txt=open(p,encoding='utf-8',errors='replace').read()
objs={}
for m in re.finditer(r'^--- !u!(\d+) &(\d+)\n(.*?)(?=^--- |\Z)',txt,re.M|re.S):
    objs[m.group(2)]=(int(m.group(1)),m.group(3))
gos={}
for oid,(cls,b) in objs.items():
    if cls==1:
        nm=re.search(r'^  m_Name: (.*)$',b,re.M)
        act=re.search(r'^  m_IsActive: (\d)$',b,re.M)
        comps=re.findall(r'- component: \{fileID: (\d+)\}',b)
        gos[oid]={'name':nm.group(1).strip() if nm else '?','active':act.group(1) if act else '?','comps':comps}
def comp_info(cid):
    cls,b=objs.get(cid,(0,''))
    s=re.search(r'm_Script: \{fileID: (-?\d+), guid: ([0-9a-f]+)',b)
    keys=[k for k in re.findall(r'^  ([A-Za-z_][A-Za-z0-9_<>`]*):',b,re.M) if not k.startswith('m_')]
    return cls,(s.group(1) if s else None),(s.group(2) if s else None),keys
def rtext(b,key):
    m=re.search(r'^  '+re.escape(key)+r': (.*)$',b,re.M)
    return m.group(1).strip() if m else None
print('GO count',len(gos))
for oid,g in gos.items():
    print('='*100); print('GO',oid,g['name'],'active',g['active'])
    for c in g['comps']:
        cls,s,g2,keys=comp_info(c)
        if cls in (1,): continue
        extra=''
        if cls in (223,): # Canvas
            extra=' renderMode=%s scale=%s pos=%s size=%s'%(rtext(objs[c][1],'m_RenderMode'),rtext(objs[c][1],'m_ScaleFactor'),rtext(objs[c][1],'m_Position'),rtext(objs[c][1],'m_SizeDelta'))
        print('   comp',c,'class',cls,'script',s,'guid',g2,'keys',keys[:10],extra)
