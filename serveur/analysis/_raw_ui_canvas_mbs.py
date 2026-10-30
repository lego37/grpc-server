import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\RGameManagers.unity"
txt=open(p,encoding='utf-8',errors='replace').read()
for oid in ('95','131','109','153','154','155','157'):
    m=re.search(r'^--- !u!114 &'+oid+r'\n(.*?)(?=^--- |\Z)',txt,re.M|re.S)
    print('='*80); print('MB',oid); print(m.group(1)[:1200] if m else 'not found')
