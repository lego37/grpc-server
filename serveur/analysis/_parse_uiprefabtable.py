import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets\UIPrefabTable.asset"
txt=open(p,encoding='utf-8',errors='replace').read()
blocks=re.split(r'\n  - _id: ',txt)[1:]
print('entries:',len(blocks))
for b in blocks:
    i=b.split('\n',1)[0].strip()
    g=re.search(r'm_AssetGUID:\s*([0-9a-f]*)',b)
    t=re.search(r'_typeName:\s*([^,\n]+)',b)
    pool=re.search(r'IsModal:\s*(\d+)\s*\n\s*DefaultCapacity:\s*(\d+)\s*\n\s*MaxSize:\s*(\d+)\s*\n\s*PrewarmAmount:\s*(\d+)',b)
    dbg=re.search(r'DebugOnly:\s*(\d+)',b)
    print(f"{i:>4}  {g.group(1) if g else '?':32}  {t.group(1).split('.')[-1] if t else '?':34} modal={pool.group(1) if pool else '?'} cap={pool.group(2) if pool else '?'}/{pool.group(3) if pool else '?'} pre={pool.group(4) if pool else '?'} dbg={dbg.group(1) if dbg else '?'}")
