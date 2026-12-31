import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGame\Scenes\System\RGameInit.unity"
txt=open(p,encoding='utf-8',errors='replace').read()
m=re.search(r'^--- !u!114 &144\n(.*?)(?=^--- )',txt,re.M|re.S)
print(m.group(1)[:4000] if m else 'ABSENT')
