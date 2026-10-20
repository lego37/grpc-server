"""ports_probe.py - releve de TOUS les ports utilises par Battle Aces.

    python analysis/ports_probe.py              # un releve
    python analysis/ports_probe.py --watch 300  # echantillonne 300 s
    python analysis/ports_probe.py --watch 300 --every 2

But : repondre a "le jeu ecoute-t-il ou envoie-t-il sur d'autres ports ?"
pendant le menu, le chargement et la partie.

Sortie : affichage + analysis/ports_probe.log (horodate).
Chaque ligne indique protocole, sens (ECOUTE / SORTANT / UDP), adresse
locale -> distante, et l'etat TCP.

A lancer AVANT de demarrer le jeu (ou juste apres) : le script attend le
processus puis enchaine les releves.
"""
import argparse
import os
import subprocess
import sys
import time
from datetime import datetime

from paths import ANALYSIS

LOG = os.path.join(ANALYSIS, "ports_probe.log")
TARGETS = ("Battle Aces",)


def log(line):
    stamp = datetime.now().strftime("%H:%M:%S")
    text = "[%s] %s" % (stamp, line)
    print(text)
    with open(LOG, "a", encoding="utf-8") as f:
        f.write(text + "\n")


def game_pids():
    ps = ("Get-Process -Name 'Battle Aces' -ErrorAction SilentlyContinue | "
          "ForEach-Object { $_.Id }")
    out = subprocess.run(["powershell", "-NoProfile", "-Command", ps],
                         capture_output=True, text=True)
    pids = set()
    for line in out.stdout.split():
        line = line.strip()
        if line.isdigit():
            pids.add(int(line))
    return pids


def snapshot(pids):
    """[(proto, local, distant, etat)] pour les PID du jeu."""
    ps = ("$ids = @(%s); Get-NetTCPConnection -ErrorAction SilentlyContinue | "
          "Where-Object { $ids -contains $_.OwningProcess } | "
          "ForEach-Object { \"TCP`t$($_.LocalAddress):$($_.LocalPort)`t"
          "$($_.RemoteAddress):$($_.RemotePort)`t$($_.State)\" }; "
          "Get-NetUDPEndpoint -ErrorAction SilentlyContinue | "
          "Where-Object { $ids -contains $_.OwningProcess } | "
          "ForEach-Object { \"UDP`t$($_.LocalAddress):$($_.LocalPort)`t-`t-\" }"
          % ",".join(str(p) for p in pids))
    out = subprocess.run(["powershell", "-NoProfile", "-Command", ps],
                         capture_output=True, text=True)
    rows = []
    for line in out.stdout.splitlines():
        parts = line.strip().split("\t")
        if len(parts) == 4:
            rows.append(tuple(parts))
    return rows


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--watch", type=int, default=0,
                    help="duree totale d'echantillonnage (s), 0 = un seul releve")
    ap.add_argument("--every", type=float, default=3.0,
                    help="intervalle entre deux releves (s)")
    args = ap.parse_args()

    log("=== ports_probe : attente de Battle Aces ===")
    deadline = time.time() + 180
    pids = set()
    while time.time() < deadline and not pids:
        pids = game_pids()
        if not pids:
            time.sleep(1)
    if not pids:
        log("ECHEC: Battle Aces introuvable")
        return 1
    log("PID: %s" % ",".join(str(p) for p in sorted(pids)))

    seen = set()
    end = time.time() + args.watch
    while True:
        rows = snapshot(pids)
        current = set(rows)
        for proto, local, remote, state in sorted(current):
            if (proto, local, remote, state) in seen:
                continue
            seen.add((proto, local, remote, state))
            sens = ("ECOUTE" if state == "Listen" else
                    "SORTANT" if state.startswith("Estab") or state == "SynSent"
                    else "UDP" if proto == "UDP" else state)
            log("%-3s %-7s %-28s -> %-28s" % (proto, sens, local, remote))
        for proto, local, remote, state in sorted(seen - current):
            log("%-3s %-7s %-28s -> %-28s   (ferme)" % (proto, "FIN", local, remote))
            seen.discard((proto, local, remote, state))

        if args.watch <= 0 or time.time() >= end:
            break
        time.sleep(args.every)

    log("=== fin : %d endpoint(s) distinct(s) observes ===" % len(seen))
    return 0


if __name__ == "__main__":
    sys.exit(main())
