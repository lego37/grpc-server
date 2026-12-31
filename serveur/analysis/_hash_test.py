import zlib, struct, hashlib
targets={'UIMenuController':1068371913,'UIPopupController':-249147439,'UIDialogController':1670307997,'UILoginFlowController':-1820458009}
def fnv1a(s):
    h=0x811c9dc5
    for b in s.encode(): h=((h^b)*0x01000193)&0xffffffff
    return h
def fnv1(s):
    h=0x811c9dc5
    for b in s.encode(): h=((h*0x01000193)&0xffffffff)^b
    return h
def djb2(s):
    h=5381
    for b in s.encode(): h=((h*33)+b)&0xffffffff
    return h
for cls,t in targets.items():
    print('===',cls,t,hex(t&0xffffffff))
    for s in (cls,'Uncapped.UI.'+cls,'Uncapped.'+cls,'RGame.'+cls,'RGame.dll'+cls,'RGame.dll:'+cls,'RGame.dll|'+cls,'Assembly-CSharp.dll:'+cls,'Assembly-CSharp.dll|'+cls,'RGame|'+cls,'RGame:'+cls,'RGame.'+cls,'UnityEngine.'+cls):
        vals={'fnv1a':fnv1a(s),'fnv1':fnv1(s),'crc':zlib.crc32(s.encode()),'djb2':djb2(s)}
        for k,v in vals.items():
            if v==(t&0xffffffff): print('MATCH',k,repr(s))
    # print some candidates
    for s in ('Uncapped.UI.'+cls,cls):
        print(' ',repr(s),'fnv1a',fnv1a(s),'crc',zlib.crc32(s.encode()))
