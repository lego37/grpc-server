import json
p='_uiprefab_table.json'
d=json.load(open(p,encoding='utf-8'))
print(type(d))
if isinstance(d,dict):
    print(list(d.keys())[:10])
    # show first entries
    for k in list(d)[:3]:
        print(k, json.dumps(d[k])[:600])
elif isinstance(d,list):
    print(len(d)); print(json.dumps(d[:3],indent=1)[:1500])
