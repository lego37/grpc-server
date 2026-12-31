import os,re
root=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGame\Localization"
tot_keys=0; tot_loc=0; folders=[]
for d in sorted(os.listdir(root)):
    p=os.path.join(root,d)
    if not os.path.isdir(p): continue
    shared=[f for f in os.listdir(p) if 'Shared Data' in f and f.endswith('.asset')]
    keys=0
    if shared:
        t=open(os.path.join(p,shared[0]),encoding='utf-8',errors='replace').read()
        keys=t.count('  - m_Id:')
    locs=[f for f in os.listdir(p) if re.search(r'_[a-z]{2}-[A-Z]{2}(-[A-Z]{2})?\.asset$',f)]
    loc_entries=0
    for f in locs:
        t=open(os.path.join(p,f),encoding='utf-8',errors='replace').read()
        loc_entries+=t.count('  - m_Id:')
    folders.append((d,keys,len(locs),loc_entries))
    tot_keys+=keys; tot_loc+=loc_entries
print(f"{'collection':34}{'keys':>6}{'locales':>8}{'entries':>9}")
for f in folders: print(f"{f[0]:34}{f[1]:>6}{f[2]:>8}{f[3]:>9}")
print(f"{'TOTAL':34}{tot_keys:>6}{'':>8}{tot_loc:>9}")
print('collections',len(folders))
# locale list from Menu
base=os.path.join(root,'MenuLocalization')
locales=sorted(re.findall(r'Menu_([a-zA-Z-]+)\.asset$',' '.join(os.listdir(base))))
print('locales',len(locales),locales)
