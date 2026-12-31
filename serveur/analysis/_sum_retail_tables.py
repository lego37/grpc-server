import json,os,re
rows=json.load(open("_retail_tables.json",encoding="utf-8"))
cs=r"E:\Battle Aces (Beta)\work\DiffableCs\RGame\Uncapped"
allt=set()
for f in os.listdir(cs):
    if f.endswith(".cs"):
        t=open(os.path.join(cs,f),encoding="utf-8",errors="replace").read()
        m=re.search(r"public class (\w+Table) : IntTable<",t)
        if m: allt.add(m.group(1))
found={r["class"] for r in rows}
print("missing:",sorted(allt-found))
print("total rows:",sum(r["count"] or 0 for r in rows))
for r in sorted(rows,key=lambda x:(x["class"])):
    print("%-38s %5s  %s"%(r["class"],r["count"],r["name"]))
