import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\MainMenu.prefab"
txt=open(p,encoding='utf-8',errors='replace').read()
# Find all MB bodies containing _playButton
for m in re.finditer(r'^--- !u!114 &(\d+)\n(.*?)(?=^--- )',txt,re.M|re.S):
    if '_playButton' in m.group(2):
        print('MB',m.group(1)); print(m.group(2)[:2500])
