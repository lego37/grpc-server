import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\MainMenu.prefab"
txt=open(p,encoding='utf-8',errors='replace').read()
m=re.search(r'^--- !u!1 &1499726237547504\n(.*?)(?=^--- )',txt,re.M|re.S)
print(m.group(1) if m else 'ABSENT')
