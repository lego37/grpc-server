# 11 — Scènes et chargement

**Rôle** : documenter **ce qui se charge** au démarrage pour Steam, dans quel
ordre, et quelles scènes sont concernées.

Preuves : `Documentation/ui_menus/02_boot.md` (ordre de `RGameInit.Start`),
`UncappedSteamRemoteStorageSync.InitializeAll` `0x183E92110`,
`UncappedSteamManager.Initialize` `0x183E91C10`,
`UncappedSteamFriends.Initialize` `0x183E733A0`,
`SteamRichPresence.Init` `0x183E8E3D0`, `GameCreatedEvent` /
`SimulationShutdownEvent`.

---

## 1. Chaîne de scènes

```text
level0 / RGameInit.unity
  (splash, intro, RGameInit)
    │  RGameInit.Start
    ├─ [3] UncappedSteamRemoteStorageSync.InitializeAll()
    ├─ [5] Tables.LoadAllPreMenuTable() / LoadAll()
    ├─ [7] LocalizationSettings.GetInitializationOperation()
    ├─ [8] UIPrefabTable.DebugLoadAllUI()
    ├─ [9] PersistentManagersSO
    └─ [10] RGameManagers (additive)
              ├─ UIMenuCanvas
              ├─ UIPopupCanvas
              ├─ UIDialogCanvasLayer
              ├─ UINotificationCanvas
              ├─ UIGameCanvas
              ├─ UIOverlayCanvas
              ├─ UIPostGameCanvas
              ├─ UIGameScreenInputCanvas
              ├─ UIVideoPlayerCanvas
              └─ UIDebugCanvas
                    │
                    ▼
              RGameMenuScene (menu)
                    ├─ Hangar / UnitPreviewRT
                    ├─ MenuSceneManager
                    └─ écrans (deck, shop, battlepass) à la demande
```

Preuve de l'ordre : `ui_menus/02_boot.md` §3 (étape 3 =
`UncappedSteamRemoteStorageSync.InitializeAll()`).

---

## 2. Où Steam s'initialise

| Étape | Composant | Preuve |
|---|---|---|
| très tôt (natif) | `SteamClient.Init(2820350)` | `reseau_et_steam/06` §2 |
| boot | `UncappedSteamRemoteStorageSync.InitializeAll()` | `RGameInit.Start` étape 3 |
| boot | `SteamInventory.Init()` | `0x183E7E6F0` |
| managers | `UncappedSteamManager.Initialize()` | `0x183E91C10` |
| managers | `UncappedSteamFriends.Initialize()` | `0x183E733A0` |
| boucle | `SteamInventory.RunCallbacks()` | `0x183E7FCA0` |

`SteamClient.Init` est appelé **avant** `SteamInventory.Init` : sans client,
les callbacks ne sont jamais délivrés (voir [02](02_initialisation_et_callbacks.md)).

---

## 3. `RGameInit.Start` et Steam

La séquence extraite de `ui_menus/02_boot.md` :

| Ordre | Appel | Lien Steam |
|---:|---|---|
| 1 | `StartInitializationRecording("Start")` | — |
| 2 | `_introFlowController.SetFlowGraph(Flow)` | — |
| 3 | **`UncappedSteamRemoteStorageSync.InitializeAll()`** | Cloud |
| 4 | reset `Timing` / Animancer | — |
| 5 | `Tables.LoadAllPreMenuTable()` + `LoadAll()` | tables de données |
| 6 | `LargeGroupAudioTable` | — |
| 7 | `LocalizationSettings.GetInitializationOperation()` | `SteamLocaleSelector` |
| 8 | `UIPrefabTable.DebugLoadAllUI()` | catalogue UI |
| 9 | `_managersSceneSO.LoadAssetAsync()` | — |
| 10 | `RGameManagers` (additive) | managers Steam |
| 11 | préchargement des unités | — |
| 12 | `_loadingFinish = true` | — |

### 3.1 Conséquence

- le Cloud Steam est synchronisé **avant** les tables et le menu ;
- la locale est choisie **après** l'init de la localisation, via
  `SteamLocaleSelector` ;
- `RGameManagers` contient `UncappedSteamManager`, qui s'initialise à son tour.

---

## 4. `GameCreated` / `SimulationShutdown`

`UncappedSteamManager.Initialize` (`0x183E91C10`) s'abonne à :

```text
_simulation.GameCreatedEvent        += OnGameCreated
_simulation.SimulationShutdownEvent += OnSimulationShutdown
_signalRouter.Subscribe<SteamDefinitionsUpdatedSignal>(OnSteamDefinitionsUpdated)
```

| Événement | Effet |
|---|---|
| `GameCreatedEvent` | présence « en partie » |
| `SimulationShutdownEvent` | retour menu (`EnterMainMenu`) |
| `SteamDefinitionsUpdatedSignal` | `UpdateSteamInventoryCBTOnlyFlag` |

La partie elle-même se déroule dans une **scène de map** (`GameSceneType.Map`),
chargée par le matchmaking/game, pas par le menu.

---

## 5. Scènes et rich presence

| Situation | Méthode | Statut |
|---|---|---|
| menu | `SteamRichPresence.EnterMainMenu()` | `AtMainMenu` |
| file 1v1 | `Queue1v1()` | `InQueue1v1` |
| file 2v2 | `Queue2v2()` | `InQueue2v2` |
| file 2vAI | `Queue2vAI()` | `InQueue2vAI` |
| partie 1v1 | `Playing1v1()` | `Playing1v1` |
| partie 2v2 | `Playing2v2()` | `Playing2v2` |
| partie 1vAI | `Playing1vAI()` | `Playing1vAI` |
| partie 2vAI | `Playing2vAI()` | `Playing2vAI` |
| lobby custom | `InCustomGameLobby()` | `InCustomGameLobby` |
| custom 1v1 | `Playing1v1CustomGame()` | `Playing1v1_Custom` |
| custom 2v2 | `Playing2v2CustomGame()` | `Playing2v2_Custom` |
| tutoriel | `PlayingTutorial()` | `PlayingTutorial` |
| spectateur | `Spectating()` | `Spectating` |

---

## 6. Remote storage au boot

`InitializeAll` est appelé **une seule fois** au démarrage (étape 3). Il :

1. initialise chaque `SteamRemoteFile` ;
2. valide les quotas (`ValidateQuotaUsages`) ;
3. en cas d'erreur, `ResetAll()`.

Les fichiers sont ensuite lus/écrits à la demande (`Read`/`Write`), pas au boot.

---

## 7. Scènes liées dans les autres docs

| Scène / sujet | Fiche |
|---|---|
| `RGameInit`, `RGameManagers`, `RGameMenuScene` | [`../ui_menus/02_boot.md`](../ui_menus/02_boot.md) |
| Hangar + `UnitPreviewRT` | [`../deck_unite/09_scene_hangar_et_preview_rt.md`](../deck_unite/09_scene_hangar_et_preview_rt.md) |
| cartes et HDRP | [`../HDRP/03_scenes_et_cartes.md`](../HDRP/03_scenes_et_cartes.md) |
| battlepass (scène de menu) | [`../warpath/07_ui_et_scenes.md`](../warpath/07_ui_et_scenes.md) |

---

## 8. Pièges

| Piège | Réalité |
|---|---|
| charger Steam après les tables | `InitializeAll` est avant |
| menu dans `level0` | il est dans `RGameManagers`/`RGameMenuScene` |
| `SteamClient.Init` managé | il est natif/très tôt |
| `RunCallbacks` dans `RGameInit` | c'est une boucle par frame |
| Cloud après le menu | il est synchronisé au boot |
| confondre scène de menu et scène de map | deux `GameSceneType` |

## 9. Vérifications

```powershell
Select-String -Path 'E:\Battle Aces (Beta)\work\Documentation\ui_menus\02_boot.md' -Pattern 'InitializeAll|RGameManagers|RGameMenuScene'
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E92110 0x183E91C10 0x183E733A0
```

Voir aussi : [02_initialisation_et_callbacks.md](02_initialisation_et_callbacks.md),
[08_remote_storage.md](08_remote_storage.md),
[09_amis_richpresence_et_join.md](09_amis_richpresence_et_join.md).