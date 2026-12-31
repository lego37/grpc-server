import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\OptionsMenu.prefab"
t=open(p,encoding='utf-8',errors='replace').read()
names=[]
for m in re.finditer(r'^--- !u!1 &\d+\n(.*?)^  m_Name: (.*?)\n',t,re.M|re.S):
    n=m.group(2).strip()
    if n and ('Tab' in n or 'Button' in n or 'Title' in n or 'Panel' in n or 'Content' in n):
        names.append(n)
seen=[]
for n in names:
    if n not in seen: seen.append(n)
print('\n'.join(seen))
