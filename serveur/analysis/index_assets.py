import UnityPy, time, os, glob, json
aa = r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64"
files = sorted(glob.glob(os.path.join(aa, "*.bundle")))
map_ = {}
t = time.time()
for i, p in enumerate(files):
    try:
        env = UnityPy.load(p)
        for k in env.container.keys():
            map_.setdefault(k, os.path.basename(p))
    except Exception as e:
        print("ERREUR", os.path.basename(p), e)
json.dump(map_, open(r"E:\Battle Aces (Beta)\work\serveur\analysis\assets_map.json", "w", encoding="utf-8"), indent=0)
print("assets:", len(map_), "en %.1fs" % (time.time()-t))
for k in sorted(map_):
    if "AIProfile" in k or "AIConfig" in k or "AICharacter" in k or "AIDeck" in k:
        print(k, "->", map_[k])
