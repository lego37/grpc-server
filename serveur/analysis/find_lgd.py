import json, struct
from bisect import bisect_right
JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
DLL  = r"E:\Battle Aces (Beta)\Battle Aces (Beta)\GameAssembly.dll"
BASE = 0x180000000
d = json.load(open(JSON, encoding="utf-8"))["addressMap"]
NAMES={}
for m in d["methodDefinitions"]:
    NAMES.setdefault(int(m["virtualAddress"],16), m.get("dotNetSignature") or m.get("name"))
for k in ("apis","exports"):
    for m in d[k]: NAMES.setdefault(int(m["virtualAddress"],16), m.get("name"))
ADDRS=sorted(NAMES)
# find getters/setters
def find(sub, sigsub=None):
    out=[]
    for m in d["methodDefinitions"]:
        nm=m.get("name") or ""; sig=m.get("dotNetSignature") or ""
        if sub in nm and (sigsub is None or sigsub in sig):
            out.append((int(m["virtualAddress"],16), sig))
    return out
for A in find("LoginResponse10get_LobbyGameData") + find("LoginResponse10set_LobbyGameData") + find("LoginResponse10get_GameConfig"):
    print(hex(A[0]), A[1])
