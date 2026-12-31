# 03 — Dépendances

**Rôle** : dire **qui possède** le routeur, **qui publie**, **qui écoute**, et
de quoi chaque couche dépend. Les listes exhaustives par signal sont en
[`fonctions/04_carte_producteurs_consommateurs.md`](fonctions/04_carte_producteurs_consommateurs.md) ;
ici on donne la vue d'ensemble.

---

## 1. Propriété du bus

```text
RGameSingleton
  └─ SignalRouter _signalRouter            (créé par RGameSingleton(), 0x183DEA900)
       ├─ Dictionary<Type,int> _typeLookup            +0x10
       └─ List<IHandlerCollection> _handlerCollections +0x18
            └─ HandlerCollection<T> (une par type abonné)
                 ├─ List<Action<T>> _handlers                +0x10
                 ├─ List<CollectionChange<T>> _pending...     +0x18 (lazy)
                 └─ int _handlingCount                        +0x20

SteamInventory
  └─ SignalRouter (instance séparée, 0x183E7E0B0)
```

| Consommateur | Accès | Preuve |
|---|---|---|
| Systèmes (`Uncapped.Systems.*`) | `IGameDependenciesProvider.SignalRouter` | voir [`../systems/03_dependances_et_services.md`](../systems/03_dependances_et_services.md) |
| Services de jeu (`Simulation`, `UnitManager`, `MapManager`, `ArmyColorsManager`, `AudioManager`, ...) | injecté / champ | étiquettes `Init(...)` / constructeurs |
| UI / ViewModels | `IMenuDependenciesProvider.SignalRouter` | voir [`../ui_menus/`](../ui_menus/README.md) |
| `SteamInventory` | instance interne | ctor `0x183E7E0B0` |

---

## 2. Couches et sens des dépendances

```text
Uncapped.Signals  (86 types : données pures)
      ▲  (référence de type)
      │
Uncapped.SignalRouter  (mécanisme, aucune dépendance aux signaux)
      ▲
      │
Producteurs  (Simulation, GameServerIntegration, FrontServerIntegration,
              casters, EventConfig, contrôleurs d'UI, objectifs...)
      │  PostSignal<S>
      ▼
Abonnés  (systèmes, managers, panneaux UI, contrôleurs d'état, objectifs...)
```

**Règle de dépendance** : `Uncapped.Signals` ne référence **que** des types de
données du jeu (composants, assets, ViewModels, Unity). Il **ne référence jamais**
`SignalRouter`, un système ou un service. Ce sont les producteurs/abonnés qui
dépendent du bus, pas l'inverse.

---

## 3. Dépendances par famille de signaux

| Famille | Types | Dépend de (types portés) | Producteurs principaux | Abonnés principaux |
|---|---|---|---|---|
| Cycle de vie / session | `ResetSystemsAndManagers`, `MapLoaded`, `ReadyToPlay`, `LoadedGameUI`, `InGameUICreated`, `Show/HideInGameUI`, `UIHideInGameSelector`, `PlayerCanIssueInputCommands`, `GameIntroCompleted`, `CountdownFinished`, `PlayCinematic`, `CinematicFinished`, `MainMenuEntryPopupFlowState`, `EnterCustomGameLobby` | `Map`, `CommandPanel`, `MinimapManager`, `ControlGroupPanel`, ViewModels | `RGameSingleton` états FSM, `MapManager`, `UIGameController`, `GameServerIntegration`, `ObjectiveOwner`, `Replay`, `VideoPlayerCanvasController` | `UIGameController`, `InGameTimelineController`, `CameraController`, `OverlayCanvasController`, `UIPostGameController`, `ObjectiveController`, `UIMenuTutorialController` |
| Connexion / matchmaking | `GameConnection*`, `JoiningGame`, `PredictJoiningGame*` | `GameMode` | `GameServerIntegration`, `FrontServerIntegration`, `CustomGameLobbyManager`, `FriendVM` | `RGameSingleton` états FSM, `UIGameConnectionStatus`, `ConcedeFlowUIController` |
| Économie / capacité | `Capacity*`, `ExpansionBuilt`, `InsufficientResources`, `InvalidUnitPlacement` | `CapacityComponent`, `AbilityId`, `Vector3` | `CapacityComponent`, `ExpansionCreatedSystem`, `PlaceUnitAbilityCaster`, `Simulation`, `AbilityButtonAction` | `CapacitySystem`, `AlertEventCreator`, `CommandPanel`, `UIPlayerFunds`, `MapSystem` |
| Combat / unités / labels | `AddPresentationLabel`, `Health*`, `RegisterKillStreak`, `RegisterTimeline`, `Light*`, `LocalArmyChanged`, `PerspectiveArmyColorsChanged`, `CosmeticArmyColorsLoaded`, `SelectedArmyColorUnit`, `GameSpeedChanged` | `HealthComponent`, `PresentationLabel`, `Light`, `UnitType`, `SimPlayer`, `EntityConfig` | `Unit`, `HealthComponent`, `HealthTimeline`, `LightEventConfig`, `LightLimiterSystem`, `Simulation`, `ArmyColorsManager`, `UnitManager`, `Replay`, `GameServerIntegration` | `HealthSystem`, `PresentationLabelsSystem`, `RepresentativeSystem`, `LightSystem`, `KillStreakSystem`, `TimelineSystem`, `FundSystem`, `MapSystem`, `TimeSystem`, `FogOfWarManager`, `UnitManager`, `UIPingController` |
| VFX / audio / emotes | `LooseVFX`, `RootedVFX`, `ClearRootedVFX`, `PrewarmVFX`, `SpawnPrefab`, `LooseAudio`, `PlayerMusicSelectionChanged`, `PreviewMusicTrackChanged`, `Emote`, `Register/UnregisterEmote`, `Spray` | `VisualEffect`, `AudioOwner`, `AudioContainer`, `UIEmoteDisplay`, `SimPlayer` | `TracerSystem`, `InstancedVFXEventConfig`, `ClearAttachedVFXEventConfig`, `UnitManager`, `DeathSpawnPrefabEventConfig`, `UIAudioEventConfig`, `IngameMusicTrackVM`, `UIPerformEmoteButton`, `Simulation`, `SprayGroundCaster` | `InstancedVFXSystem`, `DeathSpawnPrefabSystem`, `AudioManager`, `IngameMusicSelectionVM`, `EmoteSystem`, `SpraySystem` |
| UI / tooltips / chargement | `UIBack`, `UIModalPopupDisplay`, `Hide/ShowAbilityTooltip*`, `UIIntelligenceBarVisibility`, `DragAndDropStarted`, `CycleLoadingScreenTip`, `Show/HideLoadingScreen`, `UIObjectRequestSignal<T>` | ViewModels, `AbilityGroup`, `SortingLayer`… | `NavigationStack`, `AbilityButtonAction`, `ControlGroupButtonAction`, `SelectHQButton`, `DragAndDropVM`, `UIIntelligenceBar`, `VideoPlayerCanvasController`, `RGameSingleton` FSM, `OverlayCanvasController` | `AbilityTooltip`, `AbilityButtonAction`, `UIBackListenerComponent`, `ShowUIObjectNode`, `ObjectiveOwner`, `UIIntelligenceBar`, `OverlayCanvasController`, `UIPostGameController` |
| Post-game / progression / boutique | `UIPostGame*`, `UIShopRewardUnlock*`, `SelectedBundleItemChanged`, `SelectedProgressionRewardItemChanged`, `AnyRecommendedDeckSelected` | ViewModels, `IntKey<UnitType>`, `BundleItemPreviewModel` | `UIPostGameController`, `ProvingGroundsMatchResultVM`, `BattlepassPostGameVM`, `QuestProgressVM`, `MatchResultVM`, `RewardGrantedDialogVM`, `LeaguePromotionVM`, `ProvingGroundsUnitChoiceDialogVM`, `UIShopRewardUnlockVM`, `BundlePreviewVM`, `ProgressionVM` | `RGameMainListenerStack`, `UIPostGameController+BasePostGameFSMState`, `UIPostGameController`, `BundlePreviewVM`, `ProgressionVM`, `BattlepassFinalRewardVM` |
| FTUE / debug | `StartFTUE`, `QuitFTUE`, `UITutorialBotMatchDialogDismiss`, `DebugDrawPopupText`, `ToggleDynamicResolutionTuning` | aucun / texte | `UIOptionsMenu`, `UIFTUEQuitButton`, `TutorialBotMatchScreenVM` | `RGameSingleton` états tutoriel, `UIMenuTutorialController`, `DebugDrawSystem`, `DynamicResolutionSystem` |
| Survol / entrées | `PointerStart/EndHover*`, `PingStartInput`, `SprayStartInput` | `EntityConfig`, `UnitDeckSlotVM` | `UIPlayerDeckUnit`, `UnitDeckSlotVM`, `CommandPanel`, `PingButtonVM`, `UICosmeticAbilities` | `UIPlayerDeck`, `UIIntelligenceBar`, `InGamePlayerProfileDataVM`, `MatchResultVM`, `UnitSelector`, `UIPingController` |

---

## 4. Dépendances techniques

| Dépendance | Usage | Contrainte |
|---|---|---|
| `System.Type` | clé de `_typeLookup` | un type = une collection ; pas d'héritage de signal |
| `System.Collections.Generic.Dictionary` | `_typeLookup` | lookup O(1) par hash de `Type` |
| `System.Collections.Generic.List` | `_handlerCollections`, `_handlers`, `_pendingCollectionChanges` | ordre d'insertion garanti par `List<T>` |
| `System.Action<T>` | handler typé | delegate fort (pas de `WeakReference`) |
| `object` / boxing | uniquement `PostSignal(object)` | unbox vérifié, `InvalidCastException` si mauvais type |
| Unity | aucun (le routeur est du C# pur) | les **types portés** peuvent référencer Unity (`Light`, `Transform`, `VisualEffect`, `Vector3`) |

---

## 5. Ce qui dépend de quoi — vérification

- `Uncapped.Signals` ne contient **aucun** appel à `SignalRouter` : les 84
  fichiers sont des déclarations de types. Preuve : `DiffableCs` (corps vides,
  aucune méthode métier) ; `_il2cpp_type_refs.py SignalRouter` ne renvoie que
  `RGameSingleton`, `SteamInventory` et 2 méthodes de ceux-ci.
- Les producteurs/abonnés sont dans **RGame.dll** (et `Assembly-CSharp` pour
  quelques scripts) : `_signals_map.tsv` ne contient aucune entrée hors de ces
  assemblies.
- Les signaux **morts** (`UIPostGamePGRewardDismiss`, `UIPostGamePGUnitChoicePopup`)
  n'ont **ni** producteur **ni** abonné : voir
  [`services/12_signaux_morts_et_generiques.md`](services/12_signaux_morts_et_generiques.md).

---

## 6. Voir aussi

- [`fonctions/04_carte_producteurs_consommateurs.md`](fonctions/04_carte_producteurs_consommateurs.md)
- [`02_flux_execution.md`](02_flux_execution.md)
- [`../systems/03_dependances_et_services.md`](../systems/03_dependances_et_services.md)