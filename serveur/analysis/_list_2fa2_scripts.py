import UnityPy, struct, collections, json
B=r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\2fa2b6e70fed51f3d26c422052c7443a.bundle"
env=UnityPy.load(B)
scripts={}
bad=0
for o in env.objects:
    if o.type.name=='MonoScript':
        try: d=o.read()
        except Exception as e:
            bad+=1; continue
        scripts[o.path_id]=((getattr(d,'m_Namespace','') or '')+'.'+(getattr(d,'m_ClassName','') or '')).strip('.')
print('monoscripts',len(scripts),'bad',bad)
want={}
for pid,n in scripts.items():
    if any(t in n for t in ('UIMenuController','UIPopupController','UIDialogController','UIMenuTutorialController','UIPoolManager','UIPrefabTable','ShowUIObject','UIMenuScreenInputBlocker','NavigationStackEventListenerVM','UIObject','MenuFlowController')):
        print(pid,n); want[pid]=n
json.dump({str(k):v for k,v in scripts.items()},open('_2fa2_scripts.json','w'),indent=1)
json.dump({str(k):v for k,v in want.items()},open('_2fa2_target_scripts.json','w'),indent=1)
