import UnityPy, os, json
base=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64"
out=[]
for f in sorted(os.listdir(base)):
    if not f.endswith('.bundle'): continue
    p=os.path.join(base,f)
    try:
        env=UnityPy.load(p)
        keys=[k for k in env.container if k.lower().endswith(('.unity','.prefab'))]
    except Exception as e:
        print('ERR',f,e); continue
    for k in keys:
        out.append((f,k))
    if any(k.lower().endswith('.unity') for k in keys):
        print('SCENE BUNDLE',f,[k for k in keys if k.lower().endswith('.unity')])
print('total prefab/scene entries',len(out))
json.dump(out,open('_bundle_containers_scenes_prefabs.json','w'),indent=1)
