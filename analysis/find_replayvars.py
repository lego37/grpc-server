import re
p=r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data\il2cpp_data\Metadata\global-metadata.dat"
d=open(p,"rb").read()
for pat in (b"ReplayFiles", b"replayfiles", b"ReplayStartFrame", b"SmokeTest", b"ReplayFolder"):
    i=d.find(pat)
    print(pat, hex(i) if i>=0 else "absent")
    if i>=0:
        print("   ", d[max(0,i-80):i+120])
