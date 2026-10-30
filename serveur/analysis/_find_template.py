import json
d=json.load(open('assets_map.json',encoding='utf-8'))
for k,v in d.items():
    if 'RGameTemplate' in k or 'RGameMenuScene' in k:
        print(v,k)
