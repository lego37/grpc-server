import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\UIPrefabTable.asset"
t=open(p,encoding='utf-8',errors='replace').read()
# split elements
parts=re.split(r'^  - _id: ',t,flags=re.M)
for part in parts[1:]:
    m=re.match(r'(\d+)\n(.*?)(?=^  - _id: |\Z)',part,re.M|re.S)
    if not m: continue
    i=m.group(1); b=m.group(2)
    if i not in ('1','4','15','89','107','121','129','143','145','157'): continue
    typ=re.search(r'_typeName: (.*)',b)
    guid=re.search(r'm_AssetGUID: ([0-9a-f]*)',b)
    keys={k:v.strip() for k,v in re.findall(r'^    ([A-Za-z_][A-Za-z0-9_]*): (.*)$',b,re.M)}
    print('='*80); print('id',i,'type',typ.group(1) if typ else None,'guid',guid.group(1) if guid else None)
    for k in ('TakeByType','DebugOnly'):
        if k in keys: print(' ',k,keys[k])
    pim=re.search(r'PoolInfo:\n(.*?)(?=\n    [A-Za-z_]|\Z)',b,re.S)
    if pim: print(' PoolInfo',pim.group(1).replace('\n',' | ')[:500])
