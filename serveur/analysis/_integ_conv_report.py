"""Resume compact des convertisseurs Bindy (LOT-21)."""
import re

t = open(r"E:\Battle Aces (Beta)\work\serveur\analysis\_integ_dis_conv.u8.txt",
         encoding="utf-8").read().splitlines()
hdr = [(k, l) for k, l in enumerate(t) if l.startswith("###")]
for n, (i, h) in enumerate(hdr):
    j = hdr[n + 1][0] if n + 1 < len(hdr) else len(t)
    ann = []
    cmps = []
    for line in t[i:j]:
        if ";=" in line:
            v = line.split(";=", 1)[1].strip()
            if '"' in v or v.startswith("TypeInfo:"):
                ann.append(v)
        if " cmp " in line and "rip" not in line:
            cmps.append(line.split("cmp", 1)[1].strip())
    name = h.replace("###", "").strip()
    print("###", name)
    for a in dict.fromkeys(ann):
        print("   ", a)
    if cmps:
        print("    CMP", sorted(set(cmps))[:8])