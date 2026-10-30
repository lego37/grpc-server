import UnityPy, collections
B=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\b4db037eef029a3807aada7f12f1ecdc.bundle"
env=UnityPy.load(B)
print('container',list(env.container))
print('objects',len(env.objects))
print(collections.Counter(o.type.name for o in env.objects))
names=[]
for o in env.objects:
    if o.type.name=='GameObject':
        try:
            d=o.read(); names.append((o.path_id,d.m_Name,d.m_IsActive))
        except Exception as e: pass
print('gameobjects',len(names))
for pid,n,a in names[:200]: print(pid,repr(n),a)
print('--- canvases')
for o in env.objects:
    if o.type.name=='Canvas':
        try:
            d=o.read(); print(o.path_id,'go',d.m_GameObject.path_id,'renderMode',getattr(d,'m_RenderMode','?'),'order',getattr(d,'m_SortingOrder','?'),'layer',getattr(d,'m_SortingLayerID','?'))
        except Exception as e: print('err',o.path_id,e)
