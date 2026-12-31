# 01 — Pile, binaires et configuration

Dernière mise à jour : 28/10/2026.

Cette fiche décrit **ce qui est réellement chargé** quand le build retail
démarre. Les chemins sont ceux de la machine de test ; les valeurs sont celles
observées le 28/10/2026.

## 1. Identité du build

| Élément | Valeur |
| --- | --- |
| Dossier | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free` |
| Exécutable | `Battle Aces.exe`, 666 624 octets, 06/11/2024 |
| Version produit | `2022.3.40f1 (cbdda657d2f0)` |
| Moteur | Unity `2022.3.40f1`, IL2CPP |
| Build jeu | `37822` |
| `GameAssembly.dll` | 121 248 256 octets, 17/04/2025 |
| `UnityPlayer.dll` | 30 902 464 octets, 06/11/2024 |
| `baselib.dll` | 417 984 octets, 06/11/2024 |
| `Battle Aces_Data\boot.config` | `build-guid=7cd73638d9d74be8894e40f31b576bdc` |

Le build est un build retail IL2CPP : le code C# est compilé dans
`GameAssembly.dll`, pas dans des assemblies managées classiques.

## 2. Modules natifs chargés au démarrage

Les modules suivants sont visibles dans le processus retail et/ou dans
`Player.log` :

| Module | Taille | Rôle constaté |
| --- | ---: | --- |
| `GameAssembly.dll` | 121 248 256 | code IL2CPP du jeu |
| `UnityPlayer.dll` | 30 902 464 | moteur Unity |
| `baselib.dll` | 417 984 | support IL2CPP |
| `Simulation.dll` | 4 751 872 | simulation de partie, chargée après les assets |
| `aiprogram.dll` | 3 616 256 | programme d'IA, chargé avec la simulation |
| `fuzzylogicai.dll` | 1 545 216 | IA / logique floue |
| `grpc_csharp_ext.dll` | 10 248 192 | transport gRPC du client |
| `steam_api64.dll` | 275 968 | **proxy relais** (pas la DLL Valve) |
| `steam_api64_o.dll` | 298 384 | DLL Valve d'origine, renommée |

`Player.log` confirme le chargement :

```text
loaded x86_64/simulation
loaded x86_64/aiprogram
Init started... ProfilingEnabled: 0
Initialized successfully
```

Ces deux DLL sont chargées **avant** la connexion au front, mais la simulation
de partie n'est pas encore lancée au menu.

## 3. Steam : le vrai client, avec un proxy relais

### 3.1 Compte et registre

| Élément | Valeur |
| --- | --- |
| Steam réel | `C:\Program Files (x86)\Steam\steam.exe`, PID `24676` |
| `ActiveUser` | `130031416` |
| Compte | `ilego37` / `76561198090297144` |
| `SteamClientDll` | `C:\Program Files (x86)\Steam\steamclient.dll` |
| `SteamClientDll64` | `C:\Program Files (x86)\Steam\steamclient64.dll` |

Le registre pointe bien vers les DLL Valve. C'est le point qui avait été cassé
par SmartSteamEmu (voir [`04_pannes_et_pieges_FR.md`](04_pannes_et_pieges_FR.md)).

### 3.2 DLL dans le dossier du jeu

| Fichier | Taille | SHA-256 |
| --- | ---: | --- |
| `steam_api64.dll` (relais) | 275 968 | `EEDD2ED8872391DE9CF66FBB73C121F66839B08839514BF8638005B2467268B6` |
| `steam_api64_o.dll` (Valve) | 298 384 | `1DB3FD414039D3E5815A5721925DD2E0A3A9F2549603C6CAB7C49B84966A1AF3` |

Le relais est le seul élément qui force l'App ID. Son journal du 28/10 :

```text
19:46:21.538 battle-aces relay Steam proxy starting
19:46:21.543 original DLL loaded: ...\steam_api64_o.dll (1064/1064 exports resolved)
19:46:21.546 SteamAPI app id forced to 480
19:46:21.686 SteamAPI_Init -> true
```

Le manifeste Steam du jeu reste `2820350` (`appmanifest_2820350.acf`,
`buildid 18077155`, `SizeOnDisk 7616840857`). L'App ID `480` est une valeur
forcée par le relais pour que l'API Steam accepte l'initialisation ; ce n'est
pas l'App ID du manifeste.

`Battle Aces_Data\Plugins\x86_64\steam_appid.txt` contient également `480`.

### 3.3 Ce que le client reçoit

`Player.log` affiche l'identité réelle, pas celle de SmartSteamEmu :

```text
Steam Initialized!
  > [Steam Client Name]   = ilego37
  > [Steam Client Id]     = 76561198090297144
  > [Steam IP Country]    = FR
  > [Steam Game Language] = english
```

Le client envoie ensuite un ticket Steam de **234 octets** dans
`steam_login_request` (voir [`03_contrats_front_FR.md`](03_contrats_front_FR.md)).
FrontEmu ne le valide pas ; l'identité utilisée est le `steam_id` du message.

## 4. FrontEmu de travail

| Élément | Valeur |
| --- | --- |
| Processus | PID `51028` |
| Commande | `python front_emu.py --port 10148 --bind 0.0.0.0 --game-address 127.0.0.1 --game-port 10148 --feature-flags 15` |
| Démarrage | 26/10/2026 18:13:07 |
| Écoute | `::` (IPv6 + IPv4 mappé) sur `10148` |
| Journal | `serveur/frontemu/front_emu.log`, environ 49 Mo |
| Python | `C:\Users\lego37\AppData\Local\Programs\Python\Python311\python.exe` |

`--feature-flags 15` = `0x0F` : les bits Proving Grounds, didacticiel 1,
didacticiel 2 et onboarding sont considérés terminés. C'est ce qui donne un
menu normal au lieu de forcer le didacticiel.

Le serveur de travail n'a **pas** été modifié pendant la mise au point de la
copie. Les améliorations sont dans `serveur/frontemu_correction_test/`.

## 5. Fichiers de configuration

### 5.1 `gameconfig-client.toml`

À la racine du jeu. Il contient plusieurs environnements :

| Environnement | `default` | Front |
| --- | --- | --- |
| `local-namespace-none` | `true` | `127.0.0.1:10148` |
| `local-namespace-none-2` | `false` | `127.0.0.1:10149` |
| `minikube-vip` | `true` | `vip.stage.local.uncapped.games:30000` |
| `minikube`, `minikube-batman`, `minikube-robin` | `false` | hôtes de stage |
| `always-invalid` | `false` | `localhost:13337`, API `99999999` |

Deux environnements ont `default = true` (`local-namespace-none` et
`minikube-vip`), ce qui rend le fichier ambigu à la lecture. En pratique, le
client a utilisé **`-frontoverride 127.0.0.1:10148`** : la ligne de commande
gagne sur le fichier. C'est pourquoi modifier `gameconfig-client.toml` ne
suffit pas à changer le front.

### 5.2 `frontconfig-client.toml`

À la racine du jeu :

```toml
[server]
port = 10148
address = "127.0.0.1"

[client]
skip_version_check = true
bypass_steam_auth = true
dev_mode = true
```

Observations du 28/10 :

- `bypass_steam_auth = true` **n'a pas supprimé** l'envoi du ticket : le client
  a quand même envoyé 234 octets. Le champ est donc à considérer comme un
  indicateur de configuration, pas comme une garantie.
- `skip_version_check = true` n'a pas empêché la validation des versions :
  `Player.log` affiche `Front API Version match successful` et
  `Build Version match successful`.
- Le front réellement utilisé est celui de `-frontoverride`.

### 5.3 `Battle Aces_Data\boot.config`

```text
gfx-enable-gfx-jobs=1
gfx-enable-native-gfx-jobs=1
wait-for-native-debugger=0
hdr-display-enabled=0
gc-max-time-slice=3
build-guid=7cd73638d9d74be8894e40f31b576bdc
```

### 5.4 Restes d'anciens émulateurs

Présents mais **non utilisés** :

- `config.xml` (SmartSteamEmu, `AppId 480`, `ManualSteamId
  76561198000000000`) ;
- `SmartSteamEmu\SmartSteamEmu.ini` ;
- `Battle Aces_Data\Plugins\x86_64\cream_api.ini` et `cream_api.log`.

`cream_api.log` date du 03/11/2025 et pointe vers un ancien chemin
`D:/Battle Aces (Beta) - free` : il ne prouve rien sur le lancement actuel.
Ces fichiers peuvent rester en place, mais ne doivent pas servir de source de
vérité.

## 6. Locale et rendu

| Élément | Valeur |
| --- | --- |
| Langue Steam | `english` |
| Locale jeu | `English (United States) (en-US)` |
| API graphique | Direct3D 11.0 |
| GPU | NVIDIA GeForce RTX 3070 Laptop, 8 Go |
| Pilote | 32.0.16.1692 |
| Pipeline | HDRP Medium |
| OS | Windows 10 19045, 64 bits |

Le manifeste Steam du jeu est configuré en `french` (`appmanifest_2820350.acf`),
mais la langue de session Steam est `english` : le jeu suit cette dernière et
démarre en `en-US`. Ce n'est pas une anomalie du build.

## 7. Vue en couches

```text
Battle Aces.exe
  ├─ UnityPlayer.dll / GameAssembly.dll        moteur + code IL2CPP
  ├─ Simulation.dll / aiprogram.dll            simulation et IA (chargées au démarrage)
  ├─ grpc_csharp_ext.dll                       transport gRPC
  ├─ steam_api64.dll (relais)
  │    └─ steam_api64_o.dll (Valve)  ────────►  Steam réel (PID 24676)
  └─ gRPC 127.0.0.1:10148  ───────────────────►  FrontEmu (PID 51028)
```

## 8. Commandes de vérification

```powershell
$d = 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free'

Get-Item "$d\Battle Aces.exe", "$d\GameAssembly.dll", "$d\UnityPlayer.dll" |
    Select-Object Name, Length, LastWriteTime

Get-FileHash "$d\Battle Aces_Data\Plugins\x86_64\steam_api64.dll",
             "$d\Battle Aces_Data\Plugins\x86_64\steam_api64_o.dll" -Algorithm SHA256

Get-ItemProperty 'HKCU:\Software\Valve\Steam\ActiveProcess' |
    Select-Object SteamClientDll, SteamClientDll64, ActiveUser, pid

Get-NetTCPConnection -LocalPort 10148 -State Listen |
    Select-Object LocalAddress, LocalPort, OwningProcess
```

## 9. Points à retenir

- Le build est ancien (Unity 2022.3.40f1, avril 2025) mais fonctionne avec le
  vrai Steam et le relais actuel.
- L'App ID `480` est forcé ; le manifeste `2820350` reste la référence
  d'installation.
- Le front vient de `-frontoverride`, pas de `gameconfig-client.toml`.
- `bypass_steam_auth` ne supprime pas le ticket.
- Les DLL `steam_api64.dll` / `steam_api64_o.dll` doivent rester dans l'état
  décrit ci-dessus ; SmartSteamEmu les remplaçait et cassait l'identité.
