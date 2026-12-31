import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGameManagers.unity"
t=open(p,encoding='utf-8',errors='replace').read()
for oid in ('109','95','157'):
    m=re.search(r'^--- !u!114 &'+oid+r'\n(.*?)(?=^--- )',t,re.M|re.S)
    print('='*80); print(oid); print(m.group(1)[:5000] if m else 'ABSENT')
