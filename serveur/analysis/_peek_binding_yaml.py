import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\MainMenu.prefab"
t=open(p,encoding='utf-8',errors='replace').read()
m=re.search(r'^--- !u!114 &114837227276182950\n(.*?)(?=^--- )',t,re.M|re.S)
print(m.group(1)[:6000])
