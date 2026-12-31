import UnityPy, os
base=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64"
for f in sorted(os.listdir(base)):
    if not f.endswith('.bundle'): continue
    p=os.path.join(base,f)
    try: env=UnityPy.load(p)
    except Exception as e: print('ERR',f,e); continue
    names=list(env.files.keys())
    hits=[n for n in names if 'cockpit' in n.lower() or 'menu' in n.lower()]
    if hits: print(f,'->',hits)
