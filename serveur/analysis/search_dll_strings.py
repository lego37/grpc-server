import mmap

DLL = r"E:\Battle Aces (Beta)\Battle Aces (Beta)\GameAssembly.dll"
PATTERNS = [b"skip_version_check", b"skipVersionCheck", b"SkipVersionCheck",
            b"bypass_steam_auth", b"bypassSteamAuth", b"BypassSteamAuth",
            b"dev_mode", b"devMode", b"DevMode",
            b"minBuildVersion", b"buildAllowList", b"serviceApiVersion",
            b"frontConfig", b"front_config", b"client_config", b"clientConfig",
            b"VersionAcceptable", b"queuing CheckClientVersion"]

with open(DLL, "rb") as f:
    mm = mmap.mmap(f.fileno(), 0, access=mmap.ACCESS_READ)
    for p in PATTERNS:
        idx = mm.find(p)
        hits = []
        while idx != -1 and len(hits) < 4:
            hits.append(idx)
            idx = mm.find(p, idx + 1)
        if hits:
            print("%-28s TROUVE  (%d+ occurrences)  offsets=%s" % (p.decode(), len(hits), [hex(h) for h in hits]))
        else:
            print("%-28s ABSENT" % p.decode())
    mm.close()
