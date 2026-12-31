# 16 — `RangePreviewSystem`

**Identité** : `Uncapped.Systems.RangePreviewSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/RangePreviewSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem`, `IDisposable`.

**Adresses** : constructeur `0x183C40940`, `Dispose` `0x183C44130`,
`Reset` `0x183C443F0`, `Sim_FrameUpdatedEvent` (dans le fichier),
`RenderCombinedDecal` (`RenderGraphContext, TextureHandle`),
`OnPlacingPreviewChanged`, `UpdateBlockPreviews`, `UpdateEnablePreviews`,
`CullRangePreviews`, `CleanAllPreviews`, `TryRemovePreview`,
`CleanupRangePreviewVisual`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il affiche les **aperçus de portée** (attaque, placement autorisé/interdit) sous
forme de **décalques plein écran calculés en compute shader** et injectés dans
le `RenderGraph` HDRP.

Il **possède** : les listes d'aperçus (`_attackPreviews`, `_placeEnablePreviews`,
`_placeBlockPreviews`), le `ComputeBuffer` d'instances, le pass
`RenderCombinedDecal`, le culling par frustum.
Il **ne possède pas** : la décision de portée (simulation), le pool de prefabs
(`RangePreviewPool`), les couleurs (settings).

---

## 2. Cartographie

### 2.1 Constantes et IDs shader

```csharp
public const int MaxRangePreviewCountPerAlliance = 400;
private const float ThreadGroupDimention = 8;

static readonly int DBufferTextureId;          // _DBufferTexture
static readonly int UnitCountId;               // _UnitCount
static readonly int UnitRangePreviewBufferId;  // _UnitRangePreviewBuffer
static readonly int DecalColorId;              // _DecalColor
static readonly int DecalLayerMaskId;          // _DecalLayerMask
static readonly int BorderColorId;             // _BorderColor
static readonly int OuterBorderWidthId;        // _OuterBorderWidth
static readonly int InnerCircleWidthId;        // _InnerCircleWidth
static readonly int InnerCircleColorId;        // _InnerCircleColor
static readonly int InnerRadialTextureId;      // _InnerRadialTexture
static readonly int OuterRadialTextureId;      // _OuterRadialTexture
static readonly int RotationSpeedId;           // _RotationSpeed
static readonly int RadialTilingId;            // _RadialTiling
static readonly int RenderingWorldSpaceYRangeId;// _RenderingWorldSpaceYRange
static readonly int AngleFadeId;               // _AngleFade
static readonly int GlobalFadeId;              // _GlobalFade
```

### 2.2 Champs

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_cachedUnitLabels` | `ComponentBuffer<CachedLabelSet<UnitLabelType>>` |
| `+0x18` | `_attackPreviews` | `ComponentBuffer<TrackedRangePreview>` |
| `+0x20` | `_placeEnablePreviews` | `ComponentBuffer<TrackedRangePreview>` |
| `+0x28` | `_placeBlockPreviews` | `ComponentBuffer<TrackedRangePreview>` |
| `+0x30` | `_friendlyRangePreviewPreCull` | `List<Vector3>` |
| `+0x38` | `_enemyRangePreviewPreCull` | `List<Vector3>` |
| `+0x40` | `_friendlyRangePreviews` | `Vector3[]` |
| `+0x48` | `_enemyRangePreviews` | `Vector3[]` |
| `+0x50` | `_friendlyPreviewCount` | `int` |
| `+0x54` | `_enemyPreviewCount` | `int` |
| `+0x58` | `_frustumPlanes` | `Plane[]` |
| `+0x60` | `_settings` | `RangePreviewSystemSettings` |
| `+0x68` | `_unitRangePreviewBuffer` | `ComputeBuffer` |
| `+0x70` | `_previewPool` | `RangePreviewPool` |
| `+0x78` | `_simulation` | `Simulation` |
| `+0x80` | `_unitManager` | `UnitManager` |
| `+0x88` | `_globalConfig` | `GlobalConfigDefinition` |
| `+0x90` | `_presentationBuffers` | `PresentationComponentBuffers` |

`TrackedRangePreview` : `{ float CachedRange; RangePreview ActivePreview; bool RenderCombinedPreview; }`.

### 2.3 `RangePreviewSystemSettings`

| Champ | Type | Effet |
|---|---|---|
| `FullScreenDecalCompute` | `ComputeShader` | shader du pass |
| `DecalLayerMask` | `int` | layer mask du décalque |
| `RenderingYRange` | `Vector2` | plage Y de rendu |
| `StartAngleFade`, `EndAngleFade` | `float` | fondu angulaire (180 = désactivé) |
| `OuterBorderWidth`, `InnerCircleWidth` | `float` | bordures |
| `FriendlyDecalColor`, `EnemyDecalColor` | `Color` | couleurs |
| `FriendlyBorderColor`, `EnemyBorderColor` | `Color` | bordures |
| `FriendlyInnerCircleColor`, `EnemyInnerCircleColor` | `Color` | cercle interne |
| `RotationSpeed`, `RadialTiling` | `float` | animation |
| `InnerRadialTexture`, `OuterRadialTexture` | `Texture2D` | motifs |
| `GlobalFadeInAnimation` | `AnimationCurve` | apparition |

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C40940`

```text
RangePreviewSystem(deps):
    _settings      = deps.GlobalConfig.RangePreviewSystemSettings
    _previewPool   = deps.RangePreviewPool
    _simulation    = deps.Simulation
    _unitManager   = deps.UnitManager
    _globalConfig  = deps.GlobalConfig
    _presentationBuffers = deps.PresentationComponentBuffers
    _frustumPlanes = new Plane[6]
    _friendlyRangePreviews = new Vector3[400]
    _enemyRangePreviews    = new Vector3[400]
    _unitRangePreviewBuffer = new ComputeBuffer(400, Marshal.SizeOf(...), Structured, ...)
    _simulation.GameCreatedEvent          += Simulation_GameCreatedEvent
    _simulation.SimulationShutdownEvent   += Simulation_SimulationShutdown
    _simulation.FrameUpdatedEvent         += Simulation_FrameUpdatedEvent
    _unitManager.UnitsInitialized         += UnitManager_UnitsInitialized
    _router.Subscribe<IUnitPlacementAbility>(OnPlacingPreviewChanged)
```

### 3.2 `Simulation_FrameUpdatedEvent`

Gather des aperçus actifs depuis les labels (`CachedLabelSet<UnitLabelType>`),
remplit `_attackPreviews` / `_placeEnablePreviews` / `_placeBlockPreviews`, met
à jour `CachedRange` et `RenderCombinedPreview`, puis appelle le culling.

### 3.3 `CullRangePreviews`

```text
CullRangePreviews():
    planes = GeometryUtility.CalculateFrustumPlanes(camera)
    pour chaque preview:
        si IsRangePreviewVisible(packagedPreview): ajouter à la liste ami/ennemi
    upload vers _unitRangePreviewBuffer (SetData)
```

`IsRangePreviewVisible` teste la position contre les 6 plans.

### 3.4 `RenderCombinedDecal(RenderGraphContext ctx, TextureHandle dbuffer0)`

C'est le **pass RenderGraph**. Le système s'y abonne dans
`Simulation_GameCreatedEvent` :

```text
HDRenderPipeline.PreRenderDecal += RenderCombinedDecal;    // 0x184AAC7D0
```

et se désabonne dans `Dispose` (`0x184AAC9A0`). **Prouvé** : `TypeInfo:
Action<RenderGraphContext, TextureHandle>` et les appels `add_PreRenderDecal` /
`remove_PreRenderDecal`.

Le pass binde `_unitRangePreviewBuffer`, les paramètres shader (IDs §2.1) et
dispatch le compute shader `FullScreenDecalCompute` avec des groupes de `8×8`
(`ThreadGroupDimention`).

### 3.5 Cycle de vie

| Événement | Handler | Effet |
|---|---|---|
| `GameCreated` | `Simulation_GameCreatedEvent` | (ré)initialise les buffers |
| `SimulationShutdown` | `Simulation_SimulationShutdown` | `CleanAllPreviews()` |
| `UnitsInitialized` | `UnitManager_UnitsInitialized` | enregistre les labels d'unité |
| `IUnitPlacementAbility` | `OnPlacingPreviewChanged` | bascule les aperçus placement |
| `Reset` | — | `CleanAllPreviews()` |
| `Dispose` | — | libère le `ComputeBuffer` |

---

## 4. Dépendances

`Simulation` (frames, game created/shutdown), `UnitManager`, `GlobalConfig`,
`RangePreviewPool`, `PresentationComponentBuffers`, HDRP `RenderGraph` +
`ComputeShader`, `GeometryUtility`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer les couleurs/tailles | `RangePreviewSystemSettings` |
| changer le shader | `FullScreenDecalCompute` |
| changer la capacité | `MaxRangePreviewCountPerAlliance` (constante 400) |
| ajouter un type d'aperçu | `RangeViewTypes` + un `ComponentBuffer<TrackedRangePreview>` |
| piloter le placement | publier `IUnitPlacementAbility` |

---

## 6. Contraintes

- **HDRP + RenderGraph** : sans le pass, aucun décalque.
- **Capacité fixe** : 400 par alliance ; au-delà, les aperçus sont ignorés.
- **Compute buffer** : `Structured` ; le layout doit correspondre au shader.
- **Culling** : dépend de la caméra courante ; une caméra sans `Plane[]` à jour
  fait disparaître les aperçus.
- **`Dispose`** : le `ComputeBuffer` doit être libéré.

---

## 7. Exemples techniques

```csharp
// paramètres shader (noms exacts des IDs non lisibles dans le dump)
compute.SetInt(UnitCountId, count);
compute.SetBuffer(0, UnitRangePreviewBufferId, _unitRangePreviewBuffer);
compute.SetVector(DecalColorId, friendlyColor);
compute.Dispatch(0, Mathf.CeilToInt(w / 8f), Mathf.CeilToInt(h / 8f), 1);
```

---

## 8. Recettes

**Observer** : sélectionner une unité avec portée → décalque coloré au sol ;
survoler un placement invalide → rouge.

**Reproduire** : 1) collecter les positions/rayons ; 2) cull ; 3) uploader ;
4) dispatch du compute dans un pass RenderGraph après le DBuffer.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| capacité 400 | prouvé | constante |
| `ComputeBuffer` structuré | prouvé | `ComputeBuffer(Int32,Int32,ComputeBufferType,ComputeBufferMode,Int32)` |
| pass RenderGraph | prouvé | signature `RenderCombinedDecal(RenderGraphContext, TextureHandle)` |
| propriétés shader | prouvé (IDs) | résolus par `Shader.PropertyToID` ; les noms ne sont pas nécessaires au pass |
| dispatch 8×8 | prouvé | `ThreadGroupDimention = 8` |

**État** : complet.