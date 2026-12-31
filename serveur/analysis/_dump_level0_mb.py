import UnityPy
P=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\level0"
env=UnityPy.load(P)
for o in env.objects:
    if o.type.name=='MonoBehaviour':
        try: d=o.read()
        except Exception as e: print('ERR',o.path_id,e); continue
        go=d.m_GameObject.path_id if d.m_GameObject else None
        s=d.m_Script
        print('MB',o.path_id,'go',go,'script_pathid',s.path_id if s else None,'file',s.file_id if s else None)
        try:
            keys=[k for k in d.__dict__.keys() if not k.startswith('m_')]
            print('   fields:',keys)
        except Exception as e: pass
