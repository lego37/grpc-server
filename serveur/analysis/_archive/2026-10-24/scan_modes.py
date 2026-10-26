import json, re
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d = json.load(open(p, encoding="utf-8"))["addressMap"]
meths, lits, types = d["methodDefinitions"], d["stringLiterals"], d["typeInfoPointers"]

print("===== etats (FSM) de RGameSingleton =====")
for t in types:
    n = t.get("dotNetType","")
    if "RGameSingleton+" in n:
        print("  ", t["virtualAddress"], "|", n)
print()
print("===== methodes Serveur/Host/Start de RGame/RGameSingleton =====")
pat = re.compile(r"(Server|Host|StartServer|RunServer|Headless|Batch)", re.I)
n=0
for m in meths:
    g = m.get("group","")
    if "RGame.dll" in g and pat.search(m["dotNetSignature"]) and "State" not in m["dotNetSignature"]:
        print(f'   {m["virtualAddress"]} | {g.split("/",1)[1]} | {m["dotNetSignature"]}')
        n+=1
        if n>70: break
print()
print("===== chaines CLI / modes =====")
for s in lits:
    t = s["string"]
    if len(t)<=40 and re.fullmatch(r"-{1,2}[A-Za-z][A-Za-z0-9_\-]{1,25}", t or ""):
        print(f'   {s["virtualAddress"]} | {t}')
