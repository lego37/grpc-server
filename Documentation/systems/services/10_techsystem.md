# 10 — `TechSystem`

**Identité** : `Uncapped.Systems.TechSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/TechSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem` (seul).

**Adresses** : constructeur `0x183C4EB40`, `InitBuffer` `0x183C4ED20`,
`Reset` `0x183C4F0F0`, `Sim_FrameUpdatedEvent` `0x183C4F2C0`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il suit la **recherche technologique** : lit les `TechInfo` de la simulation,
maintient la liste des bâtiments tech par alliance, expose deux événements
(`ResearchStarted`, `ResearchCompleted`) et affiche une barre de progression.

Il **possède** : `_hqBuffer`, `_progressBarRenderData`, `ResearchStarted`,
`ResearchCompleted`, `UpdateTechInfo(TechInfo)`.
Il **ne possède pas** : la recherche elle-même (natif), `MapSystem` (carte),
l'UI de tech.

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_progressBarCustomPass` | `ProgressBarCustomPass` |
| `+0x18` | `_progressBarCount` | `int` |
| `+0x20` | `_progressBarRenderData` | `ProgressBarCustomPass.RenderData[]` |
| `+0x28` | `_hqBuffer` | `SparseDataSet<HeadQuarters>` |
| `+0x30` | `_mapSystem` | `MapSystem` |
| `+0x38` | `_simulation` | `Simulation` |
| `+0x40` | `_progressBarConfig` | `GlobalProgressBarConfig` |
| `+0x68` | `ResearchStarted` | `Action<TechResearchEventArgs>` |
| `+0x70` | `ResearchCompleted` | `Action<TechResearchEventArgs>` |

`TechResearchEventArgs` :

```csharp
public class TechResearchEventArgs
{
    public uint          ArmyId;       // +0x10
    public TechBuilding  TechBuilding; // +0x14
    public TechTier      TechTier;     // +0x18
    public Vector3       Position;     // +0x1C
    public TechResearchEventArgs(uint armyId, TechBuilding building,
                                 TechTier tier, Vector3 position);
}
```

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C4EB40`

```text
TechSystem(deps):
    _progressBarCustomPass = ProgressBarCustomPass.TechProgressBarPass   // 0x183E9BB90
    _mapSystem             = deps.MapSystem
    _simulation            = deps.Simulation
    _progressBarConfig     = deps.GlobalConfig.ProgressBarConfig
    _simulation.FrameUpdatedEvent += InitBuffer      // init unique
```

### 3.2 `InitBuffer` — `0x183C4ED20` (une seule fois)

```text
InitBuffer(sender, e):
    lire TechInfo par alliance        // IReadOnlySparseDataSet_Common<TechInfo>
    compter les bâtiments             // IReadOnlySparseSet
    _hqBuffer = new SparseDataSet<HeadQuarters>(...)
    _progressBarRenderData = new RenderData[N]; SetMaxSize(N)
    _simulation.FrameUpdatedEvent -= InitBuffer;
    _simulation.FrameUpdatedEvent += Sim_FrameUpdatedEvent;
```

**Preuves** : `SparseSet(int,int,uint)`, `SetMaxSize` (`0x183CCB230`),
`remove_FrameUpdatedEvent` + `add_FrameUpdatedEvent`.

### 3.3 `Sim_FrameUpdatedEvent` — `0x183C4F2C0`

```text
pour chaque HeadQuarters:
    _mapSystem.ClearAllMapTechBuildingCachedInfo();       // 0x183C369C0
    techs = frame.TechInfos[entityId]                      // IReadOnlySparseDataSet<TechInfo>
    pour chaque TechInfo:
        _mapSystem ... UpdateTechInfo(techInfo)            // 0x183DC0290
        pour chaque TechBuilding:
            si IsResearchInProgress(techInfo, building)    // 0x183E5A7F0
                ResearchStarted?.Invoke(new TechResearchEventArgs(...))
            si recherche terminée
                ResearchCompleted?.Invoke(new TechResearchEventArgs(...))
    _progressBarCustomPass.SetData(render, count);
```

**Preuves** : `TechResearchEventArgs` (`0x183C502A0`),
`IsResearchInProgress` (`0x183E5A7F0`),
`ClearAllMapTechBuildingCachedInfo` (`0x183C369C0`),
`SetData` (`0x183CCB2F0`).

### 3.4 `Reset` — `0x183C4F0F0`

Désabonne `Sim_FrameUpdatedEvent`, réabonne `InitBuffer`, vide `_hqBuffer` et
les `RenderData`. Le système repart donc en phase d'initialisation.

**Preuve** : séquence `remove_FrameUpdatedEvent` → `add_FrameUpdatedEvent`
(deux fois) dans `0x183C4F0F0`.

---

## 4. Dépendances

`Simulation` (`TechInfo`, `TechBuilding`, `TechTier`), `MapSystem`
(`ClearAllMapTechBuildingCachedInfo`, `GetAllianceMapTechBuildings`),
`ProgressBarCustomPass`, `GlobalProgressBarConfig`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| réagir à une recherche | `TechSystem.ResearchStarted` / `ResearchCompleted` |
| changer l'affichage | `TechProgressBarPass` |
| lister les bâtiments tech | `MapSystem.GetAllianceMapTechBuildings` |
| forcer une ré-init | `Reset` |

---

## 6. Contraintes

- **Deux phases** : `InitBuffer` puis `Sim_FrameUpdatedEvent` ; appeler l'un sans
  l'autre laisse `_hqBuffer` vide.
- **Carte obligatoire** : `_mapSystem` doit avoir initialisé ses buffers, sinon
  `ClearAllMapTechBuildingCachedInfo` et `UpdateTechInfo` n'ont pas de cible.
- **Un événement par transition** : `IsResearchInProgress` est testé deux fois
  (début et fin) ; un changement d'état entre deux frames peut être manqué.

---

## 7. Exemples techniques

```csharp
techSystem.ResearchStarted += e =>
    Debug.Log($"tech {e.TechBuilding} tier {e.TechTier} army {e.ArmyId}");
```

---

## 8. Recettes

**Observer** : lancer une recherche ; `ResearchStarted` part au début,
`ResearchCompleted` à la fin, la barre suit.

**Reproduire** : voir §3.2/§3.3 ; les `TechInfo` viennent du flatbuffer de
simulation.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| pass tech dédié | prouvé | `0x183E9BB90` |
| init en deux phases | prouvé | `0x183C4ED20` |
| deux événements | prouvé | champs `+0x68/+0x70` |
| update via `UpdateTechInfo` | prouvé | `0x183DC0290` |

**État** : complet.