import UnityPy, os, collections
base=r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64"
p=os.path.join(base,"03ea80691548bd9ae4025f0c566acb1b.bundle")
env=UnityPy.load(p)
c=collections.Counter(o.type.name for o in env.objects)
print(c)
for o in env.objects:
    try:
        d=o.read()
        n=getattr(d,"m_Name","")
    except Exception as e:
        n="<err %s>"%e
    print(o.type.name, n)
