import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\MainMenu.prefab"
txt=open(p,encoding='utf-8',errors='replace').read()
m=re.search(r'^--- !u!114 &114837227276182950\n(.*?)(?=^--- )',txt,re.M|re.S)
b=m.group(1)
i=b.find('_bindings:')
print(b[i:i+2600])
