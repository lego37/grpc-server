import UnityPy, json, sys
B=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\22afcd27e427dc74c718d35a50f695e4.bundle"
TARGETS={"_uiprefab_table_retail.json":-7822998007126652402}
def conv(v, depth=0):
    if depth>8: return "<deep>"
    if isinstance(v,(str,int,float,bool)) or v is None: return v
    if isinstance(v,(list,tuple)): return [conv(x,depth+1) for x in v]
    if isinstance(v,dict): return {str(k):conv(x,depth+1) for k,x in v.items()}
    dd=getattr(v,"__dict__",None)
    if dd is not None:
        out={}
        for k,x in dd.items():
            if k in ("object_reader","assets_file"): continue
            if k.startswith("_") and k not in ("_elements","_id","_typeName","m_AssetGUID","m_SubObjectName","m_FileID","m_PathID"): continue
            out[k]=conv(x,depth+1)
        return out
    return str(v)
env=UnityPy.load(B)
for out,pid in TARGETS.items():
    o=next(x for x in env.objects if x.path_id==pid)
    d=o.read()
    data=conv(d)
    json.dump(data,open(out,"w",encoding="utf-8"),indent=1,ensure_ascii=False)
    print("wrote",out)
    els=data.get("_elements") or []
    print("elements",len(els))
    for e in els[:5]: print(json.dumps(e,ensure_ascii=False)[:400])
