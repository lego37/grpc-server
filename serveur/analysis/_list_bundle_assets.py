import json
d=json.load(open('assets_map.json',encoding='utf-8'))
b='2fa2b6e70fed51f3d26c422052c7443a.bundle'
ks=sorted(k for k,v in d.items() if v==b)
print('assets in bundle:',len(ks))
for k in ks: print(k)
