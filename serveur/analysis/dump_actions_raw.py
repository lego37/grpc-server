import UnityPy, re, os
p=r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\03ea80691548bd9ae4025f0c566acb1b.bundle"
env=UnityPy.load(p)
for o in env.objects:
    if o.type.name!="MonoBehaviour": continue
    raw=o.get_raw_data()
    if b"PlayerActions" in raw and b"TerminalDebug" in raw:
        print("found", o.path_id, len(raw))
        open("PlayerActions.raw","wb").write(raw)
        for m in re.finditer(rb"[\x20-\x7e]{3,80}", raw):
            print(hex(m.start()), m.group().decode("ascii"))
