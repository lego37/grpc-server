import UnityPy
B=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\22afcd27e427dc74c718d35a50f695e4.bundle"
env=UnityPy.load(B)
print('container',len(env.container))
for k in sorted(env.container): print(k)
