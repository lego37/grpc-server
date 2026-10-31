for f in ("runsmoketest_moveNext.txt","replay_states.txt"):
    raw=open(f,"rb").read()
    print(f, raw[:8])
    txt=raw.decode("utf-16") if raw[:2] in (b"\xff\xfe",b"\xfe\xff") else raw.decode("utf-8","replace")
    lines=txt.splitlines()
    out=[L for L in lines if ("TypeInfo:" not in L and "call 0x18061cc00" not in L and "lock or dword ptr [rsp]" not in L)]
    open(f.replace(".txt","_filtered.txt"),"w",encoding="utf-8").write("\n".join(out))
    print("  ",len(lines),"->",len(out))
