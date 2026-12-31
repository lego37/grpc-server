import UnityPy, json
B=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\22afcd27e427dc74c718d35a50f695e4.bundle"
T={-8610502899701476352:"GameModeConfig_1v1",8620910304485419667:"GlobalConfigDefinition",2546735014935278853:"ClientGlobalConfigDefinition",-7856947045019982332:"MainGameModeConfigList",2338970202470254848:"TutorialConfig"}
def conv(v, depth=0):
    if depth>10: return "<deep>"
    if isinstance(v,(str,int,float,bool)) or v is None: return v
    if isinstance(v,(list,tuple)): return [conv(x,depth+1) for x in v]
    if isinstance(v,dict): return {str(k):conv(x,depth+1) for k,x in v.items()}
    dd=getattr(v,"__dict__",None)
    if dd is not None:
        out={}
        for k,x in dd.items():
            if k in ("object_reader","assets_file"): continue
            out[k]=conv(x,depth+1)
        return out
    return str(v)
env=UnityPy.load(B)
for pid,name in T.items():
    o=next((x for x in env.objects if x.path_id==pid),None)
    if o is None: print("missing",name); continue
    d=o.read(); data=conv(d)
    json.dump(data,open("_retail_%s.json"%name,"w",encoding="utf-8"),indent=1,ensure_ascii=False)
    print("=== ",name,"keys:",list(data.keys())[:25])
