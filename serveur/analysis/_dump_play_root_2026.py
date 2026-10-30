import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\PlayMainScreen.prefab"
txt=open(p,encoding='utf-8',errors='replace').read()
for oid in ('114649986673806370','114168775426067361'):
    m=re.search(r'^--- !u!114 &'+oid+r'\n(.*?)(?=^--- )',txt,re.M|re.S)
    print('='*90); print(oid)
    print(m.group(1)[:3500] if m else 'ABSENT')
