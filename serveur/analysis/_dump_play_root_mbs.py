import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\PlayMainScreen.prefab"
txt=open(p,encoding='utf-8',errors='replace').read()
for oid in ('114649986673806370','114146109142143575','114168775426067361'):
    m=re.search(r'^--- !u!114 &'+oid+r'\n(.*?)(?=^--- )',txt,re.M|re.S)
    print('='*80); print(oid); print(m.group(1) if m else 'ABSENT')
