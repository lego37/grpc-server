# -*- coding: utf-8 -*-
"""Extrait et decode les ScriptableObjects FTUE/tutoriel du bundle client.

Usage :
    python dump_ftue_assets.py [nom.asset ...]

Sans argument, decode la liste par defaut. Les arbres de champs sont ecrits
dans analysis/ftue_assets/<nom>.json (si serialisable) et un resume est
affiche sur stdout.
"""
import json
import os
import sys

import UnityPy

BUNDLE = (r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data"
          r"\StreamingAssets\aa\StandaloneWindows64"
          r"\22afcd27e427dc74c718d35a50f695e4.bundle")
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "ftue_assets")

DEFAULT = [
    "GameModeConfig_TEMP_FTUE_TUTORIAL2.asset",
    "GameModeConfig_FTUE.asset",
    "FTUEGame_II.asset",
    "FTUEGame.asset",
    "FTUE2_Enemy_Spawn.asset",
    "RGameFTUE.asset",
    "RGameTutorial.asset",
    "TutorialConfig.asset",
]


def jsonable(value, depth=0):
    if depth > 40:
        return "<profondeur>"
    if isinstance(value, (str, int, float, bool)) or value is None:
        return value
    if isinstance(value, (bytes, bytearray)):
        return "<%d octets>" % len(value)
    if isinstance(value, dict):
        return {str(k): jsonable(v, depth + 1) for k, v in value.items()}
    if isinstance(value, (list, tuple)):
        return [jsonable(v, depth + 1) for v in value]
    return repr(value)


def main():
    wanted = sys.argv[1:] or DEFAULT
    os.makedirs(OUT, exist_ok=True)
    env = UnityPy.load(BUNDLE)
    by_path = {}
    for path, pptr in env.container.items():
        base = os.path.basename(path)
        base = base.split("/")[-1]
        by_path.setdefault(base, pptr)

    for name in wanted:
        pptr = by_path.get(name)
        if pptr is None:
            print("ABSENT :", name)
            continue
        obj = None
        for o in env.objects:
            if o.path_id == pptr.path_id:
                obj = o
                break
        if obj is None:
            print("OBJET INTROUVABLE :", name)
            continue
        print("=" * 78)
        print("%s  type=%s  path_id=%s" % (name, obj.type.name, obj.path_id))
        try:
            data = obj.read_typetree()
        except Exception as exc:  # pas de typetree : on garde le brut
            print("  !! read_typetree : %r" % (exc,))
            raw = obj.get_raw_data()
            fn = os.path.join(OUT, name + ".raw")
            with open(fn, "wb") as fh:
                fh.write(raw)
            print("  brut %d octets -> %s" % (len(raw), fn))
            continue
        payload = jsonable(data)
        fn = os.path.join(OUT, name + ".json")
        with open(fn, "w", encoding="utf-8") as fh:
            json.dump(payload, fh, ensure_ascii=False, indent=2)
        if isinstance(payload, dict):
            keys = list(payload)
            print("  champs (%d) : %s" % (len(keys), ", ".join(keys)))
        print("  -> %s" % fn)


if __name__ == "__main__":
    main()
