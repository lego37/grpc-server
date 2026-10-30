import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\MainMenu.prefab"
txt=open(p,encoding='utf-8',errors='replace').read()
objs={}
for m in re.finditer(r'^--- !u!(\d+) &(\d+)\n(.*?)(?=^--- |\Z)',txt,re.M|re.S):
    objs[m.group(2)]=(int(m.group(1)),m.group(3))
gos={}
for oid,(cls,b) in objs.items():
    if cls==1:
        nm=re.search(r'^  m_Name: (.*)$',b,re.M)
        gos[oid]=(nm.group(1).strip() if nm else '?')
def field(b,k):
    m=re.search(r'^  '+re.escape(k)+r': (.*)$',b,re.M)
    return m.group(1).strip() if m else None
def comps_for(name):
    out=[]
    for oid,(cls,b) in objs.items():
        if cls!=1: continue
        if gos.get(oid)!=name: continue
        for c in re.findall(r'- component: \{fileID: (\d+)\}',b):
            if c in objs:
                out.append((c,objs[c]))
    return out
names=['MainMenu','2DBackground','Vignette','Grid','Grid_Crosses','Glow','BottomFlair','Watermarks','0','GameTitleText','VersionText','PlayButton','PlayContent','GameButtons','GameCurrencyContainer','SCInfoContainer','RightMenus','LeftMenus']
for name in names:
    print('='*100); print('GO',name)
    for cid,(cls,b) in comps_for(name):
        s=re.search(r'm_Script: \{fileID: (-?\d+)',b)
        if cls==223:
            print('  Canvas',b[:500].replace('\n',' | '))
        elif cls==224:
            continue
        elif s:
            keys=[k for k in re.findall(r'^  ([A-Za-z_][A-Za-z0-9_<>`]*):',b,re.M) if not k.startswith('m_')]
            print('  comp',cid,'script',s.group(1),'keys',keys[:20])
            if 'm_Color' in b: print('     color',field(b,'m_Color'))
            if 'm_Sprite' in b: print('     sprite',field(b,'m_Sprite'))
            if 'm_Material' in b: print('     material',field(b,'m_Material'))
            if 'm_text' in b: print('     text',field(b,'m_text')[:80] if field(b,'m_text') else None)
            if 'm_fontAsset' in b: print('     font',field(b,'m_fontAsset'))
            if 'm_fontSize' in b: print('     fontSize',field(b,'m_fontSize'))
        else:
            print('  native class',cls,'keys',[k for k in re.findall(r'^  ([A-Za-z_][A-Za-z0-9_<>`]*):',b,re.M) if not k.startswith('m_')][:10])
