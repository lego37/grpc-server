import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGameManagers.unity"
txt=open(p,encoding='utf-8',errors='replace').read()
for oid in ('131','95','157','109'):
    m=re.search(r'^--- !u!114 &'+oid+r'\n(.*?)(?=^--- |\Z)',txt,re.M|re.S)
    print('='*90); print(oid); print(m.group(1)[:3000] if m else 'ABSENT')
