import os,re,sys
targets={
'4b6e9222c6b890347bdc21c7a7783bd4':'font',
'a73582bedf2cb4d4585cbdf8bc81b5f5':'font',
'b6ac5d5f333bb2e439b1ff42c9577438':'font',
'af821d0fceca36b499d9251025f2305c':'font',
'41f514614ef5a5940872be05077bd146':'sprite',
'5f0900f32b123c64784f94e5e9da2b15':'sprite',
'6008f01aa21dbb84082f11e42c9b0819':'sprite',
'd3858d89219aa6c4899c40210a3eb58f':'sprite',
'6dadcbbf8e0f12b4e8821f21efff228a':'sprite',
'820acbdfa1db93c4297e7023d3f5f4a4':'sprite',
'c8a7991a9afcade46ba062bfe33d8bf4':'material',
'aab7c85ea04865649a46181a8db5b134':'material',
'2a079b5146be0484b86461d0e32359b2':'loc-table',
'84a17138107aeb3438fad84d922c9c1c':'loc-table',
'c620570585460cd4e876db83892902f1':'pool',
'0de53d8accccfed41939c8b42f13a5fd':'tables',
'61cb8f3977e3eeb4c9d45b01b680fd0b':'cockpit-asset',
'2ef072557bcf62242b1b5ee857299745':'hangar-asset',
}
roots=[r'E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets']
found={}
for root in roots:
    for dp,dn,fn in os.walk(root):
        for f in fn:
            if not f.endswith('.meta'): continue
            p=os.path.join(dp,f)
            try:
                head=open(p,encoding='utf-8',errors='ignore').read(300)
            except: continue
            m=re.search(r'^guid: ([0-9a-f]{32})',head,re.M)
            if not m: continue
            g=m.group(1)
            if g in targets and g not in found:
                found[g]=p[:-5]
for g,t in targets.items():
    print(g,t,'->',found.get(g,'NOT FOUND'))
