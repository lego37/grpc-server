import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\MainMenu.prefab"
txt=open(p,encoding='utf-8',errors='replace').read()
# list MonoBehaviours on MainMenu root with first-level keys
for m in re.finditer(r'^--- !u!114 &(\d+)\n(.*?)(?=^--- )',txt,re.M|re.S):
    oid,body=m.group(1),m.group(2)
    g=re.search(r'm_GameObject: \{fileID: (\d+)\}',body)
    s=re.search(r'm_Script: \{fileID: (-?\d+), guid: ([0-9a-f]+)',body)
    keys=[k for k in re.findall(r'^  ([A-Za-z_][A-Za-z0-9_<>`]*):',body,re.M) if not k.startswith('m_')]
    if g and g.group(1)=='1709254077376921':
        print('MB',oid,'script',s.group(1) if s else '?','guid',s.group(2) if s else '?','keys',keys)
        print(body[:1200])
        print('---')
