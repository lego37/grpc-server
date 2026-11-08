"""Audit des scripts reellement poses sur les assets (LOT-22).

Prouve quels `MonoBehaviour` sont **effectivement attaches** a des assets
(prefabs, scenes, ScriptableObjects, assets de bundle) — la ou une absence de
reference C# ne suffit pas et ou le tableau des `MonoScript` du joueur contient
aussi des classes d'editeur / de demos.

Sources (build non modifie `E:\\Battle Aces (Beta)\\default`) :
  - data principale : `globalgamemanagers(.assets)`, `resources.assets`,
    `sharedassets0.assets`, `level0` (charges ensemble pour resoudre les
    references externes) ;
  - bundles Addressables : `StreamingAssets/aa/StandaloneWindows64/*.bundle`
    (charges un a un).

Resolution d'un `MonoBehaviour` :
  1. `m_Script` est lu dans les octets bruts (`fileID` @16, `pathID` @20) car
     UnityPy ne reconstruit pas le type tree des scripts externes ;
  2. `fileID == 0` -> fichier `SerializedFile` courant ; sinon
     `externals[fileID-1]` -> fichier cible par nom (`m_PathID` resolu dans sa
     table `MonoScript`) ; repli sur le fichier courant (convention bundles).

Sorties :
  - `_audit_prefab_scripts.json` : { attached, tables, sources } ;
  - stdout : progression + totaux + classes des packages surveilles.

Usage :
    python -u _audit_prefab_scripts.py             # tout
    python -u _audit_prefab_scripts.py --main
    python -u _audit_prefab_scripts.py --bundles
    python -u _audit_prefab_scripts.py --root <dir>
"""
import argparse
import collections
import json
import os
import re
import struct
import time

import UnityPy

DEFAULT_ROOT = r"E:\Battle Aces (Beta)\default\Battle Aces_Data"
HERE = os.path.dirname(os.path.abspath(__file__))

MAIN_FILES = [
    "globalgamemanagers",
    "globalgamemanagers.assets",
    "resources.assets",
    "sharedassets0.assets",
    "level0",
]

WATCH = {
    "MagicaCloth2": [r"Magica", r"Cloth", r"RenderDeformer", r"VirtualDeformer"],
    "Flexalon": [r"Flexalon"],
    "Odin/Sirenix": [r"Sirenix", r"Odin"],
    "VolumetricWarFog": [r"WarFog"],
    "ALINE": [r"ALINE", r"\bChromaLines\b", r"AlineHDRP"],
    "Febucci": [r"TextAnimator", r"TAnim"],
    "MEC": [r"\bTiming\b", r"CoroutineHandle"],
    "CommandTerminal": [r"CommandTerminal"],
    "Bugsnag": [r"Bugsnag"],
    "Steamworks": [r"Steamworks", r"SteamManager", r"UncappedSteam"],
    "Graphy": [r"Graphy"],
    "SimpleFileBrowser": [r"FileBrowser"],
    "UltEvents": [r"UltEvent"],
    "Tommy": [r"Tommy"],
    "UnityUIExtensions": [r"UILineRenderer", r"UICircle", r"UI_"],
    "CsvUtil": [r"CsvUtil"],
    "DOTween": [r"DOTween", r"Tweener"],
    "Animancer": [r"Animancer"],
    "Vuplex": [r"Vuplex", r"WebViewPrefab"],
    "Doozy": [r"Doozy", r"Bindy"],
}


def basename(p):
    return os.path.basename((p or "").replace("\\", "/"))


def serialized_files(env):
    """Enumere les `SerializedFile` d'un environnement UnityPy.

    Pour un bundle, `env.files` ne contient que le `BundleFile` ; les
    `SerializedFile` (donnee + `sharedAssets`) sont accessibles via
    `ObjectReader.assets_file`.
    """
    out = []
    seen = set()
    for o in env.objects:
        f = o.assets_file
        if id(f) not in seen:
            seen.add(id(f))
            out.append(f)
    return out


ALL_FILE_TABLES = {}   # nom de SerializedFile -> {path_id: (classe, asm)}
PENDING = []           # MB non resolus : (label, nom_fichier_cible, path_id, asm_attendu)
UNRES_DIRECT = []      # MB non resolus sans fichier cible identifiable


def scan_env(env, attached, tables_classes, sources, label, verbose=False,
             sources_by_class=None, details=None):
    """Scanne un environnement complet et met a jour les compteurs."""
    t0 = time.time()
    tables = {}
    by_name = {}
    for f in serialized_files(env):
        tables[f] = {}
        by_name[basename(getattr(f, "name", ""))] = f

    mbs = []
    for o in env.objects:
        if o.type.name == "MonoScript":
            try:
                d = o.read()
            except Exception:
                continue
            cls = getattr(d, "m_ClassName", None)
            if cls:
                asm = getattr(d, "m_AssemblyName", "?")
                tables.setdefault(o.assets_file, {})[o.path_id] = (cls, asm)
                tables_classes.setdefault(cls, asm)
                ALL_FILE_TABLES.setdefault(o.assets_file.name, {})[o.path_id] = (cls, asm)
        elif o.type.name == "MonoBehaviour":
            mbs.append(o)

    n_mb = unres = 0
    for o in mbs:
        n_mb += 1
        f = o.assets_file
        try:
            raw = o.get_raw_data()
            fid = struct.unpack_from("<i", raw, 16)[0]
            pid = struct.unpack_from("<q", raw, 20)[0]
        except Exception:
            attached["<unreadable>"] += 1
            continue
        target = f
        ext_name = None
        if fid != 0:
            exts = getattr(f, "externals", None) or []
            ext_name = basename(getattr(exts[fid - 1], "path", "")) if 1 <= fid <= len(exts) else None
            if ext_name and ext_name in by_name:
                target = by_name[ext_name]
        info = tables.get(target, {}).get(pid)
        if info is None and ext_name and ext_name in ALL_FILE_TABLES:
            info = ALL_FILE_TABLES[ext_name].get(pid)
        if info:
            cls, asm = info
            key = "%s|%s" % (asm, cls)
            attached[key] += 1
            if sources_by_class is not None:
                sources_by_class.setdefault(key, collections.Counter())[label] += 1
            if details is not None:
                lst = details.setdefault(key, [])
                if len(lst) < 12:
                    go = read_go_name(o, f, by_name)
                    lst.append({"src": label, "go": go})
        else:
            unres += 1
            if ext_name:
                PENDING.append((label, ext_name, pid))
            else:
                attached["<unresolved>"] += 1
                if len(UNRES_DIRECT) < 300:
                    UNRES_DIRECT.append({"src": label, "fid": fid,
                                         "path_id": pid})
    sources[label] = {"monobehaviour": n_mb, "unresolved": unres,
                      "seconds": round(time.time() - t0, 2)}
    if verbose:
        print("  %-56s mb=%5d unres=%4d %5.1fs"
              % (label, n_mb, unres, time.time() - t0), flush=True)


def read_go_name(mb_obj, f, by_name):
    """Lit le `m_Name` du GameObject d'un MonoBehaviour (au mieux)."""
    try:
        raw = mb_obj.get_raw_data()
        gfid = struct.unpack_from("<i", raw, 0)[0]
        gpid = struct.unpack_from("<q", raw, 4)[0]
    except Exception:
        return None
    target = f
    if gfid != 0:
        exts = getattr(f, "externals", None) or []
        nm = basename(getattr(exts[gfid - 1], "path", "")) if 1 <= gfid <= len(exts) else None
        if nm and nm in by_name:
            target = by_name[nm]
    try:
        o = target.objects.get(gpid)
        if o is None:
            return None
        return getattr(o.read(), "m_Name", None)
    except Exception:
        return None


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--main", action="store_true")
    ap.add_argument("--bundles", action="store_true")
    ap.add_argument("--root", default=DEFAULT_ROOT)
    args = ap.parse_args()

    root = args.root
    aa = os.path.join(root, "StreamingAssets", "aa", "StandaloneWindows64")
    attached = collections.Counter()
    tables_classes = {}
    sources = {}
    sources_by_class = {}
    details = {}

    if args.main or not args.bundles:
        print("== data principale ==", flush=True)
        files = [os.path.join(root, n) for n in MAIN_FILES
                 if os.path.exists(os.path.join(root, n))]
        if files:
            env = UnityPy.load(*files)
            scan_env(env, attached, tables_classes, sources, "DATA", verbose=True,
                     sources_by_class=sources_by_class, details=details)

    if args.bundles or not args.main:
        print("== bundles Addressables ==", flush=True)
        if os.path.isdir(aa):
            for name in sorted(os.listdir(aa)):
                try:
                    env = UnityPy.load(os.path.join(aa, name))
                    scan_env(env, attached, tables_classes, sources, name,
                             sources_by_class=sources_by_class, details=details)
                except Exception as e:
                    sources[name] = {"error": str(e)}
                    print("  !! %s %s" % (name, e), flush=True)
        n_b = sum(1 for k in sources if k.endswith(".bundle"))
        print("  %d bundle(s) scanne(s)" % n_b, flush=True)

    out = os.path.join(HERE, "_audit_prefab_scripts.json")
    # resolution differee des references inter-bundle (MonoScript dans un autre CAB)
    resolved_pending = 0
    unresolved_refs = []
    for label, ext_name, pid in PENDING:
        info = ALL_FILE_TABLES.get(ext_name, {}).get(pid)
        if info:
            cls, asm = info
            attached["%s|%s" % (asm, cls)] += 1
            resolved_pending += 1
        else:
            attached["<unresolved>"] += 1
            if len(unresolved_refs) < 200:
                unresolved_refs.append({"src": label, "target": ext_name,
                                        "path_id": pid})
    print("  %d reference(s) inter-bundle resolue(s) apres coup" % resolved_pending,
          flush=True)
    print("  %d reference(s) non resolue(s) (fichier cible absent du jeu scanne)"
          % len(unresolved_refs), flush=True)
    print("  %d reference(s) sans cible identifiable" % len(UNRES_DIRECT),
          flush=True)
    with open(out, "w", encoding="utf-8") as f:
        json.dump({"root": root, "attached": dict(attached),
                   "tables": tables_classes, "sources": sources,
                   "sources_by_class": {k: dict(v) for k, v in sources_by_class.items()},
                   "details": details, "unresolved_refs": unresolved_refs,
                   "unresolved_direct": UNRES_DIRECT},
                  f, indent=1, ensure_ascii=False, sort_keys=True)

    total = sum(v for k, v in attached.items() if not k.startswith("<"))
    print("\n== totaux ==", flush=True)
    print("MonoBehaviour resolus  :", total, flush=True)
    print("non resolus            :", attached.get("<unresolved>", 0), flush=True)
    print("couples (assembly, classe) :", len([k for k in attached if not k.startswith("<")]), flush=True)
    print("classes distinctes     :", len({k.split("|", 1)[-1] for k in attached if not k.startswith("<")}), flush=True)
    print("table MonoScript (classes) :", len(tables_classes), flush=True)

    print("\n== packages surveilles (classes POSEES) ==", flush=True)
    for pkg, pats in sorted(WATCH.items()):
        rx = re.compile("|".join(pats), re.I)
        hits = sorted({k.split("|", 1)[-1] for k in attached
                       if not k.startswith("<") and rx.search(k)})
        print("%-20s %s" % (pkg, ", ".join(hits) if hits else "AUCUN"), flush=True)

    print("\n== top 40 (assembly|classe) ==", flush=True)
    for c, n in attached.most_common(40):
        print("  %5d  %s" % (n, c), flush=True)


if __name__ == "__main__":
    main()
