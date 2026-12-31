import os
base=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data"
for fn in ('sharedassets0.assets','globalgamemanagers.assets','resources.assets'):
    p=os.path.join(base,fn)
    data=open(p,'rb').read()
    print('='*40,fn,len(data))
    for needle in (b'_uiConfigurations',b'CockpitScene',b'WorldCenter',b'UnitPreviewScene',b'UIMenuController'):
        idx=data.find(needle)
        print(needle.decode(),idx)
        if idx>=0:
            print('   ',data[max(0,idx-60):idx+80])
