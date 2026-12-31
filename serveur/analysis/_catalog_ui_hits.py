import re
lines=open('_catalog_guid_addr.tsv',encoding='utf-8').read().splitlines()
addrs=[l.split('\t',1)[1] for l in lines if '\t' in l]
pats=['UIRoot','UICanvas','MenuCanvas','CanvasRoot','Bootstrap','GameRoot','MenuRoot','Startup','UIManager','UIRoot','RootCanvas','MenuScene','Main.unity','Boot']
for p in pats:
    hits=[a for a in addrs if p.lower() in a.lower()]
    print('===',p,len(hits))
    for a in hits[:15]: print('  ',a)
print('--- scenes')
scenes=[a for a in addrs if a.endswith('.unity')]
print(len(scenes))
for a in scenes[:80]: print('  ',a)
