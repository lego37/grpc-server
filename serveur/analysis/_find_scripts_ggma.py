import UnityPy, collections
P=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\globalgamemanagers.assets"
env=UnityPy.load(P)
print('objects',len(env.objects))
print(collections.Counter(o.type.name for o in env.objects))
n=0
for o in env.objects:
    if o.type.name=='MonoScript':
        n+=1
        try: d=o.read()
        except: continue
        cls=getattr(d,'m_ClassName','')
        ns=getattr(d,'m_Namespace','')
        if cls in ('UIMenuController','UIPopupController','UIDialogController','MenuFlowController','FlowController','UIMenuTutorialController','UIPoolManager','UIPrefabTable','ShowUIObject','UIObject','UIMenuScreenInputBlocker','UIScreenCanvas','NavigationStackEventListenerVM'):
            print(o.path_id, (ns+'.' if ns else '')+cls, getattr(d,'m_AssemblyName',''))
print('monoscripts',n)
