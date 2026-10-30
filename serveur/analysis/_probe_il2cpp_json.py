import json
p=r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d=json.load(open(p,encoding='utf-8'))
print(d.keys())
am=d['addressMap']; print('addressMap keys',am.keys())
for k,v in am.items():
    if isinstance(v,list): print(k,len(v), type(v[0]).__name__ if v else '')
    else: print(k,type(v).__name__)
