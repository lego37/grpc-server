import json,os
d=json.load(open("_uiprefab_table_retail.json",encoding="utf-8"))
g2a={}
for line in open("_catalog_guid_addr.tsv",encoding="utf-8"):
    line=line.rstrip("\n")
    if not line: continue
    parts=line.split("\t")
    if len(parts)>=2: g2a[parts[0]]=parts[1]
print("guid map",len(g2a))
rows=[]
for e in d["_elements"]:
    g=e["UIPrefabAsset"]["m_AssetGUID"]
    t=e["UIObjectType"]["_typeName"].split(",")[0].split(".")[-1]
    p=e.get("PoolInfo") or {}
    rows.append((e["_id"],t,g,g2a.get(g,"?"),p.get("IsModal"),p.get("DefaultCapacity"),p.get("MaxSize"),p.get("PrewarmAmount"),e.get("DebugOnly")))
print("id  type  prefab  modal cap max prewarm dbg")
for r in rows:
    if r[0] in (1,2,3,4,6): print(r)
unres=sum(1 for r in rows if r[3]=="?")
print("unresolved",unres,"of",len(rows))
json.dump([dict(zip(["id","type","guid","addr","modal","cap","max","prewarm","debug"],r)) for r in rows],open("_uiprefab_table_retail_named.json","w",encoding="utf-8"),indent=1,ensure_ascii=False)
