import UnityPy, os
B=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\2fa2b6e70fed51f3d26c422052c7443a.bundle"
env=UnityPy.load(B)
print('container entries:',len(env.container))
keys=sorted(env.container)
for k in keys:
    if any(x in k.lower() for x in ('flow','menu','node','screen')) and k.lower().endswith('.asset'):
        print(k)
print('--- total .asset:',sum(1 for k in keys if k.lower().endswith('.asset')))
