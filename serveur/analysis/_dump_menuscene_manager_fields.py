import re
p=r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\RGameManagers.unity"
txt=open(p,encoding='utf-8',errors='replace').read()
for m in re.finditer(r'^--- !u!114 &(\d+)\n(.*?)(?=^--- |\Z)',txt,re.M|re.S):
    oid,body=m.group(1),m.group(2)
    if '_unitPreviewSceneAsset' in body or '_cockpitSceneAsset' in body:
        print('MB',oid)
        # print fields until 'references'
        lines=body.splitlines()
        for ln in lines:
            if ln.startswith('  ') and not ln.startswith('    '):
                print(ln)
        print('---')
