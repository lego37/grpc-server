import UnityPy, os, json, re, time
base=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64"
# table classes from the managed dump
tables={}
cs=r"E:\Battle Aces (Beta)\work\DiffableCs\RGame\Uncapped"
for f in os.listdir(cs):
    if not f.endswith(".cs"): continue
    txt=open(os.path.join(cs,f),encoding="utf-8",errors="replace").read()
    m=re.search(r"public class (\w+Table) : IntTable<",txt)
    if m: tables[m.group(1)]=f
print("table classes",len(tables))
rows=[]
t0=time.time()
for f in sorted(os.listdir(base)):
    if not f.endswith(".bundle"): continue
    p=os.path.join(base,f)
    try: env=UnityPy.load(p)
    except Exception as e:
        print("ERR",f,e); continue
    for o in env.objects:
        if o.type.name!="MonoBehaviour": continue
        try: d=o.read()
        except Exception: continue
        try:
            s=d.m_Script.read()
            cls=(getattr(s,"m_ClassName","") or "")
        except Exception: cls=""
        if cls in tables:
            el=getattr(d,"_elements",None)
            n=len(el) if el is not None else None
            rows.append({"bundle":f,"path_id":o.path_id,"name":getattr(d,"m_Name",""),"class":cls,"count":n})
            print("TABLE",cls,getattr(d,"m_Name",""),n,f,flush=True)
    del env
json.dump(rows,open("_retail_tables.json","w",encoding="utf-8"),indent=1)
print("done",len(rows),"in",round(time.time()-t0,1),"s")
