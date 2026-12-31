import json
d=json.load(open('_2fa2_scripts.json',encoding='utf-8'))
targets={'1011773157','619787533','-1445952170','1230007570','1957982039','-218231429','929553812','-86967006','1068371913','-249147439','1670307997','-1820458009'}
for k,v in d.items():
    if k in targets: print(k,v)
# search by class names
for k,v in d.items():
    if any(t in v for t in ('PlayScreen','MainMenu','UIMenuController','OptionsMenu')):
        print('NAME',k,v)
