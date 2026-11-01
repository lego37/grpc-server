import json
import os
import re
import sys

sys.path.insert(0, r'E:\Battle Aces (Beta)\work\serveur\analysis')
import _ui_animation_inventory as inv

PLAY = r'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\IntroDirectorAnimDefault.playable'
PREFAB = r'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\UIInGameContent.prefab'

text = inv.read(PLAY)
docs = inv.split_docs(text)
by_id = {fid: (cls, body) for cls, fid, body in docs}

for cls, fid, body in docs:
    if 'Activation Track' in body or 'OptionsConcedeFlow' in body:
        if 'm_Clips:' not in body:
            continue
        name = re.search(r'm_Name: (.*)', body).group(1).strip()
        print('=====', name, fid)
        for m in re.finditer(r'^  - m_Version: 1\n    m_Start: ([^\n]+)\n    m_ClipIn: [^\n]+\n    m_Asset: \{fileID: (-?\d+)\}\n    m_Duration: ([^\n]+)', body, re.M):
            print('   start', m.group(1), 'duration', m.group(3), 'asset', m.group(2))

prefab_docs = inv.split_docs(inv.read(PREFAB))
names = inv.go_names(prefab_docs)
owner = inv.component_owner(prefab_docs)
print('\nbound gameobjects:')
for gid in ('1909722627370069', '1256069497284392', '1918264173551851', '1416253096181996', '1996929721055303'):
    print(gid, names.get(gid), 'owner', owner.get(gid))
