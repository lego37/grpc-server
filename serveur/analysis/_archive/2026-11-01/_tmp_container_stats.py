import glob
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import _ui_animation_inventory as inv

FILES = {os.path.splitext(os.path.basename(p))[0]: p for p in glob.glob(os.path.join(inv.ASSETS, '*.prefab'))}
TABLE = json.load(open(os.path.join(inv.ROOT, '_uiprefab_table.json'), encoding='utf-8'))
UICONTAINER = '-518163228'

containers = 0
nonempty = []
for pid, item in sorted(TABLE.items(), key=lambda kv: int(kv[0])):
    base = os.path.splitext(os.path.basename(item.get('addr') or ''))[0]
    path = FILES.get(base)
    if not path:
        continue
    docs = inv.split_docs(inv.read(path))
    names = inv.go_names(docs)
    owner = inv.component_owner(docs)
    for cls, fid, body in docs:
        if cls != '114' or ('m_Script: {fileID: %s' % UICONTAINER) not in body:
            continue
        containers += 1
        show = re.search(r'  ShowProgressors: \[(.*?)\]', body, re.S)
        hide = re.search(r'  HideProgressors: \[(.*?)\]', body, re.S)
        both = re.search(r'  ShowHideProgressors: \[(.*?)\]', body, re.S)
        if any(x and x.group(1).strip() for x in (show, hide, both)):
            nonempty.append((base, names.get(owner.get(fid)), fid, body))
print('UIContainer total', containers, 'non-empty', len(nonempty))
for base, name, fid, body in nonempty:
    print('=====', base, name, fid)
    for line in body.splitlines():
        if re.match(r'  (ShowProgressors|HideProgressors|ShowHideProgressors|OnStartBehaviour|DisableGameObjectWhenHidden)', line):
            print(line)
