import re,os,json
root=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets"
t=open(os.path.join(root,'UIPrefabTable.asset'),encoding='utf-8',errors='replace').read()
blocks=re.split(r'\n  - _id: ',t)[1:]
g2a=dict(l.split('\t') for l in open('_catalog_guid_addr.tsv',encoding='utf-8').read().splitlines())
tab={}
for b in blocks:
    i=int(b.split('\n',1)[0].strip())
    g=re.search(r'm_AssetGUID:\s*([0-9a-f]*)',b).group(1)
    ty=re.search(r'_typeName:\s*([^,\n]+)',b).group(1)
    tab[i]={'guid':g,'type':ty,'addr':g2a.get(g,'?')}
json.dump({str(k):v for k,v in tab.items()},open('_uiprefab_table.json','w'),indent=1)
print('entries',len(tab),'resolved',sum(1 for v in tab.values() if v['addr']!='?'))
for i,v in sorted(tab.items()):
    print(f"{i:>4} {v['type'].split('.')[-1]:<44} {v['addr']}")
