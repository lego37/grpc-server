import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\MainMenu.prefab"
txt=open(p,encoding='utf-8',errors='replace').read()
# find all TMP components and print font/size/text/material
n=0
for m in re.finditer(r'^--- !u!114 &(\d+)\n(.*?)(?=^--- )',txt,re.M|re.S):
    b=m.group(2)
    if 'm_fontAsset:' not in b: continue
    s=re.search(r'm_Script: \{fileID: (-?\d+)',b)
    if not s or s.group(1)!='1453722849': continue
    n+=1
    def f(k):
        mm=re.search(r'^  '+re.escape(k)+r': (.*)$',b,re.M); return mm.group(1).strip() if mm else None
    print(m.group(1),'font',f('m_fontAsset'),'size',f('m_fontSize'),'color',f('m_Color'),'text',(f('m_text') or '')[:60])
    if n>=12: break
