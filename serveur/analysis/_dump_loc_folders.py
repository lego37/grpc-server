import os,re,collections
root=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGame\Localization"
rows=[]
for d in sorted(os.listdir(root)):
    p=os.path.join(root,d)
    if not os.path.isdir(p): continue
    files=os.listdir(p)
    shared=[f for f in files if 'Shared Data' in f and f.endswith('.asset')]
    locs=sorted(set(re.findall(r'_([a-z]{2}-[A-Z]{2}(?:-[A-Z]{2})?)\.asset$', ' '.join(files))))
    rows.append((d,len(shared),len(locs),locs[:3],len(files)))
print(f"{'folder':34} {'shared':>6} {'locales':>7} files")
for r in rows:
    print(f"{r[0]:34} {r[1]:>6} {r[2]:>7} {r[4]:>5}  {','.join(r[3])}")
print('TOTAL folders',len(rows))
