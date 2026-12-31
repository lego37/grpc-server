import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGameManagers.unity"
txt=open(p,encoding='utf-8',errors='replace').read()
# find MB with _cockpitSceneAsset
for m in re.finditer(r'^--- !u!114 &(\d+)\n(.*?)(?=^--- |\Z)',txt,re.M|re.S):
    if '_cockpitSceneAsset' in m.group(2):
        print('='*90); print(m.group(1)); print(m.group(2)[:3000])
