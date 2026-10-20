#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Test live : demarre le FrontEmu sur un port local et joue un vrai handshake
gRPC bidi-streaming avec le client genere (meme chemin /front_pb.FrontService/FrontConnection)."""
import os, sys, threading, time, queue

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
sys.path.insert(0, os.path.join(HERE, "gen"))

import grpc
from google.protobuf import text_format
import front_emu
import front_pb_pb2_grpc as front_grpc
import discovery_server_pb_pb2_grpc as disc_grpc

PORT = 15999
front_emu.CFG = front_emu.Cfg()
front_emu.CFG.port = PORT

server, bound = front_emu.build_server("127.0.0.1", PORT)
assert bound, "port %d indisponible" % PORT
server.start()
print("serveur de test sur 127.0.0.1:%d" % bound)

chan = grpc.insecure_channel("127.0.0.1:%d" % PORT)
grpc.channel_ready_future(chan).result(timeout=5)

# ---- file d'envoi consommee par gRPC dans son propre thread ----
to_send = queue.Queue()


def request_iter():
    while True:
        m = to_send.get()
        if m is None:
            return
        print(">>> envoi :", text_format.MessageToString(m, as_one_line=True))
        yield m


stub = front_grpc.FrontServiceStub(chan)


def build(what):
    m = front_emu.mk("front_pb.FrontServerConsumer")
    m.message_context.id = 1
    getattr(m, what).SetInParent()
    return m


resps = stub.FrontConnection(request_iter())
try:
    for what in ["check_client_version", "get_filtered_environments", "steam_login_request"]:
        if what == "steam_login_request":
            m = build(what)
            m.steam_login_request.dev_login_data.delete_account_before_login = False
        else:
            m = build(what)
        to_send.put(m)
        # deux reponses attendues pour le login (login_response + debug_info_update)
        n = 2 if what == "steam_login_request" else 1
        for _ in range(n):
            r = next(resps)
            print("<<< recu  :", text_format.MessageToString(r, as_one_line=True))
    to_send.put(None)
finally:
    to_send.put(None)
    chan.close()
    server.stop(0)
print("\nTEST LIVE OK : le flux bidi-streaming fonctionne de bout en bout.")
