import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGameManagers.unity"
t=open(p,encoding='utf-8',errors='replace').read()
want=['_showMainMenu','_showComplianceDialog','_tutorialController','_simpleDialog','_spinnerDialog','_popupTypeToTilteTable','_connectingModal','_reconnectingModal','_disconnectedModal','_connectionIdleModal','_servicesUnavailableModal','_underMaintenanceModal']
for m in re.finditer(r'^--- !u!114 &(\d+)\n(.*?)(?=^--- )',t,re.M|re.S):
    b=m.group(2)
    hits=[w for w in want if re.search(r'^  '+re.escape(w)+r':',b,re.M)]
    if not hits: continue
    nm=re.search(r'^  m_Name: (.*)$',b,re.M)
    sc=re.search(r'm_Script: \{fileID: (-?\d+)',b)
    print('='*70); print('object',m.group(1),'name',nm.group(1) if nm else '','script',sc.group(1) if sc else '')
    for h in hits:
        mm=re.search(r'^  '+re.escape(h)+r':(.*?)(?=^  [A-Za-z_])',b,re.M|re.S)
        if mm: print(h+':'+mm.group(1).rstrip()[:500])
