import re,os
root=r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets"
targets=['_1v1Button','_playButton','_surveyPrompt','_playButton','_1vAIButton']
for dp,dn,fn in os.walk(root):
    for f in fn:
        if not f.endswith('.prefab'): continue
        p=os.path.join(dp,f)
        try: txt=open(p,encoding='utf-8',errors='replace').read()
        except: continue
        if any(t in txt for t in targets):
            print(f, [t for t in targets if t in txt])
