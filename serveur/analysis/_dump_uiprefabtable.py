import UnityPy, json
B=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\22afcd27e427dc74c718d35a50f695e4.bundle"
env=UnityPy.load(B)
oid=-7822998007126652402
o=next(x for x in env.objects if x.path_id==oid)
d=o.read()
print(type(d))
for k,v in d.__dict__.items():
    if k in ("object_reader","assets_file"): continue
    s=repr(v)
    print(k,"=",s[:300])
