raw=open(r"rea\disasm\rgameinit_subsysreg.txt","rb").read()
txt=raw.decode("utf-16") if raw[:2] in (b"\xff\xfe",b"\xfe\xff") else raw.decode("utf-8","replace")
lines=[L for L in txt.splitlines() if "TypeInfo:" not in L and "call 0x18061cc00" not in L and "lock or dword ptr [rsp]" not in L]
open(r"rea\disasm\rgameinit_subsysreg_filtered.txt","w",encoding="utf-8").write("\n".join(lines))
print(len(lines))
