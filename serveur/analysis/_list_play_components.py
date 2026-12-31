import re,sys
for p in [r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\PlayMainScreen.prefab", r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\MainMenu.prefab"]:
    print('='*80); print(p)
    txt=open(p,encoding='utf-8',errors='replace').read()
    gos={}
    for m in re.finditer(r'^--- !u!1 &(\d+)\n(.*?)(?=^--- )',txt,re.M|re.S):
        nm=re.search(r'^  m_Name: (.*)$',m.group(2),re.M)
        gos[m.group(1)]=nm.group(1).strip() if nm else '?'
    for m in re.finditer(r'^--- !u!114 &(\d+)\n(.*?)(?=^--- )',txt,re.M|re.S):
        body=m.group(2)
        keys=[k for k in re.findall(r'^  ([A-Za-z_][A-Za-z0-9_<>`]*):',body,re.M) if not k.startswith('m_')]
        if not keys: continue
        g=re.search(r'm_GameObject: \{fileID: (\d+)\}',body)
        s=re.search(r'm_Script: \{fileID: (-?\d+)',body)
        print('MB',m.group(1),'go',gos.get(g.group(1),'?') if g else '?','script',s.group(1) if s else '?','keys',keys[:12])
