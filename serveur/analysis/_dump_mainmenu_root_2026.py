import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\MainMenu.prefab"
txt=open(p,encoding='utf-8',errors='replace').read()
for oid in ('114497698957906009','114415761354986725'):
    m=re.search(r'^--- !u!114 &'+oid+r'\n(.*?)(?=^--- )',txt,re.M|re.S)
    print('='*90); print(oid)
    print(m.group(1)[:5000] if m else 'ABSENT')
