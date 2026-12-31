import json,os
idx=json.load(open('_flow_node_guid_map.json'))
for g,p in sorted(idx.items(), key=lambda kv: os.path.basename(kv[1])):
    name=os.path.basename(p)
    if name.startswith('Show UI Object'):
        print('='*90); print(name)
        print(open(p,encoding='utf-8',errors='replace').read())
