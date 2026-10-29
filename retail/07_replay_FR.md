# 07 — Replay local

Dernière mise à jour : 28/10/2026.

Statut : **validé** — un replay du 28/10 a été lu avec le patch 1×, le panneau de
lecture a été testé, puis le client s'est fermé seul.

## Principe

Le replay est **local** : le protocole FrontEmu ne contient ni liste de replays
ni RPC « lancer un replay ». Le client embarque une machine à états de replay
(`RGameReplayFileState`, `RGameReplaySmokeTestState`, `Replay.LoadFromStream`,
`Play`, `Seek`) et un dossier `StreamingAssets\SmokeTestReplay`.

Deux options de ligne de commande existent (`-replayfiles`,
`-replaysmoketest`), mais elles sont **inertes** dans le build 37822 :
`RGameConfigCommandLineLoader` les parse sans les appliquer. Le lanceur utilise
donc un détour : il copie le `.rep` dans `SmokeTestReplay` et applique un patch
Frida qui force l'entrée dans l'état « smoke test replay », puis la vitesse
initiale à `1×`.

## Procédure

### Cas normal

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu'
.\lancer_replay.bat
```

Sans argument, le lanceur prend le `.rep` le plus récent de :

```text
%USERPROFILE%\AppData\LocalLow\Uncapped Games\Battle Aces\AutoSaveReplays
```

Pour un fichier précis :

```powershell
.\lancer_replay.bat "C:\chemin\vers\mon.rep"
```

Le lanceur :

1. vérifie le registre Steam et le relais `steam_api64.dll` ;
2. réutilise FrontEmu s'il écoute déjà sur `10148`, sinon le démarre ;
3. vide `Battle Aces_Data\StreamingAssets\SmokeTestReplay\*.rep` et y copie le
   replay choisi ;
4. lance `Battle Aces.exe` avec
   `-frontoverride 127.0.0.1:10148 -logFile %TEMP%\ba_retail_replay.log` ;
5. applique `replay_patch.mjs` sur le processus ;
6. attend la fin ; **le client se ferme seul** après `Completed replay`.

### Si un client tourne déjà

`lancer_replay.bat` s'arrête avec :

```text
ERREUR : Battle Aces tourne deja (PID 4052). Ferme-le, ou relance avec -Force.
```

Le contournement utilisé le 28/10 :

```powershell
.\lancer_battle_aces.ps1 -Replay dernier -Force
```

`-Force` ferme proprement le client retail existant (`PID 4052`), puis lance le
replay (`PID 32508`). Ne pas l'utiliser si une session retail doit rester
ouverte : le replay la termine.

## Patch appliqué

`serveur/frontemu/replay_patch.mjs` attache Frida, lit la base de
`GameAssembly.dll`, vérifie les octets attendus, puis pose deux patchs en
mémoire :

| Site | Attendu | Patch | Effet |
| --- | --- | --- | --- |
| `0x183DEC8F6` | `0F 85 24 03 00 00` | `E9 25 03 00 00 90` | entre dans l'état smoke test replay |
| `0x183DF92A7` | `74 05` | `90 90` | choisit `1.0f` au lieu de `16.0f` |

Le script **vérifie les octets avant écriture** : si le client a été mis à jour,
il journalise l'écart et ne patche pas. Les adresses sont propres au build
**37822**. Une fois les patchs posés, Frida se détache ; les patchs restent en
mémoire jusqu'à la fermeture du processus.

Trace du 28/10 dans `serveur/frontemu/replay_patch.log` :

```text
[22:39:02.823] attachement a Battle Aces.exe pid=32508
[22:39:05.175] agent: base=0x7ffc25640000 ; constantes: 1x=1 16x=16
[22:39:05.176] agent: entree smoke test replay: 0f 85 24 03 00 00 -> e9 25 03 00 00 90
[22:39:05.178] agent: vitesse 1x: 74 05 -> 90 90
[22:39:05.181] agent: done ok=true
[22:39:06.692] patchs poses, frida detache (les patchs restent en memoire)
```

## Lecture observée le 28/10

| Élément | Valeur |
| --- | --- |
| Commande | `lancer_battle_aces.ps1 -Replay dernier -Force` |
| Replay | `ilego37-vs-Robot d'entrainement-build-37822_2026.10.28-22.29.23.rep` |
| Taille du `.rep` | 29 121 octets |
| Origine | match concédé à `22:29:23` (voir [`06_1v1_et_abandon_FR.md`](06_1v1_et_abandon_FR.md)) |
| Départ | `22:38:57` |
| Patch | `22:39:02` → `22:39:06` |
| PID | `32508` |
| Fin | `22:53:26` (`Completed replay`, client fermé) |
| Images | `Total Frames: 4178` |

Extraits de `%TEMP%\ba_retail_replay.log` :

```text
Starting replay smoke test number of files: 1
Load replay: E:/Battle Aces (Beta)/Battle Aces (Beta) - free/Battle Aces_Data/StreamingAssets\SmokeTestReplay\ilego37-vs-Robot d'entrainement-build-37822_2026.10.28-22.29.23.rep
...
Completed replay: E:/Battle Aces (Beta)/Battle Aces (Beta) - free/Battle Aces_Data/StreamingAssets\SmokeTestReplay\ilego37-vs-Robot d'entrainement-build-37822_2026.10.28-22.29.23.rep
Closed front Client Connection to Server: 127.0.0.1:10148
Disposing ReplayFrameAllocator. Total Frames: 4178, ...
```

La durée totale (`22:38:57` → `22:53:26`, environ 14 min 29 s) inclut le
chargement, les pauses et les changements de vitesse. Elle ne mesure donc pas
la durée du match.

## Panneau de lecture

Le panneau est en bas à gauche, par-dessus le jeu. Il contient :

- un sélecteur `All` ;
- une barre de progression bleue ;
- un bouton lecture/pause ;
- deux boutons `<<` et `>>` ;
- l'indicateur de vitesse (`1x`, `2x`, `4x`) ;
- une case `Lock Camera` (non cochée).

| Élément | Fraction client | Remarque |
| --- | ---: | --- |
| Lecture / pause | `(0.0587, 0.8867)` | icône `⏸` en lecture, `▶` en pause |
| `<<` | `(0.0794, 0.8867)` | non testé |
| `>>` | `(0.0981, 0.8867)` | augmente la vitesse |
| Sélecteur `All` | `(0.1175, 0.8133)` | non testé |
| `Lock Camera` | `(0.1806, 0.8867)` | non testé |

### Séquence testée

1. À l'arrivée : `1x`, icône `⏸` — le replay joue.
2. Clic sur lecture/pause : l'icône devient `▶`, le replay est **en pause**.
3. Clic sur `>>` : la vitesse passe à **`2x`** (capture
   `replay_avance_20261028.png`).
4. Second clic sur `>>` : la vitesse passe à **`4x`** (capture
   `replay_vitesse4_20261028.png`), toujours en pause.
5. Clic sur lecture/pause : l'icône redevient `⏸`, la lecture reprend à `4x`
   (capture `replay_reprise_4x_20261028.png`).

Un clic à `(0.0844, 0.9539)`, sous le panneau, n'a **rien** changé : la capture
`replay_vitesse_20261028.png` montre encore `1x`. Le contrôle de vitesse
utilisable est bien le bouton `>>`, pas la zone sous l'indicateur.

Les paliers observés sont `1x`, `2x` et `4x`. Les vitesses supérieures et le
bouton `<<` n'ont pas été testés.

## Ce que le replay montre

Le replay rejoue le match concédé : QG du joueur, ouvriers, base adverse et
HUD. Le panneau `Lock Camera` n'a pas été coché, et le menu en jeu n'a pas été
utilisé pendant le replay.

Le replay ne prouve pas le déroulement d'une partie « normale » : il s'agit
d'une partie où le joueur a concédé, avec l'IA gagnante (`winning_alliance_id:
1`). Il prouve en revanche que le fichier `.rep` est bien relu par le client.

## Limites

- **Le replay ferme le client** à la fin ; ne pas le lancer pendant une session
  à conserver.
- Le lanceur ne propose pas de navigateur de replays : il prend le dernier
  fichier ou un chemin explicite.
- Le dossier `SmokeTestReplay` est vidé à chaque lancement : un seul `.rep` y
  est présent.
- Le patch dépend du build 37822 ; après une mise à jour, vérifier
  `replay_patch.log` avant de conclure.
- Le panneau ne permet pas de choisir un segment précis en cliquant la barre :
  ce n'était pas testé.

## Preuves

| Fichier | Contenu |
| --- | --- |
| [`replay_etat_20261028.png`](preuves/2026-10-28/replay_etat_20261028.png) | panneau, `1x`, lecture en cours |
| [`replay_pause_20261028.png`](preuves/2026-10-28/replay_pause_20261028.png) | pause, icône `▶`, `1x` |
| [`replay_vitesse_20261028.png`](preuves/2026-10-28/replay_vitesse_20261028.png) | clic sous le panneau sans effet, encore `1x` |
| [`replay_avance_20261028.png`](preuves/2026-10-28/replay_avance_20261028.png) | `2x` après un clic sur `>>` |
| [`replay_vitesse4_20261028.png`](preuves/2026-10-28/replay_vitesse4_20261028.png) | `4x`, toujours en pause |
| [`replay_reprise_4x_20261028.png`](preuves/2026-10-28/replay_reprise_4x_20261028.png) | lecture reprise à `4x` |

Journaux :

- `serveur/frontemu/replay_patch.log` — attachement, base, octets, patchs ;
- `%TEMP%\ba_retail_replay.log` — `Load replay`, `Completed replay`,
  `Total Frames: 4178`, fermeture de la connexion Front ;
- [`../serveur/analysis/REPLAY_VITESSE_FR.md`](../serveur/analysis/REPLAY_VITESSE_FR.md)
  — analyse du choix `16.0f` et du patch 1×.
