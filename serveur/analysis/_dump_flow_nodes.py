import json,re,os
idx=json.load(open('_flow_node_guid_map.json'))
files=[]
for g,p in idx.items():
    files.append((os.path.basename(p),p))
files.sort()
for name,p in files:
    txt=open(p,encoding='utf-8',errors='replace').read()
    # strip common header lines
    lines=[l.rstrip() for l in txt.splitlines()]
    keep=[]
    for l in lines:
        if l.startswith('%') or l.startswith('---') or l.strip() in ('MonoBehaviour:','ScriptableObject:'): continue
        if re.match(r'\s*(m_ObjectHideFlags|m_CorrespondingSourceObject|m_PrefabInstance|m_PrefabAsset|m_GameObject|m_Enabled|m_EditorHideFlags|m_EditorClassIdentifier):',l): continue
        keep.append(l)
    print('='*90); print(name)
    print('\n'.join(keep))
