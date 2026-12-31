import json
cat=json.load(open(r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json",encoding='utf-8'))
ids=cat['m_InternalIds']
print('count',len(ids))
for i,s in enumerate(ids[:30]): print(i,s)
print('--- contains .prefab ---')
n=0
for i,s in enumerate(ids):
    if '.prefab' in s:
        print(i,s); n+=1
        if n>=20: break
print('--- contains MainMenu ---')
for i,s in enumerate(ids):
    if 'MainMenu' in s: print(i,s)
