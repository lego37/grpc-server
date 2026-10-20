import os, re
P = r"E:\Battle Aces (Beta)\work\serveur\analysis\proto"
want = ["CreateGameRequest","CreateGameResponse","DevLoginData","SteamLoginRequestData","SteamLoginResponseData",
        "ServerConfig","GameConfig","ProfileData","DebugGameInstanceListNotification","DebugCommandNotification",
        "GameConnectionInfo","GameClientConsumer","InputActionsEncoded","JoinedGame","GameConfigParameters",
        "CreateLobbyRequest","LobbyStateNotification","AIPlayerAssignmentNotification","ProbeConnectionNotification"]
files = {}
for fn in os.listdir(P):
    if not fn.endswith(".proto"): continue
    txt = open(os.path.join(P, fn), encoding="utf-8").read()
    for m in re.finditer(r"^message (\w+) \{", txt, re.M):
        files.setdefault(m.group(1), fn)
for w in want:
    print("%-38s %s" % (w, files.get(w, "*** ABSENT ***")))
