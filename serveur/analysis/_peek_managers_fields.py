p=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets\RGameManagers.unity"
lines=open(p,encoding='utf-8',errors='replace').read().splitlines()
for a,b in [(4380,4520),(3280,3380),(560,660)]:
    print('='*100); print('lines',a,b)
    for i in range(a-1,min(b,len(lines))): print(i+1,lines[i])
