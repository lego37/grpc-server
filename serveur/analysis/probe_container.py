import UnityPy, time, os, glob
aa = r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64"
files = sorted(glob.glob(os.path.join(aa, "*.bundle")), key=os.path.getsize)
print("bundles:", len(files))
t = time.time()
for p in files[:3]:
    env = UnityPy.load(p)
    keys = list(env.container.keys())
    print(os.path.basename(p), os.path.getsize(p)//1024, "Ko | container:", len(keys), "|", keys[:2])
print("temps %.1fs" % (time.time()-t))
