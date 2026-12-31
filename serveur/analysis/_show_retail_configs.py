import json
g=json.load(open("_retail_GlobalConfigDefinition.json",encoding="utf-8"))
for k,v in g.items():
    if k in ("m_Enabled","m_GameObject","m_Script"): continue
    s=json.dumps(v,ensure_ascii=False)
    print(k,"=",s[:220])
print("---- GameModeConfig_1v1")
m=json.load(open("_retail_GameModeConfig_1v1.json",encoding="utf-8"))
for k,v in m.items():
    if k in ("m_Enabled","m_GameObject","m_Script"): continue
    print(k,"=",json.dumps(v,ensure_ascii=False)[:400])
print("---- MainGameModeConfigList")
l=json.load(open("_retail_MainGameModeConfigList.json",encoding="utf-8"))
print(json.dumps(l.get("AvailableModes"),ensure_ascii=False)[:1500])
