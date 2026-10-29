# 04 — Pannes, faux diagnostics et approches abandonnées

Dernière mise à jour : 28/10/2026.

Cette fiche garde la trace de ce qui **n'a pas fonctionné**, pour éviter de
refaire les mêmes essais. Elle distingue les erreurs réelles des lignes de
journal qui font peur mais sont bénignes.

## 1. Tableau de diagnostic rapide

| Symptôme | Cause probable | Correctif | Statut |
| --- | --- | --- | --- |
| Identité `lego37` / `76561200028960933` au lieu de `ilego37` | registre Steam détourné par SmartSteamEmu | remettre les DLL Valve dans `HKCU\Software\Valve\Steam\ActiveProcess` | corrigé |
| `SteamAPI_Init` échoue | DLL Steam remplacée ou App ID non forcé | relancer le relais, vérifier `steam_api64_o.dll` | corrigé |
| Le client ignore le port modifié dans `gameconfig-client.toml` | `-frontoverride` prioritaire | passer le bon port dans `-frontoverride` | connu |
| Le client envoie quand même un ticket malgré `bypass_steam_auth=true` | le build continue l'authentification Steam | ne pas compter sur ce flag | connu |
| `FinalizeLoginResponse delayed due to not meeting criteria` | attente interne avant le profil | attendre la ligne `Login successful!` | bénin |
| `The referenced script (Unknown) ... missing` | placeholders UI du build | ignorer | bénin |
| Impossible d'écouter sur `10149` | ancien mock déjà en écoute | utiliser `10151`/`10152` | contourné |
| La copie FrontEmu s'arrête aussitôt | boucle `wait_for_termination(timeout=...)` mal utilisée | `stop.wait(0.5)` | corrigé |
| `smoke_lan.py --externe` plante sur `fe.CFG` | le client de test n'a pas le `CFG` du serveur distant | ignorer l'inspection GameData en mode externe | corrigé dans la copie |
| `watch_log.ps1` ne démarre pas | syntaxe `New-Object` multi-ligne invalide | `[System.IO.FileStream]::new(...)` | corrigé |
| `front_emu.log` grossit sans limite | pas de rotation dans l'original | copie avec `--log-max-mb` / `--log-keep` | copie |
| `Player.log` est écrasé à chaque essai | Unity écrit toujours le même fichier | `-logFile <chemin>` | connu |
| Deux lignes `19:46` incompatibles dans `front_emu.log` | le journal n'a pas de date | corréler avec le relais et le numéro de session | connu |

## 2. SmartSteamLoader / SmartSteamEmu — abandonné

C'est l'approche qui a causé le plus de faux diagnostics.

### Ce qui se passait

SmartSteamLoader écrivait dans le registre :

```text
HKCU\Software\Valve\Steam\ActiveProcess
    SteamClientDll   = ...\SmartSteamEmu.dll
    SteamClientDll64 = ...\SmartSteamEmu64.dll
```

Ce réglage est **global** : il détourne l'API Steam pour tous les processus,
y compris la DLL Valve `steam_api64_o.dll` que le jeu charge derrière le proxy.
Résultat :

- le jeu recevait l'identité factice `76561200028960933` / `lego37` ;
- aucun ticket Steam réel n'était disponible ;
- les fonctions amis / présence / rich presence ne correspondaient pas au
  compte réel.

### Pourquoi c'était trompeur

Le jeu démarrait quand même, et certains tests passaient. On pouvait croire que
le serveur était en cause alors que c'était l'identité Steam qui était fausse.

### Correctif

- remettre `SteamClientDll` et `SteamClientDll64` vers les DLL Valve ;
- ne plus lancer `SmartSteamLoader_x64.exe` ;
- lancer `Battle Aces.exe` directement ;
- vérifier dans `Player.log` :

```text
[Steam Client Name] = ilego37
[Steam Client Id]   = 76561198090297144
```

Le lanceur `lancer_battle_aces.ps1` fait cette vérification avant chaque
lancement et sauvegarde l'ancienne valeur dans
`%TEMP%\steam_activeprocess_backup_<horodatage>.txt`.

### Ce qu'il reste

`config.xml`, `SmartSteamEmu\SmartSteamEmu.ini` et les DLL SSE peuvent encore
être présents. Ils ne sont **pas utilisés** par le lancement validé. Ne pas les
prendre comme preuve de configuration.

## 3. CreamAPI — restes inactifs

Le dossier `Battle Aces_Data\Plugins\x86_64` contient :

- `cream_api.ini` (`appid 480`, `orgapi steam_api_o.dll`,
  `orgapi64 steam_api64_o.dll`) ;
- `cream_api.log`.

Le journal date du **03/11/2025** et pointe vers un ancien chemin
`D:/Battle Aces (Beta) - free`. Il ne correspond pas à l'installation actuelle
et ne prouve rien sur le lancement du 28/10/2026.

Le lancement validé utilise le relais `steam_api64.dll` + la DLL Valve
`steam_api64_o.dll`, pas CreamAPI.

## 4. `launch_test.ps1` — déprécié

`serveur/analysis/launch_test.ps1` est l'ancien lanceur de test :

- il tue `Battle Aces` et `SmartSteamLoader_x64` sans distinguer les processus ;
- il écrit `CommandLine` dans `SmartSteamEmu.ini` ;
- il lance le loader SSE, donc retombe dans le problème d'identité ;
- il efface `Player.log`.

Il est conservé pour l'historique, mais **ne doit plus être utilisé** pour le
build retail. Le lanceur actuel est
`serveur/frontemu/lancer_battle_aces.ps1` (ou son `.bat`).

## 5. `gameconfig-client.toml` — le port n'est pas la vérité

Le fichier contient plusieurs environnements et **deux** `default = true`
(`local-namespace-none` et `minikube-vip`). Modifier le port du premier
environnement ne change pas le front utilisé si la ligne de commande contient
`-frontoverride`.

La ligne du journal :

```text
default port [10148] loaded from server config.toml
```

parle du fichier de configuration **du serveur**, pas de
`gameconfig-client.toml`. C'est une source de confusion classique.

Règle : le front réellement contacté est celui de `-frontoverride`. Le fichier
sert de valeur par défaut quand aucune surcharge n'est fournie.

## 6. `bypass_steam_auth = true` — pas ce qu'on croit

`frontconfig-client.toml` contient :

```toml
[client]
skip_version_check = true
bypass_steam_auth = true
dev_mode = true
```

Pourtant, le 28/10 :

- le client a envoyé un `steam_login_request` avec un ticket de **234 octets** ;
- le client a validé les versions (`Front API Version match successful`,
  `Build Version match successful`).

Conclusion : dans ce build, ces options ne suppriment ni le ticket ni la
vérification de version. Il faut les traiter comme des indices de
configuration, pas comme des garanties. Le serveur ne doit pas supposer que le
ticket est absent.

## 7. `FinalizeLoginResponse delayed` — bénin

La ligne apparaît une fois :

```text
[Front] FinalizeLoginResponse delayed due to not meeting criteria
```

puis, juste après :

```text
[Front] FinalizeLoginResponse Login successful!
```

C'est une attente interne du client (services de compte / profil pas encore
prêts), pas une erreur du serveur. Elle ne doit pas déclencher un redémarrage
du front.

## 8. `The referenced script (Unknown) ... missing` — bénin

Le build affiche plusieurs fois :

```text
The referenced script (Unknown) on this Behaviour is missing!
The referenced script on this Behaviour (Game Object '<null>') is missing!
```

Ce sont des références de scripts absentes dans les scènes / prefabs du build.
Elles existent aussi sur un démarrage réussi et ne bloquent pas le menu.

## 9. Port `10149` — ancien mock

Le 28/10, `10149` était déjà occupé par :

```text
PID 30056 : python -m relay --config ...\relay_mock.toml serve
PID 39104 : python ...\run_mock_keep.py 47625
```

La copie FrontEmu a donc été lancée directement sur `10151` (front) et `10152`
(statut HTTP). Aucun message d'erreur de la copie n'a été conservé pour la
tentative sur `10149` : le seul fait établi est que le port était déjà occupé.

Ne pas tuer ces anciens processus sans avoir lu leur ligne de commande : ils
peuvent servir à d'autres tests.

## 10. Copie FrontEmu qui s'arrête immédiatement — corrigé

Première version de la copie :

```python
server.start()
server.wait_for_termination(timeout=0.5)
```

`wait_for_termination(timeout=...)` renvoie `False` au bout du délai si le
serveur n'est pas terminé ; le code appelait donc `server.stop(5)` presque
aussitôt. Le journal montrait :

```text
FrontEmu ecoute sur 127.0.0.1:10151 ...
arret du serveur...
serveur arrete
```

Correctif :

```python
stop = threading.Event()
...
while not stop.wait(0.5):
    pass
```

Le serveur reste en écoute jusqu'au signal ou à `Ctrl+C`.

## 11. `smoke_lan.py --externe` — corrigé dans la copie

En mode `--externe`, le script de test tourne dans **son** processus : il ne
partage pas le `CFG` du serveur lancé ailleurs. L'ancien code faisait :

```python
gd = fe.CFG.game_data
```

et levait `AttributeError: 'NoneType' object has no attribute 'game_data'`.

Correctif dans la copie : en mode externe, les étapes 1 à 4 (connexion, salon,
identités, `create_game_response`) sont vérifiées, et l'inspection locale du
GameData est explicitement ignorée. Le test passe sur `10151`.

L'original n'a pas été modifié : le correctif est dans
`serveur/frontemu_correction_test/smoke_lan.py`.

## 12. `watch_log.ps1` — première version invalide

La première version utilisait :

```powershell
$stream = New-Object System.IO.FileStream(
    $Path,
    [System.IO.FileMode]::Open,
    ...
)
```

Cette syntaxe multi-ligne n'est pas acceptée par PowerShell 5.1 et le script
n'a produit aucune capture. La version corrigée utilise :

```powershell
$stream = [System.IO.FileStream]::new(
    $Path,
    [System.IO.FileMode]::Open,
    [System.IO.FileAccess]::Read,
    [System.IO.FileShare]::ReadWrite -bor [System.IO.FileShare]::Delete
)
```

Elle a été testée avec création différée du fichier, accents UTF-8, timeout et
suppression en cours de capture. La fin est marquée soit par
`=== fin de capture (timeout Ns) ===`, soit par
`=== fichier supprime/renomme, fin ===` ; les deux marqueurs ne s'écrivent
jamais ensemble. Voir [`07_outils_FR.md`](07_outils_FR.md).

## 13. Journal front de 49 Mo — pas de rotation dans l'original

`serveur/frontemu/front_emu.log` faisait environ 49 Mo après des semaines
d'essais. L'original ouvre le fichier en ajout à chaque ligne et n'applique
aucune rotation. Ce n'est pas bloquant, mais :

- la recherche devient lente ;
- un `Get-Content` complet peut être pénible ;
- le fichier mélange plusieurs jours, sans date.

La copie ajoute `--log-max-mb` et `--log-keep`. Pour l'original, ne pas
tronquer pendant qu'il tourne : arrêter le serveur, archiver le journal, puis
redémarrer.

## 14. `Player.log` écrasé à chaque lancement

Unity écrit toujours dans :

```text
C:\Users\lego37\AppData\LocalLow\Uncapped Games\Battle Aces\Player.log
```

Un nouveau lancement écrase le précédent. Pour garder une preuve :

```powershell
& 'Battle Aces.exe' -frontoverride 127.0.0.1:10148 `
    -logFile "$env:TEMP\ba_retail.log"
```

Le chemin `-logFile` doit être passé au client, pas au serveur. Éviter les
espaces non échappés dans le chemin.

## 15. `front_emu.log` sans date

Les lignes sont de la forme `[19:46:39]`, sans année ni jour. Deux sessions de
jours différents peuvent donc avoir l'air de se contredire. Pour corréler :

- utiliser le journal du relais, qui est horodaté à la milliseconde et avec la
  date ;
- utiliser le numéro de session de `front_timeline.py` ;
- identifier la session par le peer (`ipv4:127.0.0.1:35116#7` pour le retail
  du 28/10).

Exemple : la session 269 est à `20:21:47` et la session 270 à `19:46:39` parce
qu'elles appartiennent à deux jours différents. Ce n'est pas une inversion.

## 16. Client Unity 6 — ne pas confondre

Un autre client est parfois ouvert :

```text
E:\BattleAcesPlayer\BattleAces.exe
Unity 6000.6.7f1, Mono
PID 51360 (le 28/10)
```

Ce n'est **pas** le build retail `- free`. Il ne doit pas servir de preuve pour
le démarrage retail, et il ne faut pas le fermer s'il est utilisé.

## 17. Pile de fermeture dans `Player.log`

Après `Destroy started...`, `Player.log` contient une pile Unity et des
statistiques mémoire. Ces lignes arrivent à l'**arrêt** du client (fermeture
propre ou forcée), pas au démarrage. Ne pas les interpréter comme un crash
initial.

Le 28/10, la fermeture a eu lieu à `19:51:30` (front) et le fichier a été
écrit à `19:51:32`.

## 18. `cream_api.log` et anciens chemins

`cream_api.log` pointe vers :

```text
D:/Battle Aces (Beta) - free/Battle Aces_Data/Plugins/x86_64/steam_api64_o.dll
```

Ce chemin n'existe plus sur la machine actuelle. Le journal est une trace
historique de CreamAPI, pas une preuve du lancement retail. Même remarque pour
`config.xml` (`ManualSteamId 76561198000000000`) et `SmartSteamEmu.ini`.

## 19. Règle de prudence sur les processus

Avant tout `Stop-Process` :

```powershell
Get-CimInstance Win32_Process -Filter "ProcessId=<PID>" |
    Select-Object ProcessId, ParentProcessId, CommandLine, ExecutablePath
```

Ne pas tuer :

- `24676` : Steam réel ;
- `51028` : FrontEmu original sur `10148` ;
- `30056` / `39104` : anciens mocks, si leur ligne de commande correspond à un
  test en cours ;
- `51360` : client Unity 6, si l'utilisateur l'utilise.

## 20. Ce qu'il faut retenir

- Le lancement validé est **direct**, avec le vrai Steam et le relais.
- SmartSteamEmu et CreamAPI sont des restes : ne pas les réactiver.
- `-frontoverride` est la source de vérité pour l'adresse du front.
- Les erreurs de port viennent souvent d'un ancien mock, pas du build.
- Les lignes `delayed` et `missing` sont bénignes.
- Un journal sans date ne se compare pas à un autre jour sans précaution.
