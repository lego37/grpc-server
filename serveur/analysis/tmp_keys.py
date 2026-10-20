import json
d=json.load(open(r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json",encoding="utf-8"))["addressMap"]
print("cles de addressMap:", list(d.keys()))
for k,v in d.items():
    if isinstance(v,list) and v and isinstance(v[0],dict):
        print("  ",k,"-> champs:",list(v[0].keys())[:25])
        break
EOF_MARKER
