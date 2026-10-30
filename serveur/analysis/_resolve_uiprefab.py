import os,re,json
# map guids -> project asset path
root=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets"
g2p={}
for dp,dn,fn in os.walk(root):
    for f in fn:
        if f.endswith('.meta'):
            p=os.path.join(dp,f)
            try: head=open(p,encoding='utf-8',errors='replace').read(400)
            except: continue
            m=re.search(r'guid:\s*([0-9a-f]{32})',head)
            if m: g2p[m.group(1)]=p[:-5]
print('meta index:',len(g2p))
# parse UIPrefabTable
t=open(os.path.join(root,'UIPrefabTable.asset'),encoding='utf-8',errors='replace').read()
blocks=re.split(r'\n  - _id: ',t)[1:]
tab={}
for b in blocks:
    i=int(b.split('\n',1)[0].strip())
    g=re.search(r'm_AssetGUID:\s*([0-9a-f]*)',b).group(1)
    ty=re.search(r'_typeName:\s*([^,\n]+)',b).group(1)
    tab[i]={'guid':g,'type':ty,'path':g2p.get(g,'?')}
missing=[i for i,v in tab.items() if v['path']=='?']
print('entries:',len(tab),'unresolved:',len(missing))
for i in sorted(missing): print('  MISSING',i,tab[i]['guid'],tab[i]['type'])
print()
# list screens (types with MainScreen/Screen/Dialog/Menu)
for i,v in sorted(tab.items()):
    if any(x in v['type'] for x in ('Screen','Dialog','Menu','Content','ReplayController')):
        print(f"{i:>4} {v['type'].split('.')[-1]:<42} {os.path.basename(v['path'])}")
json.dump({str(k):v for k,v in tab.items()},open('_uiprefab_table.json','w'),indent=1)
