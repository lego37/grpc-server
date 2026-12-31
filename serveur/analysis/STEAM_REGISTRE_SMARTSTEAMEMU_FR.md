# Identite Steam : le piege SmartSteamEmu et la reparation du registre

Date : 26/10/2026. Concerne le client retail
`E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces.exe` (build 37822).

## Symptome

Le jeu affichait une fausse identite Steam :

```
Steam Initialized!
  > [Steam Client Name]   = lego37
  > [Steam Client Id]     = 76561200028960933
```

alors que Steam etait connecte au vrai compte `ilego37` /
`76561198090297144`. Le panneau AMIS montrait Bob/Carol (relais) et le
login FrontEmu fonctionnait, mais `SteamLoginAsync` ne pouvait pas obtenir
de ticket Valve (`Failed to Get Authentication ticket from Steam!`).

## Cause

SmartSteamLoader ecrit dans le registre, a chaque lancement :

```
HKCU\Software\Valve\Steam\ActiveProcess
    SteamClientDll   = ...\SmartSteamEmu\SmartSteamEmu.dll
    SteamClientDll64 = ...\SmartSteamEmu\SmartSteamEmu64.dll
```

Ces deux valeurs sont lues par la **vraie** `steam_api64.dll` de Valve pour
choisir le backend Steam. Tant qu'elles pointent vers SmartSteamEmu, meme
`steam_api64_o.dll` (signee Valve, 298 384 octets) renvoie l'identite SSE.
Le probleme n'etait donc ni le proxy relais ni le compte Steam.

Preuve : un test Python qui charge `steam_api64_o.dll` dans un dossier
temporaire renvoyait `76561200028960933` / `lego37` avec les valeurs SSE,
puis `76561198090297144` / `ilego37` apres remise des chemins Valve.

## Correctif

Remettre les DLL de Steam et le PID du client Steam :

```powershell
$steam = Get-Process steam | Select-Object -First 1
$key = "HKCU:\Software\Valve\Steam\ActiveProcess"
Set-ItemProperty $key SteamClientDll   "C:\Program Files (x86)\Steam\steamclient.dll"
Set-ItemProperty $key SteamClientDll64 "C:\Program Files (x86)\Steam\steamclient64.dll"
New-ItemProperty $key pid $steam.Id -PropertyType DWord -Force
```

`ActiveUser` (account id 32 bits, ici `130031416`) est ecrit par Steam
lui-meme apres connexion ; ne pas y toucher.

Le lanceur `serveur/frontemu/lancer_battle_aces.ps1` fait cette verification
et cette reparation **avant chaque lancement**, avec sauvegarde :

```
%TEMP%\steam_activeprocess_backup_<horodatage>.txt
```

Ne plus jamais lancer `SmartSteamLoader_x64.exe` : il reecrit ces valeurs.
Un lancement direct de `Battle Aces.exe` ne les touche pas.

## Validation du 26/10 (apres correctif)

- `Steam Client Name = ilego37`, `Steam Client Id = 76561198090297144`.
- FrontEmu recoit `ticket=234 octets` pour `76561198090297144` (vrai ticket
  Valve, et non plus un ticket nul).
- Login, profil, deck, saison et panneau AMIS fonctionnent.
- Matchmaking 1v1 solo : file d'attente -> `matchmaking_game_found` ->
  `join_game` -> partie `RGame1v1` contre un bot FrontEmu
  (`Robot d'entrainement`, profil 6). Replay sauvegarde :
  `ilego37-vs-Robot d'entrainement-build-37822_2026.10.26-15.06.36.rep`.
- Replay relance par le lanceur unifie : `Starting replay smoke test`,
  `Load replay`, `Completed replay`, fermeture automatique du client.

## Ce qui ne marche pas (approches abandonnees)

- **SmartSteamLoader / SSE** : identite factice, pas de ticket Valve, et
  reecriture permanente du registre. Le chemin LAN/SSE n'est conserve que
  comme historique ; ne pas l'utiliser pour le client retail.
- **`steam_api64.dll.new`** (1 958 912 octets, non signe, type Goldberg /
  `steam_settings`) : renvoie `Noob` / `76561199081405965`. Ne pas installer.
- **`install.ps1` du relais** : installe le proxy et met a jour
  `SmartSteamEmu.ini`, mais ne repare pas le registre. Le lanceur unifie
  s'en charge ; ne pas relancer SmartSteamLoader apres.

## Fichiers utiles

| Fichier | Role |
| --- | --- |
| `serveur/frontemu/lancer_battle_aces.ps1` | lanceur unique (registre, FrontEmu, client, replay, stop) |
| `serveur/frontemu/lancer_battle_aces.bat` | raccourci Windows |
| `serveur/frontemu/replay_patch.mjs` | patch Frida du smoke test replay (inchange) |
| `Battle Aces_Data\Plugins\x86_64\steam_api64_o.dll` | vraie DLL Valve (ne pas remplacer) |
| `Battle Aces_Data\Plugins\x86_64\steam_api64.dll` | proxy relais (petit, non signe) |
| `%TEMP%\ba_retail.log` | journal du client lance par le lanceur |
