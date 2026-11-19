# 10 — Replays retail : création, stockage, chargement et lecture

**Rôle** : documenter le système de replay du client retail (`37822`) de bout
en bout : ce qu'un `.rep` contient, comment une partie vivante le fabrique,
où il est stocké, comment il est rouvert, comment il est parsé et comment le
lecteur l'avance.

**Ce que cette fiche n'est pas** : la reconstruction visuelle Unity 6. Le
rendu des replays dans `ripped_2026_2_0_0_level2_u6` est décrit dans
[`../../unity/REPLAY_FR.md`](../../unity/REPLAY_FR.md). Ici, on parle du
**format retail** et du **lecteur retail**.

**Niveaux de preuve** : `prouvé` = désassemblage de `GameAssembly.dll` ou
asset ; `inféré` = déduction à partir de plusieurs faits ; `reconstruction` =
code du projet Unity 6.

---

## 1. Vue d'ensemble

```
partie vivante
  Replay.Load(gameData, ..., shouldAutoSave: true, inputs: null)
  GameServerIntegration.ProcessInputActions
      -> Replay.AddReplayInputActions(frame)      (une entrée par frame)
  fin de partie / changement de partie / quit
      -> GameServerIntegration.AutoSaveReplay()
      -> Replay.AutoSaveReplay(nom)
      -> Replay.SaveReplayFile(chemin)
      -> Replay.WriteToStream
           DEFLATE( GamePb.Replay { GameData, repeated InputActions } )

fichier .rep
  FileStream
  -> DeflateStream (DEFLATE brut)
  -> CodedInputStream
  -> GamePb.Replay.ReadRawMessage
  -> Replay.Load(gameData, null, null, false, replay.InputActions)
  -> Replay.Play(PlaybackSpeed)
       FSM : Play(speed) -> ChangeState(PlayReplayState)   (prouvé)
             PlayReplayState.Update -> StepTo(frame) + LockStepAdvanceFrame
       -> Simulation.PresentRecordedFrame(inputActions, frame)
```

Le replay est **local**. Aucun message de `front_pb` ne liste, ne télécharge
ni ne lance un replay : le client n'attend rien du serveur pour relire un
`.rep`. C'est cohérent avec l'absence de RPC dédié dans les protos et avec le
fait que `LoadReplayFromFile` ouvre directement un `FileStream`.

---

## 2. Format du fichier `.rep`

### 2.1 Chaîne de décodage

**Prouvé** par `Replay.LoadFromStream` (`0x183DDD390`) et par le décodeur
[`../../serveur/frontemu/replay_dec.py`](../../serveur/frontemu/replay_dec.py) :

```
fichier
  -> DeflateStream(stream, CompressionMode.Decompress, leaveOpen: false)
  -> CodedInputStream
  -> GamePb.Replay
       game_data      = 1   (GamePb.GameData)
       input_actions  = 2   (repeated GamePb.InputActions)
  -> ReadRawMessage
```

Points importants :

- le flux est du **DEFLATE brut**, celui que produit `DeflateStream` .NET :
  pas d'en-tête gzip ni zlib. Le décodeur Python tolère gzip et zlib, mais le
  client retail écrit du DEFLATE nu ;
- le message protobuf n'est pas préfixé par sa taille : `ReadRawMessage` lit
  tout le flux décompressé ;
- `WriteToStream` (`0x183DDD5B0`) fait exactement l'inverse : `DeflateStream`,
  `CodedOutputStream`, `GamePb.Replay`, copie de `GameData` (`[this+0x40]`) et
  de la liste `_replayInputActions` (`[this+0x58]`), puis `WriteRawMessage`.

### 2.2 Contenu réel

`GamePb.Replay` ne contient que deux choses :

| Champ | Type | Contenu |
|---|---|---|
| `game_data` | `GameData` | configuration complète de la partie : `GameConfig`, carte, armées, entités, `initial_actions` de mise en place |
| `input_actions` | liste d'`InputActions` | une entrée par frame enregistrée, avec les commandes de cette frame |

**Conséquence** : un `.rep` ne contient **pas** l'état de la simulation. Il
n'y a ni points de vie, ni morts, ni projectiles, ni ressources frame par
frame. Le lecteur retail rejoue les entrées dans la simulation native ; un
outil qui n'a que le fichier doit reconstruire les événements visibles
(apparitions, déplacements, attaques) à partir de `GameData` et des
`InputActions`. C'est précisément ce que fait
[`../../unity/REPLAY_FR.md`](../../unity/REPLAY_FR.md) : 5 051 frames,
20 fps, carte RLE, 128 apparitions, 286 commandes, sans simulation exacte.

### 2.3 `GameData` et `InputActions`

`GameData` est le même contrat que celui envoyé par le serveur dans
`JoinedGame.game_data_encoded` (gzip du protobuf) : le client ne possède pas
la configuration de partie en local, il la reçoit ou la relit dans le
replay. Voir [02_simulation_native.md](02_simulation_native.md), section 4.

Les `InputActions` sont indexées par frame. Le champ `LastFrame` de `Replay`
(`+0x6C`) suit la dernière frame enregistrée, et `FrameCount` est simplement
`_replayInputActions.Count` (`0x183DDB470`). Une entrée peut être vide : le
replay est une suite d'actions par frame, pas seulement une liste
d'événements.

### 2.4 Exemple et outils

Exemple réel observé :

```
ilego37-vs-Boosh-build-37822_2025.04.25-01.09.57.rep
```

Outils existants :

| Outil | Usage |
|---|---|
| `serveur/frontemu/replay_dec.py` | décode un `.rep`, résume `GameData` et les actions ; `--dump` en JSON |
| `serveur/analysis/export_replay.py` | exporte un `.rep` vers le JSON de `ReplayPlayer` Unity |
| `serveur/frontemu/lancer_replay.bat` | copie un `.rep` dans `StreamingAssets/SmokeTestReplay` et lance le client |
| `serveur/frontemu/replay_patch.mjs` | patch Frida qui force la branche smoke test et la vitesse 1× |

Voir [07_outils.md](07_outils.md) pour le détail des scripts.

---

## 3. Création d'un replay

### 3.1 Le replay se crée pendant la partie vivante

**Prouvé** par `GameServerIntegration.ProcessJoinedGame`
(`0x183E506B0`) : quand un `JoinedGame` arrive et que l'objet `Replay` existe
(`[this+0x168]`), le client appelle :

```
Replay.Load(gameData, profile: null, playerHandle, shouldAutoSave: true,
            replayInputs: null)
```

Le `mov byte ptr [rsp+0x20], 1` juste avant l'appel (`0x183E50DEC`) prouve le
`shouldAutoSave: true`. `Replay.Load` (`0x183DDBF50`) :

- lit `GameConfig.IsCustomGame` et le stocke dans `_isCustomGame` (`+0x68`) ;
- cherche l'armée du joueur local ; à défaut, utilise
  `_initialSpectatorArmyId = 31` (`0x1F`) ;
- si une simulation est active, appelle `CleanupGameState` ; sinon `Pause`
  puis `Reset` ;
- stocke `GameData` dans `_gameData` (`+0x40`) ;
- construit `_playerHandle` (`+0x48`) avec
  `BuildPlayerHandleWithName(null, 0, false)` ;
- vide puis remplit `_replayInputActions` (`+0x58`) ;
- positionne `_hasPrerecordedInputActions` (`+0x60`) ;
- écrit `LastFrame` (`+0x6C`) depuis `Simulation._currentPresentedFrame`
  (`+0xAC`).

Aucun `CreateGame` ni `ChangeState` n'est appelé directement dans `Load`.

### 3.2 Enregistrement frame par frame

`GameServerIntegration.ProcessInputActions` (`0x183E53486`) appelle
`Replay.AddReplayInputActions` (`0x183DDC660`) pour chaque `InputActions`
traité. `AddReplayInputActions` compare le numéro de frame de l'action à la
taille de `_replayInputActions` :

- si `frame == Count` : ajoute l'action et met à jour `LastFrame` ;
- si `frame < Count` : si l'action déjà présente à cet index est identique,
  l'ignore (dédoublonnage) ; sinon journalise un avertissement puis lève une
  `ArgumentException` ;
- si `frame > Count` : lève aussi une `ArgumentException` (trou dans les
  frames).

C'est ce qui rend le replay **déterministe** : la simulation ne rejoue que
les entrées, pas un état sauvegardé.

### 3.3 Sauvegarde automatique

`GameServerIntegration.AutoSaveReplay` (`0x183E4FE70`) est appelé à trois
endroits :

| Appelant | Moment |
|---|---|
| `ProcessJoinedGame` (`0x183E50DB6`) | avant de charger une nouvelle partie : sauvegarde la précédente |
| `CleanupGameState` (`0x183E4DFE9`) | fin de partie ou nettoyage |
| `HandleApplicationQuit` | fermeture de l'application |

Il assemble le nom :

1. boucle sur les quatre alliances, avec `-NoPlayer-` en repli ;
2. joint les noms avec `-vs-` ;
3. ajoute `-build-<build>` ;
4. appelle `Replay.AutoSaveReplay(nom)`.

`Replay.AutoSaveReplay` (`0x183DDDC10`) :

- exige `_autoSave` puis le repasse à `false` : **un seul auto-save par
  partie**, même si `CleanupGameState` et `HandleApplicationQuit` se
  succèdent ;
- dossier `Path.Combine(Application.persistentDataPath, "AutoSaveReplays")` ;
- crée le dossier s'il n'existe pas ;
- liste `*.rep` ; si le nombre est **≥ 100**, supprime les plus anciens
  jusqu'à n'en laisser que **99** ;
- nettoie `replayName` : caractères interdits remplacés par `_`, puis
  `Trim('.')` ;
- ajoute `"_" + DateTime.Now.ToString("{0:yyyy.MM.dd-HH.mm.ss}") + ".rep"` ;
- appelle `SaveReplayFile`.

Chemin réel sur l'installation observée :

```
%USERPROFILE%\AppData\LocalLow\Uncapped Games\Battle Aces\AutoSaveReplays
```

`Application.persistentDataPath` correspond à ce dossier `LocalLow` pour
l'application retail.

### 3.4 Écriture du fichier

`Replay.SaveReplayFile` (`0x183DDE500`) :

- si `_gameData` est nul : `LogWarning("Cannot save a replay because there
  isn't one available")` et retourne `false` ;
- ouvre
  `FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite,
  FileShare.Read, 4096, false, FileOptions.None)` ;
- `SetLength(0)` pour tronquer un fichier existant ;
- `WriteToStream` puis dispose ;
- retourne `true` ; toute exception est journalisée en `LogError`.

`WriteToStream` (`0x183DDD5B0`) reconstruit un `GamePb.Replay` neuf à partir
de `_gameData` et de `_replayInputActions`, puis l'écrit dans le
`DeflateStream`. Le fichier est donc autonome : il contient la config de
partie et toutes les entrées, sans dépendance au serveur.

---

## 4. Stockage et nommage

| Élément | Valeur |
|---|---|
| Dossier | `AutoSaveReplays` sous `persistentDataPath` |
| Constante | `Replay.ReplayFolder = "AutoSaveReplays"` |
| Limite | `Replay.MaxAutoSaveReplays = 100` |
| Nom | `<alliance1>-vs-<alliance2>[...]-build-<build>_<date>.rep` |
| Date | `yyyy.MM.dd-HH.mm.ss` |
| Caractères interdits | remplacés par `_` |
| Purge | au-delà de 100 fichiers, on en garde 99 avant d'écrire le nouveau |

Le nom est **lisible** mais pas unique par construction : deux parties
terminées dans la même seconde écraseraient le même chemin. La date à la
seconde rend le cas rare ; il n'y a pas de compteur ni de GUID.

---

## 5. Chargement d'un replay

### 5.1 Aucun navigateur retail

**Prouvé** :

- `Replay.LoadReplayFromFile` (`0x183DDDAB0`) ouvre un `FileStream` puis
  appelle `LoadFromStream`, mais **aucun appelant direct** n'a été trouvé ;
- le client ne contient pas de classe `ReplayBrowser` ;
- `ReplayUI` est un **overlay in-game** (`ReplayUI.prefab`), pas un sélecteur
  de fichiers ;
- l'asset `GameplayDebug_ToggleReplayUI.asset` suggère un déclenchement de
  debug, pas un parcours utilisateur ;
- `MatchPlayerProfileVM.IsReplay` et `MatchResultModel.IsReplay` existent,
  mais ne prouvent pas un écran de chargement de replay local.

**Conclusion** : le build `37822` sait **lire** un `.rep` et **afficher** le
lecteur, mais le chemin de sélection d'un fichier n'est pas exposé dans
l'interface retail analysée. Les seuls chemins qui atteignent
`LoadFromStream` sont le smoke test et `LoadReplayFromFile` (sans appelant
retrouvé).

### 5.2 Entrée `RGameReplayFileState`

`RGameSingleton+RGameReplayFileState.TransitionIn` (`0x183DF48B0`) :

- lit `VariableRegister.Instance.ReplayFiles` (`+0x280`), un `string[]` ;
- pour chaque entrée, `Path.Combine(Application.streamingAssetsPath, entry)` ;
- passe la liste à `RunSmokeTestReplayUpdate`.

Cette entrée dépend de la variable `ReplayFiles`. Le parseur de ligne de
commande (`RGameConfigCommandLineLoader.ParseVariableArguments`, `0x3795520`)
ne retient que les arguments de forme `--nom valeur` ; `ParseAliases`
(`0x37957A0`) fait une **comparaison octet par octet, sensible à la casse**,
avec le littéral `-frontoverride`. `ReadVariables` (`0x6AF170`) est un
**stub partagé `ret 0`**, mais `global-metadata.dat` contient les littéraux
exacts utilisés par les variables :

| Variable | Littéral | Index metadata |
|---|---|---:|
| `ReplayFiles` | `ReplayFiles` | 13952 |
| `ReplayStartFrame` | `ReplayStartFrame` | 13955 |
| `ReplayEndFrame` | `ReplayEndFrame` | 13951 |
| `ReplaySmokeTest` | `ReplaySmokeTest` | 13954 |

La forme correcte est donc **exactement** `--ReplayFiles <chemin>` (casse
incluse), et non `-replayfiles`. Preuve : `global-metadata.dat` (string
literals) + comparaison case-sensitive de `ParseAliases`.

### 5.3 Entrée `RGameReplaySmokeTestState`

`RGameSingleton+RGameReplaySmokeTestState.TransitionIn` (`0x183DF4BD0`) :

```
Path.Combine(Application.streamingAssetsPath, "SmokeTestReplay")
Directory.GetFiles(dir, "*.rep")
log "Starting replay smoke test number of files: {0}"
-> RunSmokeTestReplayUpdate
```

`RunSmokeTestReplayUpdate.MoveNext` (`0x183DF8D30`) parcourt les fichiers :

1. si le tableau est vide, `Application.Quit(2)` ;
2. logue `Load replay: `, ouvre un `FileStream` ;
3. `Replay.LoadFromStream` ;
4. lit `ReplayStartFrame` (`+0x288`) et `ReplayEndFrame` (`+0x290`) ;
5. `ShouldCapture(start, end)` valide les bornes :
   - `-1` / `-1` → pas de capture, `endFrame = Replay.FrameCount` ;
   - `end == -1` → capture jusqu'à `Replay.FrameCount` ;
   - sinon capture de `start` à `end` ;
6. chemin capture : vitesse 1×, `Pause`, `Seek(start)`, marqueurs optionnels,
   CSV `replay_markers_{yyyyMMdd_HHmmss}.csv` avec l'en-tête
   `RenderedFrameCount,FrameCount,SimFrameCount,<markers>`, une ligne par
   frame Unity ;
7. chemin lecture simple : `PlaybackSpeed = ProfilingOutput ? 1.0f : 16.0f`,
   `Play`, `SpectatorPlayerViewEnabled = true` ;
8. fin à `CurrentFrame == endFrame`, puis `Completed replay: `.

Attention : le CSV de marqueurs n'est écrit **que** si `ShouldCapture` est
vrai. Avec les valeurs par défaut `-1` / `-1`, le smoke test joue à 16× et
n'écrit aucun CSV. Dans le build observé, `ProfilingOutput` est faux et
`ShouldCapture` retourne faux : le smoke test joue donc à **16×**. Le patch
`replay_patch.mjs` neutralise le saut `0x183DF92A7` (`je` → `nop nop`) pour
forcer **1×**, tout en laissant les boutons de vitesse de
`UIInGameReplayController` utilisables.

### 5.4 Procédure opérationnelle actuelle

Le nom d'argument est **prouvé** (`--ReplaySmokeTest`) ; le lanceur patché
reste le chemin le plus simple :

```bat
rem FrontEmu doit tourner : le login est obligatoire
serveur\frontemu\lancer_replay.bat
serveur\frontemu\lancer_replay.bat "C:\...\AutoSaveReplays\mon.rep"
```

Le lanceur :

1. vide `Battle Aces_Data\StreamingAssets\SmokeTestReplay` de ses `.rep` ;
2. y copie le replay demandé (ou le plus récent de `AutoSaveReplays`) ;
3. lance `Battle Aces.exe` directement, sans émulateur Steam ;
4. attache `replay_patch.mjs` et applique deux patchs mémoire :
   - `0x183DEC8F6` : force la branche `RGameReplaySmokeTestState` ;
   - `0x183DF92A7` : force la vitesse 1×.

Le premier patch évite de dépendre du lancement (`--ReplaySmokeTest` est
prouvé, mais le chemin par argument exige un login complet) ; le second est
nécessaire parce que la vitesse par défaut est 16×.

Revalidation observée : `Starting replay smoke test number of files: 1`,
`Load replay: ...`, `Completed replay: ...`, puis fermeture automatique.
**12 289 frames** ont été lues à 1×.

### 5.5 `Replay.Load` pour un fichier

`Replay.LoadFromStream` (`0x183DDD390`) fait, dans l'ordre :

```
new DeflateStream(stream, Decompress, leaveOpen: false)
new CodedInputStream(deflate)
new GamePb.Replay()
replay.ReadRawMessage(codedInput)
Replay.Load(replay.GameData, profile: null, playerHandle: null,
            shouldAutoSave: false, replayInputs: replay.InputActions)
Replay.Play(this._playbackSpeed)
```

`Replay.Load` est la même méthode que pour une partie vivante, avec deux
différences : `shouldAutoSave` est faux et la liste d'actions est fournie.
Elle réinitialise l'état, remplit `_replayInputActions` et positionne
`LastFrame` depuis `Simulation._currentPresentedFrame`.

**Limite** : `Load` ne crée pas la simulation. Les seuls appels prouvés à
`Simulation.CreateGame` depuis le code replay sont :

| Méthode | Adresse | Rôle |
|---|---:|---|
| `Replay.CreateReplayGame` | `0x183DDC960` | création pour un replay |
| `Replay.CreateSpectatorGame` | `0x183DDCA20` | création pour le mode spectateur |
| `Replay.BeginSpectate` | `0x183DDCCB0` | `CreateGame` puis `Play`/`GoLive` |
| `Replay+ReadyReplayState.Update` | `0x183DDEF40` | `CreateGame(_gameData, callback, recordFrames: true)` |
| `GameServerIntegration.ProcessJoinedGame` | `0x183E50EBE`, `0x183E50F2E` | partie live / replay serveur |

`CreateReplayGame` et `CreateSpectatorGame` ont des **corps prouvés** :
`Simulation.CreateGame(_gameData, callback, recordFrames: false)`. Aucun
appelant direct n'est trouvé dans ce build ; `BeginSpectate` (`0x3DDCCB0`)
appelle directement `CreateGame` → `Play(speed)` → `GoLive()`.

Le chemin d'un `.rep` fichier est **prouvé** :
`LoadFromStream` → `Load` → `Play(speed)` → `ChangeState(PlayReplayState)` ;
`ReadyReplayState.Update` appelle `CreateGame(_gameData, callback,
recordFrames: true)` à `0x3DDF07D`. `PlayReplayState.Update` fait
`StepTo(frame)` + `LockStepAdvanceFrame()` (→ `Simulation.PushSimMessage`).
Voir [`../RGame/fonctions/07_replay.md`](../RGame/fonctions/07_replay.md).

---

## 6. Parsing du replay

### 6.1 Côté client

Le client ne « parse » pas le fichier pour l'afficher : il le **décode** en
`GamePb.Replay`, charge `GameData` dans la simulation, puis rejoue les
`InputActions` frame par frame. Il n'y a pas de conversion intermédiaire en
JSON, ni de lecture des entités depuis le fichier pour le rendu : c'est la
simulation native qui produit l'état présenté.

### 6.2 Côté outils

`replay_dec.py` :

```
body = inflate_raw(open(path, "rb").read())
rep = game_pb.Replay(); rep.ParseFromString(body)
```

`inflate_raw` accepte :

| En-tête | Traitement |
|---|---|
| `1f 8b` | `gzip.decompress` |
| `78` | `zlib.decompress` |
| autre | `zlib.decompressobj(-15)` (DEFLATE brut) |

Le message obtenu expose `game_data` et `input_actions`. Le résumé affiche
le nombre d'armées, la carte, les entités et le nombre d'actions.

`export_replay.py` transforme ensuite ce message en JSON pour
`ReplayPlayer` : carte RLE, types d'unités, unités initiales, apparitions et
commandes. Ce JSON est une **reconstruction visuelle** : il ne contient pas
l'état exact de la simulation.

### 6.3 Ce qu'on peut et ne peut pas extraire

| Donnée | Disponible dans le `.rep` ? |
|---|---|
| Configuration de partie, carte, armées, decks | oui, via `GameData` |
| Entrées joueur frame par frame | oui, via `InputActions` |
| Date et build | non : seulement dans le nom du fichier auto-save |
| Points de vie / morts / projectiles | non |
| Ressources / production frame par frame | non (seulement les commandes) |
| Résultat final | non (à recalculer ou à déduire) |

---

## 7. Lecture et contrôle du playback

### 7.1 État interne

| Champ / propriété | Offset | Rôle |
|---|---:|---|
| `_gameData` | `+0x40` | configuration de la partie |
| `_playerHandle` | `+0x48` | handle du joueur local |
| `_timeProcessedCurrentFrame` | `+0x50` | ancre de temps pour l'avancement |
| `_replayInputActions` | `+0x58` | liste des actions par frame |
| `_hasPrerecordedInputActions` | `+0x60` | vrai pour un replay fichier |
| `_initialSpectatorArmyId` | `+0x64` | repli `31` |
| `_isCustomGame` | `+0x68` | partie custom |
| `_replayLockStepMode` | `+0x69` | mode lockstep |
| `LastFrame` | `+0x6C` | dernière frame enregistrée |
| `RecordedSimTickRate` | `+0x70` | 20 par défaut |
| `_playbackSpeed` | `+0x74` | vitesse de lecture |
| `_replayRunner` | `+0x78` | FSM du replay |
| `_playState` | `+0x80` | état « lecture » |
| `_seekingLiveState` | `+0x88` | état « retour au live » |
| `_readyingState` | `+0x90` | état « préparation » |
| `_seekingState` | `+0x98` | état « seek » |

Propriétés :

- `FrameCount` = `_replayInputActions.Count` (`0x183DDB470`) ;
- `CurrentFrame` = `Simulation._currentPresentedFrame` (`+0xAC`) ;
- `IsInActiveFrames` exclut la frame `-1` et `LastFrame` ;
- `UnscaledPlaybackTimeStepSeconds = 1 / RecordedSimTickRate` ;
- `ScaledPlaybackTimeStepSeconds = 1 / RecordedSimTickRate / PlaybackSpeed`.

### 7.2 `Reset`, `Play`, `Pause`

`Replay.Reset` (`0x183DDCAD0`) :

- `RecordedSimTickRate = 20` (`+0x70`) ;
- `PlaybackSpeed = 1.0` (`+0x74`) ;
- `_timeProcessedCurrentFrame = Time.time` (`+0x50`) ;
- poste `GameSpeedChangedSignal` si `_signalRouter` existe.

`Replay.Play(float)` (`0x183DDCB80`) :

- refuse une vitesse ≤ 0 : warning puis vitesse 1 ;
- fixe `_playbackSpeed` ;
- `ChangeState(_playState)`.

`PlayReplayState.TransitionIn` (`0x183DDF310`) initialise l'ancre de temps.
`PlayReplayState.Update` (`0x183DDF3C0`) :

```
step   = 1 / RecordedSimTickRate / PlaybackSpeed
écoulé = (Time.time - _timeProcessedCurrentFrame) / step
frames = floor(écoulé)
_timeProcessedCurrentFrame += frames * step
target = Simulation.CurrentPresentedFrame + frames
StepTo(target)
```

En mode lockstep (`+0x69`), une frame est retirée avant l'avancement, puis
`LockStepAdvanceFrame` est appelé si `StepTo` échoue.

### 7.3 `StepTo` et présentation

`Replay.StepTo` (`0x183DDD1C0`) :

```
Simulation.PresentRecordedFrame(_replayInputActions, targetFrame)
Simulation.PushSimMessage(inputActions courantes)
```

`Simulation.PresentRecordedFrame` (`0x183E65950`) utilise
`_replayFrameAllocatorsByAlliance` (`+0xD0`) pour charger la frame
enregistrée (`LoadRecordedFrame`, `0x183E65B90`) puis `PresentFrame`.

`ReplayFrameAllocator` n'est **pas** le format du `.rep` : c'est un cache
runtime paginé de frames de simulation.

| Élément | Valeur |
|---|---|
| Taille réservée par frame | `32768` octets |
| Pages | `NativeByteArrayAllocator`, `List<NativeSlice<byte>>` |
| Opérations | `AllocateNext`, `CanAllocate`, `Clear`, `Dispose` |

Il est rempli quand `Simulation.CreateGame` reçoit `recordFrames: true`
(replay ou spectateur), pas lors d'une partie live normale.

### 7.4 `Seek`, pas à pas et live

`Replay.Seek(int frame)` (`0x183DDCE00`) :

- poste `GameSpeedChangedSignal` ;
- vérifie `HasActiveGameConnectionInfo` ;
- borne la frame à `1 .. FrameCount - 1` ;
- écrit `SeekTo` (`+0x24`) et `PauseAfterSeek` (`+0x20`) dans
  `_seekingState` ;
- passe à `_seekingState`.

`SeekReplayState.Update` (`0x183DDF5A0`) appelle `StepTo` puis remet la
vitesse à 1 si `PauseAfterSeek`.

`Replay.StepForward` (`0x183DDCED0`) et `StepBackward` (`0x183DDCF10`) :
mettent en pause, puis appellent `Seek(CurrentFrame ± 1)`.

`Replay.GoLive` (`0x183DDCD80`) et `SeekingLiveReplayState` servent au
spectateur d'une partie encore en cours : on quitte le replay en arrière pour
revenir à la frame live.

### 7.5 Interface

`UIInGameReplayController` est l'overlay de lecture. Le prefab
`ReplayUI.prefab` (id `151`) contient :

- `Replays`, `ReplayStackedContainer` ;
- `ScrubberBar` avec `Buffered`, `Current` ;
- `RestartButton`, `PlayPauseButton`, `SpeedDualButtonContainer` ;
- `LiveButton`, `FoWCheckbox`, `LockCameraCheckbox` ;
- `ReplayPlayerDropdown`, `MinimizeButton` / `MaximizeButton`.

Le contrôleur expose `_playbackSpeeds`, `_liveLagThreshold`,
`_liveLagUITolerance`, les boutons play/pause/vitesse, le scrubber, le
dropdown de joueur spectaté et le bouton live. `LiveState` vaut
`Invalid`, `Live`, `ConsideredLive` ou `Behind`.

`UIInGameContent` référence l'overlay via `_replayUI` (`+0x90`) et
`_replayController` (`+0x98`). Voir [05_menus_et_ui.md](05_menus_et_ui.md).

### 7.6 Caméra et spectateur

`LockedSpectatorCamera` (`+0x30` : `_replayActions`) avance la caméra en
lisant les actions du replay, avec `FramesToPeekAhead` pour anticiper les
coupes. `SpectatorPlaybackSettings` règle :

- `MinPlaybackSpeed` (0,25–16) et `MaxPlaybackSpeed` (1–16) ;
- le pitch audio (`SfxPitchPlayback`, `MusicPitchPlayback`) ;
- la vitesse d'animation et de VFX ;
- `ReplayDistortion`.

Ces réglages sont appliqués par le lecteur, pas stockés dans le `.rep`.

---

## 8. Ce qui marche, ce qui ne marche pas

### 8.1 Marche

- Création automatique d'un `.rep` en fin de partie, avec nom lisible et
  purge à 100 fichiers.
- Relecture d'un `.rep` par `Replay.LoadFromStream` → `Play` → simulation
  native → HUD/overlay.
- Smoke test sur un dossier de `.rep`, avec CSV de marqueurs et fermeture
  automatique.
- Décodage hors client par `replay_dec.py` et export JSON par
  `export_replay.py`.
- Patch Frida reproductible pour forcer la branche smoke test et la vitesse
  1×.

### 8.2 Ne marche pas / n'existe pas

| Point | Constat |
|---|---|
| Options `--ReplayFiles`, `--ReplaySmokeTest`, `--ReplayStartFrame`, `--ReplayEndFrame` | variables **prouvées** et noms d'arguments **prouvés** (littéraux metadata 13952/13954/13955/13951, comparaison case-sensitive) ; l'ancienne forme `-replayfiles` (un tiret, minuscules) **ne marche pas** |
| Navigateur de replays retail | aucun `ReplayBrowser`, aucun appelant à `LoadReplayFromFile` |
| `ReplayUI` comme sélecteur de fichiers | c'est un overlay in-game |
| RPC de replay | aucun message dans `front_pb` |
| État complet dans le `.rep` | absent : seulement `GameData` + `InputActions` |
| Création de la simulation pour un `.rep` fichier | **prouvé** : `LoadFromStream` → `Load` → `Play` → `ChangeState(PlayReplayState)` ; `ReadyReplayState.Update` → `CreateGame(recordFrames: true)` à `0x3DDF07D` ; `Play`/`Seek.Update` → `StepTo` + `LockStepAdvanceFrame` |

### 8.3 Pièges

- **Ne pas confondre `FrameCount` et durée** : `FrameCount` est le nombre
  d'entrées d'input. À `RecordedSimTickRate = 20`, 12 289 frames représentent
  environ 10 min 14 s de temps simulé (12 289 / 20). Le calcul à 60 Hz
  (≈ 3 min 25) ne s'applique pas : `Reset` fixe `RecordedSimTickRate` à 20.
- **Ne pas confondre `ReplayFrameAllocator` et `.rep`** : le premier est un
  cache mémoire de frames de simulation, le second un protobuf compressé.
- **Ne pas réutiliser les adresses après mise à jour** : elles sont propres
  au build `37822`. `replay_patch.mjs` vérifie les octets d'origine et
  échoue proprement si le build change.
- **Le smoke test quitte l'application** (`Application.Quit(2)`) : ne pas le
  lancer dans un processus qu'on veut garder.
- **Le login doit avoir eu lieu** : la branche replay de
  `RGameInitialState.Update` n'est atteinte qu'après `login_response`.
- **Un `.rep` sans `GameData` ne peut pas être sauvegardé** :
  `SaveReplayFile` retourne `false` avec un warning.

---

## 9. Limites (registre : ../LEDGER/04_points_ouverts.md)

> **Statut** : limites de méthode, pas des TODO. Registre : [LEDGER/04](../LEDGER/04_points_ouverts.md).



1. ~~Quel état déclenche exactement `ReadyReplayState.Update` après
   `LoadFromStream` ?~~ **Résolu** : `Play(speed)` appelle
   `ChangeState(PlayReplayState)` ; `ReadyReplayState.Update` crée la
   simulation (`CreateGame`, `recordFrames: true`). Le détail est dans
   [`../RGame/fonctions/07_replay.md`](../RGame/fonctions/07_replay.md).
2. **`LastFrame` après chargement d'un fichier** : **prouvé** — `Load` écrit
   `LastFrame = inputs.Count - 1` ; `FrameCount` reste la référence pour la
   durée.
3. **`--ReplayFiles` avec un chemin absolu** : **prouvé** — l'argument est
   `--ReplayFiles` (casse exacte) ; `RGameReplayFileState` fait
   `Path.Combine(streamingAssetsPath, entry)`, et en .NET un second chemin
   absolu remplace le premier.
4. **Le replay live et le replay fichier partagent-ils le même FSM ?** Oui pour
   `Replay` (`Play` → `ChangeState(PlayReplayState)`) ; l'**ordre de création**
   diffère : live = `ProcessJoinedGame` → `CreateGame` → `Replay.Load` →
   `Play`/`GoLive` ; fichier = `LoadFromStream` → `Load` → `Play`, et
   `ReadyReplayState.Update` → `CreateGame(recordFrames: true)`. Les deux
   partagent `StepTo` + `LockStepAdvanceFrame`.
5. **Un replay peut-il être rejoué sans simulation native ?** Non pour le
   client retail. La reconstruction Unity 6 contourne le problème en
   reconstruisant les événements, pas en rejouant la simulation.

---

## 10. Index des preuves

| Adresse | Élément |
|---|---|
| `0x183DDB470` | `Replay.get_FrameCount` |
| `0x183DDB4C0` | `Replay.get_CurrentFrame` |
| `0x183DDBF50` | `Replay.Load` |
| `0x183DDBC80` | `Replay.Init` |
| `0x183DDC640` | `Replay.OnSimulationShutdown` |
| `0x183DDCFF0` | `Replay.ChangeState` |
| `0x183DDD2E0` | `Replay.LockStepAdvanceFrame` |
| `0x183DDE6D0` | `Replay.GenerateCrashMetadata` |
| `0x183DDC660` | `Replay.AddReplayInputActions` |
| `0x183DDC960` | `Replay.CreateReplayGame` |
| `0x183DDCA20` | `Replay.CreateSpectatorGame` |
| `0x183DDCAD0` | `Replay.Reset` |
| `0x183DDCB80` | `Replay.Play(float)` |
| `0x183DDCCB0` | `Replay.BeginSpectate` |
| `0x183DDCE00` | `Replay.Seek` |
| `0x183DDCED0` | `Replay.StepForward` |
| `0x183DDCF10` | `Replay.StepBackward` |
| `0x183DDD1C0` | `Replay.StepTo` |
| `0x183DDD390` | `Replay.LoadFromStream` |
| `0x183DDD5B0` | `Replay.WriteToStream` |
| `0x183DDDAB0` | `Replay.LoadReplayFromFile` |
| `0x183DDDC10` | `Replay.AutoSaveReplay` |
| `0x183DDE500` | `Replay.SaveReplayFile` |
| `0x183DDEF40` | `Replay+ReadyReplayState.Update` |
| `0x183DDF310` | `Replay+PlayReplayState.TransitionIn` |
| `0x183DDF3C0` | `Replay+PlayReplayState.Update` |
| `0x183DDF170` | `Replay+SeekingLiveReplayState.Update` |
| `0x183DDF5A0` | `Replay+SeekReplayState.Update` |
| `0x183E4FE70` | `GameServerIntegration.AutoSaveReplay` |
| `0x183E50DF1` | appel `Replay.Load` dans `ProcessJoinedGame` |
| `0x183E53486` | appel `Replay.AddReplayInputActions` |
| `0x183E65950` | `Simulation.PresentRecordedFrame` |
| `0x183E65B90` | `Simulation.LoadRecordedFrame` |
| `0x183E67540` | `Simulation.CreateGame` |
| `0x183DF48B0` | `RGameSingleton+RGameReplayFileState.TransitionIn` |
| `0x183DF4BD0` | `RGameSingleton+RGameReplaySmokeTestState.TransitionIn` |
| `0x183DF8D30` | `RunSmokeTestReplayUpdate.MoveNext` |

### Documentation liée

| Sujet | Fiche |
|---|---|
| Simulation native et `GameData` | [02_simulation_native.md](02_simulation_native.md) |
| HUD et `ReplayUI` | [05_menus_et_ui.md](05_menus_et_ui.md) |
| Outils d'analyse | [07_outils.md](07_outils.md) |
| Échecs et pièges | [08_echecs_et_pieges.md](08_echecs_et_pieges.md) |
| État et limites | [09_etat_et_limites.md](09_etat_et_limites.md) |
| Reconstruction visuelle Unity 6 | [`../../unity/REPLAY_FR.md`](../../unity/REPLAY_FR.md) |
| Procédure et patch Frida | [`../../serveur/frontemu/README_FR.md`](../../serveur/frontemu/README_FR.md) |

Retour à l'index : [README.md](README.md).
