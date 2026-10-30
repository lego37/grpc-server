import json,base64,re
cat=json.load(open(r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json",encoding='utf-8'))
kd=base64.b64decode(cat['m_KeyDataString'])
pat=re.compile(rb'([ -~]{2,})\x00(.{4})([0-9a-f]{32})\x00',re.DOTALL)
pairs=[]
for m in pat.finditer(kd):
    addr=m.group(1).decode('utf-8','replace'); g=m.group(3).decode()
    pairs.append((g,addr))
print('pairs',len(pairs),'unique',len(set(g for g,_ in pairs)))
g2a={}
for g,a in pairs: g2a.setdefault(g,a)
for g in ['134fd6c0ef2546649aab677c394d3c88','b671757343596294293c5c6e7e0901c3','8ae0037be3512194d9b42092bfd12053','cd15749aa3c4c1d4aa599e27504ed02f','eabe65c0c8a47f2498ad45241eea6a53']:
    print(g,'->',g2a.get(g))
with open('_catalog_guid_addr.tsv','w',encoding='utf-8') as f:
    for g,a in sorted(g2a.items()):
        f.write(g+'\t'+a+'\n')
print('prefab addrs',sum(1 for a in g2a.values() if a.endswith('.prefab')))
