for f in ("runsmoketest_moveNext.txt","replay_states.txt"):
    lines=open(f,encoding="utf-8",errors="replace").read().splitlines()
    out=[]
    for L in lines:
        if "TypeInfo:" in L: continue
        if "call 0x18061cc00" in L: continue
        if "lock or dword ptr [rsp]" in L: continue
        out.append(L)
    open(f.replace(".txt","_filtered.txt"),"w",encoding="utf-8").write("\n".join(out))
    print(f,len(lines),"->",len(out))
