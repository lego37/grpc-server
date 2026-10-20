import re, os
D = r"E:\Battle Aces (Beta)\work\serveur\analysis\proto"
NAMES = ("JoinedGame", "GameStarted", "InputActionsEncoded", "AIPlayerAssignmentNotification",
         "InputActions", "GameConfig", "GameData", "ConnectResponse", "ReadyToPlay")
for f in sorted(os.listdir(D)):
    if not f.endswith(".proto"):
        continue
    s = open(os.path.join(D, f), encoding="utf-8", errors="replace").read()
    for name in NAMES:
        m = re.search(r"message %s \{(.*?)\n\}" % name, s, re.S)
        if m:
            print("=== %s   (%s) ===" % (name, f))
            print(m.group(0))
            print()
