import UnityPy, os, json, sys, time
base=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64"
WANT=("UIPrefabTable","GlobalConfigDefinition","ClientGlobalConfigDefinition","StaticGameData","TutorialConfig","GameModeConfig")
found={}
t0=time.time()
for f in sorted(os.listdir(base)):
    if not f.endswith(".bundle"): continue
    p=os.path.join(base,f)
    try: env=UnityPy.load(p)
    except Exception as e:
        print("ERR",f,e); continue
    scripts={}
    for o in env.objects:
        if o.type.name=="MonoScript":
            try:
                d=o.read(); scripts[o.path_id]=((getattr(d,"m_Namespace","") or "")+"."+(getattr(d,"m_ClassName","") or "")).strip(".")
            except Exception: pass
    for o in env.objects:
        if o.type.name!="MonoBehaviour": continue
        try: d=o.read()
        except Exception: continue
        nm=getattr(d,"m_Name","") or ""
        cls=None
        try:
            s=d.m_Script.read()
            cls=((getattr(s,"m_Namespace","") or "")+"."+(getattr(s,"m_ClassName","") or "")).strip(".")
        except Exception: pass
        if any(w in (cls or "") or w in nm for w in WANT):
            key=f"{f}:{o.path_id}"
            found[key]={"bundle":f,"path_id":o.path_id,"name":nm,"class":cls}
            print("HIT",key,nm,cls,flush=True)
    del env
print("done",len(found),"in",round(time.time()-t0,1),"s")
json.dump(found,open("_retail_wanted_assets.json","w"),indent=1)
