import json
cat=json.load(open(r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json",encoding='utf-8'))
ids=cat['m_InternalIds']
for needle in ('RGameManagers','RGameInit','RGameMenuScene','RGameTemplate','GlobalMenuFlowGraph','UIPrefabTable','UIPoolManager','level0'):
    hits=[s for s in ids if needle.lower() in s.lower()]
    print('===',needle,len(hits))
    for h in hits[:12]: print('  ',h)
