import re
raw=open(r"rea\disasm\variable_register.txt","rb").read()
txt=raw.decode("utf-16") if raw[:2] in (b"\xff\xfe",b"\xfe\xff") else raw.decode("utf-8","replace")
lines=txt.splitlines()
want=("ReplayFiles","ReplayStartFrame","ReplayEndFrame","ReplaySmokeTest","SmokeTimeout","AISmokeTest","PerfTest","ProfilingOutput","ProfileMarkersInFile","PlayModeTest","DPSTest")
idx=[i for i,L in enumerate(lines) if any(w in L for w in want)]
print("hits",len(idx))
for i in idx:
    print("\n".join(lines[max(0,i-14):i+3]))
    print("-----")
