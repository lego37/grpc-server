import UnityPy, collections, os
B=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\2d34450d92b74b16c4045837c2039a3c.bundle"
env=UnityPy.load(B)
print('container',len(env.container))
for k in sorted(env.container): print(k)
print(collections.Counter(o.type.name for o in env.objects))
