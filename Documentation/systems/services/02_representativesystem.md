# 02 — `RepresentativeSystem`

**Identité** : `Uncapped.Systems.RepresentativeSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/RepresentativeSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem`, `ILateUpdateGameSystem`,
`IRepresentativeQuery`.

**Adresses** : constructeur `0x183C46190`,
`Simulation_FrameUpdatedEvent` `0x183C478F0`, `PromoteToRep` `0x183C46FC0`,
`TransferRepToNextRep` `0x183C47210`, `IsRepresentative` `0x183C46EA0`,
`UnitManager_UnitsReleased` `0x183C465C0`, `Reset` `0x183C49110`,
`LateUpdate` `0x186AF170` (**vide**), `DebugDrawUpdate` `0x183C491F0`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il maintient **un représentant par groupe de situation** : une unité élue porte
les événements (VFX, audio) du groupe, ce qui évite de jouer N fois le même
événement pour N unités.

Il **possède** : `_activeRep` (`SparseDataSet<Representative>`), la promotion,
le transfert d'événements d'un représentant à l'autre, la réponse
`IsRepresentative`.
Il **ne possède pas** : le calcul des secteurs (`DirectionalSectorSystem`), le
choix des événements (pipeline `EventCollection`, voir `../vfx/03`).

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_activeRep` | `SparseDataSet<Representative>` |
| `+0x18` | `_directionalSector` | `IDirectionalSectorQuery` |
| `+0x20` | `_clientGlobalConfig` | `ClientGlobalConfigDefinition` |
| `+0x28` | `_eventHandleManager` | `EventHandleManager` |
| `+0x30` | `_unitManager` | `UnitManager` |
| `+0x38` | `_sim` | `Simulation` |
| `+0x40` | `_router` | `SignalRouter` |

`Representative` (classe séparée) : entité élue, `Id`, handle d'événements.

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C46190`

```text
RepresentativeSystem(deps):
    _directionalSector   = deps.DirectionalSectorQuery
    _clientGlobalConfig  = deps.ClientGlobalConfig
    _eventHandleManager  = deps.EventHandleManager
    _unitManager         = deps.UnitManager
    _sim                 = deps.Simulation
    _router              = deps.SignalRouter
    _activeRep           = new SparseDataSet<Representative>(new EntityIdSet(...))
    _sim.FrameUpdatedEvent += Simulation_FrameUpdatedEvent
    _unitManager.UnitsReleased += UnitManager_UnitsReleased
```

### 3.2 Par frame — `0x183C478F0`

```text
Simulation_FrameUpdatedEvent(sender, e):
    vivants   = _unitManager.Units                 // IReadOnlyUnitSet
    owners    = _eventHandleManager.EventOwners    // IReadOnlySparseDataSet<IEventOwner>
    reps      = _directionalSector.GetReps(...)    // ComponentBuffer<Rep> (pool)

    pour chaque représentant actif:
        si l'entité n'est plus représentante (hash changé, morte, hors secteur):
            nouveau = TransferRepToNextRep(entityId)
            si nouveau == null: Release(rep)
            sinon: PromoteToRep(nouveau, ...)

    pour chaque rep électeur marqué IsNewToSituation:
        PromoteToRep(owner, inNewSituation: true)
```

**Preuves** : `GetReps` (`0x183C20D30`), `TransferRepToNextRep` (`0x183C47210`),
`PromoteToRep` (`0x183C46FC0`), `Release` (`0x183C460F0`),
`CollectionPool<List<uint>>`, `CollectionPool<HashSet<uint>>`.

### 3.3 `PromoteToRep` — `0x183C46FC0`

```text
PromoteToRep(candidat IEventOwner, bool inNewSituation):
    rep = UnsafeGenericPool<Representative>.Get()
    rep.Id = candidat.EventOwnerId
    _activeRep.Add(rep.Id, rep)
    candidat.HandleLabelChange()                 // labels de présentation
    _labelCache.Add(...)                          // label de présentation (CachedLabel<PresentationLabelType>)
```

Il pose aussi un label de présentation (`IntKey<PresentationLabel>`) pour que le
HUD/VFX sachent que cette unité est le représentant.

### 3.4 `TransferRepToNextRep` — `0x183C47210`

```text
TransferRepToNextRep(uint ancienEntityId):
    buffer = UnsafeGenericPool<ComponentBuffer<Rep>>.Get()
    _directionalSector.GetReps(unitType, buffer, abilities)
    choisit la première entité du même groupe (hors ancien)
    _eventHandleManager.TransferEventHandle(ancienEntityId, nouveauId)
    retourne le Representative du nouveau
```

`TransferEventHandle` (`0x183BB5A00`) est le point clé : les événements en cours
(VFX looping, audio) **suivent** le représentant.

### 3.5 `IsRepresentative` — `0x183C46EA0`

```text
IsRepresentative(IEventOwner owner):
    si owner.EventOwnerId est dans _activeRep -> true
    si owner est un SectorAudioOwner -> traité à part (audio de secteur)
    sinon false
```

**Preuve** : `TypeInfo:SectorAudioOwner` et `IReadOnlySparseDataSet<IEventOwner>`
dans le corps.

### 3.6 `LateUpdate`

`0x186AF170` : **vide**. Le dessin de debug est dans `DebugDrawUpdate`
(`0x183C491F0`, `[Conditional]`, supprimé en retail).

---

## 4. Dépendances

| Dépendance | Usage |
|---|---|
| `DirectionalSectorQuery` | élection et hash de situation |
| `EventHandleManager` | transfert des handles d'événements |
| `UnitManager` | liste des unités vivantes et `UnitsReleased` |
| `SignalRouter` | signaux de promotion (labels) |
| `ClientGlobalConfig` | seuils (via settings) |
| `SectorAudioOwner` | cas particulier de représentant audio |

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| savoir si une unité est représentante | `deps.RepresentativeQuery.IsRepresentative(owner)` |
| changer la règle d'élection | `DirectionalSectorSystem.GetReps` + `RepresentativePerSituation` |
| transférer un événement | `EventHandleManager.TransferEventHandle` |
| instrumenter | `DebugDrawUpdate` (dev) |

---

## 6. Contraintes

- **Un seul représentant par `Id`** : `_activeRep` est indexé par
  `EventOwnerId` ; deux entités ne peuvent pas partager un `Id`.
- **Transfert obligatoire** : libérer un représentant sans transférer ses
  handles laisse des VFX/audio orphelins.
- **Ordre** : dépend du hash calculé par `DirectionalSectorSystem` ; si le
  secteur n'a pas tourné, `GetReps` renvoie l'état précédent.
- **Pool** : `Representative` et `ComponentBuffer<Rep>` viennent de
  `UnsafeGenericPool` ; `Release()` est obligatoire.

---

## 7. Exemples techniques

```csharp
// savoir si une unité porte les événements du groupe
if (deps.RepresentativeQuery.IsRepresentative(unit))
    unit.PlayPresentationEvents();

// forcer un transfert (outillage)
var next = representativeSystem.TransferRepToNextRep(oldId);
```

---

## 8. Recettes

**Observer** : activer `DebugRenderFlags`, `DebugDrawUpdate` dessine
`Event REP` au-dessus des représentants.

**Reproduire** :

1. calculer les groupes (LOT-01 `DirectionalSectorSystem`) ;
2. pour chaque groupe, promouvoir la première entité ;
3. à chaque frame, si le hash change, transférer via `TransferEventHandle` ;
4. sur mort, `Release`.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| transfert d'événements | prouvé | `0x183C47210` → `0x183BB5A00` |
| `LateUpdate` vide | prouvé | `0x186AF170` |
| promotion + label | prouvé | `0x183C46FC0` |
| cas `SectorAudioOwner` | prouvé | `0x183C46EA0` |
| mise à jour d'un label à la promotion | prouvé | `IntKey<PresentationLabel>` + `CachedLabel<PresentationLabelType>` dans `0x183C46FC0` |

**État** : complet.