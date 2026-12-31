import re,glob,os
root=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets"
for p in sorted(glob.glob(os.path.join(root,'Play Sound*.asset'))):
    t=open(p,encoding='utf-8',errors='replace').read()
    name=re.search(r'^  NodeName: (.*)$',t,re.M).group(1).strip()
    aid=re.search(r'^  _audioKey:\n    _id: (\d+)',t,re.M)
    ch=re.search(r'^  _channelType: (\d+)',t,re.M)
    ev=re.search(r'^  _eventType: (\d+)',t,re.M)
    print(f'{name:20} audio={aid.group(1) if aid else "?"} channel={ch.group(1) if ch else "?"} event={ev.group(1) if ev else "?"}')
