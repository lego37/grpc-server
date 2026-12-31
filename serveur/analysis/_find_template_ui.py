import UnityPy, struct, collections, json, os
B=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\2d34450d92b74b16c4045837c2039a3c.bundle"
env=UnityPy.load(B)
objs={o.path_id:o for o in env.objects}
# MonoScripts
scripts={}
for o in env.objects:
    if o.type.name=='MonoScript':
        try: d=o.read()
        except: continue
        scripts[o.path_id]=(getattr(d,'m_Namespace','')+'.'+getattr(d,'m_ClassName','')).strip('.')
print('monoscripts',len(scripts))
for pid,n in sorted(scripts.items()): print(' ',pid,n)
# parse MonoBehaviour headers
def parse_mb(o):
    raw=o.get_raw_data()
    off=0
    fileid,=struct.unpack_from('<i',raw,off); off+=4
    pathid,=struct.unpack_from('<q',raw,off); off+=8
    enabled=raw[off]; off+=1
    off+=3  # align
    sfid,=struct.unpack_from('<i',raw,off); off+=4
    spid,=struct.unpack_from('<q',raw,off); off+=8
    # string: int32 len + bytes + align4
    ln,=struct.unpack_from('<i',raw,off); off+=4
    name=raw[off:off+ln].decode('utf-8','replace'); off+=ln
    off=(off+3)&~3
    return dict(go=pathid,go_file=fileid,script=spid,script_file=sfid,name=name)
# GameObjects and Transforms
go_name={}
for o in env.objects:
    if o.type.name=='GameObject':
        try: d=o.read(); go_name[o.path_id]=d.m_Name
        except: pass
tr={}
for o in env.objects:
    if o.type.name in ('Transform','RectTransform'):
        try:
            d=o.read()
            tr[o.path_id]=dict(go=d.m_GameObject.path_id, father=d.m_Father.path_id if d.m_Father else 0, children=[c.path_id for c in (d.m_Children or [])])
        except: pass
go2tr={v['go']:k for k,v in tr.items()}
print('gos',len(go_name),'trs',len(tr))
# find components with target scripts
targets=['UIMenuController','UIPopupController','UIDialogController','UIMenuTutorialController','UIPoolManager','UIPrefabTable','ShowUIObject','UIMenuScreenInputBlocker','NavigationStackEventListenerVM']
hits=[]
for o in env.objects:
    if o.type.name!='MonoBehaviour': continue
    try: h=parse_mb(o)
    except Exception as e: continue
    sname=scripts.get(h['script'])
    if sname and any(t in sname for t in targets):
        hits.append((sname,h['go'],h['name'],o.path_id))
print('hits',len(hits))
for sname,go,nm,pid in hits:
    print(sname,'go',go,repr(go_name.get(go)),'mbname',repr(nm),'mb',pid)
