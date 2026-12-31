import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\MainMenu.prefab"
txt=open(p,encoding='utf-8',errors='replace').read()
for mm in re.finditer(r'^--- !u!1 &(\d+)\nGameObject:\n(.*?)(?=^--- )',txt,re.M|re.S):
    if re.search(r'm_Name: MainMenu\s*$',mm.group(2),re.M):
        gid=mm.group(1); print('MainMenu GO',gid); print(mm.group(2)[:900])
        comps=re.findall(r'- component: \{fileID: (\d+)\}',mm.group(2))
        for c in comps:
            cm=re.search(r'^--- !u!(\d+) &'+c+r'\n(.*?)(?=^--- )',txt,re.M|re.S)
            if cm:
                head='\n'.join(cm.group(2).splitlines()[:12])
                print('  comp',c,'class',cm.group(1)); print('    '+head.replace('\n','\n    '))
        break
