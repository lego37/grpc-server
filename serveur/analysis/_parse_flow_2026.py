import os,re,json
root=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets"
files=[f for f in os.listdir(root) if f.startswith('Show UI Object') and f.endswith('.asset')]
files+= [f for f in os.listdir(root) if f=='Start.asset' or (f.startswith('Play Sound') and f.endswith('.asset'))]
def section(lines, key):
    out=[]; on=False; base=0
    for l in lines:
        if re.match(r'^  '+re.escape(key)+r':',l):
            on=True; base=len(l)-len(l.lstrip()); continue
        if on:
            if l.strip()=='': continue
            ind=len(l)-len(l.lstrip())
            if ind<=base and re.match(r'^  [A-Za-z_]',l): break
            out.append(l)
    return out
def parse_node(path):
    lines=open(path,encoding='utf-8',errors='replace').read().splitlines()
    d={}
    for l in lines:
        m=re.match(r'^  (NodeId|NodeName|NodeType|FlowGraphId): (.*)$',l)
        if m: d[m.group(1)]=m.group(2).strip()
    shows=[]; cur=None
    for l in section(lines,'ShowUIObject'):
        if re.match(r'^  - _prefabKey:',l):
            if cur: shows.append(cur)
            cur={}
        elif cur is not None:
            m=re.match(r'^      (_id): (.*)$',l)
            if m: cur['id']=m.group(2).strip()
            m=re.match(r'^    (_canvasLayer|_overrideCanvasLayer): (.*)$',l)
            if m: cur[m.group(1)]=m.group(2).strip()
    if cur: shows.append(cur)
    d['shows']=shows
    pays=[]; cur=None
    for l in section(lines,'Payloads'):
        if re.match(r'^  - StreamId:',l):
            if cur: pays.append(cur)
            cur={}
        elif cur is not None:
            m=re.match(r'^      (Category|Name): (.*)$',l)
            if m: cur[m.group(1)]=m.group(2).strip()
    if cur: pays.append(cur)
    d['payloads']=pays
    inports=[]
    for l in section(lines,'InputPorts'):
        m=re.match(r'^    PortId: (.*)$',l)
        if m: inports.append(m.group(1).strip())
    d['inputs']=inports
    outblock=section(lines,'OutputPorts')
    entries=[]; cur=None
    for l in outblock:
        if re.match(r'^  - NodeId:',l):
            if cur: entries.append(cur)
            cur={'conns':[],'value':None}
        elif cur is not None:
            m=re.match(r'^    PortId: (.*)$',l)
            if m: cur['port']=m.group(1).strip()
            m=re.match(r"^    Value: '(.*)'$",l)
            if m: cur['value']=m.group(1)
            m=re.match(r'^    - ([0-9a-f-]{36})$',l)
            if m: cur['conns'].append(m.group(1))
    if cur: entries.append(cur)
    d['outputs']=entries
    return d
nodes={}
for f in files:
    d=parse_node(os.path.join(root,f))
    if d.get('NodeId'):
        d['file']=f; nodes[d['NodeId']]=d
inport={}
for nid,n in nodes.items():
    for p in n['inputs']: inport[p]=nid
edges=[]
for nid,n in nodes.items():
    for p in n['outputs']:
        bid=None; trig=None
        try:
            pv=json.loads(p.get('value') or '') if p.get('value') else {}
            bid=(pv.get('ButtonId') or {}).get('Name'); trig=pv.get('Trigger')
        except Exception: pass
        for c in p['conns']:
            edges.append({'from':n.get('NodeName'),'file':n['file'],'button':bid,'trigger':trig,'to':nodes.get(inport.get(c),{}).get('NodeName'),'to_id':inport.get(c),'conn':c})
table=json.load(open('_uiprefab_table.json',encoding='utf-8'))
print('NODES',len(nodes))
for nid,n in sorted(nodes.items(), key=lambda kv: kv[1].get('NodeName','')):
    sh=[]
    for s in n['shows']:
        i=s.get('id'); t=table.get(i,{})
        sh.append({'id':i,'type':t.get('type'),'path':t.get('addr'),'canvas':s.get('_canvasLayer'),'override':s.get('_overrideCanvasLayer')})
    print('NODE',n.get('NodeName'),'|',[ (x['id'],x['type'],x['canvas'],x['path']) for x in sh],'| payloads',[p.get('Category','')+':'+p.get('Name','') for p in n['payloads']])
print('\nEDGES')
for e in sorted(edges,key=lambda x:((x['from'] or ''),(x['button'] or ''))):
    print(f"{e['from']:28s} --[{e['button']}]--> {e['to']}")
json.dump({'nodes':{k:{'name':v.get('NodeName'),'file':v['file'],'shows':v['shows'],'payloads':v['payloads']} for k,v in nodes.items()},'edges':edges},open('_flow_2026.json','w',encoding='utf-8'),indent=1,ensure_ascii=False)
