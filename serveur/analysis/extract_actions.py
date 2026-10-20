import UnityPy, os
base=r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64"
p=os.path.join(base,"03ea80691548bd9ae4025f0c566acb1b.bundle")
env=UnityPy.load(p)
for o in env.objects:
    if o.type.name != "TextAsset":
        continue
    d=o.read()
    name=d.m_Name
    if "PlayerActions" in name:
        s=bytes(d.m_Script)
        print("OK", name, len(s))
        open("PlayerActions.inputactions","wb").write(s)
    else:
        print("textasset", name)
