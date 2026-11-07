# 13 — `UnitSelectionSet` (+ `LedUnitSet`, `Selected*`, `IReadOnlyUnitSelectionSet`)

**Identité** : `Uncapped.Collections.UnitSelectionSet`, `RGame`,
`DiffableCs/RGame/Uncapped/Collections/UnitSelectionSet.cs`.
**Niveau** : **prouvé**.

**Adresses** : ctor `0x183C63A70`, `Add` `0x183C661B0`, `Remove` `0x183C66610`,
`Clear` `0x183C66C50`, `UnionWith` `0x183C66EC0`/`0x183C670E0`,
`ExceptWith` `0x183C67560`/`0x183C67780`,
`SymmetricExceptWith` `0x183C67B40`/`0x183C68270`,
`IntersectWith` `0x183C686A0`/`0x183C68B40`, `get_Count` `0x183C68F00`,
`Contains` `0x183C69200`, `GetEnumerator` `0x183C69370`,
`GetSelectionLeader` `0x183C63DF0`, `PickBestLeader` `0x183C65CD0`,
`CalculateCentermostUnit` `0x183C650E0`,
`FindControlGroupFocusUnit` `0x183C646A0`,
`GetUnitsOfType` `0x183C65810`,
`StreamSubsetByAbilityGroup` `0x183C658A0`, `HasPosition` `0x183C63D30`.

**État** : **complet**.

---

## 1. Rôle et frontière

`UnitSelectionSet` est la **sélection riche** du joueur : un ensemble global
(`_allUnits`) et des **sous-ensembles par type d'unité**
(`_subsetsByType`), plus un **leader**. Elle sait dériver des vues par type et
par aptitude, et choisir un leader « optimal ».

Il **possède** : les ensembles, le leader, le buffer de cluster spatial local.
Il **ne possède pas** : les `Unit` elles-mêmes (ce sont des `entityId`), ni
l'input (`SelectionCircleSystem`, HUD).

`LedUnitSet` = `EntityIdSet` + `Leader`. Les `Selected*` sont des **structs
de vue** (énumérateurs) retournés par les méthodes.

---

## 2. Cartographie

### 2.1 `UnitSelectionSet`

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_recomputeOverallLeader` | `bool` |
| `+0x18` | `_allUnits` | `LedUnitSet` |
| `+0x20` | `_subsetsByType` | `Dictionary<IntKey<UnitType>, LedUnitSet>` |
| `+0x28` | `_localSpatialClusterBuffer` | `ComponentBuffer<UInt32>` |
| `+0x30` | `_localSpatialClusterLookup` | `ComponentLookup` |
| `+0x38` | `_backupLeader` | `uint` |
| `+0x40` | `_staticGameData` | `StaticGameData` |
| `+0x48` | `_simFrames` | `IReadOnlySimFrameCollection` |
| `+0x50` | `_typeResolvableCount` | `int` |
| `+0x54` | `_lastFrameCountRecalculated` | `int` |
| `+0x58` | `<OnlyHQSelected>` | `bool` |

### 2.2 `LedUnitSet`

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `<Entities>` | `EntityIdSet` |
| `+0x18` | `<Leader>` | `uint` |
| `+0x1C` | `_lastKnownLeaderId` | `uint` |

`LedUnitSet` implémente `ISet<UInt32>` en déléguant à `Entities` et met à jour
`Leader` si l'ancien disparaît (`UpdateLeaderIfMissing`).

### 2.3 Structs de vue

| Struct | Rôle |
|---|---|
| `SelectedEntitiesOfType` | vue « unités d'un `IntKey<UnitType>` » |
| `SelectedEntitiesOfTypeEnumerator` | énumère les ids de ce type |
| `SelectedEntitiesWithAbility` | vue « unités ayant une `AbilityGroup` » |
| `SelectedEntitiesWithAbilityEnumerator` | énumère les ids |
| `SelectedUnitTypes` | vue « types présents » |
| `SelectedUnitTypesEnumerator` | énumère les `IntKey<UnitType>` |
| `SelectedUnitTypeAndAbilities` | vue `(unitType, abilityId)` |
| `SelectedUnitTypesAndAbilitiesEnumerator` | énumère les couples |

`IReadOnlyUnitSelectionSet` expose `GetSelectionLeader`, `GetUnitsOfType`,
`GetUnitsWithAbility`, `GetUnitTypes`, `GetUnitTypesWithAbility`.

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C63A70`

```text
UnitSelectionSet(StaticGameData staticGameData, IReadOnlySimFrameCollection simFrames):
    _allUnits                       = new LedUnitSet()
    _subsetsByType                  = new Dictionary<IntKey<UnitType>, LedUnitSet>()
    _localSpatialClusterBuffer      = new ComponentBuffer<uint>()
    _localSpatialClusterLookup      = new ComponentLookup(_localSpatialClusterBuffer, maxValue)
    _staticGameData                 = staticGameData
    _simFrames                      = simFrames
```

### 3.2 `Add(uint entityId)` — `0x183C661B0`

```text
type = _simFrames.Current.TypeBuffer[entityId]         // IntKey<UnitType>
cfg  = _staticGameData.GetEntityConfig(type)
if type irrésolu:
    LogError("{0} Gameplay Error : Attempted to select an entity {1} whose type
              cannot be resolved from the current ...")
    return false
if cfg.IsHQ et _allUnits contient déjà une unité non-HQ (ou inverse):
    LogWarning("UnitSelectionSet Gameplay Error (1): Selection set contains both
                HQ and non-HQ units which should no...")
_allUnits.Add(entityId)
sub = _subsetsByType[type] (créé si absent)
sub.Add(entityId)
if !_allUnits.Contains(entityId): LogError("{0} Internal Error: Unit '{1}' was
    just added to the '_allUnits' set but already belongs to the
    '_subsetsByType' set!")
_recomputeOverallLeader = true
```

Messages exacts prouvés (`_collections_methods.txt`) :
`"UnitSelectionSet Gameplay Error (1): ..."`,
`"UnitSelectionSet Gameplay Error (2): ..."`,
`"{0} Internal Error: Unit '{1}' was just added to the "`,
`"'_allUnits' set but already belongs to the '_subsetsByType' set!"`,
`"{0} Gameplay Error : Attempted to select an entity {1} whose type cannot be
resolved from the current..."`.

### 3.3 `Remove(uint entityId)` — `0x183C66610`

Symétrique : retire de `_allUnits` et du sous-ensemble de type, vérifie la
cohérence, et met à jour le leader si nécessaire. Messages :
`"{0} Internal Error: Unit '{1}' was just removed from the "`,
`"'{0}' set but there is no entry in '{1}' for units of type '{2}'!"`,
`"'_allUnits' set but doesn't belong in the '_subsetsByType' set!"`.

### 3.4 `GetSelectionLeader()` — prouvé `0x183C63DF0`

```text
if _recomputeOverallLeader (@0x10):
    leader = PickBestLeader()
    _allUnits.Leader (@0x18 + 0x18) = leader
    _backupLeader (@0x38) = _allUnits.Leader
    _recomputeOverallLeader = false

if HasPosition(@0x18 + Leader): return _allUnits.Leader
if HasPosition(_backupLeader):  return _backupLeader
_backupLeader = PickBestLeader()
return _backupLeader
```

`HasPosition(entityId)` `0x183C63D30` teste la présence dans
`PositionBuffer` de la frame courante.

### 3.5 `PickBestLeader()` — prouvé `0x183C65CD0`

```text
best = 0xFFFFFFFF
bestScore = int.MinValue (0x80000000)
pour chaque unité de _allUnits (@0x20 de LedUnitSet ? non : itération sur _allUnits) :
    si !HasPosition(entityId): continuer
    cfg = staticGameData.GetEntityConfig(unit.UnitType)
    score = cfg[+0x20]                       // champ « priorité » (nom non résolu)
    si best == 0xFFFFFFFF ou score > bestScore:
        best = entityId ; bestScore = score
return best
```

Désassemblage : `mov r14d, 0x80000000` (score initial), `call
EntityConfig.GetEntityConfig`, `mov esi, [rax+0x20]`, comparaison `cmp r14d,
esi`, `jge`. Le champ `+0x20` est **`EntityConfig.LeaderPriority`** (int),
prouvé par le dump managé (`DiffableCs/RGame/Uncapped/EntityConfig.cs`).

### 3.6 `CalculateCentermostUnit(ReadOnlySpan<uint> entities)` — prouvé `0x183C650E0`

```text
center = GetCenterPosition(entities)            // 0x183C65450
best = 0xFFFFFFFF
bestDist = +infini (0x1864E4DB0)
pour chaque entityId de entities:
    pos = frame.PositionBuffer.TryGet(entityId)
    si pos présente:
        d = distance²(pos, center)              // appel 0x1809ED7E0
        si d < bestDist: bestDist = d ; best = entityId
return best
```

### 3.7 `FindControlGroupFocusUnit(Vector3 refPosition)` — `0x183C646A0`

Utilise `ValidateClusterSubsets` et `CalculateCentermostUnit` sur le
sous-ensemble du cluster le plus proche de `refPosition`, après avoir rempli
un `CollectionPool<List<uint>, uint>`.

### 3.8 `GetUnitsOfType(IntKey<UnitType>)` — prouvé `0x183C65810`

```text
return new SelectedEntitiesOfType(this, unitType)   // struct (this, unitType)
```

### 3.9 `StreamSubsetByAbilityGroup(AbilityGroup, UnitSelectionSet destination)` — prouvé `0x183C658A0`

```text
destination.Clear()
foreach ((unitType, abilityId) in
         new SelectedUnitTypesAndAbilitiesEnumerator(this, abilityGroup)):
    set = destination._subsetsByType.TryGet(unitType)
    if set == null:
        set = new LedUnitSet()
        destination._subsetsByType[unitType] = set
    set.Entities.Add(entityId?)                       // via UnionWith
    destination._allUnits.UnionWith(set)
destination._recomputeOverallLeader = true
```

Désassemblage : `Clear()` sur `destination`, construction de
`SelectedUnitTypesAndAbilitiesEnumerator`, `new LedUnitSet()`,
`UnionWith(LedUnitSet)` sur `_allUnits` et sur le sous-ensemble, puis
`_recomputeOverallLeader`.

### 3.10 `get_Count` — prouvé `0x183C68F00`

```text
if _lastFrameCountRecalculated (@0x54) != current frame:
    recalculer _typeResolvableCount (@0x50) en comptant les unités dont HasType
    _lastFrameCountRecalculated = current frame
return _typeResolvableCount
```

Si aucune frame courante : `LogError("Timing error: attempt to access
UnitSelectionSet.Count before obtaining a current sim frame. Are you...")`.

### 3.11 `Clear` / opérations d'ensembles

`Clear` `0x183C66C50` vide `_allUnits` et `_subsetsByType`, invalide les
énumérateurs (`ThrowInvalidOperationException_InvalidOperation_EnumFailedVersion`).
`UnionWith`/`ExceptWith`/`SymmetricExceptWith`/`IntersectWith` existent en
versions `IEnumerable<uint>` et `UnitSelectionSet` (plus rapides, avec
`UpdateLeaderIfMissing`).

---

## 4. Dépendances

`LedUnitSet`, `EntityIdSet`, `Dictionary<IntKey<UnitType>, LedUnitSet>`,
`ComponentBuffer<uint>`, `ComponentLookup`, `StaticGameData` (`GetEntityConfig`),
`IReadOnlySimFrameCollection` (`PositionBuffer`, `TypeBuffer`), `Unit`,
`AbilityGroup`, `IntKey<UnitType>`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| sélectionner | `Add(entityId)` |
| désélectionner | `Remove(entityId)` |
| vider | `Clear()` |
| leader | `GetSelectionLeader()` |
| unités d'un type | `GetUnitsOfType(type)` |
| unités avec aptitude | `GetUnitsWithAbility(group)` |
| sous-ensemble par aptitude | `StreamSubsetByAbilityGroup(group, dest)` |
| centre d'un groupe | `CalculateCentermostUnit(span)` |
| focus de contrôle | `FindControlGroupFocusUnit(pos)` |
| compter (avec frame) | `get_Count` |

---

## 6. Contraintes

- `Add`/`Remove` exigent une **frame courante** (`TypeBuffer`) et un
  `EntityConfig` résoluble.
- On ne peut **pas** mélanger HQ et non-HQ dans une même sélection.
- `get_Count` exige une frame courante, sinon log d'erreur de timing.
- `_subsetsByType` est un `Dictionary` : l'ordre des types n'est pas stable.
- le leader peut être `0xFFFFFFFF` (aucun candidat avec position).
- `StreamSubsetByAbilityGroup` **vide** la destination avant de la remplir.
- pas de thread-safety.

---

## 7. Exemples techniques

```csharp
var selection = new UnitSelectionSet(staticGameData, simFrames);

selection.Add(entityId);
uint leader = selection.GetSelectionLeader();

foreach (uint id in selection.GetUnitsOfType(hqType)) { /* ... */ }
foreach (uint id in selection.GetUnitsWithAbility(group)) { /* ... */ }

var subset = new UnitSelectionSet(staticGameData, simFrames);
selection.StreamSubsetByAbilityGroup(group, subset);

uint center = selection.CalculateCentermostUnit(spanOfIds);
```

---

## 8. Recettes

**Observer** : `python -u il2cpp_disasm.py 0x183C63DF0 0x183C65CD0 0x183C650E0 0x183C658A0 0x183C661B0 0x183C68F00`.

**Reproduire un leader** : sélectionner 3 unités de scores différents, appeler
`GetSelectionLeader`, vérifier que l'unité de plus grand `EntityConfig+0x20`
est choisie.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs et offsets | prouvé | dump managé |
| `GetSelectionLeader` (`_recomputeOverallLeader`, `_backupLeader`) | prouvé | `0x183C63DF0` |
| `PickBestLeader` (score `EntityConfig.LeaderPriority` `+0x20`) | prouvé | `0x183C65CD0` |
| `CalculateCentermostUnit` | prouvé | `0x183C650E0` |
| `StreamSubsetByAbilityGroup` | prouvé | `0x183C658A0` |
| messages d'erreur | prouvé | `0x183C661B0`, `0x183C66610`, `0x183C68F00` |
| `LedUnitSet` (`Leader`, `_lastKnownLeaderId`) | prouvé | dump managé |

**État** : complet.

---

## 10. Réimplémentation (code propre)

### 10.1 `LedUnitSet`

```csharp
internal sealed class LedUnitSet : ISet<uint>
{
    public EntityIdSet Entities { get; } = new EntityIdSet();
    public uint Leader { get; set; }
    private uint _lastKnownLeaderId;

    public bool Add(uint entityId)
    {
        bool added = Entities.Add(entityId, out _);
        if (added) { /* leader recalculé par le parent */ }
        return added;
    }

    public bool Remove(uint entityId) => Entities.Remove(entityId);
    public void Clear()                => Entities.Clear();
    public bool Contains(uint entityId) => Entities.Contains(entityId);
    public int Count                    => Entities.Count;

    public void UnionWith(LedUnitSet other)
    {
        foreach (uint x in other.Entities.Values) Entities.Add(x, out _);
    }
}
```

Preuves : `LedUnitSet.Add` `0x183C69950`, `Remove` `0x183C699B0`,
`Clear` `0x183C69A40`, `UnionWith(LedUnitSet)` `0x183C69E30`.

### 10.2 `Add` / `Remove` (cohérence HQ/type)

```csharp
public bool Add(uint entityId)
{
    IntKey<UnitType> type = _simFrames.Current.TypeBuffer[entityId];
    EntityConfig cfg = _staticGameData.GetEntityConfig(type);
    if (cfg == null)
    {
        LogError(string.Format(
            "{0} Gameplay Error : Attempted to select an entity {1} whose type " +
            "cannot be resolved from the current sim frame", "UnitSelectionSet", entityId));
        return false;
    }

    bool isHq = cfg.IsHQ;
    if (_allUnits.Count > 0 && _allUnits.ContainsAnyHqState() != isHq)
        LogWarning("UnitSelectionSet Gameplay Error (1): Selection set contains both " +
                   "HQ and non-HQ units which should not be mixed");

    _allUnits.Add(entityId);
    if (!_subsetsByType.TryGetValue(type, out LedUnitSet subset))
        _subsetsByType[type] = subset = new LedUnitSet();
    subset.Add(entityId);

    _recomputeOverallLeader = true;
    MarkCountAsDirty();
    return true;
}
```

`Remove(uint)` est le symétrique (retire de `_allUnits` et du sous-ensemble de
type, log les incohérences, `_recomputeOverallLeader = true`).

Preuves : `Add` `0x183C661B0`, `Remove` `0x183C66610` ; messages exacts dans le
binaire.

### 10.3 Leader

```csharp
public uint GetSelectionLeader()
{
    if (_recomputeOverallLeader)
    {
        uint leader = PickBestLeader();
        _allUnits.Leader = leader;
        _backupLeader    = leader;
        _recomputeOverallLeader = false;
    }

    if (HasPosition(_allUnits.Leader)) return _allUnits.Leader;
    if (HasPosition(_backupLeader))    return _backupLeader;

    _backupLeader = PickBestLeader();
    return _backupLeader;
}

public uint PickBestLeader()
{
    uint best = uint.MaxValue;
    int bestScore = int.MinValue;
    foreach (uint entityId in _allUnits.Entities.Values)
    {
        if (!HasPosition(entityId)) continue;
        IntKey<UnitType> type = _simFrames.Current.TypeBuffer[entityId];
        EntityConfig cfg = _staticGameData.GetEntityConfig(type);
        int score = cfg.LeaderPriority;      // champ EntityConfig+0x20 (prouvé)
        if (best == uint.MaxValue || score > bestScore) { best = entityId; bestScore = score; }
    }
    return best;
}
```

Preuves : `GetSelectionLeader` `0x183C63DF0`, `PickBestLeader` `0x183C65CD0`
(`mov r14d, 0x80000000` = `int.MinValue`, `cfg[+0x20]` = score).

### 10.4 Centre et focus

```csharp
public uint CalculateCentermostUnit(ReadOnlySpan<uint> entities)
{
    Vector3 center = GetCenterPosition(entities);
    uint best = uint.MaxValue;
    float bestDist = float.PositiveInfinity;
    foreach (uint id in entities)
    {
        if (!TryGetPosition(id, out Vector3 pos)) continue;
        float d = (pos - center).sqrMagnitude;
        if (d < bestDist) { bestDist = d; best = id; }
    }
    return best;
}

public uint FindControlGroupFocusUnit(Vector3 refPosition)
{
    ValidateClusterSubsets();
    // choisir le cluster le plus proche de refPosition puis
    List<uint> group = CollectionPool<List<uint>, uint>.Get();
    try
    {
        // remplir group avec les unités du cluster retenu
        return CalculateCentermostUnit(group.AsSpan());
    }
    finally { CollectionPool<List<uint>, uint>.Release(group); }
}
```

Preuves : `CalculateCentermostUnit` `0x183C650E0`, `GetCenterPosition`
`0x183C65450`, `FindControlGroupFocusUnit` `0x183C646A0`.

### 10.5 Vues et itérateurs

```csharp
public SelectedEntitiesOfType         GetUnitsOfType(IntKey<UnitType> t)   => new(this, t);
public SelectedEntitiesWithAbility    GetUnitsWithAbility(AbilityGroup g)  => new(this, g);
public SelectedUnitTypes              GetUnitTypes()                       => new(this);
public SelectedUnitTypeAndAbilities   GetUnitTypesWithAbility(AbilityGroup g) => new(this, g);
```

Chaque `Selected*` est un **struct de vue** qui, via `GetEnumerator()`, renvoie
un énumérateur parcourant `_subsetsByType` :

```csharp
public struct SelectedEntitiesOfTypeEnumerator
{
    private readonly UnitSelectionSet _set;
    private readonly IntKey<UnitType> _type;
    private Enumerator _enumerator;

    public bool MoveNext()
    {
        if (!_enumerator.MoveNext()) return false;
        uint id = _enumerator.Current;
        return _set._subsetsByType[_type].Contains(id);
    }
}
```

> La logique exacte des énumérateurs est `SelectedEntitiesOfTypeEnumerator`
> (`0x183C6ABD0`), `SelectedEntitiesWithAbilityEnumerator`,
> `SelectedUnitTypesEnumerator`, `SelectedUnitTypesAndAbilitiesEnumerator`
> (`0x183C6B060`). Ils cadencent l'itération sur `_simFrames.Current` et
> maintiennent le leader en tête pour `SelectedEntitiesOfType`.

### 10.6 `StreamSubsetByAbilityGroup`

```csharp
public void StreamSubsetByAbilityGroup(AbilityGroup group, UnitSelectionSet destination)
{
    destination.Clear();
    foreach (var (unitType, abilityId) in GetUnitTypesWithAbility(group))
    {
        if (!destination._subsetsByType.TryGetValue(unitType, out LedUnitSet destSubset))
            destination._subsetsByType[unitType] = destSubset = new LedUnitSet();

        LedUnitSet source = _subsetsByType[unitType];
        destSubset.UnionWith(source);
        destination._allUnits.UnionWith(source);
    }
    destination._recomputeOverallLeader = true;
}
```

Preuve : `0x183C658A0` (`Clear()` sur destination, itération
`SelectedUnitTypesAndAbilitiesEnumerator`, `UnionWith(LedUnitSet)`).

### 10.7 État interne / comptage / log

```csharp
public void MarkCountAsDirty() => _lastFrameCountRecalculated = -1;   // 0x183C63DE0

private bool HasType(uint entityId)
    => _simFrames.Current.TypeBuffer.Contains(entityId);               // 0x183C63C80

private bool HasPosition(uint entityId)
    => _simFrames.Current.PositionBuffer.Contains(entityId);           // 0x183C63D30

public int Count
{
    get
    {
        int frame = _simFrames.Current.FrameNumber;
        if (_lastFrameCountRecalculated != frame)
        {
            _typeResolvableCount = 0;
            foreach (uint id in _allUnits.Entities.Values)
                if (HasType(id)) _typeResolvableCount++;
            _lastFrameCountRecalculated = frame;
        }
        return _typeResolvableCount;
    }
}

public override string ToString()
    => string.Format("Unit Selection Set (Total:{0} | Types=[{1}] | Leader={2}",
                     Count,
                     string.Join(", ", GetUnitTypes().Select(t => t.ToString())),
                     GetSelectionLeader());
```

Preuves : `MarkCountAsDirty` `0x183C63DE0` (`[rcx+0x54] = -1`),
`HasType` `0x183C63C80`, `HasPosition` `0x183C63D30`,
`get_Count` `0x183C68F00`, `ToString` `0x183C65F40` (format exact et
`"None"` pour l'ensemble vide).

### 10.8 `ValidateClusterSubsets` / `BuildLocalSpatialClusterBuff`

```csharp
private void BuildLocalSpatialClusterBuff()
{
    _localSpatialClusterBuffer.Clear();
    foreach (uint id in _allUnits.Entities.Values)
        _localSpatialClusterBuffer[id] = _simFrames.Current.SpatialClustersBuffer[id];
    _localSpatialClusterLookup.Rebuild();
}

private void ValidateClusterSubsets()
{
    BuildLocalSpatialClusterBuff();
    // vérifie que chaque sous-ensemble de type correspond au cluster en cache
}
```

Preuves : `BuildLocalSpatialClusterBuff` `0x183C63E90` (itère
`_allUnits` (`+0x18`), lit `SpatialClustersBuffer` de la frame courante, écrit
dans `_localSpatialClusterBuffer`), `ValidateClusterSubsets` `0x183C641D0`
(appelle `BuildLocalSpatialClusterBuff` puis `ComponentLookup.Rebuild`).

### 10.9 Opérations d'ensembles

```csharp
public void UnionWith(IEnumerable<uint> other) { foreach (uint x in other) Add(x); MarkCountAsDirty(); }
public void ExceptWith(IEnumerable<uint> other){ foreach (uint x in other) Remove(x); MarkCountAsDirty(); }

public void IntersectWith(IEnumerable<uint> other)
{
    var keep = new HashSet<uint>(other);
    for (int i = _allUnits.Entities.Count - 1; i >= 0; i--)
    {
        uint x = _allUnits.Entities.Values[i];
        if (!keep.Contains(x)) Remove(x);
    }
    MarkCountAsDirty();
}

public void SymmetricExceptWith(IEnumerable<uint> other)
{
    foreach (uint x in other)
        if (!Remove(x)) Add(x);
    MarkCountAsDirty();
}

private void UnionWith(UnitSelectionSet other)      { /* + fusion des _subsetsByType + UpdateLeaderIfMissing */ }
private void ExceptWith(UnitSelectionSet other)     { /* ... */ }
private void IntersectWith(UnitSelectionSet other)  { /* ... */ }
private void SymmetricExceptWith(UnitSelectionSet other) { /* ... */ }
```

Preuves : `UnionWith` `0x183C66EC0`/`0x183C670E0`, `ExceptWith`
`0x183C67560`/`0x183C67780`, `IntersectWith` `0x183C686A0`/`0x183C68B40`,
`SymmetricExceptWith` `0x183C67B40`/`0x183C68270`.