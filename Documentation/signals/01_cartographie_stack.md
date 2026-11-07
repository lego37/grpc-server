# 01 — Cartographie de la stack

**Rôle** : inventaire complet du bus et des **86 types** de `Uncapped.Signals` :
champs, offsets, genre, rôle. C'est la référence pour écrire un `PostSignal` ou
un handler sans se tromper de type.

---

## 1. `Uncapped.SignalRouter` (le bus)

Fichier : `DiffableCs/RGame/Uncapped/SignalRouter.cs`.
Namespace : **`Uncapped`** (pas `Uncapped.Signals`).
Adresses : ctor `0x183E57DA0`, `PostSignal(Object)` `0x183E57C80`.

| Offset | Champ | Type | Preuve |
|---:|---|---|---|
| `+0x10` | `_typeLookup` | `Dictionary<Type, int>` | ctor `0x183E57DA0` (alloue `Dictionary<Type,int>` et stocke à `+0x10`) |
| `+0x18` | `_handlerCollections` | `List<IHandlerCollection>` | ctor (alloue `List<IHandlerCollection>` et stocke à `+0x18`) |

API (génériques) :

| Méthode | Résolution | VA |
|---|---|---|
| `AddSignalReceiver<TSignal>(Action<TSignal>)` | générique partagé | `0x1811F2090` (unique pour tous les `T`) |
| `PostSignal<TSignal>(TSignal)` | générique partagé, 11 variantes ABI | ex. `MapLoadedSignal` = `0x1811F3260` |
| `RemoveSignalReceiver<TSignal>(Action<TSignal>)` | générique partagé | `0x1811F4D00` (unique pour tous les `T`) |
| `PostSignal(object)` | non générique | `0x183E57C80` |

`SignalRouter` est créé par `RGameSingleton()` (`0x183DEA900` : `call
0x183E57DA0` à `0x183DEB53F`, stockage à `+0x238`) et exposé par
`RGameSingleton.get_SignalRouter` (RVA `0x3B10A10` → VA `0x183B10A10`).
`SteamInventory()` (`0x183E7E0B0` : `call 0x183E57DA0` à `0x183E7E38D`) en
crée **un second** pour ses propres événements Steam.

---

## 2. `SignalRouter+HandlerCollection<TSignal>` (une collection par type)

Fichier : même `SignalRouter.cs` (classe imbriquée privée).
Instanciation concrète de référence : `HandlerCollection<MapLoadedSignal>`
(groupe `RGame.dll/Uncapped/SignalRouter+HandlerCollection\`1[Uncapped/Signals/MapLoadedSignal]`).

| Offset | Champ | Type | Preuve |
|---:|---|---|---|
| `+0x10` | `_handlers` | `List<Action<TSignal>>` | `Handle` `0x1817E67A0` (`mov r9,[rax+0x10]`) ; `Add` `0x1817E63F0` |
| `+0x18` | `_pendingCollectionChanges` | `List<CollectionChange<TSignal>>` (créée à la demande) | `Add`/`Remove` (`lea rdi,[rcx+0x18]`) |
| `+0x20` | `_handlingCount` | `int` | `Handle` (`inc [rcx+0x20]` / `dec`) ; `Add`/`Remove` (`cmp [rcx+0x20],0`) |

Sous-types imbriqués (mêmes fichiers) :

| Type | Rôle | Détail |
|---|---|---|
| `CollectionChange<TSignal>` | élément de file | `Type` (`Add=0`/`Remove=1`) `@0x0`, `Handler` `Action<TSignal>` `@0x0` (struct `[IsReadOnly]`, générique) |
| `CollectionChange<TSignal>.ChangeType` | enum | `Add = 0`, `Remove = 1` |
| `IHandlerCollection` | interface non générique | `void Handle(object signal)` — implémentée explicitement par `HandlerCollection<T>` |

Méthodes concrètes (référence `MapLoadedSignal`) :

| Méthode | VA |
|---|---|
| `HandlerCollection<MapLoadedSignal>()` | `0x1817E71F0` |
| `Add(Action<MapLoadedSignal>)` | `0x1817E63F0` |
| `Remove(Action<MapLoadedSignal>)` | `0x1817E65F0` |
| `Handle(MapLoadedSignal)` | `0x1817E67A0` |
| `HandlePendingCollectionChanges()` | `0x1817E6BC0` |
| `IHandlerCollection.Handle(object)` | `0x1817E6980` |
| `ToString()` | `0x1817F7470` |

---

## 3. Les 86 types de `Uncapped.Signals`

Légende des genres : **S** = `struct`, **C** = `class`, **E** = `enum` imbriqué.
« vide » = aucune donnée (signal d'événement pur).

### 3.1 Cycle de vie de partie, chargement et session (16)

| Type | G | Champs (offset) | Rôle |
|---|---|---|---|
| `ResetSystemsAndManagersSignal` | S | vide | demande de `Reset(ResetMode)` global |
| `MapLoadedSignal` | S | `Map` `Map`@0x0 | carte prête |
| `ReadyToPlaySignal` | S | vide | simulation prête à jouer |
| `LoadedGameUISignal` | S | vide | UI de partie chargée |
| `InGameUICreatedSignal` | S | `CommandPanel`@0x0, `MinimapManager`@0x8, `ControlGroupPanel`@0x10 | UI de partie construite |
| `ShowInGameUISignal` | S | `PlayGameIntroAnimation` bool@0x0, `WaitForTutorialLoading` bool@0x1 | afficher l'UI de partie |
| `HideInGameUISignal` | S | vide | masquer l'UI de partie |
| `UIHideInGameSelectorSignal` | S | vide | fermer un sélecteur in-game |
| `PlayerCanIssueInputCommandsSignal` | S | vide | (dé)bloquer l'input joueur |
| `GameIntroCompletedSignal` | S | `TriggerEventName` string@0x0, `ValidGameMode` bool@0x8 | intro de partie terminée |
| `CountdownFinishedSignal` | S | vide | décompte terminé |
| `PlayCinematicSignal` | S | vide | lancer la cinématique |
| `CinematicFinishedSignal` | C | vide | cinématique terminée |
| `MainMenuEntryPopupFlowStateSignal` | S | `State` `FlowState`@0x0 | état du popup d'entrée du menu |
| `FlowState` | E | `Started = 0`, `Stopped = 1` | état ci-dessus |
| `EnterCustomGameLobbySignal` | S | vide | entrer dans un lobby custom |

### 3.2 Connexion, matchmaking et prédiction (7)

| Type | G | Champs | Rôle |
|---|---|---|---|
| `GameConnectionLost` | S | vide | connexion de partie perdue |
| `GameConnectionRestablished` | S | vide | connexion rétablie |
| `GameConnectionActionReceiveDelayed` | S | vide | réception des actions différée |
| `GameConnectionActionReceiveRestored` | S | vide | réception restaurée |
| `JoiningGameSignal` | S | `GameMode` `GameMode`@0x0 | jonction d'une partie |
| `PredictJoiningGameSignal` | S | `GameMode` `GameMode`@0x0 | prédiction « jonction en cours » |
| `PredictJoiningGameFailedSignal` | S | vide | prédiction de jonction échouée |

### 3.3 Économie, expansion, capacité (5)

| Type | G | Champs | Rôle |
|---|---|---|---|
| `CapacityInitializedSignal` | S | `CapacityComponent`@0x0 | capacité initialisée |
| `CapacityReleaseSignal` | S | `CapacityComponent`@0x0 | capacité libérée |
| `ExpansionBuiltSignal` | S | `EntityId` uint@0x0 | expansion construite |
| `InsufficientResourcesSignal` | S | `AbilityId` uint@0x0, `InsufficientHealth`@0x4, `InsufficientPrimaryResource`@0x5, `InsufficientSecondaryResource`@0x6, `InsufficientSupply`@0x7 | ressources insuffisantes |
| `InvalidUnitPlacementSignal` | S | `AbilityId` uint@0x0, `Position` `Vector3`@0x4 | placement invalide |

### 3.4 Combat, unités, labels, lumières, couleurs (12)

| Type | G | Champs | Rôle |
|---|---|---|---|
| `AddPresentationLabelSignal` | S | `EntityId` uint@0x0, `Label` `CachedLabel<PresentationLabelType>`@0x4 | ajouter un label de présentation |
| `HealthComponentInitializedSignal` | S | `EntityId` uint@0x0, `HealthComponent`@0x8 | composant santé initialisé |
| `HealthPresenterInitializedSignal` | S | `EntityId` uint@0x0, `Timeline` `HealthPresentationLabelCondition[]`@0x8, `ImmunityLabel` `IntKey<PresentationLabel>`@0x10, `HitLabel` `IntKey<PresentationLabel>`@0x14 | présentation santé initialisée |
| `RegisterKillStreakSignal` | S | `TargetUnitType` `IntKey<UnitType>`@0x0 | enregistrer une série de kills |
| `RegisterTimelineSignal` | S | `EventOwner` `IEventOwner`@0x0 | enregistrer une timeline |
| `LightRequestSignal` | S | `Light`@0x0, `Duration` `Nullable<float>`@0x8, `EntityId` uint@0x10, `Priority` int@0x14 | demande de lumière |
| `ValidatedLightSignal` | S | `Light`@0x0, `Duration` `Nullable<float>`@0x8, `OwnerId` uint@0x10 | lumière validée |
| `LocalArmyChangedSignal` | S | `ArmyId` uint@0x0, `AllianceId` uint@0x4, `PerspectiveChanged` bool@0x8, `Perspective` `Perspective`@0xC | armée locale changée |
| `PerspectiveArmyColorsChangedSignal` | S | vide | couleurs d'armée changées |
| `CosmeticArmyColorsLoadedSignal` | S | `ArmyId` uint@0x0, `ArmyColors` `CosmeticArmyColors`@0x8 | couleurs cosmétiques chargées |
| `SelectedArmyColorUnitSignal` | S | `SelectedUnit` `SelectArmyColorPreviewUnitItemModel`@0x0 | unité de preview couleur sélectionnée |
| `GameSpeedChangedSignal` | S | `GameSpeed` float@0x0 | vitesse de jeu changée |

### 3.5 VFX, audio, emotes, sprays (12)

| Type | G | Champs | Rôle |
|---|---|---|---|
| `LooseVFXSignal` | S | `VFX` `VisualEffect`@0x0, `Position` `Vector3`@0x8, `Direction` `Nullable<Vector3>`@0x14, `HitMaterial` `Nullable<int>`@0x24, `Speed` `Nullable<float>`@0x2C, `Lifetime` `Nullable<float>`@0x34, `Radius` `Nullable<float>`@0x3C | VFX non attaché |
| `RootedVFXSignal` | S | `VFX`@0x0, `Root` `Transform`@0x8, `SimID` uint@0x10, `EventOwnerId` `Id`@0x14, `OwnerConfig` `EntityConfig`@0x18, `Delay` float@0x20, `AllowPostDead` bool@0x24, `Direction`@0x28, `Speed`@0x38, `Lifetime`@0x40, `Target` `Unit`@0x48, `Endpoint` `Vector3`@0x50 | VFX attaché à une racine |
| `ClearRootedVFXSignal` | S | `SimId` uint@0x0, `EventOwnerId` `Id`@0x4, `Root` `Transform`@0x8, `Delay` float@0x10 | nettoyer les VFX attachés |
| `PrewarmVFXSignal` | S | `VFX` `VisualEffect`@0x0 | préchauffer un VFX |
| `SpawnPrefabSignal` | S | `EventConfig` `DeathSpawnPrefabEventConfig`@0x0, `EventOwner` `IEventOwner`@0x8, `Velocity` `Nullable<Vector3>`@0x10 | spawner un prefab d'événement |
| `LooseAudioSignal` | S | `AudioOwner`@0x0, `AudioContainer`@0x8, `AudioChannelType`@0x10, `SoundEventType`@0x14 | son non attaché |
| `PlayerMusicSelectionChangedSignal` | S | `SelectionItem` `IngameMusicTrackVM`@0x0 | piste musicale choisie |
| `PreviewMusicTrackChangedSignal` | S | `PreviewItem` `IngameMusicTrackVM`@0x0 | preview de piste changée |
| `EmoteSignal` | S | `Player` `SimPlayer`@0x0, `Index` uint@0x8 | emote jouée |
| `RegisterEmoteSignal` | S | `EmoteDisplay` `UIEmoteDisplay`@0x0 | enregistrer un affichage d'emote |
| `UnregisterEmoteSignal` | S | `EmoteDisplay` `UIEmoteDisplay`@0x0 | désenregistrer |
| `SpraySignal` | S | `SprayPlayer` `SimPlayer`@0x0, `Position` `Vector3`@0x8 | spray posé |

### 3.6 UI, navigation, tooltips, chargement (11)

| Type | G | Champs | Rôle |
|---|---|---|---|
| `UIBackSignal` | S | vide | retour arrière UI |
| `UIModalPopupDisplay` | S | `Visible` bool@0x0 | afficher/masquer un modal |
| `HideAbilityTooltipSignal` | S | vide | masquer l'infobulle d'aptitude |
| `ShowAbilityTooltipSignal` | S | `AbilityGroup`@0x0, `HotKeyName` string@0x8, `ArmyId` uint@0x10, `EntityId` uint@0x14, `UnitType` `IntKey<UnitType>`@0x18 | afficher l'infobulle complète |
| `ShowAbilityTooltipSignalSimple` | S | `AbilityGroupNameText` string@0x0 | infobulle simplifiée |
| `UIIntelligenceBarVisibilitySignal` | S | `Player` `SimPlayer`@0x0, `IsVisible` bool@0x8 | barre d'intelligence visible |
| `DragAndDropStartedSignal` | S | vide | début de drag & drop |
| `CycleLoadingScreenTipSignal` | S | `CycleForward` bool@0x0 | faire tourner l'astuce de chargement |
| `ShowLoadingScreenSignal` | S | `LoadingScreenGameMode` `GameMode`@0x0 | afficher l'écran de chargement |
| `HideLoadingScreenSignal` | S | vide | masquer l'écran de chargement |
| `UIObjectRequestSignal<T>` | S | `Callback` `Action<T>`@0x0 | demande d'objet UI typé |

### 3.7 Post-game, progression, boutique (12)

| Type | G | Champs | Rôle |
|---|---|---|---|
| `UIPostGameFlowSignal` | S | `Next` `PostGameScreens`@0x0 | écran post-game suivant |
| `PostGameScreens` | E | `None=0`, `MatchResult=1`, `ProvingGroundsRewards=2`, `LeaguePromotion=3`, `QuestProgress=4`, `BattlePassRewards=5`, `AdditionalRewardsGranted=6`, `End=7` | énumération ci-dessus |
| `UIPostGameFlowEndSignal` | S | vide | flux post-game terminé |
| `UIPostGamePopUpDismissSignal` | S | `ShouldClaimReward` bool@0x0 | fermer un popup post-game |
| `UIPostGamePGUnitChoiceSelectedSignal` | S | `SelectedUnit` `IntKey<UnitType>`@0x0 | unité Proving Grounds choisie |
| `UIPostGamePGRewardDismissSignal` | S | vide | **mort** (voir §5) |
| `UIPostGamePGUnitChoicePopupSignal` | S | `Unit1` `IntKey<UnitType>`@0x0, `Unit2` `IntKey<UnitType>`@0x4 | **mort** (voir §5) |
| `UIShopRewardUnlockContinueSignal` | S | vide | continuer après déblocage boutique |
| `UIShopRewardUnlockEquipSignal` | S | vide | équiper l'objet débloqué |
| `SelectedBundleItemChangedSignal` | S | `SelectedModel` `BundleItemPreviewModel`@0x0 | item de bundle sélectionné |
| `SelectedProgressionRewardItemChangedSignal` | S | `RewardItem` `ProgressionRewardItemRuntime`@0x0 | récompense de progression sélectionnée |
| `AnyRecommendedDeckSelectedSignal` | S | vide | deck recommandé sélectionné |

### 3.8 FTUE, tutoriels, debug (5)

| Type | G | Champs | Rôle |
|---|---|---|---|
| `StartFTUESignal` | S | vide | démarrer le FTUE |
| `QuitFTUESignal` | S | vide | quitter le FTUE |
| `UITutorialBotMatchDialogDismissSignal` | S | vide | fermer le dialogue bot-match |
| `DebugDrawPopupTextSignal` | S | `Text` string@0x0, `StartPos` `Vector3`@0x8 | texte de debug au-dessus d'un point |
| `ToggleDynamicResolutionTuningSignal` | S | vide | basculer le tuning de résolution dynamique |

### 3.9 Survol et entrées (6)

| Type | G | Champs | Rôle |
|---|---|---|---|
| `PointerStartHoverPlayerDeckUnitSignal` | S | `UnitEntityConfig` `EntityConfig`@0x0, `ArmyId` uint@0x8 | survol d'une unité du deck joueur |
| `PointerEndHoverPlayerDeckUnitSignal` | S | vide | fin de survol |
| `PointerStartHoverUnitDeckSlotSignal` | S | `UnitDeckSlotVM`@0x0 | survol d'un slot de deck |
| `PointerEndHoverUnitDeckSlotSignal` | S | vide | fin de survol de slot |
| `PingStartInputSignal` | S | `PingType` `IntKey<PingType>`@0x0 | début d'un ping |
| `SprayStartInputSignal` | S | vide | début d'un spray |

### 3.10 Total

| Catégorie | Types |
|---|---:|
| Cycle de vie / session | 16 |
| Connexion / matchmaking | 7 |
| Économie / capacité | 5 |
| Combat / unités / labels | 12 |
| VFX / audio / emotes | 12 |
| UI / tooltips / chargement | 11 |
| Post-game / boutique | 12 |
| FTUE / debug | 5 |
| Survol / entrées | 6 |
| **Total** | **86** |

Couverture vérifiée par
`python -u _audit_roadmap_types.py Uncapped.Signals` →
`TOTAL 86 types, 0 absents de la documentation`.

---

## 4. Qui héberge le bus

| Porteur | Champ / accès | Preuve |
|---|---|---|
| `RGameSingleton` | crée `SignalRouter`, expose `get_SignalRouter` | ctor `0x183DEA900`, getter VA `0x183B10A10` |
| `SteamInventory` | routeur **interne** séparé | ctor `0x183E7E0B0`, `Reset` `0x183E7F470` |
| `IGameDependenciesProvider.SignalRouter` | fourni aux systèmes/services de jeu | voir [`../systems/03_dependances_et_services.md`](../systems/03_dependances_et_services.md) |
| `IMenuDependenciesProvider.SignalRouter` | fourni aux ViewModels / écrans | voir [`../ui_menus/`](../ui_menus/README.md) |

---

## 5. Signaux déclarés mais absents du binaire

| Type | Occurrences dans `il2cpp.json` | Verdict |
|---|---:|---|
| `UIPostGamePGRewardDismissSignal` | **0** | code mort (aucune méthode, aucun `TypeInfo`, aucun `MethodInfo`) |
| `UIPostGamePGUnitChoicePopupSignal` | **0** | code mort |

Preuve : `Select-String -Path il2cpp.json -Pattern <type> -SimpleMatch | Measure-Object`
→ 0. Détails et conséquences :
[`services/12_signaux_morts_et_generiques.md`](services/12_signaux_morts_et_generiques.md).

---

## 6. Signaux génériques

| Type | Usage | Preuve |
|---|---|---|
| `UIObjectRequestSignal<T>` | `UIObjectAccessorComponent<T>` / `UIObjectInstanceAccessorComponent<T>` : `HandleUIObjectRequest(UIObjectRequestSignal<T>)` + `Callback` | `DiffableCs/RGame/Uncapped/UI/UIObjectAccessorComponent<T>.cs` ; 678 occurrences `UIObjectRequestSignal` dans `il2cpp.json`, dont `HandlerCollection<UIObjectRequestSignal<object>>` |

Les signaux génériques n'ont **pas** de `MethodInfo` par `T` dans
`methodInfoPointers` : l'appel générique passe le contexte par `rgctx`. C'est
documenté comme limite de la méthode de scan (voir
[`07_pieges_et_limites.md`](07_pieges_et_limites.md) §3).

---

## 7. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`services/01_signalrouter.md`](services/01_signalrouter.md)
- [`services/02_handler_collection.md`](services/02_handler_collection.md)