import re
for p in [r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\PlayMainScreen.prefab", r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\MainMenu.prefab"]:
    print('='*80); print(p)
    txt=open(p,encoding='utf-8',errors='replace').read()
    # first GO root
    gos={}
    for m in re.finditer(r'^--- !u!1 &(\d+)\n(.*?)(?=^--- )',txt,re.M|re.S):
        nm=re.search(r'^  m_Name: (.*)$',m.group(2),re.M)
        gos[m.group(1)]=nm.group(1).strip() if nm else '?'
    root=re.search(r'^--- !u!224 &(\d+)\n(.*?)(?=^--- )',txt,re.M|re.S)
    # find transform with father 0
    for m in re.finditer(r'^--- !u!(4|224) &(\d+)\n(.*?)(?=^--- )',txt,re.M|re.S):
        if re.search(r'm_Father: \{fileID: 0\}',m.group(3)):
            go=re.search(r'm_GameObject: \{fileID: (\d+)\}',m.group(3)).group(1)
            print('ROOT',gos.get(go),go)
            comps=re.findall(r'- component: \{fileID: (\d+)\}',re.search(r'^--- !u!1 &'+go+r'\n(.*?)(?=^--- )',txt,re.M|re.S).group(1))
            for c in comps:
                cm=re.search(r'^--- !u!\d+ &'+c+r'\n(.*?)(?=^--- )',txt,re.M|re.S)
                if not cm: continue
                b=cm.group(1)
                s=re.search(r'm_Script: \{fileID: (-?\d+)',b)
                keys=[k for k in re.findall(r'^  ([A-Za-z_][A-Za-z0-9_<>`]*):',b,re.M) if not k.startswith('m_')]
                print('  comp',c,'script',s.group(1) if s else '?','keys',keys[:15])
            break
