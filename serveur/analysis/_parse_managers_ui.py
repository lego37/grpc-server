import re, os
p=r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\RGameManagers.unity"
txt=open(p,encoding='utf-8',errors='replace').read()
# split docs
docs=re.split(r'^--- !u!(\d+) &(\d+).*$',txt,flags=re.M)
# docs: [pre, class, id, body, class, id, body...]
objs=[]
for i in range(1,len(docs),3):
    cls,oid,body=docs[i],docs[i+1],docs[i+2]
    objs.append((int(cls),oid,body))
go={}
for cls,oid,body in objs:
    if cls==1:
        m=re.search(r'^  m_Name: (.*)$',body,re.M)
        go[oid]=m.group(1).strip() if m else '?'
print('gameobjects',len(go))
# map component->go
def field(body,name):
    m=re.search(r'^  '+name+r':\s*(.*)$',body,re.M)
    return m.group(1).strip() if m else None
for cls,oid,body in objs:
    if cls==114:
        g=field(body,'m_GameObject')
        gm=re.search(r'fileID: (\d+)',g or '')
        gid=gm.group(1) if gm else '?'
        script=field(body,'m_Script')
        sg=re.search(r'guid: ([0-9a-f]+)',script or '')
        # field names in body: lines with two-space indent key
        keys=[m.group(1) for m in re.finditer(r'^  ([A-Za-z_][A-Za-z0-9_<>`]*):',body,re.M)]
        keys=[k for k in keys if k not in ('m_ObjectHideFlags','m_CorrespondingSourceObject','m_PrefabInstance','m_PrefabAsset','m_GameObject','m_Enabled','m_EditorHideFlags','m_Script','m_Name','m_EditorClassIdentifier')]
        if go.get(gid) in ('UIMenuCanvas','UIPopupCanvas','UIDialogCanvasLayer','UINotificationCanvas') or any(k in keys for k in ('_showMainMenu','_showComplianceDialog','_simpleDialog','_spinnerDialog')):
            print('GO',go.get(gid),'MB',oid,'guid',sg.group(1) if sg else '?','keys',keys)
