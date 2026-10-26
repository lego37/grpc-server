"""Joue un replay Battle Aces via le lanceur unifie.

Historique
---------
Ce script lancait autrefois `SmartSteamLoader_x64.exe` puis attachait Frida
pour forcer `RGameReplaySmokeTestState` (les options `-replayfiles` /
`-replaysmoketest` sont parses mais jamais appliquees par le client).

SmartSteamLoader est desormais **interdit** : il reecrit
`HKCU\\Software\\Valve\\Steam\\ActiveProcess\\SteamClientDll(64)` et detourne
l'API Steam, ce qui remplace le vrai compte par l'identite SmartSteamEmu
(`76561200028960933`, sans ticket Valve). Le lanceur unifie repare ce
registre, lance le client retail en direct avec le vrai Steam, puis applique
le meme patch Frida (`replay_patch.mjs`).

Le detail du patch (RVA, etat FSM) reste dans `replay_patch.mjs` et dans
`README_FR.md` (section Replays).

Usage :
    python replay_launch.py                 # dernier .rep de AutoSaveReplays
    python replay_launch.py chemin\\fichier.rep

Ce fichier ne fait plus que deleguer a `lancer_battle_aces.ps1 -Replay ...`.
"""
import os
import subprocess
import sys

ICI = os.path.dirname(os.path.abspath(__file__))
PS1 = os.path.join(ICI, "lancer_battle_aces.ps1")


def main():
    if not os.path.isfile(PS1):
        print("ERREUR: lanceur introuvable:", PS1)
        return 1
    replay = sys.argv[1] if len(sys.argv) > 1 else "dernier"
    command = [
        "powershell", "-NoProfile", "-ExecutionPolicy", "Bypass",
        "-File", PS1, "-Replay", replay,
    ]
    print("delegation :", " ".join(command))
    return subprocess.call(command)


if __name__ == "__main__":
    sys.exit(main())
