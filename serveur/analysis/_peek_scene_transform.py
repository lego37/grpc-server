import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGameManagers.unity"
t=open(p,encoding='utf-8',errors='replace').read()
for oid in ('47','50','23'):
    m=re.search(r'^--- !u!(\d+) &'+oid+r'\n(.*?)(?=^--- )',t,re.M|re.S)
    if not m: print(oid,'ABSENT'); continue
    b=m.group(2)
    go=re.search(r'm_GameObject: \{fileID: (\d+)\}',b)
    print('='*50); print('id',oid,'class',m.group(1),'go',go.group(1) if go else None)
    print(b[:1200])
