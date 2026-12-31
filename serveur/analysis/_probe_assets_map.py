import json
p='assets_map.json'
d=json.load(open(p,encoding='utf-8'))
print(type(d))
if isinstance(d,dict):
    print('keys:',list(d)[:10])
    k=next(iter(d))
    print('first key:',k)
    print('first value type:',type(d[k]))
    v=d[k]
    if isinstance(v,dict):
        print('value keys:',list(v)[:10])
        print('sample:',dict(list(v.items())[:3]))
    else:
        print('sample:',repr(v)[:500])
