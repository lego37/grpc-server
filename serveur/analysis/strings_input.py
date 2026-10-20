import re, os
p=r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\03ea80691548bd9ae4025f0c566acb1b.bundle"
d=open(p,"rb").read()
seen=[]
for m in re.finditer(rb"[\x20-\x7e]{3,120}", d):
    s=m.group().decode("ascii")
    if re.search(r"Keyboard|Mouse/|Gamepad|Terminal|Debug", s):
        seen.append((m.start(), s))
for off,s in seen:
    print(hex(off), s)
