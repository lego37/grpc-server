import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGameManagers.unity"
txt=open(p,encoding='utf-8',errors='replace').read()
m=re.search(r'^--- !u!114 &104\n(.*?)(?=^--- )',txt,re.M|re.S)
b=m.group(1) if m else ''
print(b[:2500])
