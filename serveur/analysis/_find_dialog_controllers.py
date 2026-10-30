import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets\RGameManagers.unity"
txt=open(p,encoding='utf-8',errors='replace').read()
for m in re.finditer(r'^--- !u!114 &(\d+)\n(.*?)(?=^--- |\Z)',txt,re.M|re.S):
    oid,body=m.group(1),m.group(2)
    keys=re.findall(r'^  ([A-Za-z_][A-Za-z0-9_<>`]*):',body,re.M)
    if any(k in keys for k in ('_dialog','_simpleDialog','_showMainMenu','_popupTypeToTilteTable','_showComplianceDialog')):
        s=re.search(r'm_Script: \{fileID: (-?\d+)',body)
        g=re.search(r'm_GameObject: \{fileID: (\d+)\}',body)
        print('MB',oid,'script',s.group(1) if s else '?','go',g.group(1) if g else '?','keys',[k for k in keys if not k.startswith('m_')][:20])
