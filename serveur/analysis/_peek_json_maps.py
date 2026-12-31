import json
for p in ('_2fa2_scripts.json','_2fa2_target_scripts.json','_flow_node_guid_map.json','_flow_nodes.json'):
    try:
        d=json.load(open(p,encoding='utf-8'))
        print('='*20,p,type(d), len(d) if hasattr(d,'__len__') else '')
        s=json.dumps(d)[:1200]
        print(s)
    except Exception as e:
        print(p,'ERR',e)
