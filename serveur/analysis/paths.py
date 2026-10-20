"""paths.py - chemins partages (aucun chemin absolu vers le depot).

    from paths import ROOT, FRONTEMU, ANALYSIS, GAME, LOCALLOW

Le depot est localise a partir de ce fichier : il peut donc etre clone ou
deplace n'importe ou (E:\\..., D:\\..., autre machine) sans rien reconfigurer.

Seuls les chemins EXTERIEURS au depot restent absolus, et ils sont tous
surchargeables par variable d'environnement :

    BA_GAME      dossier d'installation du jeu
                 (defaut : E:\\Battle Aces (Beta)\\Battle Aces (Beta) - free)
    BA_LOCALLOW  dossier LocalLow du jeu (logs, replays auto)
                 (defaut : %USERPROFILE%\\AppData\\LocalLow\\Uncapped Games\\Battle Aces)
    BA_FRIDA_HOME dossier de l'installation frida-node
                 (defaut : %TEMP%\\opencode\\frida-install)
"""
import os

ANALYSIS = os.path.dirname(os.path.abspath(__file__))          # ...\serveur\analysis
ROOT = os.path.dirname(ANALYSIS)                               # ...\serveur
FRONTEMU = os.path.join(ROOT, "frontemu")

GAME_ROOT = os.environ.get("BA_GAME_ROOT", r"E:\Battle Aces (Beta)")
GAME = os.environ.get(
    "BA_GAME", os.path.join(GAME_ROOT, "Battle Aces (Beta) - free"))

SSE = os.path.join(GAME, "SmartSteamEmu")
LOADER = os.path.join(SSE, "SmartSteamLoader_x64.exe")
SSE_INI = os.path.join(SSE, "SmartSteamEmu.ini")
GAME_INI = os.path.join(GAME, "gameconfig-client.toml")

LOCALLOW = os.environ.get(
    "BA_LOCALLOW",
    os.path.join(os.environ.get("USERPROFILE", r"C:\Users\lego37"),
                 r"AppData\LocalLow\Uncapped Games\Battle Aces"))
PLAYER_LOG = os.path.join(LOCALLOW, "Player.log")
AUTOSAVE = os.path.join(LOCALLOW, "AutoSaveReplays")

FRIDA_HOME = os.environ.get(
    "BA_FRIDA_HOME",
    os.path.join(os.environ.get("TEMP", r"C:\Users\lego37\AppData\Local\Temp"),
                 "opencode", "frida-install"))

REPLAYS = os.path.join(FRONTEMU, "replays")
RESULTS = os.path.join(FRONTEMU, "resultats")
NAMES_INDEX = os.path.join(ANALYSIS, "names_index.tsv")


def rel(*parts):
    """Chemin relatif a la racine du depot."""
    return os.path.join(ROOT, *parts)


def check():
    """Affiche l'etat des chemins (utile apres un deplacement)."""
    for name in ("ROOT", "FRONTEMU", "ANALYSIS", "GAME", "SSE", "LOADER",
                 "GAME_INI", "LOCALLOW", "PLAYER_LOG", "AUTOSAVE",
                 "FRIDA_HOME", "NAMES_INDEX"):
        p = globals()[name]
        print("%-12s %-4s %s" % (name, "OK" if os.path.exists(p) else "--", p))


if __name__ == "__main__":
    check()
