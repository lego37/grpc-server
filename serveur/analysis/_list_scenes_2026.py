import re,os
roots=[r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets"]
# list all .unity files in 2026 export
for root in roots:
    for dp,dn,fn in os.walk(root):
        for f in fn:
            if f.endswith('.unity'):
                print(os.path.join(dp,f).replace(root,''))
