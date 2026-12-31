"""Lance le serveur d'émulation.

Usage :

    python run_server.py --host 127.0.0.1 --port 8765

Puis :

    curl http://127.0.0.1:8765/emu/battlepass
    curl http://127.0.0.1:8765/ISteamUser/CheckAppOwnership/v1?steamid=...
"""

from __future__ import annotations

import argparse
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from steam_emu.server import EmulatorState, serve  # noqa: E402


def main() -> int:
    parser = argparse.ArgumentParser(description="Émulateur Steam / Warpath")
    parser.add_argument("--host", default="127.0.0.1")
    parser.add_argument("--port", type=int, default=8765)
    parser.add_argument("--steam-id", type=int, default=76561198090297144)
    parser.add_argument("--name", default="Player")
    args = parser.parse_args()

    httpd, state = serve(args.host, args.port, EmulatorState(args.steam_id, args.name))
    print("steam_emu: http://%s:%d" % (args.host, args.port))
    print("  profil   : GET  /emu/profile")
    print("  battlepass: GET /emu/battlepass")
    print("  inventaire: GET  /emu/inventory")
    try:
        httpd.serve_forever()
    except KeyboardInterrupt:
        print("\nsteam_emu: arrêt")
    finally:
        httpd.server_close()
    return 0


if __name__ == "__main__":
    raise SystemExit(main())