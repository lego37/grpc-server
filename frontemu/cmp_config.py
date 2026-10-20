"""Compare la GameConfig temoin (servie) avec la config locale du client (dump).

But : trouver la difference exacte qui fait planter le sim au premier pas
(simulation.dll+0x9a203, ligne de grille nulle, rbx=4).
"""
import os
import sys
import hashlib

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import replay_dec as rd

HERE = os.path.dirname(os.path.abspath(__file__))


def md5b(b):
    return hashlib.md5(b).hexdigest()


def fields(m):
    return [f.name for f in m.DESCRIPTOR.fields]


def key_of(e):
    for k in ("id", "key", "name", "entity_key"):
        if k in fields(e):
            return k
    return None


def index_by(seq, key):
    d = {}
    for m in seq:
        d[getattr(m, key)] = m
    return d


def diff_maps(name, a, b, key):
    ka, kb = index_by(a, key), index_by(b, key)
    only_a = sorted(set(ka) - set(kb))
    only_b = sorted(set(kb) - set(ka))
    print("  %-12s : servis=%d client=%d  | seulement_servis=%s | seulement_client=%s"
          % (name, len(a), len(b), only_a[:12], only_b[:12]))
    changed = 0
    samples = []
    for k in sorted(set(ka) & set(kb)):
        sa, sb = ka[k].SerializeToString(deterministic=True), kb[k].SerializeToString(deterministic=True)
        if sa != sb:
            changed += 1
            if len(samples) < 6:
                samples.append((k, len(sa), len(sb),
                                [f.name for f in ka[k].DESCRIPTOR.fields
                                 if ka[k].SerializeToString() != kb[k].SerializeToString()]
                                if False else None))
    print("  %-12s : identiques=%d  differents=%d" % (name, len(ka.keys() & kb.keys()) - changed, changed))
    return ka, kb, changed


def main():
    which = sys.argv[1] if len(sys.argv) > 1 else "client_game_config_2.pb"
    tpl_path = rd.newest_replay(min_frames=1000)
    rep = rd.load_replay(tpl_path)
    tpl = rep.game_data.game_config
    raw_cli = open(os.path.join(HERE, which), "rb").read()
    cli = rd.mk("game_pb.GameConfig")
    cli.ParseFromString(raw_cli)

    print("temoin      : %s" % os.path.basename(tpl_path))
    print("template    : %d octets  md5=%s" % (tpl.ByteSize(), md5b(tpl.SerializeToString())))
    print("client dump : %d octets  md5=%s" % (cli.ByteSize(), md5b(raw_cli)))
    print("game_config : %s" % ("IDENTIQUE" if tpl.SerializeToString() == raw_cli else "DIFFERENT"))
    print("")

    print("=== champs singuliers ===")
    for f in tpl.DESCRIPTOR.fields:
        if f.is_repeated or f.type == f.TYPE_MESSAGE:
            continue
        va, vb = getattr(tpl, f.name), getattr(cli, f.name)
        flag = "" if va == vb else "   <<< DIFFERENT"
        print("  %-28s servi=%-22r client=%r%s" % (f.name, va, vb, flag))

    print("")
    print("=== sous-messages singuliers ===")
    for f in tpl.DESCRIPTOR.fields:
        if f.is_repeated or f.type != f.TYPE_MESSAGE:
            continue
        ha, hb = tpl.HasField(f.name), cli.HasField(f.name)
        sa = tpl.__getattribute__(f.name).SerializeToString(deterministic=True) if ha else b""
        sb = cli.__getattribute__(f.name).SerializeToString(deterministic=True) if hb else b""
        flag = "" if sa == sb else "   <<< DIFFERENT"
        print("  %-28s servi=(%s,%d o) client=(%s,%d o)%s"
              % (f.name, ha, len(sa), hb, len(sb), flag))
        if sa != sb and hasattr(tpl.__getattribute__(f.name), "DESCRIPTOR"):
            fa = tpl.__getattribute__(f.name)
            fb = cli.__getattribute__(f.name)
            for g in fa.DESCRIPTOR.fields:
                if g.is_repeated or g.type == g.TYPE_MESSAGE:
                    continue
                va, vb = getattr(fa, g.name), getattr(fb, g.name)
                if va != vb:
                    print("      %-24s servi=%r client=%r" % (g.name, va, vb))

    print("")
    print("=== listes ===")
    for f in tpl.DESCRIPTOR.fields:
        if not f.is_repeated:
            continue
        la, lb = getattr(tpl, f.name), getattr(cli, f.name)
        extra = ""
        if f.type == f.TYPE_MESSAGE and len(la) and len(lb):
            k = key_of(la[0])
            extra = "  (cle=%r)" % k
            ia = index_by(la, k)
            ib = index_by(lb, k)
            n_chg = 0
            first = []
            for kk in sorted(set(ia) & set(ib)):
                if ia[kk].SerializeToString(deterministic=True) != ib[kk].SerializeToString(deterministic=True):
                    n_chg += 1
                    if len(first) < 5:
                        first.append(kk)
            extra += "  seulement_servis=%s seulement_client=%s differents=%d%s" % (
                sorted(set(ia) - set(ib))[:8], sorted(set(ib) - set(ia))[:8], n_chg,
                (" ex:" + str(first)) if first else "")
        elif f.type == f.TYPE_MESSAGE:
            extra = "  (l'un des deux est vide)"
        print("  %-28s servi=%-5d client=%-5d%s" % (f.name, len(la), len(lb), extra))

    print("")
    print("=== GameData (replay) vs GameConfig client ===")
    gd = rep.game_data
    print("  game_data champs  : %s" % fields(gd))
    print("  initial_actions   : %d" % len(gd.initial_actions))
    print("  input_actions rep : %d" % len(rep.input_actions))


if __name__ == "__main__":
    main()
