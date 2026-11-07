# services/06 — Combat, unités, labels, lumières et couleurs (12 types)

**Namespace** : `Uncapped.Signals`.
**État** : **complet**.

---

## 1. `AddPresentationLabelSignal`

- **Champs** : `EntityId` uint @0x0, `Label` `CachedLabel<PresentationLabelType>` @0x4.
- **Post** :
  `Unit.TriggerUnitHitsAnother(Unit, Unit, bool, IReadOnlySimFrameComponentBuffers)` (`0x183BFF0B0`),
  `HealthSystem.Sim_FrameUpdatedEvent(object, FrameUpdatedEventArgs)` (`0x183C271E0`),
  `RepresentativeSystem.PromoteToRep(IEventOwner, bool)` (`0x183C46FC0`),
  `RepresentativeSystem.Simulation_FrameUpdatedEvent(object, FrameUpdatedEventArgs)` (`0x183C478F0`).
- **Add** : `PresentationLabelsSystem.PresentationLabelsSystem(IGameDependenciesProvider)` (`0x183C39DA0`).
- **Note** : quatre producteurs différents ajoutent des labels (dégâts, santé,
  représentativité) ; un seul consommateur, le cache de labels.

## 2. `HealthComponentInitializedSignal`

- **Champs** : `EntityId` uint @0x0, `HealthComponent` @0x8.
- **Post** : `HealthComponent.IInitializeHandler.Initialize()` (`0x183BADC20`).
- **Add** : `HealthSystem.HealthSystem(IGameDependenciesProvider)` (`0x183C25D30`).

## 3. `HealthPresenterInitializedSignal`

- **Champs** : `EntityId` uint @0x0, `Timeline` `HealthPresentationLabelCondition[]` @0x8,
  `ImmunityLabel` `IntKey<PresentationLabel>` @0x10, `HitLabel` `IntKey<PresentationLabel>` @0x14.
- **Post** : `HealthTimeline.IInitializeHandler.Initialize()` (`0x183B1C020`).
- **Add** : `HealthSystem.HealthSystem(IGameDependenciesProvider)` (`0x183C25D30`).
- **Note** : `HealthSystem` reçoit les deux signaux (composant + présentation)
  et câble les barres de vie sur l'entité.

## 4. `RegisterKillStreakSignal`

- **Champs** : `TargetUnitType` `IntKey<UnitType>` @0x0.
- **Post** : `UnitManager.OnUnitFinishLoading(IntKey<UnitType>)` (`0x183C06930`).
- **Add** : `KillStreakSystem.KillStreakSystem(IGameDependenciesProvider)` (`0x183C2DB70`).
- **Note** : enregistre le type d'unité dont les kills alimentent la série.

## 5. `RegisterTimelineSignal`

- **Champs** : `EventOwner` `IEventOwner` @0x0.
- **Post** : `TimelineEventConfig.Trigger(EventContext)` (`0x183BE4290`).
- **Add** : `TimelineSystem.TimelineSystem(IGameDependenciesProvider)` (`0x183C50350`).

## 6. `LightRequestSignal`

- **Champs** : `Light` @0x0, `Duration` `Nullable<float>` @0x8,
  `EntityId` uint @0x10, `Priority` int @0x14.
- **Post** : `LightEventConfig.Trigger(EventContext)` (`0x183BDC2C0`).
- **Add** : `LightLimiterSystem.LightLimiterSystem(IGameDependenciesProvider)` (`0x183C32DE0`).
- **Note** : demande « allumer cette lumière N secondes, priorité P » ;
  `LightLimiterSystem` arbitre.

## 7. `ValidatedLightSignal`

- **Champs** : `Light` @0x0, `Duration` `Nullable<float>` @0x8, `OwnerId` uint @0x10.
- **Post** : `LightLimiterSystem.LimitEntityLightsBasedOnPriority()` (`0x183C33C10`).
- **Add** : `LightSystem.LightSystem(IGameDependenciesProvider)` (`0x183C35650`).
- **Note** : réponse du limiteur ; `LightSystem` applique `Light.enabled`.

## 8. `LocalArmyChangedSignal`

- **Champs** : `ArmyId` uint @0x0, `AllianceId` uint @0x4,
  `PerspectiveChanged` bool @0x8, `Perspective` `Perspective` @0xC.
- **Post** : `Simulation.OnPlayerJoined(SimPlayer)` (`0x183E64A60`),
  `Simulation.SetSpectatorArmyId(uint)` (`0x183E661B0`).
- **Add** (13) : `ConcedeFlowUIController` (`0x183B43590`),
  `ControlGroupPanel.Create()` (`0x183B46880`),
  `UnitSelector.Init(...)` (`0x183BECBB0`),
  `FundSystem..ctor` (`0x183C252C0`), `MapSystem..ctor` (`0x183C36540`),
  `SpawnWorkerSystem..ctor` (`0x183C4B8E0`), `TimeSystem..ctor` (`0x183C50E90`),
  `UICosmeticAbilities.Initialize()` (`0x183C7FF00`),
  `InGamePlayerProfileDataVM.Initialize()` (`0x183C83D90`),
  `UIPingController.Initialize()` (`0x183C86480`),
  `FogOfWarManager.Init(...)` (`0x183D9E680`),
  `ArmyColorsManager.Init(...)` (`0x183E57F70`),
  `CameraController.Create()` (`0x183E9C170`).
- **Rmv** (4) : `ConcedeFlowUIController` (`0x183B43E40`),
  `UICosmeticAbilities` (`0x183C80240`), `InGamePlayerProfileDataVM` (`0x183C84070`),
  `UIPingController` (`0x183C86540`).
- **Note** : signal **le plus écouté** avec `UIBackSignal` ; il dit « l'armée
  locale (ou le spectateur) a changé », avec la perspective.

## 9. `PerspectiveArmyColorsChangedSignal`

- **Champs** : vide.
- **Post** : `ArmyColorsManager.OnLocalArmyChanged(LocalArmyChangedSignal)` (`0x183E58820`).
- **Add** : `MinimapManager.IInitializeHandler.Initialize()` (`0x183B4CB80`),
  `UnitManager.Init(...)` (`0x183C05790`),
  `HealthSystem.HealthSystem(...)` (`0x183C25D30`).
- **Rmv** : `MinimapManager.IReleaseHandler.Release()` (`0x183B4D070`).
- **Note** : `ArmyColorsManager` **relaie** `LocalArmyChangedSignal` en
  changement de couleurs ; c'est un exemple de signal → signal.

## 10. `CosmeticArmyColorsLoadedSignal`

- **Champs** : `ArmyId` uint @0x0, `ArmyColors` `CosmeticArmyColors` @0x8
  (propriétés get-only).
- **Post** : `ArmyColorsManager.SetArmyColorCosmetic(uint, IntKey<CosmeticItem>)` (`0x183E59320`).
- **Add** : `UnitManager.Init(...)` (`0x183C05790`),
  `MapSystem.MapSystem(...)` (`0x183C36540`).
- **Note** : après chargement asynchrone des couleurs cosmétiques ; les unités
  et la carte les appliquent.

## 11. `SelectedArmyColorUnitSignal`

- **Champs** : `SelectedUnit` `SelectArmyColorPreviewUnitItemModel` @0x0.
- **Post** :
  `SelectArmyColorPreviewUnitItemVM.OnPerformedAction(InputAction.CallbackContext)` (`0x183C9D1F0`),
  `SelectArmyColorPreviewUnitVM.Initialize()` (`0x183C9E080`),
  `SelectArmyColorPreviewUnitVM.OnSelectNextUnit(bool)` (`0x183C9E510`).
- **Add** : `SelectArmyColorPreviewUnitVM.Initialize()` (`0x183C9E080`).
- **Rmv** : `SelectArmyColorPreviewUnitVM.Release()` (`0x183C9E2E0`).

## 12. `GameSpeedChangedSignal`

- **Champs** : `GameSpeed` float @0x0.
- **Post** (8) :
  `Replay.set_PlaybackSpeed(float)` (`0x183DDB740`),
  `Replay.Reset()` (`0x183DDCAD0`), `Replay.GoLive()` (`0x183DDCD80`),
  `Replay.Pause()` (`0x183DDCF50`),
  `Replay+SeekingLiveReplayState.TransitionIn()` (`0x183DDF0C0`),
  `Replay+SeekingLiveReplayState.Update()` (`0x183DDF170`),
  `Replay+SeekingLiveReplayState.TransitionOut()` (`0x183DDF250`),
  `GameServerIntegration.ProcessInputActions(InputActions, bool)` (`0x183E52D30`).
- **Add** : `InstancedVFXSystem..ctor` (`0x183C28130`),
  `MapSystem..ctor` (`0x183C36540`), `TimeSystem..ctor` (`0x183C50E90`),
  `RGameSingleton.Init()` (`0x183DE6B00`).
- **Note** : la vitesse est pilotée par le replay **et** par l'input joueur ;
  `TimeSystem` propage le `timeScale` aux présentateurs.

---

## Réimplémentation (code propre)

```csharp
public readonly struct AddPresentationLabelSignal
{
    public readonly uint EntityId;
    public readonly CachedLabel<PresentationLabelType> Label;
}
public readonly struct HealthComponentInitializedSignal
{
    public readonly uint EntityId;
    public readonly HealthComponent HealthComponent;
}
public readonly struct HealthPresenterInitializedSignal
{
    public readonly uint EntityId;
    public readonly HealthPresentationLabelCondition[] Timeline;
    public readonly IntKey<PresentationLabel> ImmunityLabel;
    public readonly IntKey<PresentationLabel> HitLabel;
}
public readonly struct RegisterKillStreakSignal { public readonly IntKey<UnitType> TargetUnitType; }
public readonly struct RegisterTimelineSignal   { public readonly IEventOwner EventOwner; }
public readonly struct LightRequestSignal
{
    public readonly Light Light;
    public readonly float? Duration;
    public readonly uint EntityId;
    public readonly int Priority;
}
public readonly struct ValidatedLightSignal
{
    public readonly Light Light;
    public readonly float? Duration;
    public readonly uint OwnerId;
}
public readonly struct LocalArmyChangedSignal
{
    public readonly uint ArmyId;
    public readonly uint AllianceId;
    public readonly bool PerspectiveChanged;
    public readonly Perspective Perspective;
}
public readonly struct PerspectiveArmyColorsChangedSignal { }
public readonly struct CosmeticArmyColorsLoadedSignal
{
    public uint ArmyId { get; }
    public CosmeticArmyColors ArmyColors { get; }
}
public readonly struct SelectedArmyColorUnitSignal
{
    public readonly SelectArmyColorPreviewUnitItemModel SelectedUnit;
}
public readonly struct GameSpeedChangedSignal { public readonly float GameSpeed; }
```

Chaîne `LocalArmyChanged → PerspectiveArmyColorsChanged` (dans
`ArmyColorsManager.OnLocalArmyChanged`) :

```csharp
private void OnLocalArmyChanged(LocalArmyChangedSignal s)
{
    ApplyArmyColors(s.ArmyId, s.AllianceId);
    _signalRouter.PostSignal(new PerspectiveArmyColorsChangedSignal());
}
```

---

## Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `LocalArmyChanged` : 13 abonnés / 4 retraits | prouvé | `_signals_map.tsv` |
| `GameSpeedChanged` : 8 producteurs | prouvé | `_signals_map.tsv` |
| relais `LocalArmyChanged → PerspectiveArmyColorsChanged` | prouvé | `0x183E58820` (les deux signaux) |
| champs | prouvé | `DiffableCs` |

État : **complet**.

---

## Voir aussi

- [`../systems/02_economie.md`](../../systems/03_dependances_et_services.md)
- [`../systems/03_dependances_et_services.md`](../../systems/03_dependances_et_services.md)
- [`../vfx/`](../../vfx/README.md)