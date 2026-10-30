import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets\RGameManagers.unity"
txt=open(p,encoding='utf-8',errors='replace').read()
# list all GOs and their component fileIDs (component list)
objs={}
for m in re.finditer(r'^--- !u!(\d+) &(\d+)\n(.*?)(?=^--- |\Z)',txt,re.M|re.S):
    objs[(int(m.group(1)),m.group(2))]=m.group(3)
go={}
for (cls,oid),body in objs.items():
    if cls==1:
        nm=re.search(r'^  m_Name: (.*)$',body,re.M)
        comps=re.findall(r'- component: \{fileID: (\d+)\}',body)
        go[oid]=(nm.group(1).strip() if nm else '?',comps)
for oid,(nm,comps) in go.items():
    if nm in ('UIMenuCanvas','UIPopupCanvas','UIDialogCanvasLayer','UINotificationCanvas','UIGameCanvas','UIOverlayCanvas','UIPostGameCanvas'):
        print('GO',nm,'id',oid)
        for c in comps:
            body=objs.get((114,c))
            if body:
                s=re.search(r'm_Script: \{fileID: (-?\d+)',body)
                keys=[k for k in re.findall(r'^  ([A-Za-z_][A-Za-z0-9_<>`]*):',body,re.M) if not k.startswith('m_')]
                print('   MB',c,'script',s.group(1) if s else '?','keys',keys)
            else:
                # native
                for (cls,cid),b in objs.items():
                    if cid==c:
                        print('   native class',cls,'id',c)
                        break
