import json,os,re
idx=json.load(open('_flow_node_guid_map.json'))
for g,p in idx.items():
    if os.path.basename(p)=='Show UI Object_0.asset':
        txt=open(p,encoding='utf-8',errors='replace').read()
        i=txt.find('  ShowUIObject:')
        print(txt[i:i+1600])
