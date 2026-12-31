import json
cat=json.load(open(r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json",encoding='utf-8'))
addrs=[l.split('\t',1)[1] for l in open('_catalog_guid_addr.tsv',encoding='utf-8').read().splitlines() if '\t' in l]
scenes=sorted(a for a in addrs if a.lower().endswith('.unity'))
print('scenes',len(scenes))
for a in scenes: print(a)
print('--- scene-ish addresses')
for a in sorted(addrs):
    low=a.lower()
    if any(x in low for x in ('scene','level','uiroot','menu')) and not low.endswith(('.prefab','.asset','.png','.tga','.mat','.controller','.anim','.wav')):
        print(a)
