import json
p=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json"
d=json.load(open(p,encoding='utf-8'))
print(type(d), list(d.keys())[:10] if isinstance(d,dict) else len(d))
for k,v in (d.items() if isinstance(d,dict) else []):
    if isinstance(v,(str,int,float,bool)) or v is None:
        print(k,'=',v)
    elif isinstance(v,list):
        print(k,'= list',len(v))
    elif isinstance(v,dict):
        print(k,'= dict',list(v.keys())[:8])
