# -*- coding: utf-8 -*-
"""Test de bout en bout du mode LAN (2 clients) contre le VRAI serveur.

Simule exactement ce que font deux clients Battle Aces lances sur la meme
machine (ou deux PC) :

    1. chacun ouvre son flux FrontConnection et se logue
       -> le serveur doit leur donner des identites DISTINCTES (sinon les deux
          se croient joueur 1 dans la partie) ;
    2. chacun clique "Partie personnalisee" (create_lobby_request, MODE_1V1)
       -> le 2e REJOINT le salon du 1er (aucune invitation necessaire) et le
          1er est prevenu par un lobby_state_notification POUSSE ;
    3. chacun se declare pret (ready_to_start + son deck) ;
    4. l'hote lance (start_game)
       -> les DEUX recoivent le MEME create_game_response (meme game_handle).

Usage :
    python smoke_lan.py                 # cree le serveur en interne (port 10198)
    python smoke_lan.py --externe       # contre un serveur deja lance
"""
import argparse
import os
import queue
import sys
import threading
import time

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)

import grpc                                    # noqa: E402
import front_emu as fe                         # noqa: E402
import front_pb_pb2                            # noqa: E402
import front_pb_pb2_grpc as front_grpc         # noqa: E402

# journal separe : les sessions de test ne doivent pas polluer front_emu.log
fe.LOG_FILE = os.path.join(HERE, "smoke_lan.log")


class Client:
    """un client front vu par le test : un flux gRPC + une file d'envoi."""

    def __init__(self, port, name, steam_id, timeout=40):
        self.name = name
        self.steam_id = steam_id
        self.timeout = timeout
        self.ch = grpc.insecure_channel("127.0.0.1:%d" % port)
        self.stub = front_grpc.FrontServiceStub(self.ch)
        self.q = queue.Queue()
        self.recues = []
        self.lock = threading.Lock()
        self.thread = threading.Thread(target=self._run, daemon=True)

    def start(self):
        self.thread.start()

    def _requetes(self):
        while True:
            m = self.q.get()
            if m is None:
                return
            yield m

    def _run(self):
        try:
            for r in self.stub.FrontConnection(self._requetes(), timeout=self.timeout):
                with self.lock:
                    self.recues.append(r)
                print("  [%s] >>> %s" % (self.name, fe.desc_cut(r, 150)))
        except grpc.RpcError as e:
            print("  [%s] flux termine (%s)" % (self.name, e))

    def send(self, m):
        self.q.put(m)

    def close(self):
        self.q.put(None)

    def wait_for(self, pred, timeout=20, quoi="message"):
        t0 = time.time()
        while time.time() - t0 < timeout:
            with self.lock:
                for r in self.recues:
                    if pred(r):
                        return r
            time.sleep(0.05)
        raise AssertionError("%s : %s non recu" % (self.name, quoi))

    def drain(self):
        with self.lock:
            self.recues = []


def login(c, steam_id, nom):
    m = front_pb_pb2.FrontServerConsumer()
    d = m.steam_login_request.steam_login_request_data
    d.player_name = nom
    d.player_handle.steam_id = steam_id
    c.send(m)


def creer_salon(c, steam_id, nom):
    m = front_pb_pb2.FrontServerConsumer()
    m.create_lobby_request.game_mode = 1            # MODE_1V1
    m.create_lobby_request.rating.league = 1        # IRON
    m.create_lobby_request.host_player.player_handle.steam_id = steam_id
    m.create_lobby_request.host_player.player_name = nom
    c.send(m)


def pret(c, units):
    m = front_pb_pb2.FrontServerConsumer()
    m.update_lobby_state_request.update_actions.add() \
        .ready_to_start.deck.units.extend(units)
    c.send(m)


def lancer(c):
    m = front_pb_pb2.FrontServerConsumer()
    m.update_lobby_state_request.update_actions.add() \
        .start_game.deck.units.extend([74, 75])
    c.send(m)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--port", type=int, default=10198)
    ap.add_argument("--externe", action="store_true",
                    help="le serveur est deja lance sur --port")
    a = ap.parse_args()

    serveur = None
    if not a.externe:
        cfg = fe.Cfg()
        cfg.port = a.port
        cfg.game_port = a.port
        fe.CFG = cfg
        fe.GAME = fe.GameRoom(cfg)
        serveur, borne = fe.build_server("127.0.0.1", a.port, workers=4)
        if not borne:
            print("impossible d'ecouter sur le port %d" % a.port)
            return 1
        serveur.start()
        time.sleep(0.5)

    # Les deux clients annoncent le MEME steam_id : c'est le cas reel quand les
    # deux instances partagent le meme emulateur Steam.
    A = Client(a.port, "client1", 1111)
    B = Client(a.port, "client2", 1111)
    A.start()
    B.start()

    try:
        print("\n--- 1. login des deux clients")
        login(A, 1111, "Joueur")
        login(B, 1111, "Joueur")
        la = A.wait_for(lambda r: r.HasField("login_response"), quoi="login_response")
        lb = B.wait_for(lambda r: r.HasField("login_response"), quoi="login_response")
        ida = la.login_response.profile_data.id.profile_id
        idb = lb.login_response.profile_data.id.profile_id
        nom_a = la.login_response.profile_data.name
        nom_b = lb.login_response.profile_data.name
        print("    identites servies : %r (%s) / %r (%s)" %
              (nom_a, ida, nom_b, idb))
        assert ida != idb, "memes identites : les deux clients se croiraient joueur 1"
        print("OK  identites distinctes")

        print("\n--- 2. les deux cliquent 'Partie personnalisee'")
        creer_salon(A, 1111, "Joueur")
        A.wait_for(lambda r: r.HasField("create_lobby_response"),
                   quoi="create_lobby_response")
        A.drain()
        creer_salon(B, 1111, "Joueur")
        rb = B.wait_for(lambda r: r.HasField("create_lobby_response"),
                        quoi="create_lobby_response")
        lsb = rb.create_lobby_response.lobby_state.lobby_state
        print("    salon vu par le 2e : statut=%d, %d membre(s)" %
              (lsb.lobby_status, len(lsb.members)))
        assert len(lsb.members) == 2, \
            "le 2e client aurait du rejoindre le salon (%d membre)" % len(lsb.members)
        # l'hote a ete PREVENU sans rien redemander
        na = A.wait_for(lambda r: r.HasField("lobby_state_notification"),
                        quoi="lobby_state_notification (push)")
        lsa = na.lobby_state_notification.lobby_state
        print("    hote prevenu : statut=%d, %d membre(s)" %
              (lsa.lobby_status, len(lsa.members)))
        assert len(lsa.members) == 2
        print("OK  le 2e client a rejoint le salon, l'hote est prevenu")

        print("\n--- 3. chacun se declare pret")
        pret(A, [74, 75])
        pret(B, [76, 77])
        A.wait_for(lambda r: r.HasField("update_lobby_state_response"),
                   quoi="update_lobby_state_response")
        B.wait_for(lambda r: r.HasField("update_lobby_state_response"),
                   quoi="update_lobby_state_response")
        A.drain()
        B.drain()

        print("\n--- 4. l'hote lance la partie")
        lancer(A)
        ra = A.wait_for(lambda r: r.HasField("create_game_response"),
                        quoi="create_game_response")
        rb = B.wait_for(lambda r: r.HasField("create_game_response"),
                        quoi="create_game_response")
        ga = ra.create_game_response.created_game
        gb = rb.create_game_response.created_game
        print("    client1 : %r %s:%d mode=%d" %
              (ga.game_handle.game_name, ga.address, ga.port,
               ra.create_game_response.game_mode))
        print("    client2 : %r %s:%d mode=%d" %
              (gb.game_handle.game_name, gb.address, gb.port,
               rb.create_game_response.game_mode))
        assert ga.game_handle.game_name == gb.game_handle.game_name, \
            "les deux clients ne recoivent pas la meme partie"
        print("OK  meme partie annoncee aux deux clients")

        print("\n--- 5. GameData servi")
        if fe.CFG is None:
            # En mode --externe, le serveur tourne dans un autre processus :
            # son CFG local n'est pas visible ici. Les etapes 1 a 4 ont deja
            # verifie le salon et la reponse create_game_response ; on ne peut
            # pas inspecter le GameData sans endpoint dedie.
            print("    (mode externe : GameData non inspectable, verification "
                  "locale ignoree)")
        else:
            gd = fe.CFG.game_data
            for i, armee in enumerate(gd.game_config.armies[:2]):
                j = armee.players[0]
                print("    armee %d : %r (%d), %d unites, alliance=%d" %
                      (i, j.player_handle_with_name.player_name,
                       j.player_handle_with_name.player_handle.steam_id,
                       len(armee.deck.units), armee.alliance_id))
            ids = [gd.game_config.armies[i].players[0]
                   .player_handle_with_name.player_handle.steam_id for i in (0, 1)]
            assert len(set(ids)) == 2, ids
            print("OK  une armee par joueur, identites distinctes")
    finally:
        A.close()
        B.close()
        time.sleep(0.3)
        if serveur is not None:
            serveur.stop(0)

    print("\nTEST LAN : OK")
    return 0


if __name__ == "__main__":
    sys.exit(main())
