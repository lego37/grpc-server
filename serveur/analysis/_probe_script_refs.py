import UnityPy, struct
# find UnitPreviewScene script id
P=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\globalgamemanagers.assets"
env=UnityPy.load(P)
for o in env.objects:
    if o.type.name=='MonoScript':
        try: d=o.read()
        except: continue
        if getattr(d,'m_ClassName','') in ('UnitPreviewScene','CockpitScene','UIMenuController'):
            print('script',o.path_id,getattr(d,'m_ClassName',''))
# read MB on Hangar Scene
B=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\b4db037eef029a3807aada7f12f1ecdc.bundle"
env=UnityPy.load(B)
for o in env.objects:
    if o.type.name=='MonoBehaviour':
        raw=o.get_raw_data()
        fileid,=struct.unpack_from('<i',raw,0)
        gopath,=struct.unpack_from('<q',raw,4)
        en=raw[12]; off=16
        sfid,=struct.unpack_from('<i',raw,off); off+=4
        spid,=struct.unpack_from('<q',raw,off); off+=8
        print('MB',o.path_id,'go',gopath,'script_file',sfid,'script_path',spid,'len',len(raw))
