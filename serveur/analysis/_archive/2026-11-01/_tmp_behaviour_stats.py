import collections
import glob
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import _ui_animation_inventory as inv

FILES = {os.path.splitext(os.path.basename(p))[0]: p for p in glob.glob(os.path.join(inv.ASSETS, '*.prefab'))}
TABLE = json.load(open(os.path.join(inv.ROOT, '_uiprefab_table.json'), encoding='utf-8'))

start0 = collections.Counter()
enable0 = []
callbacks = 0
animtype = collections.Counter()
named = []
for pid, item in sorted(TABLE.items(), key=lambda kv: int(kv[0])):
    base = os.path.splitext(os.path.basename(item.get('addr') or ''))[0]
    path = FILES.get(base)
    if not path:
        continue
    docs = inv.split_docs(inv.read(path))
    names = inv.go_names(docs)
    owner = inv.component_owner(docs)
    for cls, fid, body in docs:
        if cls != '114' or inv.UI_ANIMATOR_FILEID not in body:
            continue
        rec = inv.parse_ui_animator(body)
        if not rec:
            continue
        go = names.get(owner.get(fid), '')
        if rec['on_start_behaviour'] == 0:
            start0[base] += 1
        if rec['on_enable_behaviour'] == 0:
            enable0.append((base, go, rec['on_start_behaviour'], rec['animation_type']))
        if rec['animator_name']:
            named.append((base, go, rec['animator_name'], rec['on_start_behaviour'], rec['on_enable_behaviour'], rec['animation_type']))
        if 'OnPlayCallback:\n        m_Calls: []' not in body or 'OnFinishCallback:\n        m_Calls: []' not in body:
            callbacks += 1
        animtype[rec['animation_type']] += 1

print('OnStart=0 by prefab:')
for k, v in start0.most_common():
    print('  %-52s %d' % (k, v))
print('\nOnEnable=0:')
for row in enable0:
    print('  ', row)
print('\nNamed:')
for row in named:
    print('  ', row)
print('\ncallbacks non-empty (or parse mismatch):', callbacks)
print('animation types:', dict(animtype))
