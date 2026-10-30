import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\MainMenu.prefab"
txt=open(p,encoding='utf-8',errors='replace').read()
for oid in ('114070144503078884','1799881864385010','114351927688405570'):
    m=re.search(r'^--- !u!(\d+) &'+oid+r'\n(.*?)(?=^--- )',txt,re.M|re.S)
    print('='*40,oid,'class',m.group(1) if m else '?')
    if m: print(m.group(2)[:500])
