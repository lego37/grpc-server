"""cmp_initial.py - compare les initial_actions des replays (1v1 37822 vs 2v2 31240).

    python analysis/cmp_initial.py

But : preparer le remappage des initial_actions d'un replay 2v2 d'ancien build
vers les ids d'entites du build 37822.

Affiche, pour chaque replay :
  - build, nombre d'armees, nombre d'actions initiales
  - le detail compact des create_entity (army_id, entity_type)
  - les entity_type utilises, et s'ils existent dans la config 37822
"""
import collections
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from paths import AUTOSAVE, FRONTEMU, REPLAYS

sys.path.insert(0, FRONTEMU)

import replay_dec

ACTION_FIELDS = ("create_entity", "join_army", "execute_command",
                 "debug_command", "ui_command")


def which(act):
    for f in ACTION_FIELDS:
        try:
            if act.HasField(f):
                return f
        except Exception:
            pass
    return "?"


def dump(path, label):
    r = replay_dec.load_replay(path)
    gd = r.game_data
    gc = gd.game_config
    build = gc.version_build.build if gc.HasField("version_build") else "?"
    print("=" * 78)
    print("%s : %s" % (label, os.path.basename(path)))
    print("  build=%s armees=%d entites=%d actions=%d cell_data=%d"
          % (build, len(gc.armies), len(gc.entities), len(gd.initial_actions),
             len(gc.map.cell_data)))
    for i, a in enumerate(gc.armies):
        players = [p.player_handle_with_name.player_name or "?" for p in a.players]
        print("    armee[%d] alliance=%d joueurs=%s deck=%s"
              % (i, a.alliance_id, players,
                 list(a.deck.units) if a.HasField("deck") else []))

    kinds = collections.Counter()
    types = collections.Counter()
    for act in gd.initial_actions:
        k = which(act)
        kinds[k] += 1
        if k == "create_entity":
            ce = act.create_entity
            types[ce.entity_type] += 1
            print("    create_entity army=%d entity_type=%d setups=%d"
                  % (ce.army_id, ce.entity_type, len(ce.unit_setup_data)))
        elif k == "join_army":
            ja = act.join_army
            print("    join_army army=%d deck=%s" % (ja.army_id, list(ja.deck.units)))
        else:
            print("    %s" % k)
    print("  entity_types : %s" % dict(types))
    print("  genres       : %s" % dict(kinds))
    return gc, types


def main():
    ref_ids = None

    print("### 1v1 build 37822 (replays/)")
    for name in sorted(os.listdir(REPLAYS)):
        if name.endswith(".rep"):
            gc, types = dump(os.path.join(REPLAYS, name), "37822")
            ref_ids = {e.entity_type for e in gc.entities}
            print("  ids d'entites disponibles : %d (min=%d max=%d)"
                  % (len(ref_ids), min(ref_ids), max(ref_ids)))
            print("  types utilises absents de la config : %s"
                  % sorted(t for t in types if t not in ref_ids))
            break

    print()
    print("### 2v2 build 31240 (AutoSaveReplays)")
    for name in sorted(os.listdir(AUTOSAVE)):
        if not name.endswith(".rep"):
            continue
        try:
            r = replay_dec.load_replay(os.path.join(AUTOSAVE, name))
        except Exception:
            continue
        gc = r.game_data.game_config
        if len(gc.armies) != 4:
            continue
        gc2, types = dump(os.path.join(AUTOSAVE, name), "31240 2v2")
        if ref_ids:
            missing = sorted(t for t in types if t not in ref_ids)
            print("  types utilises ABSENTS de la config 37822 : %s" % missing)
            print("  types 37822 non utilises par la 2v2 : %s"
                  % sorted(ref_ids - set(types))[:20])
        break


if __name__ == "__main__":
    main()
