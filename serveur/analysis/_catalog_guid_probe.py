import json,base64,re
cat=json.load(open(r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json",encoding='utf-8'))
kd=base64.b64decode(cat['m_KeyDataString'])
print('kd len',len(kd))
guids=['134fd6c0ef2546649aab677c394d3c88','b671757343596294293c5c6e7e0901c3','8ae0037be3512194d9b42092bfd12053','cd15749aa3c4c1d4aa599e27504ed02f','eabe65c0c8a47f2498ad45241eea6a53']
for g in guids:
    b=g.encode()
    i=kd.find(b)
    print(g,'pos',i)
    if i>=0:
        chunk=kd[max(0,i-40):i+120]
        print('  ',repr(chunk))
        print('  ',''.join(chr(c) if 32<=c<127 else '.' for c in chunk))
