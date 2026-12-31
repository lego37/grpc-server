import json
p=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json"
cat=json.load(open(p,encoding='utf-8'))
print(type(cat), list(cat.keys())[:40])
for k,v in cat.items():
    if isinstance(v,list): print(k,'list',len(v), type(v[0]).__name__ if v else '')
    elif isinstance(v,dict): print(k,'dict',len(v), list(v)[:5])
    else: print(k,type(v).__name__,str(v)[:80])
# find strings with b0e7 in whole JSON recursively
import re
raw=open(p,encoding='utf-8').read()
print('b0e7 occurrences',raw.count('b0e7'))
for m in re.finditer('b0e7',raw):
    print(raw[m.start()-100:m.start()+100])
