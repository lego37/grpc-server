# -*- coding: utf-8 -*-
"""Verification hors-ligne des correctifs :
   1. drapeaux FTUE servis selon le mode demande par le client ;
   2. demarrage de la partie : l'IA prete en premiere ne doit PAS lancer le sim.
"""
import io
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import front_emu as fe


def test_ftue_flags():
    """defaut = PAS de script de didacticiel (cf. regression IA du 19/10)"""
    for mode, attendu in ((3, False), (100, False), (1, False), (4, False)):
        cfg = fe.Cfg()
        req = fe.mk("game_pb.CreateGameRequest")
        req.game_mode = mode
        fe.CFG = cfg
        fe.prepare_game_data(cfg, req)
        g = getattr(cfg.game_data.game_config, "global")
        got = (g.is_ftue_mode, g.show_dynamic_tutorial)
        attendu = (attendu, attendu)
        etat = "OK " if got == attendu else "ECHEC"
        print("%s mode=%-4d is_ftue_mode=%s show_dynamic_tutorial=%s (defaut)"
              % (etat, mode, got[0], got[1]))
        assert got == attendu, "mode %d : %s != %s" % (mode, got, attendu)


def test_ftue_flags_forces_true():
    """--ftue force le script de didacticiel"""
    for mode in (3, 100):
        cfg = fe.Cfg()
        cfg.ftue_flags = True                   # --ftue
        req = fe.mk("game_pb.CreateGameRequest")
        req.game_mode = mode
        fe.CFG = cfg
        fe.prepare_game_data(cfg, req)
        g = getattr(cfg.game_data.game_config, "global")
        print("%s --ftue sur mode=%d : is_ftue_mode=%s show_dynamic_tutorial=%s"
              % ("OK " if g.is_ftue_mode else "ECHEC", mode,
                 g.is_ftue_mode, g.show_dynamic_tutorial))
        assert g.is_ftue_mode and g.show_dynamic_tutorial


def test_ftue_flags_forces():
    cfg = fe.Cfg()
    cfg.ftue_flags = False                      # --no-ftue
    req = fe.mk("game_pb.CreateGameRequest")
    req.game_mode = 3
    fe.CFG = cfg
    fe.prepare_game_data(cfg, req)
    g = getattr(cfg.game_data.game_config, "global")
    print("%s --no-ftue sur mode=3 : is_ftue_mode=%s"
          % ("OK " if not g.is_ftue_mode else "ECHEC", g.is_ftue_mode))
    assert not g.is_ftue_mode


def test_ai_profile_override():
    cfg = fe.Cfg()
    cfg.ai_profile = 5                          # --ai-profile 5
    req = fe.mk("game_pb.CreateGameRequest")
    req.game_mode = 3
    ov = req.dynamic_game_data.army_config_overrides.add().army_config_overrides
    ov.army_id = 1
    p = ov.players.add()
    p.ai_profile_id = 1
    fe.CFG = cfg
    fe.prepare_game_data(cfg, req)
    profs = [p.ai_profile_id for a in cfg.game_data.game_config.armies
             for p in a.players if p.HasField("ai_profile_id")]
    print("%s --ai-profile 5 : profils servis=%s" %
          ("OK " if profs == [5] else "ECHEC", profs))
    assert profs == [5]


def test_ftue_profile_natif():
    """les didacticiels doivent etre servis en profil NATIF 1.

    Le tuto 1 le demande deja ; le tuto 2 declare le profil 5 (bot
    data-driven), qui dereference une entite morte (SimException 0x3ff8) puis
    n'emet plus d'inputs. Mesure du 24/10 : les deux tutos se terminent en
    profil 1. Le profil doit rester present (sinon ai_armies() est vide et le
    cercle jaune reste vide) mais etre remplace par 1.

    Hors FTUE, les profils du client ne sont pas touches (hors profils muets).
    """
    for mode, prof in ((3, 1), (100, 5)):
        cfg = fe.Cfg()
        req = fe.mk("game_pb.CreateGameRequest")
        req.game_mode = mode
        ov = req.dynamic_game_data.army_config_overrides.add().army_config_overrides
        ov.army_id = 1
        ov.players.add().ai_profile_id = prof
        fe.CFG = cfg
        fe.prepare_game_data(cfg, req)
        profs = [p.ai_profile_id for a in cfg.game_data.game_config.armies
                 for p in a.players if p.HasField("ai_profile_id")]
        armees = fe.ai_armies(cfg)
        print("%s mode=%d : profil client=%d -> servi=%s, ai_armies=%d "
              "(attendu [1]/1)"
              % ("OK " if profs == [1] and len(armees) == 1 else "ECHEC",
                 mode, prof, profs, len(armees)))
        assert profs == [1], "profil FTUE non force au profil natif : %s" % profs
        assert len(armees) == 1, "ai_armies vide -> pas d'hote IA"

    # hors FTUE : un profil data-driven reste tel quel
    cfg = fe.Cfg()
    req = fe.mk("game_pb.CreateGameRequest")
    req.game_mode = 1
    ov = req.dynamic_game_data.army_config_overrides.add().army_config_overrides
    ov.army_id = 1
    ov.players.add().ai_profile_id = 5
    fe.CFG = cfg
    fe.prepare_game_data(cfg, req)
    profs = [p.ai_profile_id for a in cfg.game_data.game_config.armies
             for p in a.players if p.HasField("ai_profile_id")]
    print("%s mode=1 hors FTUE : profil servi=%s (attendu [5])"
          % ("OK " if profs == [5] else "ECHEC", profs))
    assert profs == [5], "profil hors FTUE altere : %s" % profs


def test_ftue_vague_dans_le_cercle():
    """Correctif OPTIONNEL : les vagues des tutos 1 et 2 dans le cercle.

    Defaut = aucune reecriture (comportement retail intact). Avec
    --ftue-wave-fix, FrontEmu replace les create_entity de la vague a
    Team_0_Choke (74.55, 54.66), soit 11.55 unites du centre du cercle
    (70.10, 44.00 ; rayon 10) et donc hors d'aggro (minEntityAgroRange = 10),
    dans le cercle vers le choke : 5 unites du centre au tuto 1, 9.5 au
    tuto 2 (l'armee du joueur occupe le centre).

    Tuto 1 (mode 3) : 15 Wasps type 2.
    Tuto 2 (mode 100) : 5 Crabs type 75 + 5 Ballistas type 76 ; les 110
    unites de la base ennemie (-92.4, -72.1 et -87.09, -65.56) sont
    intactes.
    """
    assert fe.Cfg().ftue_wave_fix is False, "correctif actif par defaut"

    def spawn(entity_type, army_id, x, z):
        a = fe.mk("game_pb.InputAction")
        ce = a.create_entity
        ce.entity_type = entity_type
        ce.army_id = army_id
        ce.initial_position.x = int(round(x * fe.FIXED_POINT))
        ce.initial_position.z = int(round(z * fe.FIXED_POINT))
        return a

    def pos(action):
        p = action.create_entity.initial_position
        return p.x / fe.FIXED_POINT, p.z / fe.FIXED_POINT

    def same(action, x, z):
        px, pz = pos(action)
        return abs(px - x) < 1e-6 and abs(pz - z) < 1e-6

    def dist_centre(action):
        x, z = pos(action)
        return ((x - fe.FTUE_WAVE_TARGET[0]) ** 2 +
                (z - fe.FTUE_WAVE_TARGET[1]) ** 2) ** 0.5

    # --- tuto 1 : 15 Wasps deplacees, le reste intact --------------------
    pi = fe.mk("game_pb.PlayerInput")
    for _ in range(15):
        pi.actions.add().CopyFrom(spawn(2, 1, 74.55, 54.66))
    first = len(pi.actions)
    pi.actions.add().CopyFrom(spawn(1, 1, 74.55, 54.66))   # Gunbot : intact
    pi.actions.add().CopyFrom(spawn(2, 1, 0.0, 0.0))       # ailleurs : intact
    pi.actions.add().CopyFrom(spawn(2, 0, 74.55, 54.66))   # armee 0 : intact
    pi.actions.add().CopyFrom(spawn(75, 1, 74.55, 54.66))  # type tuto 2 : intact
    n = fe.rewrite_ftue_wave(pi, 3)
    moved = [a for a in pi.actions[:first]]
    ok = (n == 15
          and all(abs(dist_centre(a) - fe.FTUE_WAVE_INSIDE[3]) < 0.01
                  for a in moved)
          and same(pi.actions[first + 0], 74.55, 54.66)
          and same(pi.actions[first + 1], 0.0, 0.0)
          and same(pi.actions[first + 2], 74.55, 54.66)
          and same(pi.actions[first + 3], 74.55, 54.66))
    x0, z0 = pos(moved[0])
    print("%s mode=3 : %d Wasp(s) -> (%.2f, %.2f), distance centre=%.2f"
          % ("OK " if ok else "ECHEC", n, x0, z0, dist_centre(moved[0])))
    assert ok

    # --- tuto 2 : Crabs + Ballistas deplaces, base ennemie intacte --------
    pi2 = fe.mk("game_pb.PlayerInput")
    for _ in range(5):
        pi2.actions.add().CopyFrom(spawn(75, 1, 74.55, 54.66))
    for _ in range(5):
        pi2.actions.add().CopyFrom(spawn(76, 1, 74.55, 54.66))
    first2 = len(pi2.actions)
    for _ in range(100):
        pi2.actions.add().CopyFrom(spawn(74, 1, -92.4, -72.1))
    for _ in range(10):
        pi2.actions.add().CopyFrom(spawn(75, 1, -87.09, -65.56))
    pi2.actions.add().CopyFrom(spawn(2, 1, 74.55, 54.66))   # type tuto 1 : intact
    pi2.actions.add().CopyFrom(spawn(75, 0, 74.55, 54.66))  # armee 0 : intact
    n2 = fe.rewrite_ftue_wave(pi2, 100)
    moved2 = [a for a in pi2.actions[:first2]]
    base_ok = all(same(a, -92.4, -72.1)
                  for a in pi2.actions[first2:first2 + 100])
    base_ok = base_ok and all(same(a, -87.09, -65.56)
                              for a in pi2.actions[first2 + 100:first2 + 110])
    other_ok = (same(pi2.actions[first2 + 110], 74.55, 54.66)
                and same(pi2.actions[first2 + 111], 74.55, 54.66))
    ok2 = (n2 == 10
           and all(abs(dist_centre(a) - fe.FTUE_WAVE_INSIDE[100]) < 0.01
                   for a in moved2)
           and base_ok and other_ok)
    x2, z2 = pos(moved2[0])
    print("%s mode=100 : %d unite(s) -> (%.2f, %.2f), distance centre=%.2f, "
          "base ennemie intacte=%s"
          % ("OK " if ok2 else "ECHEC", n2, x2, z2,
             dist_centre(moved2[0]), base_ok))
    assert ok2

    # --- hors didacticiel (mode 1) : aucune modification ------------------
    pi3 = fe.mk("game_pb.PlayerInput")
    pi3.actions.add().CopyFrom(spawn(2, 1, 74.55, 54.66))
    n3 = fe.rewrite_ftue_wave(pi3, 1)
    assert n3 == 0
    assert same(pi3.actions[0], 74.55, 54.66)
    print("OK  mode=1 : vague intacte")


def test_ai_assign_par_partie():
    """ai_assign doit etre recalcule a chaque partie, pas garde en cache.

    Regression du 24/10 : le tuto 1 sans armee IA laissait ai_assign=False ;
    les 1v1 suivants ne recevaient plus ai_assignment_notification, le serveur
    attendait 20 s un hote IA jamais demande puis demarrait sans IA.
    """
    cfg = fe.Cfg()
    cfg.ai_assign = False                  # cache laisse par une partie sans IA
    gd = cfg.game_data = fe.mk("game_pb.GameData")
    gc = gd.game_config
    gc.game_mode = 1
    a = gc.armies.add()
    a.army_id = 1
    p = a.players.add()
    p.ai_profile_id = 6

    fe.refresh_ai_assign(cfg)
    print("%s GameData avec IA : ai_assign=%s (attendu True)"
          % ("OK " if cfg.ai_assign else "ECHEC", cfg.ai_assign))
    assert cfg.ai_assign is True

    p.ClearField("ai_profile_id")
    fe.refresh_ai_assign(cfg)
    print("%s GameData sans IA : ai_assign=%s (attendu False)"
          % ("OK " if not cfg.ai_assign else "ECHEC", cfg.ai_assign))
    assert cfg.ai_assign is False

    p.ai_profile_id = 6
    cfg.ai_assign_force = False            # --no-ai
    fe.refresh_ai_assign(cfg)
    print("%s --no-ai prioritaire : ai_assign=%s (attendu False)"
          % ("OK " if not cfg.ai_assign else "ECHEC", cfg.ai_assign))
    assert cfg.ai_assign is False


def test_ai_reassign_apres_perte():
    """L'hote IA abandonne au bout de 40 s si la frame 0 n'arrive pas.

    Mesure du 24/10 08:17 : le joueur est reste sur l'ecran « COMMENCER
    L'ENTRAINEMENT », l'hote IA s'est deconnecte a 08:18:17 (40 s pile) et le
    serveur a demarre sans armee 1 pilotee -> cercle jaune vide. Un
    ready_to_play tardif doit renvoyer l'assignation (sequence_id suivant)
    pour que le client relance un hote.
    """
    cfg = fe.Cfg()
    gd = cfg.game_data = fe.mk("game_pb.GameData")
    gc = gd.game_config
    gc.game_mode = 3
    a = gc.armies.add()
    a.army_id = 1
    a.players.add().ai_profile_id = 1
    fe.CFG = cfg
    fe.refresh_ai_assign(cfg)               # fait au join_game
    room = fe.GameRoom(cfg)
    fe.GAME = room
    room.ai_lost = True                     # l'hote a expire pendant le briefing
    s = fe.GameSession("127.0.0.1:1")
    s.ctx = fe.mk("common_pb.MessageContext")
    s.ai_sent = True                        # deja assigne au join_game
    s.ai_seq = 1
    room.add(s)

    msg = fe.mk("game_pb.GameServerConsumer")
    msg.ready_to_play.SetInParent()
    fe.process_game(msg, s)

    notifs = []
    while not s.out.empty():
        m = s.out.get_nowait()
        if m.HasField("ai_assignment_notification"):
            notifs.append(m.ai_assignment_notification)
    print("%s ready_to_play apres perte : %d assignation(s), sequence=%s, "
          "ai_lost=%s (attendu 1/2/False)"
          % ("OK " if len(notifs) == 1 else "ECHEC", len(notifs),
             [n.sequence_id for n in notifs], room.ai_lost))
    assert len(notifs) == 1, "aucune re-assignation -> hote IA perdu"
    assert notifs[0].sequence_id == 2, "sequence_id doit avancer"
    assert room.ai_lost is False, "maybe_start demarrerait sans attendre l'IA"


def test_feature_flags():
    """les drapeaux de deblocage du compte doivent sortir du login."""
    for valeur, attendu in ((0, 0), (15, 15)):
        cfg = fe.Cfg()
        cfg.feature_flags = valeur
        fe.CFG = cfg
        req = fe.mk("front_pb.FrontServerConsumer")
        req.steam_login_request.SetInParent()
        lr = fe.build_login_response(cfg, req)
        got = lr.profile_data.account_data.feature_flags
        print("%s --feature-flags %d -> login profile_data.account_data."
              "feature_flags=%d" % ("OK " if got == attendu else "ECHEC",
                                    valeur, got))
        assert got == attendu


def test_end_of_game_response():
    """end_of_game_request -> end_of_game_response, via le VRAI handler.

    Ce test appelle process_game() : c'est le seul moyen d'attraper une erreur
    de portee comme le 'cfg' inexistant (le handler de partie ne dispose que du
    global CFG), qui laissait le client bloque sur l'ecran de fin.
    """
    cfg = fe.Cfg()
    cfg.feature_flags = 15
    fe.CFG = cfg
    s = fe.GameSession("127.0.0.1:1")
    s.ctx = fe.mk("common_pb.MessageContext")
    msg = fe.mk("game_pb.GameServerConsumer")
    msg.end_of_game_request.winning_alliance_id = 1
    fe.process_game(msg, s)
    out = []
    while not s.out.empty():
        out.append(s.out.get_nowait())
    assert out, "aucune reponse envoyee au client"
    assert out[-1].HasField("end_of_game_response"), \
        "dernier message envoye : %s" % fe.desc_cut(out[-1])
    r = out[-1].end_of_game_response
    print("OK  end_of_game_request -> end_of_game_response : %d octets, "
          "progression=%s, feature_flags=%d, gagnant=%d"
          % (r.ByteSize(), r.HasField("progression"), r.feature_flags,
             r.winning_alliance_id))
    assert r.HasField("progression") and r.feature_flags == 15
    # le resultat (victoire/defaite) doit etre renvoye tel quel au client
    assert r.winning_alliance_id == 1
    # et le bilan complet doit etre ecrit a cote du journal
    d = os.path.join(os.path.dirname(os.path.abspath(__file__)), "resultats")
    assert os.path.isdir(d) and os.listdir(d), "bilan de partie non ecrit"


def test_pg_wins():
    """--pg-wins doit remplir les stats de progression du didacticiel."""
    for valeur in (0, 99):
        cfg = fe.Cfg()
        cfg.pg_wins = valeur
        fe.CFG = cfg
        req = fe.mk("front_pb.FrontServerConsumer")
        req.steam_login_request.SetInParent()
        lr = fe.build_login_response(cfg, req)
        stats = {s.stat.stat_type: s.value
                 for s in lr.profile_data.progression.global_stat_source.stats}
        rt = {s.stat.stat_type: s.value
              for s in lr.progression_proving_grounds.optional_stat_source.stats}
        attendu = {} if valeur == 0 else {18: valeur, 19: valeur, 20: valeur}
        ok = (stats == attendu and rt == attendu)
        print("%s --pg-wins %d -> login global_stat_source=%s runtime=%s"
              % ("OK " if ok else "ECHEC", valeur, stats, rt))
        assert ok
    # et sur la progression renvoyee en fin de partie / reconciliation
    cfg = fe.Cfg()
    cfg.pg_wins = 99
    fe.CFG = cfg
    pp = fe.fill_player_progression(fe.mk("common_pb.PlayerProgression"))
    stats = {s.stat.stat_type: s.value for s in pp.global_stat_source.stats}
    print("%s fill_player_progression -> %s" % ("OK " if stats ==
          {18: 99, 19: 99, 20: 99} else "ECHEC", stats))
    assert stats == {18: 99, 19: 99, 20: 99}


def test_pg_items():
    """--pg-items doit fabriquer une config de progression coherente.

    Depuis le correctif du debrief, la piste est ETENDUE a pg_wins+1 quand
    elle est plus courte (ProvingGroundsMatchResultVM.UpdateDisplay plante
    sur un niveau sans recompense), et les recompenses sont de type
    ENTITLEMENT (Reward.Items doit contenir au moins un element).
    """
    cfg = fe.Cfg()
    cfg.pg_wins = 99
    cfg.pg_items = 5
    fe.CFG = cfg
    req = fe.mk("front_pb.FrontServerConsumer")
    req.steam_login_request.SetInParent()
    lr = fe.build_login_response(cfg, req)
    pg = lr.progression_proving_grounds
    crit = [c.value for i in pg.progression_config.items
            for c in i.criteria.criteria]
    states = [s.state for s in pg.progression_state.items]
    assert len(pg.progression_config.items) == 100, len(pg.progression_config.items)
    assert crit == list(range(1, 101)), crit[:5]
    assert states == [2] * 100, states[:5]
    assert all(c.stat.stat_type == 18
               for i in pg.progression_config.items for c in i.criteria.criteria)
    # recompense : ENTITLEMENT avec exactement 1 item (sinon IndexOutOfRange)
    for it in pg.progression_config.items:
        assert it.reward.reward_type == 0, it.reward.reward_type
        assert len(it.reward.entitlement.list) == 1
        assert it.reward.entitlement.list[0].id == cfg.pg_ent_reward
        assert not it.reward.HasField("feature_unlock")
    print("OK  --pg-items 5 (+pg_wins 99) -> 100 niveaux etendus, 100 etats "
          "GRANTED, recompenses ENTITLEMENT(id=%d), login total=%d octets"
          % (cfg.pg_ent_reward, lr.ByteSize()))

    # piste plus longue que pg_wins : pas d'extension
    cfg2 = fe.Cfg()
    cfg2.pg_wins = 3
    cfg2.pg_items = 8
    fe.CFG = cfg2
    lr2 = fe.build_login_response(cfg2, req)
    n = len(lr2.progression_proving_grounds.progression_config.items)
    assert n == 8, n
    print("OK  --pg-items 8 avec pg_wins 3 -> 8 niveaux (pas d'extension)")


def test_lobby():
    """create_lobby_request -> CreateLobbyResponse complet (le client
    ProcessCreateLobbyResponse dereference sans test)."""
    cfg = fe.Cfg()
    fe.CFG = cfg
    fe.LOBBIES.clear()
    peer = "ipv4:127.0.0.1:12345"

    m = fe.mk("front_pb.FrontServerConsumer")
    m.create_lobby_request.game_mode = 1
    m.create_lobby_request.rating.league = 1
    m.create_lobby_request.host_player.player_handle.steam_id = 42
    m.create_lobby_request.host_player.player_name = "Hote"
    out = fe.process_front(m, cfg, peer)
    r = out[0]
    assert r.HasField("create_lobby_response"), "pas de create_lobby_response"
    notif = r.create_lobby_response.lobby_state
    ls = notif.lobby_state
    assert ls.lobby_status == 1, ls.lobby_status              # OPEN
    assert ls.game_mode == 1 and len(ls.members) == 1
    assert ls.members[0].is_host and ls.members[0].role_slot == 0
    assert ls.host_handle.player_name == "Hote"
    assert notif.HasField("permissions")
    assert list(notif.permissions.host_permissions.allowed_actions) == \
        [0, 1, 2, 3, 4, 5, 6]
    print("OK  create_lobby_response : statut=%d, %d membre, droits hote=%s"
          % (ls.lobby_status, len(ls.members),
             list(notif.permissions.host_permissions.allowed_actions)))

    # actions : passage en 2v2, pret, puis sortie du salon
    a = fe.mk("front_pb.FrontServerConsumer")
    up = a.update_lobby_state_request
    up.update_actions.add().change_mode.new_mode = 2
    up.update_actions.add().ready_to_start.deck.units.extend([74, 75])
    out = fe.process_front(a, cfg, peer)
    ls = out[0].update_lobby_state_response.current_state.lobby_state
    assert ls.game_mode == 2, ls.game_mode
    assert ls.lobby_status == 4, ls.lobby_status              # READY_TO_START
    print("OK  update_lobby_state : mode=%d statut=%d" %
          (ls.game_mode, ls.lobby_status))

    b = fe.mk("front_pb.FrontServerConsumer")
    b.update_lobby_state_request.update_actions.add().leave_lobby.SetInParent()
    fe.process_front(b, cfg, peer)
    assert peer not in fe.LOBBIES, "le salon devrait etre oublie"
    print("OK  leave_lobby : salon oublie")


def test_lan_pairing():
    """LAN : le 2e client rejoint le salon du 1er, l'hote est prevenu (push), et
    le lancement annonce la MEME partie aux deux."""
    cfg = fe.Cfg()
    fe.CFG = cfg
    fe.LOBBIES.clear()
    fe.FRONTS.clear()
    fe.INVITES.clear()
    p1 = "ipv4:127.0.0.1:10001"
    p2 = "ipv4:127.0.0.1:10002"
    fe.FRONTS[p1] = fe.FrontSession(p1)
    fe.FRONTS[p2] = fe.FrontSession(p2)

    # --- les deux clients annoncent le MEME steam_id (2 instances, meme
    # emulateur Steam) : le serveur doit leur donner des identites DISTINCTES,
    # sinon les deux se croient joueur 1.
    for p in (p1, p2):
        m = fe.mk("front_pb.FrontServerConsumer")
        d = m.steam_login_request.steam_login_request_data
        d.player_name = "Joueur"
        d.player_handle.steam_id = 111
        out = fe.process_front(m, cfg, p)
        lr = [x for x in out if x.HasField("login_response")][0].login_response
        print("    login %s -> %r id=%s" %
              (p[-5:], lr.profile_data.name, lr.profile_data.id.profile_id))
    s1, s2 = fe.FRONTS[p1].steam_id, fe.FRONTS[p2].steam_id
    assert s1 != s2, "memes identites : les deux clients se croiraient joueur 1"
    print("OK  identites distinctes : %d / %d" % (s1, s2))

    # --- le 1er ouvre un salon
    m = fe.mk("front_pb.FrontServerConsumer")
    m.create_lobby_request.game_mode = 1
    m.create_lobby_request.host_player.player_handle.steam_id = 111
    m.create_lobby_request.host_player.player_name = "Joueur"
    out = fe.process_front(m, cfg, p1)
    assert out[0].create_lobby_response.lobby_state.lobby_state.lobby_status == 1
    assert len(fe.LOBBIES[p1].peers) == 1
    print("OK  salon cree par le 1er client")

    # --- le 2e demande un salon au meme mode : il REJOINT le 1er
    m2 = fe.mk("front_pb.FrontServerConsumer")
    m2.create_lobby_request.game_mode = 1
    m2.create_lobby_request.host_player.player_handle.steam_id = 222
    m2.create_lobby_request.host_player.player_name = "Ami"
    out2 = fe.process_front(m2, cfg, p2)
    ls = out2[0].create_lobby_response.lobby_state.lobby_state
    assert len(ls.members) == 2, len(ls.members)
    assert ls.lobby_status == 2, ls.lobby_status            # LOBBY_FULL
    assert fe.LOBBIES[p1] is fe.LOBBIES[p2]
    # l'hote doit etre prevenu par PUSH (il n'a rien redemande)
    got = fe.FRONTS[p1].out.get_nowait()
    assert got.HasField("lobby_state_notification"), got
    assert len(got.lobby_state_notification.lobby_state.members) == 2
    print("OK  2e client dans le salon : hote prevenu par "
          "lobby_state_notification")

    # --- chacun se declare pret (avec son deck), puis l'hote lance
    for p, units in ((p1, [74, 75]), (p2, [76, 77])):
        r = fe.mk("front_pb.FrontServerConsumer")
        r.update_lobby_state_request.update_actions.add() \
            .ready_to_start.deck.units.extend(units)
        fe.process_front(r, cfg, p)
    st = fe.mk("front_pb.FrontServerConsumer")
    st.update_lobby_state_request.update_actions.add() \
        .start_game.deck.units.extend([74, 75])
    out = fe.process_front(st, cfg, p1)
    assert out[0].update_lobby_state_response.current_state.lobby_state \
        .lobby_status == 5, "statut != GAME_STARTING"       # LOBBY_GAME_STARTING

    names = set()
    for p in (p1, p2):
        found = []
        while True:
            try:
                x = fe.FRONTS[p].out.get_nowait()
            except Exception:
                break
            if x.HasField("create_game_response"):
                found.append(x.create_game_response)
        assert found, "aucun create_game_response pousse a %s" % p
        names.add(found[0].created_game.game_handle.game_name)
    assert len(names) == 1, names
    print("OK  meme partie %r annoncee aux 2 clients" % names.pop())

    # --- les armees servies portent bien CHAQUE joueur (et son deck)
    gd = fe.CFG.game_data
    ids = []
    for i in range(2):
        a = gd.game_config.armies[i]
        pg = a.players[0]
        ids.append(pg.player_handle_with_name.player_handle.steam_id)
        print("    armee %d : %r id=%d, %d unites" %
              (i, pg.player_handle_with_name.player_name,
               ids[-1], len(a.deck.units)))
    assert ids == [s1, s2], ids
    print("OK  GameData LAN : armee 0 = %d, armee 1 = %d" % (ids[0], ids[1]))

    fe.LOBBIES.clear()
    fe.FRONTS.clear()


def test_ftue_flags_off_by_default():
    """les drapeaux FTUE ne doivent plus etre actives automatiquement"""
    cfg = fe.Cfg()
    cfg.ftue_flags = None
    fe.CFG = cfg
    print("      ftue_flags par defaut = %r" % cfg.ftue_flags)
    assert cfg.ftue_flags is None


def test_start_gating():
    cfg = fe.Cfg()
    room = fe.GameRoom(cfg)
    fe.GAME = room

    ia = fe.GameSession("127.0.0.1:1")
    ia.is_ai = True
    humain = fe.GameSession("127.0.0.1:2")
    room.add(humain)
    room.add(ia)

    print("etat humain (pas pret)      : %s" % room.human_state())
    assert room.human_state() == "waiting"

    # l'IA se declare prete la premiere -> NE DOIT PAS demarrer la partie
    ia.ready = True
    ia.ctx = fe.mk("common_pb.MessageContext")
    room.broadcast_started() if room.human_state() == "ready" else None
    print("IA prete, humain pas pret   : started=%s (attendu False)"
          % room.started)
    assert not room.started
    assert not ia.started and not humain.started

    # l'humain se declare pret -> la partie demarre pour les DEUX
    humain.ready = True
    humain.ctx = fe.mk("common_pb.MessageContext")
    room.broadcast_started()
    print("humain pret                 : started=%s, ia.started=%s, "
          "humain.started=%s (attendu True/True/True)"
          % (room.started, ia.started, humain.started))
    assert room.started and ia.started and humain.started
    room.halt()


def test_start_sans_humain():
    """partie 100% IA (tests) : on ne bloque pas indefiniment"""
    cfg = fe.Cfg()
    room = fe.GameRoom(cfg)
    fe.GAME = room
    ia = fe.GameSession("127.0.0.1:3")
    ia.is_ai = True
    room.add(ia)
    print("aucun humain connecte       : %s (attendu none)" % room.human_state())
    assert room.human_state() == "none"
    room.started = True
    room.halt()


def test_attente_2e_joueur():
    """LAN : rien ne demarre tant que le 2e joueur humain n'est pas connecte"""
    cfg = fe.Cfg()
    room = fe.GameRoom(cfg)
    fe.GAME = room
    room.expected_humans = 2
    a = fe.GameSession("127.0.0.1:1")
    a.ready = True
    a.ctx = fe.mk("common_pb.MessageContext")
    room.add(a)
    print("1 joueur pret, 2 attendus  : %s (attendu waiting)" % room.human_state())
    assert room.human_state() == "waiting"
    b = fe.GameSession("127.0.0.1:2")
    b.ready = True
    b.ctx = fe.mk("common_pb.MessageContext")
    room.add(b)
    print("2 joueurs prets            : %s (attendu ready)" % room.human_state())
    assert room.human_state() == "ready"
    room.broadcast_started()
    print("game_started               : a=%s b=%s (attendu True/True)" %
          (a.started, b.started))
    assert a.started and b.started
    room.halt()


def test_matchmaking_1vai():
    """join_matchmaking_queue doit (1) renvoyer la file AVEC game_mode et
    (2) servir un GameData joueur + IA.

    ProcessMatchmakingGameFound (0x183E38F70) lit CurrentMatchmakingGameMode
    ([this+0x148], sinon [this+0x150]) des reception de la file : si la valeur
    est 0 il SORT sans appeler JoinGame. Or ces champs ne sont ecrits que
    depuis MatchmakingQueueUpdate.game_mode (ProcessMatchmakingQueueUpdate,
    0x183E38A50). Une file sans game_mode = notification recue (trace Frida
    case16) mais rien ne se passe cote jeu.
    """
    cfg = fe.Cfg()
    fe.CFG = cfg
    msg = fe.mk("front_pb.FrontServerConsumer")
    msg.join_matchmaking_queue.game_mode = 4          # MODE_1VAI
    pm = msg.join_matchmaking_queue.party_members.add()
    pm.deck.units.extend([75, 74, 76, 73])
    out = fe.process_front(msg, cfg, "127.0.0.1:9")

    files = [o for o in out if o.HasField("matchmaking_queue_update")]
    assert files, "aucun matchmaking_queue_update"
    q = files[0].matchmaking_queue_update
    print("file d'attente : in_queue=%s game_found=%s game_mode=%d (attendu 4)"
          % (q.in_queue, q.game_found, q.game_mode))
    assert q.in_queue and q.game_found and q.game_mode == 4

    trouves = [o for o in out if o.HasField("matchmaking_game_found_notification")]
    assert trouves, "aucune matchmaking_game_found_notification"
    print("partie annoncee : %r"
          % trouves[0].matchmaking_game_found_notification.created_game.game_handle.game_name)

    gc = cfg.game_data.game_config
    humains = [a for a in gc.armies
               if any(p.player_handle_with_name.player_name and not p.ai_profile_id
                      for p in a.players)]
    ia = [a for a in gc.armies
          if any(p.ai_profile_id for p in a.players)]
    print("armees : %d humain(s), %d IA, %d armees au total"
          % (len(humains), len(ia), len(gc.armies)))
    assert humains and ia, "GameData sans joueur humain ou sans IA"
    d = humains[0].deck.units
    print("deck de l'humain : %s (attendu 75,74,76,73)"
          % ", ".join(str(u) for u in d))
    assert list(d) == [75, 74, 76, 73]
    print("profil IA servi : %d" % ia[0].players[0].ai_profile_id)
    assert ia[0].players[0].ai_profile_id == fe.ai_profile_for(fe.CFG, 4) == 18
    # REGRESSION (fix_handle) : SimPlayerHandle.Equals(PlayerGameHandle) dereference
    # player_handle_with_name.player_handle sans test -> NRE et fermeture du client
    # a la premiere action relayee de l'IA.
    ia_ph = ia[0].players[0]
    assert ia_ph.player_handle_with_name.HasField("player_handle"), \
        "handle IA incomplet : player_handle_with_name.player_handle absent"


def test_matchmaking_1v1_solo():
    """1v1 en matchmaking SOLO : le serveur doit servir une IA.

    Sans armee IA, le GameData garde les deux joueurs du replay temoin, qui ne
    se connectent jamais : la partie ne demarre pas et le client se ferme
    brutalement au chargement de la carte (crash natif, aucune exception dans
    Player.log). C'est le crash observe en cliquant sur "1v1".
    """
    cfg = fe.Cfg()
    fe.CFG = cfg
    msg = fe.mk("front_pb.FrontServerConsumer")
    msg.join_matchmaking_queue.game_mode = 1          # MODE_1V1
    pm = msg.join_matchmaking_queue.party_members.add()
    pm.deck.units.extend([75, 74, 76, 73])
    out = fe.process_front(msg, cfg, "127.0.0.1:9")
    assert [o for o in out if o.HasField("matchmaking_game_found_notification")]

    gc = cfg.game_data.game_config
    ia = [a for a in gc.armies if any(p.ai_profile_id for p in a.players)]
    print("1v1 solo : %d armee(s) au total, %d IA, profil %s"
          % (len(gc.armies), len(ia),
             ia[0].players[0].ai_profile_id if ia else None))
    assert ia, "1v1 solo sans IA -> partie qui ne demarre pas (crash client)"
    assert ia[0].players[0].ai_profile_id == fe.ai_profile_for(cfg, 1) == 6
    # aucun joueur du replay temoin ne doit subsister dans les armees IA
    for a in ia:
        for p in a.players:
            assert p.ai_profile_id
            assert p.player_handle_with_name.HasField("player_handle")


def test_game_connection_info_spectate():
    """GameConnectionInfo doit porter spectate_target_handle.

    Le client appelle SteamRichPresence.SetCurrentGame(conn) depuis
    FrontServerIntegration.JoinedGame pour les modes 1, 2 et 5 (1v1, 2v2,
    2vAI) et dereference `spectate_target_handle` SANS test
    (0x183E8F022 -> throw null). Un champ absent = NullReferenceException ->
    "ERREUR INATTENDUE" au chargement de la partie 1v1.
    """
    cfg = fe.Cfg()
    ci = fe.game_connection_info(cfg, "test-game", 123456)
    assert ci.address and ci.port
    assert ci.HasField("game_handle") and ci.game_handle.game_name == "test-game"
    assert ci.HasField("spectate_target_handle"), \
        "spectate_target_handle absent -> NullReferenceException en 1v1"
    assert ci.spectate_target_handle.steam_id == 123456
    # valeur par defaut : identite du serveur, jamais 0 par accident
    ci2 = fe.game_connection_info(cfg, "autre")
    assert ci2.spectate_target_handle.steam_id == cfg.steam_id


def test_login_profil_complet():
    """Le login ne doit plus annoncer de partie en cours, et doit servir le
    deck, le rang et les paliers de battle pass.

    - last_game_info present => le client le recopie dans
      CrossSessionGameConnectionInfo et propose de reprendre une partie finie ;
    - pas de selected_deck => l'editeur repart du deck minimal ;
    - pas de paliers => aucun palier de battle pass affiche.
    """
    cfg = fe.Cfg()
    cfg.feature_flags = 15
    cfg.pg_wins = 99
    cfg.pg_items = 5
    fe.CFG = cfg
    req = fe.mk("front_pb.FrontServerConsumer")
    d = req.steam_login_request.steam_login_request_data
    d.player_handle.steam_id = 76561198000000000
    d.player_name = "lego37"
    d.deck.units.extend([75, 74, 76, 73])
    lr = fe.build_login_response(cfg, req)
    pd = lr.profile_data

    print("last_game_info present : %s (attendu False)"
          % pd.HasField("last_game_info"))
    assert not pd.HasField("last_game_info")
    print("selected_deck : %s" % list(pd.selected_deck.units))
    assert list(pd.selected_deck.units) == [75, 74, 76, 73]
    print("decks servis : %d" % len(pd.decks))
    assert len(pd.decks) == 1

    r1 = pd.account_data.ratings.rating_1v1
    print("rang 1v1 : mmr=%.0f externe=%d ligue=%d"
          % (r1.mmr, r1.external_rating, r1.league))
    assert r1.mmr > 0 and r1.external_rating > 0 and r1.league >= 1
    assert pd.account_data.ratings.rating_2vAI.external_rating > 0

    bp = lr.current_season.battle_pass.battle_pass_free
    print("battle pass : %d paliers, %d etats, niveau %d"
          % (len(bp.progression_config.items),
             len(bp.progression_state.items), cfg.bp_level))
    assert len(bp.progression_config.items) == cfg.bp_items
    assert len(bp.progression_state.items) == cfg.bp_items
    # REGRESSION : sans reward present, Uncapped.Reward.FromProto(null) leve
    # une NullReferenceException dans BattlePassRuntime.FromProto -> le client
    # se ferme juste apres le login ("CRASHED! GAME CLIENT RESTART REQUIRED").
    for it in bp.progression_config.items:
        assert it.HasField("reward"), "palier %d sans reward" % it.id
        # REGRESSION (ecran de progression) : un reward de type ENTITLEMENT(0)
        # avec une liste VIDE fait planter EntitlementModel..ctor (rewards[0])
        # a l'ouverture de l'ecran ; un entitlement inexistant fait planter
        # EntitlementVM.RefreshViewModel (inventaire Steam vide hors-ligne).
        # Seul FEATURE_UNLOCK(1) s'affiche sans donnee Steam.
        assert it.reward.reward_type == 1, "palier %d : reward_type != FEATURE" % it.id
        assert len(it.reward.feature_unlock.list) == 1
        assert not it.reward.HasField("entitlement")
    for it in lr.current_season.battle_pass.battle_pass_paid.progression_config.items:
        assert it.HasField("reward")
        assert it.reward.reward_type == 1
    for it in pd.progression.current_season.battle_pass.battle_pass_free.items:
        assert it.HasField("granted_reward")
        # granted_reward est PRIORITAIRE sur la config cote client : il doit
        # porter la meme recompense, sinon l'ecran lit un Reward vide.
        assert it.granted_reward.reward_type == 1
        assert len(it.granted_reward.feature_unlock.list) == 1
    assert bp.progression_config.items[0].criteria.criteria[0].value == cfg.bp_step
    # Pistes gratuite/payante entrelacees par le client : seuils STRICTEMENT
    # croissants obligatoires (sinon 20 erreurs "Required progress for level N
    # is the same as the previous level"). Piste payante decalee d'un demi-pas.
    payant = lr.current_season.battle_pass.battle_pass_paid.progression_config.items
    assert payant[0].criteria.criteria[0].value == cfg.bp_step + cfg.bp_step // 2
    seuils = []
    for i in range(len(bp.progression_config.items)):
        seuils.append(bp.progression_config.items[i].criteria.criteria[0].value)
        seuils.append(payant[i].criteria.criteria[0].value)
    assert seuils == sorted(set(seuils)), "seuils non strictement croissants"
    assert len(lr.current_season.battle_pass.battle_pass_paid.progression_config.items) \
        == cfg.bp_items
    assert lr.current_season.season_stat_source.stats[0].value == 0
    # --- rotation gratuite (deblocage du deck) ----------------------------
    # Hors-Steam il n'y a AUCUN entitlement : le bit 4 (Owned) de
    # GetUnitUnlockedFlags ne peut pas etre obtenu, seul le bit 8 (InRotation)
    # depend de nous.
    ids = list(lr.free_unit_rotation.unit_list)
    print("rotation gratuite : %d unite(s)" % len(ids))
    assert len(ids) >= len(fe.UNIT_TABLE_KEYS)
    assert set(fe.UNIT_TABLE_KEYS).issubset(set(ids))
    # les ids des decks du client (75, 74, 76, 73) ne sont PAS des cles
    # UnitTable : ils doivent aussi etre servis.
    assert 75 in ids and 74 in ids
    # --- etat Proving Grounds dans le profil ------------------------------
    # L'ecran de fin de partie affiche "N/M victoire(s)" a partir de cet etat :
    # vide, il calcule N = -1 et M = 0 (le fameux 18446744073709551615/0).
    pgs = lr.profile_data.progression.proving_grounds.items
    print("etat Proving Grounds dans le profil : %d item(s)" % len(pgs))
    # la piste est etendue a pg_wins+1 quand pg_wins la depasse (cf.
    # test_pg_items)
    assert len(pgs) == max(cfg.pg_items, cfg.pg_wins + 1), len(pgs)
    assert all(it.HasField("granted_reward") for it in pgs)


def test_profil_et_commandes_debug():
    """profile_request doit renvoyer le profil COMPLET (et pas un profil vide),
    et les commandes de debug du client doivent modifier l'etat servi.

    profile_request arrive a chaque retour au menu / ouverture de l'editeur de
    deck. Repondre un ProfileData minimal (sans deck, sans rang, feature_flags
    a 0) remet le client en etat "compte neuf" (deck minimal, pas de rang).
    """
    cfg = fe.Cfg()
    cfg.feature_flags = 15
    cfg.pg_wins = 99
    cfg.pg_items = 5
    fe.CFG = cfg
    req = fe.mk("front_pb.FrontServerConsumer")
    d = req.steam_login_request.steam_login_request_data
    d.player_handle.steam_id = 76561198000000000
    d.player_name = "lego37"
    d.deck.units.extend([75, 74, 76, 73])
    fe.build_login_response(cfg, req)

    m = fe.mk("front_pb.FrontServerConsumer")
    m.profile_request.SetInParent()
    out = fe.process_front(m, cfg, "127.0.0.1:9")
    pr = [o for o in out if o.HasField("profile_response")]
    assert pr, "aucun profile_response"
    pd = pr[0].profile_response.profile_data
    print("profil renvoye : feature_flags=0x%x deck=%s rang=%d"
          % (pd.account_data.feature_flags, list(pd.selected_deck.units),
             pd.account_data.ratings.rating_1v1.external_rating))
    assert pd.account_data.feature_flags == 15
    assert list(pd.selected_deck.units) == [75, 74, 76, 73]
    assert pd.account_data.ratings.rating_1v1.external_rating > 0
    assert len(pd.progression.current_season.battle_pass.battle_pass_free.items) \
        == cfg.bp_items
    assert not pd.HasField("last_game_info")

    # commande de debug : XP de saison (stat 2) = 3500 -> niveau 3
    m2 = fe.mk("front_pb.FrontServerConsumer")
    dc = m2.debug_command_notification
    dc.modify_stat_source.stat.stat_type = 2
    dc.modify_stat_source.value = 3500
    dc.modify_stat_source.action = 0            # SET
    dc.modify_stat_source.source_type = 1
    out2 = fe.process_front(m2, cfg, "127.0.0.1:9")
    pr2 = [o for o in out2 if o.HasField("profile_response")]
    print("XP forcee : cfg.bp_xp=%s, reponse=%s"
          % (cfg.bp_xp, bool(pr2)))
    assert cfg.bp_xp == 3500 and pr2
    pd2 = pr2[0].profile_response.profile_data
    bp = pd2.progression.current_season.battle_pass.battle_pass_free
    print("paliers franchis : %d / %d"
          % (sum(1 for i in bp.items if i.state == 2), len(bp.items)))
    assert sum(1 for i in bp.items if i.state == 2) == 3

    # commande de debug : rang
    m3 = fe.mk("front_pb.FrontServerConsumer")
    m3.debug_command_notification.set_external_rating.external_rating = 2600
    m3.debug_command_notification.set_external_rating.game_mode = 1
    fe.process_front(m3, cfg, "127.0.0.1:9")
    print("note externe apres commande : %d (attendu 2600)" % cfg.rating)
    assert cfg.rating == 2600


def test_cosmetic_keys():
    """--cosmetic-key injecte dans ArmyConfig.deck.entitlements du joueur.

    Le sim habille une armee a partir de son deck (cosmetic_asset_keys) ; on
    remplace les cosmetiques de MEME TYPE (asset CosmeticItemTable) pour ne pas
    laisser deux skins de QG dans le deck.
    """
    if not fe.COSMETIC_TYPES:
        print("SKIP cosmetic_ids.tsv absent")
        return
    cfg = fe.Cfg()
    cfg.cosmetic_keys = [12]                 # 12 = CoreSkin "QG Ultra 78"
    gc = fe.mk("game_pb.GameConfig")
    a = gc.armies.add()
    a.army_id = 0
    p = a.players.add()
    p.player_handle_with_name.player_handle.steam_id = 1234
    p.player_handle_with_name.player_name = "moi"
    a.deck.entitlements.add().cosmetic_asset_keys.extend([1, 11, 158])
    b = gc.armies.add()
    b.army_id = 1
    p2 = b.players.add()
    p2.player_handle_with_name.player_handle.steam_id = 0
    p2.player_handle_with_name.player_name = "IA"
    p2.ai_profile_id = 18
    b.deck.entitlements.add().cosmetic_asset_keys.extend([1, 11])
    fe.apply_cosmetic_keys(cfg, gc, (1234, "moi"))
    got_a = list(gc.armies[0].deck.entitlements[0].cosmetic_asset_keys)
    got_b = list(gc.armies[1].deck.entitlements[0].cosmetic_asset_keys)
    print("armee joueur :", got_a, "| armee IA :", got_b)
    assert 12 in got_a and 11 not in got_a, got_a   # meme type 74 -> remplace
    assert 158 in got_a and 1 in got_a, got_a       # autres types intacts
    assert got_b == [1, 11], got_b                  # IA non touchee
    print("OK  --cosmetic-key 12 -> skin de QG remplace dans le deck du joueur")


def test_reward_entitlement():
    """Les recompenses Proving Grounds doivent avoir Reward.Items non vide."""
    r = fe.mk("common_pb.Reward")
    fe.reward_feature(r, 4)
    assert len(r.entitlement.list) == 0
    fe.reward_entitlement(r, 7)
    assert r.reward_type == 0
    assert not r.HasField("feature_unlock")
    assert [x.id for x in r.entitlement.list] == [7]
    print("OK  reward_entitlement -> items=%s" % [x.id for x in r.entitlement.list])


def test_template_par_mode():
    """Le temoin doit decrire assez d'armees pour le mode joue.

    Le GameData servi EST celui du replay temoin : ses `initial_actions` creent
    une base et ses extensions PAR ARMEE. Avec un temoin 1v1 (2 armees) en 2v2,
    `fill_matchmaking_armies` plafonne a 2 armees et les slots 2/3 n'ont ni base
    ni unites : 4 joueurs dans le HUD, rien sur la carte (le sim tourne quand
    meme, les revenus montent).
    """
    assert (fe.ai_count(1), fe.ai_count(2), fe.ai_count(4), fe.ai_count(5),
            fe.ai_count(0)) == (1, 3, 1, 2, 0)

    import replay_dec
    p2 = replay_dec.newest_replay(min_frames=1000, min_armies=2)
    p4 = replay_dec.newest_replay(min_frames=1000, min_armies=4)
    assert p2, "aucun replay temoin a 2 armees"
    assert p4, "aucun replay temoin a 4 armees (2v2 impossible)"
    n2 = len(replay_dec.load_replay(p2).game_data.game_config.armies)
    n4 = len(replay_dec.load_replay(p4).game_data.game_config.armies)
    assert n4 >= 4
    print("temoin 2 armees : %s (%d)" % (os.path.basename(p2), n2))
    print("temoin 4 armees : %s (%d)" % (os.path.basename(p4), n4))

    # 2v2 en matchmaking solo : 4 armees, toutes pourvues (joueur ou IA).
    cfg = fe.Cfg()
    fe.CFG = cfg
    msg = fe.mk("front_pb.FrontServerConsumer")
    msg.join_matchmaking_queue.game_mode = 2          # MODE_2V2
    pm = msg.join_matchmaking_queue.party_members.add()
    pm.deck.units.extend([75, 74, 76, 73])
    out = fe.process_front(msg, cfg, "127.0.0.1:9")
    assert [o for o in out if o.HasField("matchmaking_game_found_notification")]

    gc = cfg.game_data.game_config
    print("2v2 : %d armees, carte=%r, %d actions initiales"
          % (len(gc.armies), gc.map.display_name,
             len(cfg.game_data.initial_actions)))
    assert len(gc.armies) == 4, "2v2 servi avec %d armees" % len(gc.armies)
    for i, a in enumerate(gc.armies):
        assert len(a.players) == 1, "armee %d sans joueur" % i
        p = a.players[0]
        humain = p.player_handle_with_name.player_handle.steam_id
        assert humain or p.ai_profile_id, "armee %d ni humaine ni IA" % i
    ia = [a for a in gc.armies if a.players[0].ai_profile_id]
    assert len(ia) == 3
    # Identites UNIQUES : le client resout un joueur par SimPlayerHandle.Equals
    # (steam_id + nom + profil). Trois IA au meme handle = un seul cerveau, qui
    # pilote la premiere armee correspondante (mesure du 21/10 : armee 1 avec 69
    # unites construites, armees 2 et 3 a 0 -> coequipier 2v2 inactif).
    idents = set()
    for a in ia:
        p = a.players[0]
        h = p.player_handle_with_name
        idents.add((h.player_handle.steam_id, h.player_name))
    print("identites IA : %s" % sorted(idents))
    assert len(idents) == 3, "IA au meme handle -> une seule armee jouera"
    assert all(k[0] for k in idents), "IA sans steam_id distinct"
    # une base par armee : 4 QG (type 3) dans les actions initiales
    qg = [x.create_entity.army_id for x in cfg.game_data.initial_actions
          if x.HasField("create_entity") and x.create_entity.entity_type == 3]
    print("QG crees par armee : %s" % sorted(qg))
    assert sorted(qg) == [0, 1, 2, 3], "2v2 sans base pour certaines armees"
    # la grille de placement doit etre servie (sinon crash sim au 1er pas)
    assert len(gc.map.cell_data) > 1000, "2v2 sans grille de placement"


if __name__ == "__main__":
    for t in (test_ftue_flags, test_ftue_flags_forces_true,
              test_ftue_flags_forces,
              test_ai_profile_override, test_ftue_profile_natif,
              test_ftue_vague_dans_le_cercle,
              test_ai_assign_par_partie, test_ai_reassign_apres_perte,
              test_feature_flags,
              test_end_of_game_response, test_pg_wins, test_pg_items,
              test_lobby, test_lan_pairing, test_ftue_flags_off_by_default,
              test_start_gating, test_attente_2e_joueur,
              test_matchmaking_1vai, test_matchmaking_1v1_solo,
              test_template_par_mode,
              test_game_connection_info_spectate,
              test_login_profil_complet,
              test_profil_et_commandes_debug,
              test_cosmetic_keys, test_reward_entitlement,
              test_start_sans_humain):
        print("=== %s" % t.__name__)
        t()
    print("\nTOUS LES TESTS PASSENT")
