import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\RGame\Scenes\Maps\RGameMenuScene\RGameMenuScene.unity"
txt=open(p,encoding='utf-8',errors='replace').read()
objs={}
for m in re.finditer(r'^--- !u!(\d+) &(\d+)\n(.*?)(?=^--- |\Z)',txt,re.M|re.S):
    objs[(int(m.group(1)),m.group(2))]=m.group(3)
print('objects',len(objs))
roots=[]
for (cls,oid),b in objs.items():
    if cls==1:
        nm=re.search(r'^  m_Name: (.*)$',b,re.M).group(1).strip()
        tr=re.search(r'- component: \{fileID: (\d+)\}',b)
        # find transform father
        father=None
        for (c2,o2),b2 in objs.items():
            if c2 in (4,224) and re.search(r'm_GameObject: \{fileID: '+oid+r'\}',b2):
                fm=re.search(r'm_Father: \{fileID: (\d+)\}',b2)
                father=fm.group(1) if fm else None
                break
        roots.append((oid,nm,father))
print('gameobjects',len(roots))
for oid,nm,father in roots:
    if father in (None,'0'):
        print('ROOT',oid,nm)
        b=objs[(1,oid)]
        comps=re.findall(r'- component: \{fileID: (\d+)\}',b)
        for c in comps:
            for (cls,o2),b2 in objs.items():
                if o2==c:
                    keys=[k for k in re.findall(r'^  ([A-Za-z_][A-Za-z0-9_<>`]*):',b2,re.M) if not k.startswith('m_')]
                    print('   comp',c,'class',cls,'keys',keys[:20])
                    break
