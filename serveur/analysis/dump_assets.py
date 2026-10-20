import UnityPy, sys, re, os
B = r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\22afcd27e427dc74c718d35a50f695e4.bundle"
names = sys.argv[1:]
env = UnityPy.load(B)
out = r"E:\Battle Aces (Beta)\work\serveur\analysis"
for want in names:
    tgt = None
    for path, pptr in env.container.items():
        if path.endswith(want):
            tgt = pptr
            break
    if tgt is None:
        print("ABSENT:", want); continue
    for o in env.objects:
        if o.path_id == tgt.path_id:
            data = o.get_raw_data()
            break
    fn = os.path.join(out, want.replace(" ", "_") + ".raw")
    open(fn, "wb").write(data)
    print("=== %s : %d octets -> %s" % (want, len(data), fn))
    strs = [(m.start(), m.group().decode("utf-8", "replace")) for m in re.finditer(rb"[\x20-\x7e]{4,}", data)]
    for off, s in strs[:80]:
        print("   ", off, s)
