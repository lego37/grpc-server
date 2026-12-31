import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGameManagers.unity"
t=open(p,encoding='utf-8',errors='replace').read()
objs={}
for m in re.finditer(r'^--- !u!(\d+) &(\d+)\n(.*?)(?=^--- |\Z)',t,re.M|re.S):
    objs[m.group(2)]=(int(m.group(1)),m.group(3))
def f(b,k,default=None):
    m=re.search(r'^  '+re.escape(k)+r': (.*)$',b,re.M); return m.group(1).strip() if m else default
gos={}
for oid,(cls,b) in objs.items():
    if cls!=1: continue
    gos[oid]={'name':f(b,'m_Name'),'active':f(b,'m_IsActive'),'comps':re.findall(r'- component: \{fileID: (\d+)\}',b)}
# rects and canvases by m_GameObject
rects={}; canv={}
for oid,(cls,b) in objs.items():
    g=f(b,'m_GameObject') or ''
    mm=re.match(r'\{fileID: (\d+)\}',g)
    if not mm: continue
    go=mm.group(1)
    if cls==224: rects[go]=b
    if cls==223: canv[go]=b
for go,g in gos.items():
    if go not in canv: continue
    c=canv[go]; r=rects.get(go,'')
    def rf(k):
        m=re.search(r'^  '+re.escape(k)+r': (.*)$',r,re.M); return m.group(1).strip() if m else '?'
    print(g['name'],'| active',g['active'],'| render',f(c,'m_RenderMode'),'| pp',f(c,'m_PixelPerfect'),'| sortLayer',f(c,'m_SortingLayerID'),'| sortOrder',f(c,'m_SortingOrder'),'| size',rf('m_SizeDelta'),'| scale',rf('m_LocalScale'),'| pos',rf('m_LocalPosition'),'| parent',rf('m_Father'))
    print('   comps:',[(cid,objs.get(cid,(0,''))[0]) for cid in g['comps'] if cid in objs])
