import mmap

GM = r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data\il2cpp_data\Metadata\global-metadata.dat"
PATTERNS = [b"skip_version_check", b"skipVersionCheck", b"SkipVersionCheck",
            b"bypass_steam_auth", b"BypassSteamAuth",
            b"dev_mode", b"devMode",
            b"minBuildVersion", b"min_build_version", b"buildAllowList", b"build_allow_list",
            b"serviceApiVersion", b"service_api_version",
            b"frontConfig", b"front_config", b"environments",
            b"check_client_version", b"steam_login_request", b"queuing CheckClientVersion",
            b"ClientCheckVersion", b"allowList", b"EnvironmentConfig"]

with open(GM, "rb") as f:
    mm = mmap.mmap(f.fileno(), 0, access=mmap.ACCESS_READ)
    for p in PATTERNS:
        idx = mm.find(p)
        n = 0
        first = None
        while idx != -1 and n < 1000:
            if first is None:
                first = idx
            n += 1
            idx = mm.find(p, idx + 1)
        print("%-28s %s%s" % (p.decode(), "TROUVE x%d" % n if n else "ABSENT",
                              ("  premier offset=%s" % hex(first)) if first is not None else ""))
    mm.close()
