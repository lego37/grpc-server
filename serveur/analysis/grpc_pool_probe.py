"""Reproduit la saturation du pool de threads gRPC de FrontEmu.

FrontEmu utilise un ThreadPoolExecutor de 8 threads (valeur historique) et
chaque flux bidi (FrontConnection, DiscoveryConnection, GameConnection) occupe
un thread *pendant toute sa duree de vie*. Un client retail ouvre au moins un
FrontConnection et deux GameConnections ; un salon LAN 2v2 en ouvre donc plus
que huit. Ce script ouvre N FrontConnection volontairement maintenues ouvertes,
puis tente une requete Discovery : si le pool est sature, elle reste en attente
et expire.

Il lance lui-meme une instance isolee de FrontEmu (jamais le serveur original
sur 10148), interroge son port de statut pour compter les sessions, et nettoie
tout a la fin.

Usage :
    python grpc_pool_probe.py [--server front_emu.py] [--workers 8]
                              [--port 10161] [--status-port 10162]
    python grpc_pool_probe.py --attach --port 10151 --status-port 10152 \
                              --hold 5 --expect free

Avec --workers absent, le serveur garde sa valeur par defaut. Le test reussit
si la 9e requete expire avec le pool de 8 et repond des qu'un flux est libere.

--attach vise un serveur deja lance (par exemple la copie avec un vrai client
retail connecte) et compte les sessions deja presentes : --hold 5 sur un
serveur qui a deja 3 flux porte le total a 8, puis la requete temoin verifie
qu'il reste de la place.
"""
import argparse
import json
import os
import socket
import subprocess
import sys
import tempfile
import threading
import time
import urllib.request

HERE = os.path.dirname(os.path.abspath(__file__))
DEFAULT_SERVER = os.path.join(HERE, "..", "frontemu_correction_test", "front_emu.py")
DEFAULT_GEN = os.path.join(HERE, "..", "frontemu_correction_test", "gen")
PYTHON = sys.executable

sys.path.insert(0, DEFAULT_GEN)

import grpc  # noqa: E402
import front_pb_pb2  # noqa: E402
import front_pb_pb2_grpc  # noqa: E402
import discovery_server_pb_pb2  # noqa: E402
import discovery_server_pb_pb2_grpc  # noqa: E402


def free_port(start):
    for port in range(start, start + 50):
        with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as s:
            try:
                s.bind(("127.0.0.1", port))
            except OSError:
                continue
            return port
    raise RuntimeError("aucun port libre a partir de %d" % start)


def get_status(port):
    with urllib.request.urlopen("http://127.0.0.1:%d/status" % port,
                                timeout=2) as r:
        return json.load(r)


def wait_health(port, timeout=15.0):
    end = time.time() + timeout
    last = None
    while time.time() < end:
        try:
            with urllib.request.urlopen("http://127.0.0.1:%d/healthz" % port,
                                        timeout=1) as r:
                if r.status == 200:
                    return
        except Exception as exc:  # serveur pas encore pret
            last = exc
        time.sleep(0.2)
    raise RuntimeError("statut HTTP indisponible : %r" % (last,))


class HeldFront:
    """Un FrontConnection ouvert, avec une requete envoyee puis attente."""

    def __init__(self, channel):
        self.gate = threading.Event()
        self.call = None
        stub = front_pb_pb2_grpc.FrontServiceStub(channel)
        self.stub = stub

    def gen(self):
        m = front_pb_pb2.FrontServerConsumer()
        m.check_client_version.SetInParent()
        yield m
        self.gate.wait()

    def start(self):
        # Le call demarre immediatement ; la consommation des requetes se fait
        # dans un thread interne a gRPC. On ne consomme pas les reponses : le
        # handler serveur reste bloque sur sa file de sortie.
        self.call = self.stub.FrontConnection(self.gen())

    def close(self):
        self.gate.set()
        if self.call is not None:
            self.call.cancel()


def wait_sessions(status_port, want, timeout=5.0):
    end = time.time() + timeout
    seen = None
    while time.time() < end:
        try:
            seen = get_status(status_port)["front"]["sessions"]
        except Exception:
            seen = None
        if seen == want:
            return seen
        time.sleep(0.1)
    raise RuntimeError("sessions front = %r, attendu %d" % (seen, want))


def try_discovery(channel, timeout):
    stub = discovery_server_pb_pb2_grpc.DiscoveryServiceStub(channel)
    req = discovery_server_pb_pb2.DiscoveryServerConsumer()
    req.get_environments_request.SetInParent()
    t0 = time.time()
    try:
        call = stub.DiscoveryConnection(iter([req]), timeout=timeout)
        rep = next(call)
        call.cancel()
        return ("ok", time.time() - t0, len(rep.get_environments_response.environments))
    except grpc.RpcError as exc:
        return (exc.code().name, time.time() - t0, None)


def main():
    ap = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    ap.add_argument("--server", default=DEFAULT_SERVER)
    ap.add_argument("--workers", type=int, default=None)
    ap.add_argument("--port", type=int, default=10161)
    ap.add_argument("--status-port", type=int, default=10162)
    ap.add_argument("--attach", action="store_true",
                    help="utiliser un serveur deja lance sur --port/--status-port "
                         "au lieu d'en demarrer un isole")
    ap.add_argument("--hold", type=int, default=8,
                    help="nombre de FrontConnection a maintenir (defaut 8)")
    ap.add_argument("--timeout", type=float, default=3.0,
                    help="delai de la requete temoin (defaut 3 s)")
    ap.add_argument("--expect", choices=("auto", "blocked", "free"),
                    default="auto",
                    help="resultat attendu : blocked (pool sature), free "
                         "(pool dimensionne), auto (blocked si workers <= "
                         "flux totaux, sinon free ; sans info, suppose 8)")
    args = ap.parse_args()

    server = os.path.abspath(args.server)
    if not os.path.isfile(server):
        raise SystemExit("serveur introuvable : %s" % server)

    if args.attach:
        port = args.port
        status_port = args.status_port
        proc = None
        log_path = None
        print("serveur  : deja lance, cible 127.0.0.1:%d (statut %d)"
              % (port, status_port))
    else:
        port = free_port(args.port)
        status_port = free_port(args.status_port)
        tmpdir = tempfile.mkdtemp(prefix="frontemu_pool_")
        log_path = os.path.join(tmpdir, "front_emu.log")
        cmd = [PYTHON, server,
               "--port", str(port),
               "--bind", "127.0.0.1",
               "--game-address", "127.0.0.1",
               "--game-port", str(port),
               "--status-port", str(status_port),
               "--status-bind", "127.0.0.1",
               "--log-file", log_path,
               "--log-messages", "none"]
        if args.workers is not None:
            cmd += ["--workers", str(args.workers)]
        print("serveur  :", " ".join(cmd))
        proc = subprocess.Popen(cmd, cwd=os.path.dirname(server),
                                stdout=subprocess.DEVNULL,
                                stderr=subprocess.DEVNULL)
    channel = None
    streams = []
    verdict = 1
    try:
        wait_health(status_port)
        channel = grpc.insecure_channel("127.0.0.1:%d" % port)
        grpc.channel_ready_future(channel).result(timeout=10)

        state = get_status(status_port)
        base_sessions = state["front"]["sessions"]
        base_streams = int(state.get("streams", {}).get("active") or 0)
        workers = state.get("streams", {}).get("workers")
        print("avant test : %d session(s) front, %d flux actif(s), pool=%s"
              % (base_sessions, base_streams, workers))

        for i in range(args.hold):
            s = HeldFront(channel)
            streams.append(s)
            s.start()
            want = base_sessions + i + 1
            wait_sessions(status_port, want)
            print("flux %d/%d ouvert (sessions=%d)" % (i + 1, args.hold, want))

        code, elapsed, n = try_discovery(channel, args.timeout)
        print("temoin avec %d flux de test (%d au total) : %s en %.2f s"
              % (args.hold, base_streams + args.hold, code, elapsed))
        blocked = code in ("DEADLINE_EXCEEDED", "CANCELLED")

        victim = streams.pop()
        victim.close()
        want = base_sessions + args.hold - 1
        wait_sessions(status_port, want)
        print("un flux libere (sessions=%d)" % want)
        code2, elapsed2, n2 = try_discovery(channel, args.timeout)
        print("temoin apres liberation : %s en %.2f s (%r environnement(s))"
              % (code2, elapsed2, n2))
        freed = code2 == "ok"

        print()
        expect = args.expect
        total = base_streams + args.hold
        if expect == "auto":
            effective = workers if workers is not None else (
                args.workers if args.workers is not None else 8)
            expect = "blocked" if effective <= total else "free"
        print("VERDICT : pool sature=%s, requete liberee=%s (attendu=%s)"
              % (blocked, freed, expect))
        if expect == "blocked" and blocked and freed:
            print("  -> defaut reproduit : %d flux bloquent le pool." % total)
            if n is not None:
                print("  -> la requete bloquee avait pourtant abouti cote "
                      "serveur (%d environnement(s))" % n)
            verdict = 0
        elif expect == "free" and code == "ok" and code2 == "ok":
            print("  -> pool dimensionne : %d flux au total laissent encore de "
                  "la place, la requete temoin repond." % total)
            verdict = 0
        else:
            print("  -> resultat inattendu avec ce reglage.")
    finally:
        for s in streams:
            s.close()
        if channel is not None:
            channel.close()
        if proc is not None:
            proc.terminate()
            try:
                proc.wait(timeout=8)
            except subprocess.TimeoutExpired:
                proc.kill()
            time.sleep(0.3)
        if log_path:
            print("journal  :", log_path)
            if os.path.isfile(log_path):
                with open(log_path, "r", encoding="utf-8", errors="replace") as fh:
                    tail = fh.readlines()[-25:]
                for line in tail:
                    print("  " + line.rstrip())
    return verdict


if __name__ == "__main__":
    sys.exit(main())
