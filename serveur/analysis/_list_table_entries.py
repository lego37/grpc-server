import json
d=json.load(open('_uiprefab_table.json',encoding='utf-8'))
print('entries',len(d))
for k,v in d.items():
    a=v.get('addr','')
    if any(s in a for s in ('MainMenu.prefab','PlayMainScreen.prefab','OptionsMenu.prefab','EditDeckScreen.prefab','ShopMainScreen.prefab','PlayerProfileScreen.prefab','CollectionScreen.prefab','LeaderboardScreen.prefab')):
        print(k,v)
print('--- all ids sorted')
def key(k):
    try:return int(k)
    except:return 99999
for k in sorted(d,key=key):
    print(k,d[k]['type'],d[k]['addr'])
