import json,base64,re
cat=json.load(open(r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json",encoding='utf-8'))
kd=base64.b64decode(cat['m_KeyDataString'])
for g in ['134fd6c0ef2546649aab677c394d3c88','cd15749aa3c4c1d4aa599e27504ed02f']:
    i=kd.find(g.encode())
    print('='*80); print(g,i)
    for off in range(i-24,i+40):
        print(off, '%02x'%kd[off], repr(chr(kd[off])) if 32<=kd[off]<127 else '')
