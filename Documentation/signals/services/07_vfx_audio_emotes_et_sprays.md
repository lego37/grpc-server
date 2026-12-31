# services/07 — VFX, audio, emotes et sprays (12 types)

**Namespace** : `Uncapped.Signals`.
**État** : **complet**.

> Ces signaux sont des **messages** ; leur consommation (pool, GPU instancié,
> mixage) est décrite dans [`../../vfx/`](../../vfx/README.md) et
> la documentation audio (LOT-07, à venir).

---

## 1. `LooseVFXSignal`

- **Champs** : `VFX` `VisualEffect` @0x0, `Position` `Vector3` @0x8,
  `Direction` `Nullable<Vector3>` @0x14, `HitMaterial` `Nullable<int>` @0x24,
  `Speed` `Nullable<float>` @0x2C, `Lifetime` `Nullable<float>` @0x34,
  `Radius` `Nullable<float>` @0x3C.
- **Post** : `TracerSystem.PlayHit(VisualEffect, Vector3, Vector3, int?, float?)` (`0x183C604E0`).
- **Add** : `InstancedVFXSystem.InstancedVFXSystem(IGameDependenciesProvider)` (`0x183C28130`).
- **Note** : impact de tracer non attaché ; les `Nullable` sont optionnels.

## 2. `RootedVFXSignal`

- **Champs** : `VFX` @0x0, `Root` `Transform` @0x8, `SimID` uint @0x10,
  `EventOwnerId` `Id` @0x14, `OwnerConfig` `EntityConfig` @0x18,
  `Delay` float @0x20, `AllowPostDead` bool @0x24,
  `Direction` `Nullable<Vector3>` @0x28, `Speed` `Nullable<float>` @0x38,
  `Lifetime` `Nullable<float>` @0x40, `Target` `Unit` @0x48,
  `Endpoint` `Vector3` @0x50.
- **Post** : `InstancedVFXEventConfig.Trigger(EventContext)` (`0x183BDA960`),
  `TracerSystem.ProcessState(TracerSystem.TracerState)` (`0x183C61C90`).
- **Add** : `InstancedVFXSystem..ctor` (`0x183C28130`).
- **Note** : VFX attaché à une racine (unité/bâtiment) ; `AllowPostDead`
  autorise le post-mortem.

## 3. `ClearRootedVFXSignal`

- **Champs** : `SimId` uint @0x0, `EventOwnerId` `Id` @0x4,
  `Root` `Transform` @0x8, `Delay` float @0x10.
- **Post** : `ClearAttachedVFXEventConfig.Trigger(EventContext)` (`0x183BBC670`).
- **Add** : `InstancedVFXSystem..ctor` (`0x183C28130`).

## 4. `PrewarmVFXSignal`

- **Champs** : `VFX` `VisualEffect` @0x0.
- **Post** : `UnitManager.OnUnitFinishLoading(IntKey<UnitType>)` (`0x183C06930`).
- **Add** : `InstancedVFXSystem..ctor` (`0x183C28130`).
- **Note** : préchauffe le pool quand une unité finit de charger.

## 5. `SpawnPrefabSignal`

- **Champs** : `EventConfig` `DeathSpawnPrefabEventConfig` @0x0,
  `EventOwner` `IEventOwner` @0x8, `Velocity` `Nullable<Vector3>` @0x10.
- **Post** : `DeathSpawnPrefabEventConfig.Trigger(EventContext)` (`0x183BD0200`).
- **Add** : `DeathSpawnPrefabSystem.DeathSpawnPrefabSystem(IGameDependenciesProvider)` (`0x183C17480`).

## 6. `LooseAudioSignal`

- **Champs** : `AudioOwner` @0x0, `AudioContainer` @0x8,
  `AudioChannelType` @0x10, `SoundEventType` @0x14.
- **Post** : `UIAudioEventConfig.IUIEventConfig.Trigger(UIEventContextData)` (`0x183C7F450`).
- **Add** : `AudioManager.Init(AudioSourceManager, IGameDependenciesProvider, Simulation)` (`0x183B343B0`).
- **Note** : son non attaché (UI ou one-shot) ; le conteneur décrit le son.

## 7. `PlayerMusicSelectionChangedSignal`

- **Champs** : `SelectionItem` `IngameMusicTrackVM` @0x0 (propriété get-only).
- **Post** : `IngameMusicTrackVM.OnMusicTrackSelectionChanged(bool)` (`0x183D15F80`),
  `IngameMusicTrackVM.ResetMusicSelection()` (`0x183D16420`).
- **Add** : `IngameMusicSelectionVM.Initialize()` (`0x183D13C50`).
- **Rmv** : `IngameMusicSelectionVM.Release()` (`0x183D14320`).

## 8. `PreviewMusicTrackChangedSignal`

- **Champs** : `PreviewItem` `IngameMusicTrackVM` @0x0 (propriété get-only).
- **Post** : `IngameMusicTrackVM.OnStartPreviewMusicTrack()` (`0x183D15C70`).
- **Add / Rmv** : `IngameMusicSelectionVM` (`0x183D13C50` / `0x183D14320`).

## 9. `EmoteSignal`

- **Champs** : `Player` `SimPlayer` @0x0, `Index` uint @0x8 (propriétés get-only).
- **Post** : `UIPerformEmoteButton.PerformEmote()` (`0x183C81500`),
  `Simulation.HandleUICommands(InputActions)` (`0x183E668E0`).
- **Add** : `EmoteSystem.EmoteSystem(IGameDependenciesProvider)` (`0x183C220E0`),
  `GameServerIntegration.Init(...)` (`0x183E4CDB0`).

## 10. `RegisterEmoteSignal`

- **Champs** : `EmoteDisplay` `UIEmoteDisplay` @0x0.
- **Post** : `UIEmoteDisplay.Initialize()` (`0x183C80D90`).
- **Add** : `EmoteSystem..ctor` (`0x183C220E0`).
- **Note** : l'UI s'enregistre auprès du système d'emotes.

## 11. `UnregisterEmoteSignal`

- **Champs** : `EmoteDisplay` `UIEmoteDisplay` @0x0.
- **Post** : `UIEmoteDisplay.Release()` (`0x183C80E40`).
- **Add** : `EmoteSystem..ctor` (`0x183C220E0`).

## 12. `SpraySignal`

- **Champs** : `SprayPlayer` `SimPlayer` @0x0, `Position` `Vector3` @0x8.
- **Post** : `SprayGroundCaster.ProcessMapInput(UnitSelectionSet, Vector3, bool)` (`0x1837A8CE0`),
  `Simulation.HandleUICommands(InputActions)` (`0x183E668E0`).
- **Add** : `SpraySystem.SpraySystem(IGameDependenciesProvider)` (`0x183C4D230`),
  `GameServerIntegration.Init(...)` (`0x183E4CDB0`).

---

## Réimplémentation (code propre)

```csharp
public readonly struct LooseVFXSignal
{
    public readonly VisualEffect VFX;
    public readonly Vector3 Position;
    public readonly Vector3? Direction;
    public readonly int? HitMaterial;
    public readonly float? Speed;
    public readonly float? Lifetime;
    public readonly float? Radius;
}

public readonly struct RootedVFXSignal
{
    public readonly VisualEffect VFX;
    public readonly Transform Root;
    public readonly uint SimID;
    public readonly Id EventOwnerId;
    public readonly EntityConfig OwnerConfig;
    public readonly float Delay;
    public readonly bool AllowPostDead;
    public readonly Vector3? Direction;
    public readonly float? Speed;
    public readonly float? Lifetime;
    public readonly Unit Target;
    public readonly Vector3 Endpoint;
}

public readonly struct ClearRootedVFXSignal
{
    public readonly uint SimId;
    public readonly Id EventOwnerId;
    public readonly Transform Root;
    public readonly float Delay;
}

public readonly struct PrewarmVFXSignal { public readonly VisualEffect VFX; }
public readonly struct SpawnPrefabSignal
{
    public readonly DeathSpawnPrefabEventConfig EventConfig;
    public readonly IEventOwner EventOwner;
    public readonly Vector3? Velocity;
}
public readonly struct LooseAudioSignal
{
    public readonly AudioOwner AudioOwner;
    public readonly AudioContainer AudioContainer;
    public readonly AudioChannelType AudioChannelType;
    public readonly SoundEventType SoundEventType;
}
public readonly struct PlayerMusicSelectionChangedSignal { public IngameMusicTrackVM SelectionItem { get; } }
public readonly struct PreviewMusicTrackChangedSignal { public IngameMusicTrackVM PreviewItem { get; } }
public readonly struct EmoteSignal
{
    public SimPlayer Player { get; }
    public uint Index { get; }
}
public readonly struct RegisterEmoteSignal   { public readonly UIEmoteDisplay EmoteDisplay; }
public readonly struct UnregisterEmoteSignal { public readonly UIEmoteDisplay EmoteDisplay; }
public readonly struct SpraySignal
{
    public readonly SimPlayer SprayPlayer;
    public readonly Vector3 Position;
}
```

> Les `Nullable<T>` du dump sont rendus en `T?` ; l'ABI et la taille
> correspondent (voir offsets).

---

## Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `InstancedVFXSystem` s'abonne aux 4 signaux VFX | prouvé | `0x183C28130` (4 entrées `add`) |
| `GameServerIntegration.Init` écoute `Emote` et `Spray` | prouvé | `0x183E4CDB0` |
| champs et `Nullable` | prouvé | `DiffableCs` |

État : **complet**.

---

## Voir aussi

- [`../../vfx/03_evenements_et_eventowner.md`](../../vfx/03_evenements_et_eventowner.md)
- [`../../vfx/04_visual_effect_manager_et_pool.md`](../../vfx/04_visual_effect_manager_et_pool.md)
- [`../../cosmetiques/08_emotes_et_sprays.md`](../../cosmetiques/08_emotes_et_sprays.md)