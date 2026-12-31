import UnityPy, os, collections, json
B=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\2fa2b6e70fed51f3d26c422052c7443a.bundle"
env=UnityPy.load(B)
print('objects:',len(env.objects))
c=collections.Counter(o.type.name for o in env.objects)
print(c)
# list MonoBehaviours with FlowNode-ish names
for o in env.objects:
    if o.type.name in ('MonoBehaviour','ScriptableObject'):
        try:
            d=o.read()
            n=getattr(d,'m_Name','')
        except Exception as e:
            n='<err>'
        if any(x in str(n) for x in ('Flow','Menu','Node','UI')):
            print(o.type.name, o.path_id, n)
