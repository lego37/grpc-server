import json,re
d=json.load(open('assets_map.json',encoding='utf-8'))
pats=['/UI/','UIPrefab','PrefabType','FlowGraph','MenuFlow','UIPool','MainMenu','OptionsMenu','PlayMainScreen','HUD','Screen']
seen={}
for k,v in d.items():
    if any(p.lower() in k.lower() for p in pats):
        seen.setdefault(v,[]).append(k)
print('bundles concerned:',len(seen))
for b,ks in sorted(seen.items(), key=lambda x:-len(x[1]))[:20]:
    print(b,len(ks))
print()
print('--- UI prefabs (Assets/.../Prefab) ---')
n=0
for k,v in d.items():
    if k.lower().endswith('.prefab') and ('/ui/' in k.lower() or 'menu' in k.lower() or 'screen' in k.lower()):
        print(v,k); n+=1
        if n>=80: break
print('total printed',n)
