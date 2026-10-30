import json
cat=json.load(open(r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json",encoding='utf-8'))
raw=open(r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json",encoding='utf-8').read()
for n in ('b0e7222a4cba37e4db5597f48c5ec133','Cockpit','cockpit'):
    print(n, raw.find(n))
