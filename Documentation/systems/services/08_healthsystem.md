# 08 — `HealthSystem`

**Identité** : `Uncapped.Systems.HealthSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/HealthSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem`, `IUpdateGameSystem`.

**Adresses** : constructeur `0x183C25D30`, `Reset` `0x183C26EA0`,
`Sim_FrameUpdatedEvent` `0x183C271E0`,
`OnHealthComponentInitialized` `0x183C26900`,
`OnHealthPresenterInitialized` `0x183C26700`,
`OnPerspectiveArmyColorsChanged` `0x183C26FA0`,
`UnitManager_UnitsReleased` `0x183C26A60`,
`Update` `0x183C279B0`.

**État** : **complet**.

---

## 1. Rôle et frontière

C'est le système de **barres de vie présentées** : il accumule l'état de santé
simulé, lisse la présentation (PV « présentés »), gère les labels
d'invulnérabilité/impact, et pousse un `RenderData[]` au pass HUD.

Il **possède** : `_healthbarComponentDataBuffer`, `_presentedHealthBuffer`,
`_healthComponentBuffer`, `_healthTimelinesBuffer`, les caches de labels
immunité/impact, les `RenderData`.
Il **ne possède pas** : les dégâts (natif), l'activation d'événements
(`EventRunner`), le rendu HUD (`ProgressBarCustomPass`).

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_healthbarCustomPass` | `ProgressBarCustomPass` |
| `+0x18` | `_presentationComponentBuffers` | `PresentationComponentBuffers` |
| `+0x20` | `_healthbarCount` | `int` |
| `+0x28` | `_healthbarRenderData` | `ProgressBarCustomPass.RenderData[]` |
| `+0x30` | `_healthbarComponentDataBuffer` | `ComponentBuffer<HealthbarComponentData>` |
| `+0x38` | `_presentedHealthBuffer` | `ComponentBuffer<PresentedHealth>` |
| `+0x40` | `_healthComponentBuffer` | `SparseDataSet<HealthComponent>` |
| `+0x48` | `_healthTimelinesBuffer` | `SparseDataSet<HealthPresentationLabelCondition[]>` |
| `+0x50` | `_immunityLabelsCache` | `SparseDataSet<CachedLabel<PresentationLabelType>>` |
| `+0x58` | `_hitLabelsCache` | `SparseDataSet<CachedLabel<PresentationLabelType>>` |
| `+0x60` | `_router` | `SignalRouter` |

Types imbriqués :

```csharp
public struct HealthbarComponentData
{
    public Vector3 Offset;   // +0x00
    public float4  Color;    // +0x0C
    public float2  HalfSize; // +0x1C
    public HealthbarComponentData(HealthComponent healthComponent);
}

public struct PresentedHealth
{
    public int   Health;   // +0x00
    public float Percent;  // +0x04
    public PresentedHealth(int health, float percent);
}
```

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C25D30`

```text
HealthSystem(deps):
    _healthbarCustomPass = ProgressBarCustomPass.HealthbarBarPass   // 0x183E9B920
    _presentationComponentBuffers = deps.PresentationComponentBuffers
    _router = deps.SignalRouter
    _healthbarComponentDataBuffer = new ComponentBuffer<HealthbarComponentData>(...)
    _presentedHealthBuffer        = new ComponentBuffer<PresentedHealth>(...)
    _healthComponentBuffer        = new SparseDataSet<HealthComponent>(...)
    _healthTimelinesBuffer        = new SparseDataSet<HealthPresentationLabelCondition[]>(...)
    _immunityLabelsCache          = new SparseDataSet<CachedLabel<PresentationLabelType>>(...)
    _hitLabelsCache               = new SparseDataSet<CachedLabel<PresentationLabelType>>(...)
    _healthbarRenderData          = new RenderData[N]
    _simulation.FrameUpdatedEvent            += Sim_FrameUpdatedEvent
    _router.Subscribe<PerspectiveArmyColorsChangedSignal>(OnPerspectiveArmyColorsChanged)
    _router.Subscribe<HealthPresenterInitializedSignal>(OnHealthPresenterInitialized)
    _router.Subscribe<HealthComponentInitializedSignal>(OnHealthComponentInitialized)
    _unitManager.UnitsReleased               += UnitManager_UnitsReleased
```

### 3.2 Signaux

| Signal | Handler | Effet |
|---|---|---|
| `HealthComponentInitializedSignal` | `0x183C26900` | crée `HealthbarComponentData`, ajoute le composant, initialise `PresentedHealth` |
| `HealthPresenterInitializedSignal` | `0x183C26700` | enregistre les labels (`IntKey<PresentationLabel>`) dans les caches immunité/impact |
| `PerspectiveArmyColorsChangedSignal` | `0x183C26FA0` | reconstruit `HealthbarComponentData` avec la nouvelle couleur |

### 3.3 `Sim_FrameUpdatedEvent` — `0x183C271E0`

```text
pour chaque entité ayant une barre:
    (current, max) = frame.Health[entityId]          // IReadOnlyComponentBuffer<ValueTuple<int,int>>
    percent = (float)current / (float)max            // divss, prouvé
    _presentedHealthBuffer[entityId] = new PresentedHealth(current, percent)
    labels = labelCache[entityId]
    couleur = _healthbarComponentDataBuffer[entityId].Color
    render[i] = { position + Offset, HalfSize, percent, couleur }
```

Les labels d'immunité/impact (`CachedLabel<PresentationLabelType>`) modifient la
couleur ou masquent la barre (via `SetContains` sur `CachedLabelSet`).

### 3.4 `Update` — `0x183C279B0`

Applique les `RenderData` au pass HUD (`SetData`) en fin de frame, après que
tous les systèmes ont mis à jour leur état. C'est le **seul** travail de
`Update` : aucune lecture de simulation.

**Preuve** : `ProgressBarCustomPass.SetData` (`0x183CCB2F0`) en fin de méthode ;
lecture de `IReadOnlySparseDataSet<UnitFadeRecord>` pour l'alpha.

### 3.5 `Reset` — `0x183C26EA0`

Vide les buffers (`ComponentBuffer`/`SparseDataSet`) et remet
`_healthbarCount = 0`.

---

## 4. Dépendances

`Simulation` (PV, labels), `PresentationComponentBuffers`, `SignalRouter`,
`ProgressBarCustomPass`, `CachedLabelSet`, `MaterialPropertyEffectComponent`
(pour le fade).

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer la couleur | `PerspectiveArmyColorsChangedSignal` ou `HealthbarComponentData.Color` |
| changer le calcul du pourcentage | `Sim_FrameUpdatedEvent` (`current / max`) |
| ajouter un label (bouclier, poison) | `HealthPresentationLabelCondition[]` et les caches |
| changer le rendu | `HealthbarBarPass` |

---

## 6. Contraintes

- **Deux buffers indexés par entité** : `_healthbarComponentDataBuffer` (géométrie
  + couleur) et `_presentedHealthBuffer` (`(current, percent)` recalculé à chaque
  frame) doivent rester synchronisés ; une entité sans l'un des deux est ignorée.
- **Division par zéro** : `percent = current / max` sans garde ; un `max == 0`
  produit `NaN`/`Infinity` (barre invalide).
- **`Update` après la simulation** : si `Update` est appelé avant
  `PresentAvailableSimFrame`, les PV affichés ont une frame de retard.
- **Labels** : les caches sont des `SparseDataSet` ; un label non enregistré
  n'a aucun effet (pas d'erreur).
- **HDRP** : pass dédié.

---

## 7. Exemples techniques

```csharp
// barre personnalisée
var data = new HealthbarComponentData(healthComponent);
data.Color = new float4(1, 0, 0, 1);
_presentedHealthBuffer[entityId] = new PresentedHealth(hp, hp / (float)max);
```

---

## 8. Recettes

**Observer** : frapper une unité → la barre diminue ; appliquer un label
d'immunité → la barre change d'aspect.

**Reproduire** : 1) créer les deux buffers ; 2) sur
`HealthComponentInitialized`, remplir la géométrie ; 3) par frame, lire
`(current,max)` et lisser ; 4) `SetData` en `Update`.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| pass HUD dédié | prouvé | `0x183E9B920` |
| deux buffers par entité | prouvé | champs `+0x30`/`+0x38` |
| signaux consommés | prouvé | constructeur |
| `percent = current / max` sans garde | prouvé | `divss` en `0x183C27529` |
| labels lus par entité | prouvé | `IntKey<PresentationLabel>` + `HealthPresentationLabelCondition[]` |

**État** : complet. Voir aussi [`../03_dependances_et_services.md`](../03_dependances_et_services.md).