#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Tests des ameliorations de la copie FrontEmu.

Ne lance pas de serveur gRPC et ne touche pas au FrontEmu de travail : les
tests manipulent uniquement les fonctions de configuration, de journalisation
et de statut. Le test de port choisit un port libre ephemere.
"""
import contextlib
import io
import json
import os
import socket
import subprocess
import sys
import tempfile

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
sys.path.insert(0, os.path.join(HERE, "gen"))

import front_emu


def free_port():
    s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    try:
        s.bind(("127.0.0.1", 0))
        return s.getsockname()[1]
    finally:
        s.close()


def test_log_rotation():
    old = (front_emu.LOG_FILE, front_emu.LOG_MAX_BYTES,
           front_emu.LOG_BACKUPS, front_emu.LOG_MESSAGES)
    with tempfile.TemporaryDirectory() as d:
        front_emu.LOG_FILE = os.path.join(d, "front_emu.log")
        front_emu.LOG_MAX_BYTES = 200
        front_emu.LOG_BACKUPS = 2
        front_emu.LOG_MESSAGES = "summary"
        with contextlib.redirect_stdout(io.StringIO()):
            for i in range(40):
                front_emu.log("ligne de test %02d %s" % (i, "x" * 40))
        assert os.path.isfile(front_emu.LOG_FILE), "journal courant absent"
        assert os.path.isfile(front_emu.LOG_FILE + ".1"), "rotation .1 absente"
        assert os.path.getsize(front_emu.LOG_FILE) < 400, "rotation inefficace"
    (front_emu.LOG_FILE, front_emu.LOG_MAX_BYTES,
     front_emu.LOG_BACKUPS, front_emu.LOG_MESSAGES) = old


def test_desc_modes():
    old = front_emu.LOG_MESSAGES
    m = front_emu.mk("front_pb.FrontServerConsumer")
    m.profile_request.SetInParent()
    try:
        front_emu.LOG_MESSAGES = "none"
        assert front_emu.desc(m) == "<front_pb.FrontServerConsumer>"
        front_emu.LOG_MESSAGES = "summary"
        assert len(front_emu.desc(m)) <= 830
        front_emu.LOG_MESSAGES = "full"
        assert "profile_request" in front_emu.desc(m)
    finally:
        front_emu.LOG_MESSAGES = old


def test_preflight_port_busy():
    port = free_port()
    s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    s.bind(("127.0.0.1", port))
    s.listen(1)
    try:
        cfg = front_emu.Cfg()
        cfg.port = port
        errors, _ = front_emu.preflight(cfg, "127.0.0.1", port, 0, "127.0.0.1")
        assert any("indisponible" in e for e in errors), errors
    finally:
        s.close()


def test_status_snapshot():
    old_cfg, old_fronts, old_lobbies, old_game = (
        front_emu.CFG, front_emu.FRONTS, front_emu.LOBBIES, front_emu.GAME)
    try:
        cfg = front_emu.Cfg()
        cfg.port = 10149
        cfg.game_port = 10149
        front_emu.CFG = cfg
        front_emu.FRONTS = {}
        front_emu.LOBBIES = {}
        front_emu.GAME = None
        data = front_emu.status_snapshot()
        assert data["status"] == "ok"
        assert data["config"]["game_port"] == 10149
        assert data["front"]["sessions"] == 0
        assert data["streams"]["active"] == 0
        assert "peak" in data["streams"]
        assert "workers" in data["streams"]
    finally:
        (front_emu.CFG, front_emu.FRONTS,
         front_emu.LOBBIES, front_emu.GAME) = (
            old_cfg, old_fronts, old_lobbies, old_game)


def test_compteurs_flux():
    old = (front_emu.STREAMS_ACTIVE, front_emu.STREAMS_PEAK,
           front_emu.STREAM_WORKERS)
    try:
        front_emu.STREAMS_ACTIVE = 0
        front_emu.STREAMS_PEAK = 0
        front_emu.STREAM_WORKERS = 32
        front_emu.stream_open()
        front_emu.stream_open()
        assert front_emu.stream_state() == {
            "active": 2, "peak": 2, "workers": 32}
        front_emu.stream_close()
        assert front_emu.stream_state() == {
            "active": 1, "peak": 2, "workers": 32}
    finally:
        (front_emu.STREAMS_ACTIVE, front_emu.STREAMS_PEAK,
         front_emu.STREAM_WORKERS) = old


def test_game_port_suit_le_port():
    port = free_port()
    proc = subprocess.run(
        [sys.executable, "front_emu.py", "--port", str(port), "--check"],
        cwd=HERE, capture_output=True, text=True, timeout=60)
    assert proc.returncode == 0, proc.stderr
    data = json.loads(proc.stdout)
    assert data["config"]["game_port"] == port, data
    assert data["config"]["workers"] == 32, data


def main():
    tests = [
        test_log_rotation,
        test_desc_modes,
        test_preflight_port_busy,
        test_status_snapshot,
        test_compteurs_flux,
        test_game_port_suit_le_port,
    ]
    failed = 0
    for test in tests:
        try:
            test()
            print("[OK ] %s" % test.__name__)
        except Exception as e:
            failed += 1
            print("[KO ] %s : %s" % (test.__name__, e))
    print("\n%d/%d tests OK" % (len(tests) - failed, len(tests)))
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
