#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Exporte tous les replays d'un dossier et ecrit le manifeste du navigateur.

Chaque `.rep` est converti en JSON par `export_replay.py` dans
`Assets/App/Resources/Replays/<id>.json`, puis un `manifest.json` decrit la
liste (joueurs, decks, date, duree, carte) sans charger les JSON complets.

Utilisation :
    py -3.11 serveur/analysis/export_all_replays.py
    py -3.11 serveur/analysis/export_all_replays.py --limit 20
    py -3.11 serveur/analysis/export_all_replays.py --dir "D:\\replays" --out-dir "..."
"""
import argparse
import datetime as _dt
import json
import os
import re
import sys
import traceback

HERE = os.path.dirname(os.path.abspath(__file__))
FRONTEMU = os.path.normpath(os.path.join(HERE, "..", "frontemu"))
sys.path.insert(0, HERE)
sys.path.insert(0, FRONTEMU)

import export_replay  # noqa: E402
import replay_dec  # noqa: E402

DEFAULT_DIR = os.path.join(
    os.environ.get("USERPROFILE", r"C:\Users\lego37"),
    "AppData", "LocalLow", "Uncapped Games", "Battle Aces",
    "AutoSaveReplays")

DEFAULT_OUT_DIR = os.path.normpath(os.path.join(
    HERE, "..", "..", "..", "unity", "ripped_2026_2_0_0_level2_u6",
    "Assets", "App", "Resources", "Replays"))


def slug(text: str) -> str:
    value = re.sub(r"[^A-Za-z0-9._-]+", "_", text)
    value = re.sub(r"_+", "_", value).strip("._-")
    return value or "replay"


def parse_meta(filename: str):
    """Extrait titre, date, build et mode depuis le nom de fichier retail."""
    stem = os.path.splitext(os.path.basename(filename))[0]
    build = ""
    match = re.search(r"-build-(\d+)_", stem)
    if match:
        build = match.group(1)
    date = ""
    match = re.search(r"_(\d{4}\.\d{2}\.\d{2}-\d{2}\.\d{2}\.\d{2})$", stem)
    if match:
        raw = match.group(1)
        try:
            parsed = _dt.datetime.strptime(raw, "%Y.%m.%d-%H.%M.%S")
            date = parsed.strftime("%Y-%m-%d %H:%M")
        except ValueError:
            date = raw
    title = re.split(r"-build-\d+_", stem)[0]
    title = title.replace("-vs-", " vs ")
    return title, date, build


def mode_label(players):
    count = len(players)
    if count == 2:
        return "1v1"
    if count == 4:
        return "2v2"
    if count > 0:
        return "%dv%d" % (count // 2, count - count // 2)
    return "?"


def build_entry(replay_path, payload, entry_id):
    title, date, build = parse_meta(replay_path)
    players = payload.get("armies", [])
    return {
        "id": entry_id,
        "file": os.path.basename(replay_path),
        "title": title,
        "date": date,
        "build": build,
        "mode": mode_label(players),
        "map": payload.get("map", {}).get("name", ""),
        "fps": int(payload.get("fps", 20)),
        "frameCount": int(payload.get("frameCount", 0)),
        "localTeam": int(payload.get("localTeam", 0)),
        "duration": float(payload.get("duration", 0.0)),
        "size": 0,
        "players": players,
    }


def export_one(replay_path, output_path):
    """Appelle le main() de export_replay avec des arguments temporaires."""
    old = sys.argv
    try:
        sys.argv = ["export_replay.py", replay_path, "-o", output_path]
        code = export_replay.main()
    finally:
        sys.argv = old
    if code != 0:
        raise RuntimeError("export_replay a retourne %s" % code)
    with open(output_path, encoding="utf-8") as handle:
        return json.load(handle)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--dir", default=DEFAULT_DIR,
                        help="dossier des .rep (defaut: AutoSaveReplays)")
    parser.add_argument("--out-dir", default=DEFAULT_OUT_DIR,
                        help="dossier Resources/Replays de Unity")
    parser.add_argument("--limit", type=int, default=0,
                        help="ne traiter que les N replays les plus recents")
    parser.add_argument("--keep", action="store_true",
                        help="ne pas supprimer les anciens JSON du dossier")
    args = parser.parse_args()

    if not os.path.isdir(args.dir):
        print("dossier introuvable: " + args.dir, file=sys.stderr)
        return 2
    os.makedirs(args.out_dir, exist_ok=True)

    files = [os.path.join(args.dir, name)
             for name in os.listdir(args.dir) if name.lower().endswith(".rep")]
    files.sort(key=lambda p: os.path.getmtime(p), reverse=True)
    if args.limit > 0:
        files = files[:args.limit]

    entries = []
    skipped = []
    used = set()
    for index, replay_path in enumerate(files, 1):
        name = os.path.basename(replay_path)
        try:
            replay = replay_dec.load_replay(replay_path)
            map_data = replay.game_data.game_config.map
            if not len(map_data.cell_data):
                skipped.append((name, "cell_data absent (build trop ancien)"))
                continue
            entry_id = slug(os.path.splitext(name)[0])
            if entry_id in used:
                suffix = 2
                while "%s_%d" % (entry_id, suffix) in used:
                    suffix += 1
                entry_id = "%s_%d" % (entry_id, suffix)
            used.add(entry_id)
            output_path = os.path.join(args.out_dir, entry_id + ".json")
            payload = export_one(replay_path, output_path)
            entry = build_entry(replay_path, payload, entry_id)
            entry["size"] = os.path.getsize(output_path)
            entries.append(entry)
            print("[%d/%d] %s -> %s (%d Ko)" % (
                index, len(files), name, entry_id, entry["size"] // 1024))
        except Exception as exc:  # noqa: BLE001 - on continue les autres replays
            skipped.append((name, str(exc)))
            print("[%d/%d] ECHEC %s: %s" % (index, len(files), name, exc),
                  file=sys.stderr)
            if os.environ.get("BA_EXPORT_TRACE"):
                traceback.print_exc()

    # Les plus recents d'abord (le tri initial le fait deja, mais on garde
    # l'ordre du manifeste explicite).
    entries.sort(key=lambda e: e.get("date", ""), reverse=True)

    if not args.keep:
        keep = {e["id"] + ".json" for e in entries}
        keep.add("manifest.json")
        keep.add("sample_replay.json")
        for name in os.listdir(args.out_dir):
            if not name.lower().endswith(".json"):
                continue
            if name not in keep:
                try:
                    os.remove(os.path.join(args.out_dir, name))
                except OSError:
                    pass

    manifest = {
        "version": 1,
        "generated": _dt.datetime.now().strftime("%Y-%m-%dT%H:%M:%S"),
        "replays": entries,
    }
    manifest_path = os.path.join(args.out_dir, "manifest.json")
    with open(manifest_path, "w", encoding="utf-8", newline="\n") as handle:
        json.dump(manifest, handle, ensure_ascii=False, indent=1)
    print("MANIFESTE %s : %d replays" % (manifest_path, len(entries)))
    if skipped:
        print("IGNORES : %d" % len(skipped))
        for name, reason in skipped[:20]:
            print("  - %s : %s" % (name, reason))
    return 0 if entries else 1


if __name__ == "__main__":
    raise SystemExit(main())
