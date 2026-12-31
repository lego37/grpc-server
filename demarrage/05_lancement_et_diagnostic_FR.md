# 05 — Lancement et diagnostic

Dernière mise à jour : 28/10/2026.

Cette fiche donne les commandes qui ont réellement fonctionné le 28/10/2026,
puis une méthode de diagnostic rapide. Les chemins sont ceux de la machine de
test.

## 1. Prérequis

Avant de lancer le client :

1. **Steam réel** est démarré et connecté (`ilego37`).
2. Le registre Steam pointe vers les DLL Valve, pas vers SmartSteamEmu.
3. Le relais `steam_api64.dll` est installé dans le dossier du jeu, avec
   `steam_api64_o.dll` à côté.
4. FrontEmu écoute sur `127.0.0.1:10148`.
5. Aucun client retail n'est déjà lancé.
6. Le dossier de preuves du jour existe.

### Contrôle du registre Steam

```powershell
$k = 'HKCU:\Software\Valve\Steam\ActiveProcess'
Get-ItemProperty $k |
    Select-Object SteamClientDll, SteamClientDll64, ActiveUser, pid
```

Attendu :

```text
SteamClientDll   : C:\Program Files (x86)\Steam\steamclient.dll
SteamClientDll64 : C:\Program Files (x86)\Steam\steamclient64.dll
```

Si les chemins contiennent `SmartSteamEmu`, ne pas lancer : réparer d'abord
(voir [`04_pannes_et_pieges_FR.md`](04_pannes_et_pieges_FR.md)).

### Contrôle de Steam et du front

```powershell
Get-Process steam -ErrorAction SilentlyContinue |
    Select-Object Id, StartTime, Path

Get-NetTCPConnection -LocalPort 10148 -State Listen -ErrorAction SilentlyContinue |
    Select-Object LocalAddress, LocalPort, OwningProcess

Get-CimInstance Win32_Process -Filter "ProcessId=51028" |
    Select-Object ProcessId, CommandLine, ExecutablePath
```

## 2. Lancement recommandé

### 2.1 Lanceur unifié

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu'
.\lancer_battle_aces.bat
```

Ou directement en PowerShell :

```powershell
.\lancer_battle_aces.ps1
```

Le lanceur :

- vérifie et répare le registre Steam si nécessaire ;
- vérifie le relais ;
- réutilise FrontEmu s'il écoute déjà sur `10148` ;
- lance `Battle Aces.exe` en direct avec `-frontoverride` et `-logFile` ;
- affiche le PID et les chemins des journaux.

Options utiles :

| Option | Effet |
| --- | --- |
| `-ServeurSeul` | démarre FrontEmu seulement |
| `-Replay dernier` | choisit le dernier replay AutoSaveReplays |
| `-Replay "C:\...\mon.rep"` | impose un replay témoin |
| `-Stop` | ferme le client (et FrontEmu si le lanceur l'a démarré) |
| `-Force` | ferme un client déjà lancé |
| `-Port 10148` | change le port du front |
| `-FeatureFlags 15` | force les drapeaux de compte |
| `-LogFile <chemin>` | journal client sans espaces |

### 2.2 Lancement manuel

Pour un test contrôlé, lancer le client directement :

```powershell
$exe = 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces.exe'
$log = Join-Path $env:TEMP 'ba_retail.log'
if (Test-Path $log) { Remove-Item $log -Force }

$p = Start-Process -FilePath $exe `
    -ArgumentList @('-frontoverride', '127.0.0.1:10148', '-logFile', $log) `
    -WorkingDirectory (Split-Path $exe -Parent) `
    -PassThru

$p | Select-Object Id, StartTime, Responding
```

Ne pas oublier `-frontoverride` : sans lui, le client peut utiliser un autre
environnement de `gameconfig-client.toml`.

### 2.3 Capturer le journal horodaté

**À exécuter avant l'étape 2.2**, pour que le watcher soit déjà en attente
quand le client crée le journal.

Le journal Unity n'a pas d'heures. Pour obtenir une chronologie :

```powershell
$watcher = 'E:\Battle Aces (Beta)\work\demarrage\outils\watch_log.ps1'
$src = Join-Path $env:TEMP 'ba_retail.log'
$cap = 'E:\Battle Aces (Beta)\work\demarrage\preuves\2026-10-28\demarrage_retail.log'

# Supprimer l'ancien journal : sinon le watcher le lit jusqu'au bout et
# reste positionne a l'ancienne fin quand Unity le reecrit.
if (Test-Path $src) { Remove-Item $src -Force }

$argLine = '-NoProfile -ExecutionPolicy Bypass -File "{0}" -Path "{1}" -Out "{2}" -TimeoutSec 240' -f $watcher, $src, $cap
Start-Process -FilePath 'powershell.exe' -ArgumentList $argLine -WindowStyle Hidden
```

Les guillemets autour des chemins sont nécessaires : `Start-Process
-ArgumentList` ne les ajoute pas, et les chemins contiennent des espaces.
Démarrer le watcher **avant** le client : il attend la création du fichier.
Supprimer l'ancien journal est indispensable : sinon le watcher se place à
l'ancienne fin de fichier et rate le nouveau lancement.

## 3. Vérifier l'arrivée au menu

### 3.1 Preuve côté client

```powershell
$log = Join-Path $env:TEMP 'ba_retail.log'
Select-String -Path $log -Pattern `
    'FinalizeLoginResponse Login successful|Front API Version match|Build Version match|Game server of major'
```

Attendu :

```text
[Front] FinalizeLoginResponse Login successful!
Front API Version match successful. Server API = { "major": 1 } | Client API = 40
Build Version match successful. Server Build Allow List = [ ] | Client Build = 37822
[Front] Game server of major API 32 matched with client.
```

### 3.2 Preuve côté relais Steam

```powershell
$relay = 'E:\Battle Aces (Beta)\relay\state\steam_api64_relay.log'
Select-String -Path $relay -Pattern 'AtMainMenu' |
    Select-Object -Last 1
```

Attendu :

```text
2026-10-28 19:46:41.559 [info] SetRichPresence("game_status", "AtMainMenu")
```

C'est la preuve la plus fiable : elle vient du client et elle est horodatée.

### 3.3 Preuve visuelle

```powershell
& 'E:\Battle Aces (Beta)\work\demarrage\outils\capture_ecran.ps1' `
    -Out 'E:\Battle Aces (Beta)\work\demarrage\preuves\2026-10-28\accueil.png'
```

La capture couvre tout l'écran virtuel. Vérifier visuellement la présence du
menu et du nom `ilego37`.

## 4. Arrêter proprement

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu'
.\lancer_battle_aces.bat -Stop
```

Le lanceur ferme le client retail. Il ne ferme **pas** Steam et ne ferme pas
FrontEmu s'il ne l'a pas démarré lui-même.

Pour un client lancé manuellement :

```powershell
$p = Get-Process -Name 'Battle Aces' -ErrorAction SilentlyContinue
if ($p) {
    $p.CloseMainWindow() | Out-Null
    $p.WaitForExit(15000)
}
```

Éviter `Stop-Process -Force` sauf nécessité : le client peut laisser une
connexion front ouverte et un journal incomplet.

## 5. Lancer la copie FrontEmu (test isolé)

La copie ne touche pas l'original. Utiliser un autre port, par exemple
`10151` (front) et `10152` (statut HTTP).

### 5.1 Vérification avant démarrage

```powershell
$py = 'C:\Users\lego37\AppData\Local\Programs\Python\Python311\python.exe'
$dir = 'E:\Battle Aces (Beta)\work\serveur\frontemu_correction_test'

& $py "$dir\front_emu.py" --port 10151 --check
```

Le rapport JSON doit avoir `"ok": true`.

### 5.2 Démarrage

```powershell
$emuArgs = @(
    'front_emu.py',
    '--port', '10151',
    '--bind', '127.0.0.1',
    '--game-address', '127.0.0.1',
    '--game-port', '10151',
    '--feature-flags', '15',
    '--status-port', '10152',
    '--log-messages', 'summary',
    '--log-max-mb', '5'
)

$p = Start-Process -FilePath $py -ArgumentList $emuArgs `
    -WorkingDirectory $dir -WindowStyle Hidden `
    -RedirectStandardOutput "$dir\stdout_copie.log" `
    -RedirectStandardError "$dir\stderr_copie.log" `
    -PassThru

$p | Select-Object Id, StartTime
```

### 5.3 Contrôle HTTP

```powershell
Invoke-RestMethod 'http://127.0.0.1:10152/healthz' |
    ConvertTo-Json -Compress

Invoke-RestMethod 'http://127.0.0.1:10152/status' |
    ConvertTo-Json -Depth 6
```

`/healthz` répond `{"status":"ok","uptime_s":...}`. `/status` donne les
sessions front, les salons, l'état de partie et la configuration.

### 5.4 Client sur la copie

```powershell
$exe = 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces.exe'
$log = Join-Path $env:TEMP 'ba_retail_copie.log'
if (Test-Path $log) { Remove-Item $log -Force }
Start-Process -FilePath $exe `
    -ArgumentList @('-frontoverride', '127.0.0.1:10151', '-logFile', $log) `
    -WorkingDirectory (Split-Path $exe -Parent)
```

Le menu doit apparaître comme avec l'original. Vérifier ensuite
`Invoke-RestMethod http://127.0.0.1:10152/status` : une session front doit
être visible.

### 5.5 Arrêt

Si la copie tourne dans une console :

```text
Ctrl+C
```

Le handler de signal arrête gRPC et le serveur HTTP. Si elle a été lancée avec
`Start-Process` en fenêtre cachée, récupérer le PID puis :

```powershell
Get-CimInstance Win32_Process -Filter "ProcessId=<PID>" |
    Select-Object ProcessId, CommandLine
Stop-Process -Id <PID>
```

Le chemin d'arrêt par signal existe dans le code, mais le test live du 28/10 a
utilisé `Stop-Process` ; le prochain test devrait exercer `Ctrl+C` pour valider
la sortie propre en conditions réelles.

## 6. Diagnostic rapide

| Symptôme | À vérifier | Action |
| --- | --- | --- |
| Aucun processus après le lancement | sortie du lanceur, `Battle Aces.exe` existe | relancer avec `-Force`, lire l'erreur |
| Le processus meurt en quelques secondes | `Player.log`, `ba_retail.log` | chercher `SteamAPI_Init`, DLL manquante |
| Bloqué sur `Connecting` | `Get-NetTCPConnection 10148`, `-frontoverride` | démarrer FrontEmu, corriger le port |
| `SteamAPI_Init` faux | registre, `steam_api64_o.dll`, relais | réparer le registre, réinstaller le relais |
| Identité `lego37` | chemins SSE dans le registre | remettre les DLL Valve |
| Login refusé | `front_emu.log` : `steam_login_request` présent ? | vérifier `login_response` non vide |
| Menu absent malgré login | `get_game_versions` / `major=32` | corriger la réponse de version |
| `10148` occupé | PID propriétaire | ne pas tuer sans identifier ; utiliser un autre port |
| `10149` occupé | ancien mock | utiliser `10151`/`10152` |
| Watcher sans sortie | fichier source créé ? chemin correct ? | tester avec un fichier temporaire |
| Capture noire | session verrouillée / écran éteint | relancer la capture après déverrouillage |

## 7. Carte des ports

| Port | Usage |
| ---: | --- |
| `10148` | FrontEmu original (serveur de travail) |
| `10149` | ancien mock / relay de test, à éviter |
| `10151` | copie FrontEmu (front) |
| `10152` | copie FrontEmu (statut HTTP) |
| `480` | App ID Steam forcé par le relais — ce n'est pas un port |

## 8. Ordre recommandé pour une campagne de test

1. Vérifier le registre Steam et le relais.
2. Vérifier que FrontEmu original écoute (ou démarrer la copie sur un port
   libre).
3. Démarrer `watch_log.ps1` si l'on veut la chronologie.
4. Lancer le client avec `-frontoverride` et `-logFile`.
5. Attendre `AtMainMenu` dans le journal du relais.
6. Prendre une capture.
7. Vérifier `Player.log` (login, versions).
8. Arrêter le client proprement.
9. Copier les journaux et la capture dans `preuves/AAAA-MM-JJ/`.

## 9. Ce qu'il ne faut pas faire

- Lancer `serveur/analysis/launch_test.ps1` : il utilise SmartSteamLoader.
- Lancer `SmartSteamLoader_x64.exe` : il détourne le registre Steam.
- Modifier `serveur/frontemu/front_emu.py` pendant les tests : utiliser la
  copie.
- Tuer Steam, FrontEmu ou un client Unity 6 sans vérifier son rôle.
- Réutiliser un `Player.log` d'un autre lancement : il est écrasé.
- Copier un ticket Steam dans un document ou un ticket de bug.
