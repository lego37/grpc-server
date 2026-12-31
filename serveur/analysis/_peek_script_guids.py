import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\MainMenu.prefab"
t=open(p,encoding='utf-8',errors='replace').read()
for cid in ['114914194998215968','114657166950441145','114148191012367765','114556765796935814','114711817799050427','114851659665430533','114000198748856600']:
    m=re.search(r'^--- !u!114 &'+cid+r'\n(.*?)(?=^--- )',t,re.M|re.S)
    if not m: print(cid,'ABSENT'); continue
    b=m.group(1)
    sc=re.search(r'm_Script: \{fileID: (-?\d+), guid: ([0-9a-f]+)',b)
    go=re.search(r'm_GameObject: \{fileID: (\d+)\}',b)
    print(cid,'script',sc.groups() if sc else None,'go',go.group(1) if go else None)
