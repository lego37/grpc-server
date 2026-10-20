import UnityPy, os, json, re
b = r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\22afcd27e427dc74c718d35a50f695e4.bundle"
env = UnityPy.load(b)
tgt = None
for path, pptr in env.container.items():
    if path.endswith("AIProfileTable.asset"):
        tgt = pptr
        break
print("PPtr:", tgt, "path_id", tgt.path_id, "m_FileID", getattr(tgt, "m_FileID", None))
data = None
for o in env.objects:
    if o.path_id == tgt.path_id:
        data = o.get_raw_data()
        print("type:", o.type.name)
        break
print("taille brute:", len(data) if data else None)
if data:
    open(r"E:\Battle Aces (Beta)\work\serveur\analysis\AIProfileTable.raw","wb").write(data)
    for m in re.finditer(rb"[\x20-\x7e]{4,}", data):
        print(m.start(), m.group().decode())
