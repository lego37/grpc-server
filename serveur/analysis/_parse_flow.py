import json,os,re
idx=json.load(open('_flow_node_guid_map.json'))
tab=json.load(open('_uiprefab_table.json'))
nodes={}
for g,p in idx.items():
    name=os.path.basename(p)
    txt=open(p,encoding='utf-8',errors='replace').read()
    node={}
    node['file']=name
    for key in ('NodeId','NodeType','NodeName','NodeDescription','Passthrough','ClearGraphHistory'):
        m=re.search(r'^  '+key+r':\s*(.*)$',txt,re.M)
        node[key]=m.group(1).strip() if m else ''
    # ports
    ports=[]
    for pm in re.finditer(r'^  - NodeId: ([0-9a-f-]+)\n    PortId: ([0-9a-f-]+)\n    Direction: (\d)\n    Capacity: (\d)\n    Connections:(.*?)(?=^    Value:)',txt,re.M|re.S):
        conns=re.findall(r'^    - ([0-9a-f-]+)$',pm.group(5),re.M)
        ports.append({'port':pm.group(2),'dir':int(pm.group(3)),'cap':int(pm.group(4)),'conns':conns})
    node['ports']=ports
    # payloads (StreamId Category/Name)
    pays=re.findall(r'^  - StreamId:\n      Category: (.*?)\n      Name: (.*?)\n',txt,re.M)
    node['payloads']=pays
    # show ui objects
    shows=[]
    for sm in re.finditer(r'^  ShowUIObject:\n  - _prefabKey:\n      _id: (\d+)\n.*?^    _overrideCanvasLayer: (\d+)\n    _canvasLayer: (\d+)\n    _parent:',txt,re.M|re.S):
        pid=int(sm.group(1)); shows.append({'id':pid,'override':int(sm.group(2)),'canvas':int(sm.group(3))})
    node['shows']=shows
    # model type names maybe
    node['models']=re.findall(r'^      type: \{class: ([^,]*), ns: ([^,]*), asm: ([^}]*)\}',txt,re.M)
    node['audio']=re.findall(r'^  _audioKey:\n    _id: (\d+)\n  _channelType: (\d+)\n  _eventType: (\d+)',txt,re.M)
    nodes[node['NodeId']]=node
# port -> node map
port2node={}
for nid,n in nodes.items():
    for p in n['ports']: port2node[p['port']]=nid
print('nodes',len(nodes))
# build edges
print('\n=== EDGES ===')
for nid,n in nodes.items():
    for p in n['ports']:
        if p['dir']==1:
            for c in p['conns']:
                tgt=port2node.get(c,'?')
                print(f"{n['NodeName']:<24} [{n['NodeType']}] -> {nodes.get(tgt,{}).get('NodeName','?'):<24} [{nodes.get(tgt,{}).get('NodeType','?')}]")
print('\n=== NODES ===')
for nid,n in sorted(nodes.items(), key=lambda kv: kv[1]['file']):
    extra=''
    if n['shows']:
        extra=' shows='+', '.join(f"{s['id']}:{tab.get(str(s['id']),{}).get('type','?').split('.')[-1]}->{os.path.basename(tab.get(str(s['id']),{}).get('addr','?'))} canvas={s['canvas']} override={s['override']}" for s in n['shows'])
    if n['payloads']: extra+=' payloads='+repr(n['payloads'])
    if n['audio']: extra+=' audio='+repr(n['audio'])
    print(f"{n['NodeName']:<24} type={n['NodeType']} file={n['file']}{extra}")
json.dump(nodes,open('_flow_nodes.json','w'),indent=1)
