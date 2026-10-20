import json
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
d = json.load(open(p, encoding="utf-8"))["addressMap"]
meths = d["methodDefinitions"]
def show(title, pred, limit=40):
    print("=====", title)
    n = 0
    for m in meths:
        if pred(m):
            print(f'  {m["virtualAddress"]} | {m["group"]} | {m["dotNetSignature"]}')
            n += 1
            if n >= limit: break
show("VariableRegister ctor/register/init", lambda m: "VariableRegister" in m.get("group","") and any(k in m["dotNetSignature"] for k in ["ctor","Register","Add","Init","Read","Write"]))
show("CommandArg / console", lambda m: "CommandArg" in m["dotNetSignature"] or "CommandArg" in m.get("group",""), 25)
show("RGameEnvironment", lambda m: "RGameEnvironment" in m.get("group",""), 40)
