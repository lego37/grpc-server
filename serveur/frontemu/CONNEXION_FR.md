# Se connecter à FrontEmu — guide court

Guide pratique pour démarrer le serveur et connecter le jeu, en local ou en
réseau local. Pour le fonctionnement interne et le protocole, voir
[`README_FR.md`](README_FR.md). Ce guide ne contient **aucun secret** (voir §8).

## 0. Prérequis

- Python 3.11 avec `grpcio` et `protobuf` ; si besoin, adapter la variable `PY`
  en tête de `lancer_frontemu.bat` à votre installation.
- Le jeu et son émulateur Steam déjà configurés (fournis séparément).
- Le port **TCP 10148** libre.

## 1. En résumé

| Étape | Action | Fichier |
|---|---|---|
| 1 | Démarrer le serveur | `lancer_frontemu.bat` |
| 2 | Vérifier l'adresse du serveur | `SmartSteamEmu.ini` |
| 3 | Lancer le jeu par le loader | `SmartSteamLoader_x64.exe` |
| 4 | Contrôler la connexion | `front_emu.log` + `Player.log` |

Ordre important : **le serveur doit écouter avant le lancement du jeu**.

## 2. Démarrer le serveur

Double-cliquer sur `lancer_frontemu.bat`, ou en ligne de commande :

```bat
cd /d "E:\Battle Aces (Beta)\work\serveur\frontemu"
lancer_frontemu.bat
```

Le serveur écoute sur `0.0.0.0:10148` et annonce `127.0.0.1:10148` comme
adresse de partie. Laisser la fenêtre ouverte : le journal complet s'écrit dans
`front_emu.log`.

## 3. Lancer le jeu

Ne pas lancer `Battle Aces.exe` directement : passer par le loader Steam émulé.

```text
E:\Battle Aces (Beta)\Battle Aces (Beta) - free\SmartSteamEmu\SmartSteamLoader_x64.exe
```

Vérifier dans `SmartSteamEmu.ini` :

```ini
Target      = ...\Battle Aces.exe
CommandLine = -frontoverride 127.0.0.1:10148
```

C'est **la seule ligne à changer** pour viser un autre serveur. Attendre 5 à
10 secondes : l'authentification Steam échoue puis le client continue en login
local (`bypass_steam_auth`). Cliquer ensuite sur « Jouer ».

## 4. Vérifier que la connexion est établie

Côté serveur, dans `front_emu.log` :

```text
=== FrontConnection ouverte  (peer=ipv4:127.0.0.1:xxxxx)
login STEAM : name=...
debug_info_update : 1 client(s) connecte(s)
```

Côté client, dans
`%USERPROFILE%\AppData\LocalLow\Uncapped Games\Battle Aces\Player.log` :

```text
Connecting to: 127.0.0.1:10148 Service: front
[Front] FinalizeLoginResponse Login successful!
Game server of major API 32 matched with client.
```

Si ces lignes apparaissent, la connexion est bonne. Le message
`FinalizeLoginResponse delayed due to not meeting criteria` est normal pendant
l'attente du login.

## 5. Deuxième PC sur le réseau local

1. Arrêter le serveur local s'il tourne déjà (même port), puis sur le PC
   serveur lancer `lancer_frontemu_lan.bat` : il affiche l'adresse IP à
   utiliser.
2. Autoriser `python.exe` sur le port **TCP 10148** dans le pare-feu Windows
   (réseau privé).
3. Sur le 2e PC, mettre dans `SmartSteamEmu.ini` :

   ```ini
   CommandLine = -frontoverride <IP-du-PC-serveur>:10148
   ```

4. Les deux joueurs lancent le jeu, puis ouvrent « Partie personnalisée » →
   mode 1v1. Le 2e client rejoint automatiquement le salon du 1er ; chacun se
   déclare prêt et l'hôte lance la partie.

Si le PC a plusieurs cartes réseau, forcer l'adresse annoncée :

```bat
lancer_frontemu.bat --game-address <IP>
```

## 6. Depuis Internet

Ne pas exposer directement le port 10148 : le serveur n'a ni TLS ni
authentification par défaut. Passer par un tunnel privé (WireGuard, Tailscale,
ZeroTier…) et utiliser l'adresse du tunnel :

```bat
lancer_frontemu.bat --game-address <IP-VPN>
```

Côté client : `-frontoverride <IP-VPN>:10148`. N'ouvrir le port que sur
l'interface du tunnel, jamais sur l'interface publique.

## 7. Dépannage rapide

| Symptôme | À vérifier |
|---|---|
| Rien dans `front_emu.log` | serveur lancé ? jeu lancé par le loader ? `-frontoverride` correct ? |
| Boucle sur « Connecting to… » | IP et port, pare-feu, même réseau ou même VPN |
| Login jamais accepté | lire `Player.log` : c'est lui qui dit si le client a accepté |
| Le 2e PC ne rejoint pas | ping du PC serveur, TCP 10148, même mode 1v1 |
| 2e instance refusée sur le même PC | utiliser un 2e PC (ou le mode LAN du lanceur) |

En cas de doute, comparer les deux journaux : le serveur dit ce qu'il a reçu,
`Player.log` dit ce que le client a accepté.

## 8. Ce que ce guide ne contient pas

Volontairement : identifiants et tickets Steam, App ID et configuration de
l'émulateur, certificats et clés TLS, chemins personnels, identifiants de
session. Ces éléments restent dans les fichiers locaux (`SmartSteamEmu.ini`,
`steam_settings`, certificats) et ne doivent pas être publiés.

`front_emu.log` et `Player.log` contiennent aussi des données de session
(identité, adresses IP) : les nettoyer avant de les partager.
