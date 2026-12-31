import json
d=json.load(open('assets_map.json',encoding='utf-8'))
for needle in ['UIPrefabTable','UIPoolManager','FlowGraph','MenuFlow','MenuGraph','UIMenu','CanvasRoot','MenuScene','Cockpit','UIPrefab']:
    print('===',needle)
    n=0
    for k,v in d.items():
        if needle.lower() in k.lower():
            print(' ',v,k); n+=1
            if n>=25: break
    if n==0: print('  (none)')
