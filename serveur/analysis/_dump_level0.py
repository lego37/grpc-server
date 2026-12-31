import UnityPy,collections,os
P=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\level0"
env=UnityPy.load(P)
print('objects',len(env.objects))
c=collections.Counter(o.type.name for o in env.objects)
print(c)
# mono scripts names
scripts={}
for o in env.objects:
    if o.type.name=='MonoScript':
        try: d=o.read(); scripts[o.path_id]=(d.m_ClassName,d.m_Namespace,d.m_AssemblyName)
        except Exception as e: scripts[o.path_id]=('<err>','','')
print('scripts',len(scripts))
# dump gameobjects hierarchy and components
for o in env.objects:
    if o.type.name in ('GameObject','Transform','RectTransform','Canvas','Camera','MonoBehaviour'):
        try:
            d=o.read()
        except Exception as e:
            continue
        if o.type.name=='GameObject':
            print('GO',o.path_id,repr(d.m_Name),'active',d.m_IsActive)
        elif o.type.name in ('Transform','RectTransform'):
            go=d.m_GameObject
            print(' TR',o.path_id,'go',go.path_id if go else None,'father',d.m_Father.path_id if d.m_Father else None)
        elif o.type.name=='MonoBehaviour':
            s=d.m_Script
            nm=scripts.get(s.path_id,('?','','')) if s else ('?','','')
            print(' MB',o.path_id,'go',d.m_GameObject.path_id if d.m_GameObject else None,'script',nm)
        else:
            print(' ',o.type.name,o.path_id)
