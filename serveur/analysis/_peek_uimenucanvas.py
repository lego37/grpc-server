import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGameManagers.unity"
t=open(p,encoding='utf-8',errors='replace').read()
# find UIMenuCanvas GO transform chain
# GO 23, find RectTransform referencing m_GameObject 23
for m in re.finditer(r'^--- !u!(224|4) &(\d+)\n(.*?)(?=^--- )',t,re.M|re.S):
    b=m.group(3)
    if re.search(r'm_GameObject: \{fileID: 23\}',b):
        print('='*60); print('class',m.group(1),'id',m.group(2)); print(b[:2500])
# find Canvas component for GO 23
for m in re.finditer(r'^--- !u!223 &(\d+)\n(.*?)(?=^--- )',t,re.M|re.S):
    b=m.group(2)
    if re.search(r'm_GameObject: \{fileID: 23\}',b):
        print('='*60); print('Canvas',m.group(1)); print(b[:3000])
