import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGameManagers.unity"
t=open(p,encoding='utf-8',errors='replace').read()
def obj(i):
    m=re.search(r'^--- !u!\d+ &'+str(i)+r'\n(.*?)(?=^--- )',t,re.M|re.S)
    return m.group(1) if m else ''
for i in (84,71,162,161):
    print('='*30,i); print(obj(i))
