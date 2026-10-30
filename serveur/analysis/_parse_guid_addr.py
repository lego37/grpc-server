import json,re,base64
cat=json.load(open(r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json",encoding='utf-8'))
kd=base64.b64decode(cat['m_KeyDataString'])
# find guid occurrences, walk back to preceding printable address
guids=[]
for m in re.finditer(rb'([0-9a-f]{32})\x00',kd):
    g=m.group(1).decode()
    # walk back: format is <addr>\0<5 bytes bucket><guid>
    p=m.start()
    # bucket index is 4 bytes just before guid + one byte? examine
    j=p-1
    # skip 5 bytes (bucket index)
    j-=5
    # now expect \0 terminator of address
    if j>=0 and kd[j:j+1]==b'\x00':
        # walk back to previous null
        k=j-1
        while k>0 and kd[k]!=0: k-=1
        addr=kd[k+1:j].decode('utf-8','replace')
        guids.append((g,addr))
print('pairs',len(guids))
g2a={g:a for g,a in guids}
print('unique guids',len(g2a))
for g in ['134fd6c0ef2546649aab677c394d3c88','b671757343596294293c5c6e7e0901c3','8ae0037be3512194d9b42092bfd12053','cd15749aa3c4c1d4aa599e27504ed02f','eabe65c0c8a47f2498ad45241eea6a53']:
    print(g,'->',g2a.get(g))
# dump all to tsv
with open('_catalog_guid_addr.tsv','w',encoding='utf-8') as f:
    for g,a in sorted(guids):
        f.write(g+'\t'+a+'\n')
# check prefab paths
print('--- example prefab addresses')
n=0
for g,a in guids:
    if a.endswith('.prefab'):
        print(g,a); n+=1
        if n>=10: break
