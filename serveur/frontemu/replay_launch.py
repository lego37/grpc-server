"""Lance un replay Battle Aces (build 37822) en mode "smoke test replay".

Pourquoi ce detour ?
--------------------
Les variables de ligne de commande (-replayfiles, -replaysmoketest, ...) sont
bien PARSEES par RGameConfigCommandLineLoader (on voit "Command Line Args: ..."
dans Player.log) mais elles ne sont JAMAIS appliquees : sa methode
ReadVariables() est vide (RVA 0x6af170, stub partage) et seul -frontoverride
a un alias code en dur dans ParseAliases (0x1837957A0). Verifie en lancant le
jeu avec -replayfiles <chemin absolu valide> : aucune ligne "Load replay".

Le jeu possede en revanche deux etats dedies, choisis dans
RGameSingleton+RGameInitialState.Update (0x183DEC5A0) :

    ReplayFiles (Variable +0x280) non vide  -> etat [FSM+0x308] (RGameReplayFileState)
    ReplaySmokeTest (Variable +0x298)       -> etat [FSM+0x310] (RGameReplaySmokeTestState)
    autre bool (Variable +0x2a0)            -> etat [FSM+0x318]
    sinon                                   -> etat [FSM+0x2f8] (menu normal)

RGameReplaySmokeTestState fait :
    Directory.GetFiles(Path.Combine(Application.streamingAssetsPath,
                                    "SmokeTestReplay"), "*.rep")
    -> Replay.LoadFromStream + set_PlaybackSpeed(1.0) + Play + Seek
    -> "Completed replay: ..." puis Application.Quit(2)

On force donc la branche "ReplaySmokeTest" en patchant 6 octets dans
RGameInitialState.Update (voir replay_patch.mjs), et on depose le .rep dans
<StreamingAssets>\\SmokeTestReplay\\.

Prerequis : FrontEmu doit tourner (le bloc replay n'est atteint qu'apres
login_response ; sans serveur front, Update sort avant).

Usage :
    python replay_launch.py                 # dernier .rep de AutoSaveReplays
    python replay_launch.py chemin\\fichier.rep
"""
import os
import re
import shutil
import subprocess
import sys
import time

GAME = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free"
SSE = os.path.join(GAME, "SmartSteamEmu")
LOADER = os.path.join(SSE, "SmartSteamLoader_x64.exe")
INI = os.path.join(SSE, "SmartSteamEmu.ini")
AUTOSAVE = os.path.join(
    os.environ.get("USERPROFILE", r"C:\Users\lego37"),
    r"AppData\LocalLow\Uncapped Games\Battle Aces\AutoSaveReplays")
SMOKE = os.path.join(GAME, r"Battle Aces_Data\StreamingAssets\SmokeTestReplay")
FRIDA_DIR = r"C:\Users\lego37\AppData\Local\Temp\opencode\frida-install"
PATCH_JS = os.path.join(FRIDA_DIR, "replay_patch.mjs")


def die(msg):
    print("ERREUR:", msg)
    sys.exit(1)


def game_running():
    out = subprocess.run(
        ["powershell", "-NoProfile", "-Command",
         "(Get-Process -Name 'Battle Aces' -ErrorAction SilentlyContinue | Measure-Object).Count"],
        capture_output=True, text=True)
    try:
        return int(out.stdout.strip() or "0") > 0
    except ValueError:
        return False


def pick_rep(argv):
    if len(argv) > 1:
        rep = os.path.abspath(argv[1])
        if not os.path.isfile(rep):
            die("fichier introuvable: %s" % rep)
        return rep
    if not os.path.isdir(AUTOSAVE):
        die("dossier AutoSaveReplays introuvable: %s" % AUTOSAVE)
    reps = [os.path.join(AUTOSAVE, f) for f in os.listdir(AUTOSAVE) if f.lower().endswith(".rep")]
    if not reps:
        die("aucun .rep dans %s" % AUTOSAVE)
    reps.sort(key=os.path.getmtime)
    return reps[-1]


def fix_ini():
    """Remet Target/StartIn sur le dossier courant (l'ini peut pointer vers D:)."""
    if not os.path.isfile(INI):
        die("SmartSteamEmu.ini introuvable: %s" % INI)
    with open(INI, "r", encoding="utf-8-sig") as f:
        txt = f.read()
    # lambda obligatoire : un remplacement "str" interprete les \B de "Battle Aces"
    txt = re.sub(r"(?m)^Target = .*$",
                 lambda m: "Target = " + os.path.join(GAME, "Battle Aces.exe"), txt)
    txt = re.sub(r"(?m)^StartIn = .*$",
                 lambda m: "StartIn = " + GAME + "\\", txt)
    txt = re.sub(r"(?m)^SteamClientPath = .*$",
                 lambda m: "SteamClientPath = " + os.path.join(SSE, "SmartSteamEmu.dll"), txt)
    txt = re.sub(r"(?m)^SteamClientPath64 = .*$",
                 lambda m: "SteamClientPath64 = " + os.path.join(SSE, "SmartSteamEmu64.dll"), txt)
    with open(INI, "w", encoding="utf-8", newline="\r\n") as f:
        f.write(txt)


def main():
    if game_running():
        die("Battle Aces tourne deja : ferme-le (le patch doit etre pose au demarrage).")

    rep = pick_rep(sys.argv)
    print("replay     :", rep)

    os.makedirs(SMOKE, exist_ok=True)
    for f in os.listdir(SMOKE):
        if f.lower().endswith(".rep"):
            os.remove(os.path.join(SMOKE, f))
    dest = os.path.join(SMOKE, os.path.basename(rep))
    shutil.copy2(rep, dest)
    print("copie vers :", dest)

    fix_ini()
    print("lancement  :", LOADER)
    subprocess.Popen([LOADER], cwd=SSE)

    time.sleep(2)
    print("patch frida:", PATCH_JS)
    r = subprocess.run(["node", PATCH_JS], cwd=FRIDA_DIR)
    if r.returncode != 0:
        die("le patch Frida a echoue (voir replay_patch.log)")
    print()
    print("OK - le replay demarre des que le login FrontEmu est termine.")
    print("Le jeu se ferme tout seul a la fin du replay (Application.Quit).")


if __name__ == "__main__":
    main()
