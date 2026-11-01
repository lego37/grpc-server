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


def callbacks_empty(body):
    for name in ('OnPlayCallback', 'OnStopCallback', 'OnFinishCallback'):
        m = re.search(r'^    %s:\n      m_PersistentCalls:\n        m_Calls: (.*)$' % name, body, re.M)
        if not m or m.group(1).strip() != '[]':
            return False
    return True


nonempty = 0
total = 0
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
        total += 1
        if not callbacks_empty(body):
            nonempty += 1
            print('NONEMPTY', base, names.get(owner.get(fid)), fid)
print('total', total, 'nonempty', nonempty)

print('\n=== UIInGameContent named / special animators')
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
        if base == 'UIInGameContent' and (rec['animator_name'] or go in ('ResearchAnims', 'WarningIcon')):
            print('---', go, rec['animator_name'], 'start', rec['on_start_behaviour'], 'enable', rec['on_enable_behaviour'], 'type', rec['animation_type'])
            for cat, e in rec['categories'].items():
                if e.get('enabled'):
                    print('   ', cat, json.dumps(e, ensure_ascii=False))

print('\n=== OnEnable=0 settings')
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
        if not rec or rec['on_enable_behaviour'] != 0:
            continue
        go = names.get(owner.get(fid), '')
        desc = []
        for cat, e in rec['categories'].items():
            if e.get('enabled'):
                desc.append('%s dur=%s ease=%s from=%s to=%s' % (cat, e.get('duration'), e.get('ease'), e.get('FromValue'), e.get('ToValue')))
        print(base, go, rec['animator_name'], 'start', rec['on_start_behaviour'], '|', ' ; '.join(desc))
