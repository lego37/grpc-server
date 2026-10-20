import json
from bisect import bisect_right
d = json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json", encoding="utf-8"))["addressMap"]
NAMES={}
for m in d["methodDefinitions"]: NAMES.setdefault(int(m["virtualAddress"],16), (m.get("dotNetSignature") or m.get("name")))
A=sorted(NAMES)
for target in (0x183e4bb55, 0x183e3cb1a, 0x183de9cb2):
    i=bisect_right(A,target)-1
    print(hex(target),"->",hex(A[i]),NAMES[A[i]])
