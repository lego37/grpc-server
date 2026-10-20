"""Compare le GameData d'un replay "maison" (ecrit par le client, build courant)
avec le GameData temoin servi par FrontEmu.

But : detecter les champs que le client complete/corrige, et surtout les types
d'entite qui manquent (message 'unit type id 28 not found').

Usage : python insp_own_replay.py [chemin.rep]
"""
import glob
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import replay_dec as rd

FOLDER = os.path.expanduser(
    r"~\AppData\LocalLow\Uncapped Games\Battle Aces\AutoSaveReplays")


def own_replays():
    out = []
    for p in glob.glob(os.path.join(FOLDER, "*.rep")):
        try:
            rep = rd.load_replay(p)
            gc = rep.game_data.game_config
            if (gc.HasField("version_build")
                    and gc.version_build.build == "37822"):
                out.append((os.path.getmtime(p), p, rep))
        except Exception:
            pass
    return sorted(out, reverse=True)


def types(gc):
    return sorted(e.entity_type if e.HasField("entity_type") else -1
                  for e in gc.entities)


def main():
    path = sys.argv[1] if len(sys.argv) > 1 else None
    if path is None:
        own = own_replays()
        if not own:
            print("aucun replay build 37822")
            return
        for mt, p, rep in own:
            print("--- %s\n    %s" % (os.path.basename(p), rd.summary(rep)))
        path = own[0][1]
        rep = own[0][2]
        print("\n=== analyse de %s ===" % os.path.basename(path))
    else:
        rep = rd.load_replay(path)
        print(rd.summary(rep))

    gd = rep.game_data
    gc = gd.game_config
    tp = types(gc)
    print("\nentites: %d  (types %s..%s)" % (len(tp), tp[:5], tp[-5:]))
    print("type 28 present : %s" % (28 in tp))
    print("armees: %d" % len(gc.armies))
    for i, a in enumerate(gc.armies):
        print("  armee %d id=%s joueurs=%s ai=%s deck=%s" % (
            i, a.army_id if a.HasField("army_id") else "(0)",
            [p.player_handle_with_name.player_name for p in a.players],
            a.modifiers.ai_profile_id if a.HasField("modifiers") else 0,
            list(a.deck.units)[:8]))
    print("initial_actions: %d" % len(gd.initial_actions))
    print("frames: %d" % len(rep.input_actions))

    print("\n=== frames 0..24 (actions) ===")
    for i, f in enumerate(rep.input_actions[:25]):
        parts = []
        for pia in f.player_input_actions:
            acts = []
            for a in pia.actions:
                w = None
                for fld in ("join_army", "execute_command", "create_entity",
                            "debug_command", "ui_command"):
                    if a.HasField(fld):
                        w = fld
                        break
                if w == "join_army":
                    acts.append("join_army(army=%s)" % a.join_army.army_id)
                elif w == "execute_command":
                    ec = a.execute_command
                    acts.append("exec(types=%s queued=%s)" % (
                        [d.entity_type for d in ec.entity_type_data], ec.queued))
                elif w == "create_entity":
                    acts.append("create(type=%s army=%s)" % (
                        a.create_entity.entity_type, a.create_entity.army_id))
                else:
                    acts.append(str(w))
            parts.append("%s:%s" % (
                pia.player_handle.player_handle_with_name.player_name or "?",
                ",".join(acts)))
        print("frame %-4d fps=%s dt=%s  %s" % (
            f.game_frame, f.debug_frames_per_second,
            f.debug_game_time_step_ms, " | ".join(parts)))


if __name__ == "__main__":
    main()
