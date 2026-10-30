import json
d=json.load(open('assets_map.json',encoding='utf-8'))
needles=['MainCanvas','UIRoot','UICanvas','Menu.prefab','UI.prefab','Canvas.prefab','Root.prefab','FlowController','Doozy','UIManager']
for n in needles:
    print('===',n)
    c=0
    for k,v in d.items():
        if n.lower() in k.lower():
            print('  ',v,k); c+=1
            if c>=20: break
    if not c: print('  none')
