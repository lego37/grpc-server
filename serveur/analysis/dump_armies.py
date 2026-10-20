"""Affiche les armees (joueurs, deck, entitlements, banner/portrait) du GameData
servi par FrontEmu, a partir du replay le plus recent (ou d'un chemin donne).

    python dump_armies.py [chemin.rep]
"""
import sys

sys.path.insert(0, r"E:\Battle Aces (Beta)\work\serveur\frontemu")
import replay_dec  # noqa: E402


def main():
    path = sys.argv[1] if len(sys.argv) > 1 else replay_dec.newest_replay(min_frames=1000)
    print("replay :", path)
    rep = replay_dec.load_replay(path)
    gd = rep.game_data
    gc = gd.game_config
    print("armees :", len(gc.armies))
    for a in gc.armies:
        print("-" * 70)
        print("army_id=%d alliance=%d banner_id=%d portrait_id=%d"
              % (a.army_id, a.alliance_id, a.banner_id, a.portrait_id))
        print("  joueurs :", [(p.player_handle_with_name.player_name,
                               p.player_handle_with_name.player_handle.steam_id,
                               p.ai_profile_id) for p in a.players])
        print("  unites  :", list(a.deck.units))
        print("  abilities:", list(a.deck.active_ability_groups))
        for e in a.deck.entitlements:
            print("  entitlement inventory_service_id=%d keys=%s"
                  % (e.inventory_service_id, list(e.cosmetic_asset_keys)))


if __name__ == "__main__":
    main()
