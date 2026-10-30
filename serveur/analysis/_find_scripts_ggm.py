import UnityPy, collections
P=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\globalgamemanagers"
env=UnityPy.load(P)
print('objects',len(env.objects))
print(collections.Counter(o.type.name for o in env.objects))
for o in env.objects:
    if o.type.name=='MonoScript':
        try:
            d=o.read()
        except Exception as e:
            continue
        name=getattr(d,'m_ClassName','')
        ns=getattr(d,'m_Namespace','')
        if 'UIMenuController' in name or 'UIPopupController' in name or 'UIDialogController' in name or name in ('MenuFlowController','FlowController','UIMenuTutorialController','UIPoolManager','UIPrefabTable'):
            print(o.path_id, ns+'.'+name, getattr(d,'m_AssemblyName',''))
