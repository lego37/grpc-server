import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\OptionsMenu.prefab"
t=open(p,encoding='utf-8',errors='replace').read()
names=[]
for m in re.finditer(r'^--- !u!1 &(\d+)\n(.*?)(?=^--- )',t,re.M|re.S):
    b=m.group(2); nm=re.search(r'^  m_Name: (.*)$',b,re.M)
    if nm: names.append((m.group(1),nm.group(1).strip()))
for i,n in names:
    if any(k.lower() in n.lower() for k in ('tab','graphic','sound','gameplay','hotkey','general','content')):
        print(i,n)
