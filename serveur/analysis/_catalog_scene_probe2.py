import json
p=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json"
raw=open(p,encoding='utf-8').read()
cat=json.loads(raw)
ids=cat['m_InternalIds']
print('internalIds',len(ids))
for needle in ('Cockpit','NewMenu','Hangar','RGameMenuScene','RGameManagers','RGameInit','Menu'):
    hits=[(i,s) for i,s in enumerate(ids) if needle.lower() in s.lower()]
    print('===',needle,len(hits))
    for i,s in hits[:25]: print('  ',i,s)
print('--- around cockpit byte')
i=raw.find('Cockpit')
print(raw[max(0,i-600):i+600])
for g in ('64e2817f222cf0f46a96311802ae5e34','b0e7222a4cba37e4db5597f48c5ec133'):
    print('GUID',g,'raw',raw.find(g))
