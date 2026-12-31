import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\RGameManagers.unity"
txt=open(p,encoding='utf-8',errors='replace').read()
def doc(oid):
    m=re.search(r'^--- !u!\d+ &'+oid+r'\n(.*?)(?=^--- |\Z)',txt,re.M|re.S)
    return m.group(1) if m else 'ABSENT'
for oid in ('131','95','157','109','84','71','162','161','167','166'):
    print('='*90); print(oid); print(doc(oid)[:4000])
