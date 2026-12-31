import json
d=json.load(open('_uiprefab_table.json',encoding='utf-8'))
lines=['| id | Type | Prefab / adresse |','|---:|---|---|']
for k,v in sorted(d.items(),key=lambda x:int(x[0])):
    typ=v.get('type','') or ''
    addr=v.get('addr','') or ''
    lines.append(f'| `{k}` | `{typ}` | `{addr}` |')
table='\n'.join(lines)
p=r"E:\Battle Aces (Beta)\work\Documentation\ui_menus\04_canvas_et_prefabs.md"
t=open(p,encoding='utf-8').read()
assert '<!-- UIPREFAB_TABLE -->' in t
t=t.replace('<!-- UIPREFAB_TABLE -->',table)
open(p,'w',encoding='utf-8',newline='\n').write(t)
print('rows',len(lines)-2)
