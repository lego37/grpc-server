import UnityPy
B=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\2fa2b6e70fed51f3d26c422052c7443a.bundle"
env=UnityPy.load(B)
scripts={}
for o in env.objects:
    if o.type.name=="MonoScript":
        d=o.read()
        scripts[o.path_id]=((getattr(d,"m_Namespace","") or "")+"."+(getattr(d,"m_ClassName","") or "")).strip(".")
print("scripts",len(scripts))
print("has UIPrefabTable script:", [k for k,v in scripts.items() if "UIPrefabTable"==v])
sample=[o for o in env.objects if o.type.name=="MonoBehaviour"][:3]
for o in sample:
    try:
        d=o.read()
        print("mb",o.path_id,type(d), getattr(d,"m_Script",None))
        print(list(d.__dict__.keys())[:20] if hasattr(d,"__dict__") else "no dict")
    except Exception as e:
        print("ERR",e)
print("files", env.files.keys())
