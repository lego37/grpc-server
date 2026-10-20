import json, os
p = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
out = r"E:\Battle Aces (Beta)\work\serveur\analysis"
d = json.load(open(p, encoding="utf-8"))["addressMap"]

KW = ["udp","tcp","socket","quic","kcp","enet","netcode","litenet","reliable","channel",
      "websocket","http2","signalr","grpc-web","GameConnectionInfo","GameServer","game_server",
      "join","Join","port =","bind","listen","ipaddress","dns","endpoint"]

lines = []
for s in d["stringLiterals"]:
    t = s["string"]
    if len(t) > 160: continue
    for k in KW:
        if k in t:
            lines.append(f'S {s["virtualAddress"]} | {t}')
            break
open(os.path.join(out,"strings_net.txt"),"w",encoding="utf-8").write("\n".join(lines))
print("strings_net:", len(lines))

# types contenant Net/Transport/Socket/GameServer/Connection
tlines = []
for x in d["typeInfoPointers"]:
    n = x.get("dotNetType","")
    if any(k.lower() in n.lower() for k in ["GameServer","Transport","Socket","Udp","Tcp","Network","NetClient","NetServer","Connection","LiteNet","ENet","Kcp"]):
        tlines.append(f'{x["virtualAddress"]} | {x["type"]} | {n}')
open(os.path.join(out,"types_net.txt"),"w",encoding="utf-8").write("\n".join(sorted(set(tlines))))
print("types_net:", len(set(tlines)))
