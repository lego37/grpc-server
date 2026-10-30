import re,glob,os
root=r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets"
for p in sorted(glob.glob(os.path.join(root,'Show UI Object*.asset'))):
    t=open(p,encoding='utf-8',errors='replace').read()
    name=re.search(r'^  NodeName: (.*)$',t,re.M).group(1).strip()
    goback=re.findall(r"Value: '\{\"CanGoBack\":(true|false)\}'",t)
    outs=[]
    m=re.search(r'^  OutputPorts:\n(.*?)(?=^  RunUpdate:)',t,re.M|re.S)
    if m:
        for vm in re.finditer(r"Value: '(.*?)'\n",m.group(1)):
            v=vm.group(1)
            bm=re.search(r'"ButtonId":\{"Category":"([^"]*)","Name":"([^"]*)"',v)
            if bm: outs.append(bm.group(1)+'/'+bm.group(2))
    print(f'{name:26} goback={goback} out={outs}')
