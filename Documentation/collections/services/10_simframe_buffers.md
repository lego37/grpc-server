# 10 — `SimFrameComponentBuffers` (+ interface, extensions, métriques, `EntityComponentBuffers`, structs)

**Identité** : `Uncapped.Collections.ComponentBuffers.SimFrameComponentBuffers`,
`RGame.Collections`,
`DiffableCs/RGame.Collections/Uncapped/Collections/ComponentBuffers/SimFrameComponentBuffers.cs`.
**Niveau** : **prouvé**.

**Adresses** : `Update` `0x18378B170`, `FlipPerspective` `0x18378BE90`,
`GatherMetrics` `0x18378BEE0`, `Dispose` `0x18378AE20`,
`PopulateVectorBuffer` `0x18378CB90`,
`PopulateQuaternionBuffer` `0x18378C7D0`,
`UpdateCommandsBuffer` `0x18378EE50`.

**État** : **complet**.

---

## 1. Rôle et frontière

`SimFrameComponentBuffers` est **le conteneur d'une frame de simulation côté
client** : 30+ buffers typés, remplis en une passe depuis le flatbuffer
`SimFrame` fourni par `Simulation.dll`, puis exposés en **lecture seule** via
`IReadOnlySimFrameComponentBuffers`.

Il **possède** : tous les buffers de la frame, `_simFrame`, `_isPerspectiveFlipped`,
`FrameNumber`, `LocalArmyId`, `LocalAllianceId`.
Il **ne possède pas** : la production du flatbuffer (`Simulation`), ni la
politique d'historique (`SimFrameCollection`).

`SimFrameComponentBuffersExtensions` ajoute des helpers de lecture
(`GetHeadQuartersId`, `HaveLabelsChangedThisSimFrame`, `TryGetAbilityCharge`,
`TryGetArmyTechInfo`, `TryGetEntityStatus`).
`SimFrameComponentBufferUsageMetrics` / `BufferMetrics` mesurent l'occupation.
`EntityComponentBuffers` est une vue « une entité sur 2 frames ».

---

## 2. Cartographie

### 2.1 Champs (prouvés, dump managé + `Update` `0x18378B170`)

Voir la table complète dans
[`../01_cartographie_stack.md`](../01_cartographie_stack.md) §4.13. Rappel des
familles :

| Famille | Buffers |
|---|---|
| `NativeComponentBuffer<T>` | `ArmyBuffer`, `TypeBuffer`, `StateBuffer`, `TargetsBuffer`, `PositionBuffer`, `RotationBuffer`, `AimingRotationBuffer`, `VelocityBuffer`, `LabelBuffer`, `ActivationDataBuffer`, `PresentationLabelBuffer`, `SetupElapsedTimeBuffer`, `SpatialClustersBuffer` |
| `ComponentBuffer<T>` | `HealthBuffer`, `HQDataBuffer`, `TechInfoBuffer`, `LoadCapacityBuffer`, `ResourceBuildingBuffer`, `SelfDestructAuthorizationBuffer`, `AttackCycleInfoBuffer` |
| `ComponentArrayBuffer<T>` | `CommandsBuffer`, `AbilityChargesBuffer`, `StatusEffectsBuffer` |
| `SparseDataSet<T>` | `ArmyResourcesBuffer` |
| `FixedCapacityArray<T>` | `_hitByData` (`HitByEventData`), `_insufficiencies` (`Insufficiency`) |
| scalaire | `_isPerspectiveFlipped`, `_simFrame`, `FrameNumber`, `LocalArmyId`, `LocalAllianceId`, `BalanceOfPower`, `GameState`, `SimStats` |

### 2.2 Interface

`IReadOnlySimFrameComponentBuffers` expose les 26+ buffers en lecture
(`IReadOnlyComponentBuffer<T>`, `IReadOnlyNativeSparseDataSet<T>`,
`IReadOnlyComponentArrayBuffer<T>`, `ReadOnlySpan<T>`), plus `FrameNumber`,
`LocalAllianceId`, `GameState`, `SimStats`, `BalanceOfPower`, `HitByData`,
`Insufficiencies`.

> L'implémentation est **explicite** : `SimFrameComponentBuffers` implémente
> chaque `get_*` d'interface séparément. Ajouter un buffer impose d'ajouter la
> propriété des deux côtés.

### 2.3 Structs

| Struct | Champs | Source |
|---|---|---|
| `HitByEventData` | `VictimId`, `HitById`, `SourceType`, `AbilityId`, `IsProjectileHit`, `IsSplashHit` | dump managé |
| `StatusEffectData` | `StatusId` (`uint`), `Progress` (`float`) | dump managé |
| `SelfDestructAuthorizationData` | `SelfDestructAuthTimeLeft` (`float`), `Denied` (`bool`) | dump managé |

### 2.4 Métriques

`SimFrameComponentBufferUsageMetrics` : `Dictionary<string, BufferMetrics> _metricsMap`.

`BufferMetrics` : `CapacityUsed`, `ReservedCapacity`, `MaxValueEncountered`,
`ReservedMaxValue` + `CapacityUsedPercent`, `UnusedCapacity`,
`MaxValueDelta`, `MaxValueDeltaPercent`, `Aggregate`.

---

## 3. Flux d'exécution

### 3.1 `Update(bool isPerspectiveFlipped)` — prouvé `0x18378B170`

```text
_isPerspectiveFlipped = isPerspectiveFlipped
UpdateStateBuffer()
UpdateHealthBuffers()
UpdatePositionBuffer()
UpdateRotationBuffer()
UpdateAimingRotationBuffer()
UpdateVelocityBuffer()
UpdateLabelBuffer()
UpdatePresentationLabelBuffer()
UpdateArmyBuffer()
UpdateTypeBuffer()
UpdateTargetsBuffer()
UpdateActivationData()
UpdateSetupBuffers()
UpdateSpatialClustersBuffer()
UpdateHQDataBuffer()
UpdateTechInfoBuffer()
UpdateCommandsBuffer()
UpdateAbilityChargesBuffer()
UpdateStatusEffectsBuffer()
UpdateLoadCapacityBuffer()
UpdateSelfDestructAuthorizationBuffer()
UpdateArmyResourcesBuffer()
UpdateResourceBuildingDataBuffer()
UpdateHitByData()
UpdateInsufficienciesBuffer()
UpdateBalanceOfPower()
UpdateGameState()
UpdateSimStatsBuffer()
UpdateAttackCycleInfoBuffer()
```

Chaque `Update*Buffer` :

1. lit `Nullable<EntityXxxBuffer> get_Xxx()` (flatbuffer) ;
2. si la table est absente → `ThrowInvalidOperationException_InvalidOperation_NoValue()` ;
3. sinon copie les entrées (via `Populate*` pour les vecteurs/quaternions, ou
   `Add`/`Fill_Unchecked` pour les buffers managés).

Exemple `UpdateCommandsBuffer` (`0x18378EE50`) : lit `get_Commands()` et
`get_Lookup()`, puis
`ComponentBufferExtensions.Fill_Unchecked(_rangeBuffer, lookup, "CommandsBuffer")`
et remplit `CommandsBuffer` entrée par entrée.

### 3.2 `PopulateVectorBuffer` / `PopulateQuaternionBuffer`

**Prouvé** `0x18378CB90` (Vector3) et `0x18378C7D0` (Quaternion) :

```text
PopulateVectorBuffer(dest, entitySpan, dataOffset, dataLength, bufferName):
    dest.Clear()                                  // ou réallocation
    dest._ids.Fill_Unchecked(entitySpan)          // ids
    for i in 0..dataLength-1:
        v = read Vector3 at dataOffset + i*12
        if _isPerspectiveFlipped:
            v = flip(v)                           // xorps avec masque de signe
        dest[i] = v
```

La branche `cmp byte [r14+0x28], 0` (`_isPerspectiveFlipped`) prouve le
comportement conditionnel.

### 3.3 `FlipPerspective(bool)` — `0x18378BE90`

Écrit `_isPerspectiveFlipped` (@0x28) puis rappelle
`UpdatePositionBuffer`, `UpdateVelocityBuffer`, `UpdateRotationBuffer`,
`UpdateAimingRotationBuffer`.

### 3.4 `GatherMetrics()` — `0x18378BEE0`

Construit un `SimFrameComponentBufferUsageMetrics` et, pour chaque buffer,
`Capture(buffer, "Nom")`. Le `ToString()` trie les entrées par nom.

### 3.5 `Dispose()` — `0x18378AE20`

Libère les `NativeArray` des buffers natifs et appelle `Dispose()` sur les
sous-buffers.

### 3.6 `SimFrameComponentBuffersExtensions`

| Helper | Effet |
|---|---|
| `GetHeadQuartersId(buffers, armyId)` | `HQDataBuffer` → entité HQ de l'armée |
| `HaveLabelsChangedThisSimFrame(frames, entityId)` | compare `LabelBuffer` et `SimPresentationLabelsBuffer` entre `Previous` et `Current` |
| `TryGetAbilityCharge(buffers, entityId, abilityId)` | cherche dans `AbilityChargesBuffer` |
| `TryGetArmyTechInfo(buffers, armyId, out TechInfo)` | `HQ` → `TechInfoBuffer` |
| `TryGetEntityStatus(buffers, entityId, statusId)` | cherche dans `StatusEffectsBuffer` |

### 3.7 `EntityComponentBuffers`

```text
Initialize(uint entityId, IReadOnlySimFrameComponentBuffers current):
    EntityId = entityId
    SimFrameUpdate(last: null, current)

SimFrameUpdate(last, current):
    _lastFrameBuffers    = last
    _currentFrameBuffers = current
    // les propriétés lisent _currentFrameBuffers (et _lastFrameBuffers pour PrevState)
```

Propriétés : `ArmyId`, `EntityId`, `LocationAtFrameStart/End`,
`RotationAtFrameStart/End`, `VelocityAtFrameEnd`, `PrevState`, `State`,
`UnitType`, `ResourceBuildingData`, `TechInfo`.

> `SimFrameUpdate` (`0x183110D50`) : corps **prouvé** (deux stores d'indices) —
> `_lastFrameBuffers = last`, `_currentFrameBuffers = current`. `Initialize`
> pose `EntityId` puis appelle `SimFrameUpdate(current, current)` (les deux vues
> pointent la frame initiale).

---

## 4. Dépendances

`Uncapped.Flatbuffers` (`SimFrame`, `EntityIntBuffer`, …), `ComponentBuffer<T>`,
`NativeComponentBuffer<T>`, `ComponentArrayBuffer<T>`, `SparseDataSet<T>`,
`FixedCapacityArray<T>`, `ComponentBufferExtensions`, `Unity.Collections`.
Consommé par les 31 systèmes (`../../systems/`), le HUD, les VFX.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| remplir une frame | `Update(bool)` |
| changer de perspective | `FlipPerspective(bool)` |
| mesurer l'occupation | `GatherMetrics()` |
| libérer | `Dispose()` |
| lire un composant | buffer typé de l'interface |
| ajouter un buffer | voir [`../04_points_entree_et_extensions.md`](../04_points_entree_et_extensions.md) §4 |

---

## 6. Contraintes

- `Update` doit être appelé **avant** toute lecture.
- les tables flatbuffer absentes lèvent `InvalidOperation_NoValue` : un
  schéma incomplet casse la frame.
- `_hitByData` et `_insufficiencies` sont des `FixedCapacityArray<T>` à
  capacité fixe.
- `CommandsBuffer`/`AbilityChargesBuffer`/`StatusEffectsBuffer` sont des
  `ComponentArrayBuffer<T>` : spans invalidés par `Remove`.
- accès non thread-safe.

---

## 7. Exemples techniques

```csharp
frame.Update(isPerspectiveFlipped: false);

foreach (var (id, hp) in frame.HealthBuffer)
{
    int cur = hp.Item1, max = hp.Item2;
}

if (frame.PositionBuffer.TryGet(id) is Vector3 pos) { /* ... */ }

uint hq = SimFrameComponentBuffersExtensions.GetHeadQuartersId(frame, armyId);
if (SimFrameComponentBuffersExtensions.TryGetEntityStatus(frame, id, statusId) is StatusEffectData s)
{ /* s.StatusId, s.Progress */ }

var metrics = frame.GatherMetrics();
Console.WriteLine(metrics.ToString());
```

---

## 8. Recettes

**Observer** : `python -u il2cpp_disasm.py 0x18378B170 0x18378BE90 0x18378BEE0 0x18378EE50 0x18378CB90`.

**Lire une frame réelle** : voir [`../06_recettes.md`](../06_recettes.md) §7.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| offsets des buffers | prouvé | dump managé |
| ordre de remplissage | prouvé | `0x18378B170` |
| `Fill_Unchecked` sur `CommandsBuffer` | prouvé | `0x18378EE50` |
| flip conditionnel | prouvé | `0x18378CB90` |
| métriques | prouvé | `0x18378BEE0` |
| `EntityComponentBuffers.Initialize` | prouvé | `0x183C6E940` |

**État** : complet.

---

## 10. Réimplémentation (code propre)

### 10.1 `Update(bool)` — ordre exact

```csharp
public void Update(bool isPerspectiveFlipped)
{
    _isPerspectiveFlipped = isPerspectiveFlipped;
    UpdateStateBuffer();
    UpdateHealthBuffers();
    UpdatePositionBuffer();
    UpdateRotationBuffer();
    UpdateAimingRotationBuffer();
    UpdateVelocityBuffer();
    UpdateLabelBuffer();
    UpdatePresentationLabelBuffer();
    UpdateArmyBuffer();
    UpdateTypeBuffer();
    UpdateTargetsBuffer();
    UpdateActivationData();
    UpdateSetupBuffers();
    UpdateSpatialClustersBuffer();
    UpdateHQDataBuffer();
    UpdateTechInfoBuffer();
    UpdateCommandsBuffer();
    UpdateAbilityChargesBuffer();
    UpdateStatusEffectsBuffer();
    UpdateLoadCapacityBuffer();
    UpdateSelfDestructAuthorizationBuffer();
    UpdateArmyResourcesBuffer();
    UpdateResourceBuildingDataBuffer();
    UpdateHitByData();
    UpdateInsufficienciesBuffer();
    UpdateBalanceOfPower();
    UpdateGameState();
    UpdateSimStatsBuffer();
    UpdateAttackCycleInfoBuffer();
}
```

Preuve : `0x18378B170` (séquence d'appels).

### 10.2 Buffers natifs scalaires (`UpdateTypeBuffer`, `UpdateArmyBuffer`, `UpdateStateBuffer`, `UpdateTargetsBuffer`, `UpdateActivationData`, `UpdateSetupBuffers`, `UpdateSpatialClustersBuffer`, `UpdatePresentationLabelBuffer`, `UpdateLabelBuffer`)

Ces `Update*Buffer` lisent une table `EntityIntBuffer` (ou équivalent) et
remplissent un `NativeComponentBuffer<T>`/`NativeSparseDataSet<T>` via
`Fill_Unchecked(ids, values)`.

```csharp
private void UpdateTypeBuffer()
{
    EntityIntBuffer t = Require(_simFrame.Types);       // lève NoValue si absent
    TypeBuffer.Clear();
    TypeBuffer.Fill_Unchecked(t.Ids, t.Values);         // ids = entityIds, values = types
}

private void UpdateArmyBuffer()
{
    EntityIntBuffer t = Require(_simFrame.ArmyIds);
    ArmyBuffer.Clear();
    ArmyBuffer.Fill_Unchecked(t.Ids, t.Values);
}

private void UpdateStateBuffer()
{
    EntityIntBuffer t = Require(_simFrame.States);
    StateBuffer.Clear();
    StateBuffer.Fill_Unchecked(t.Ids, t.Values);
}

private T Require<T>(Nullable<T> v) where T : class
    => v ?? throw new InvalidOperationException();      // ThrowInvalidOperation_NoValue
```

> **Contrat flatbuffer** : chaque `get_X()` renvoie un `Nullable<Table>` ;
> absent → `InvalidOperation_NoValue`. Les champs `Ids`/`Values` sont des
> vecteurs du flatbuffer (l'index `__offset(6)` lu par le binaire correspond au
> champ 3 de la table, cf.
> [`../../reseau_et_steam/rgame_generated/06_sim_et_flatbuffers.md`](../../reseau_et_steam/rgame_generated/06_sim_et_flatbuffers.md)).

Preuves : `UpdateTypeBuffer` `0x18378CE20`, `UpdateArmyBuffer` `0x18378D030`
(même squelette : `get_Types`/`get_ArmyIds`, `__offset(6)`, `GetUint`, chaîne
`"TypeBuffer"`/`"ArmyBuffer"`).

### 10.3 Buffers natifs vectoriels (`UpdatePositionBuffer`, `UpdateVelocityBuffer`, `UpdateRotationBuffer`, `UpdateAimingRotationBuffer`)

```csharp
private void UpdatePositionBuffer()
{
    EntityVec3Buffer t = Require(_simFrame.Positions);
    PopulateVectorBuffer(PositionBuffer, t.Ids, t.DataOffset, t.Count, "PositionBuffer");
}

private void UpdateVelocityBuffer()
{
    EntityVec3Buffer t = Require(_simFrame.Velocities);
    PopulateVectorBuffer(VelocityBuffer, t.Ids, t.DataOffset, t.Count, "VelocityBuffer");
}

private void UpdateRotationBuffer()
{
    EntityVec4Buffer t = Require(_simFrame.Rotations);
    PopulateQuaternionBuffer(RotationBuffer, t.Ids, t.DataOffset, t.Count, "RotationBuffer");
}

private void UpdateAimingRotationBuffer()
{
    EntityVec4Buffer t = Require(_simFrame.AimingRotations);
    PopulateQuaternionBuffer(AimingRotationBuffer, t.Ids, t.DataOffset, t.Count, "AimingRotationBuffer");
}
```

Preuves : `UpdatePositionBuffer` `0x18378DA40` (lit `get_Positions()`,
`Vectors(i)`, `__offset(6)`), `UpdateVelocityBuffer` `0x18378E060`,
`UpdateRotationBuffer` `0x18378DC40`, `UpdateAimingRotationBuffer` `0x18378DE50`.

### 10.4 `PopulateVectorBuffer` / `PopulateQuaternionBuffer`

```csharp
private void PopulateVectorBuffer(NativeComponentBuffer<Vector3> dest,
    ReadOnlySpan<uint> entitySpan, int dataOffset, int dataLength, string bufferName)
{
    dest.Clear();
    dest._ids.Fill_Unchecked(entitySpan);
    for (int i = 0; i < dataLength; i++)
    {
        Vector3 v = _simFrame.ReadVector3(dataOffset + i * 12);
        if (_isPerspectiveFlipped) v = FlipSign(v);   // xorps avec masque de signe
        dest[i] = v;
    }
}

private void PopulateQuaternionBuffer(NativeComponentBuffer<Quaternion> dest,
    ReadOnlySpan<uint> entitySpan, int dataOffset, int dataLength, string bufferName)
{
    dest.Clear();
    dest._ids.Fill_Unchecked(entitySpan);
    for (int i = 0; i < dataLength; i++)
    {
        Quaternion q = _simFrame.ReadQuaternion(dataOffset + i * 16);
        if (_isPerspectiveFlipped) q = FlipSign(q);
        dest[i] = q;
    }
}
```

Preuve : `PopulateVectorBuffer` `0x18378CB90`, `PopulateQuaternionBuffer`
`0x18378C7D0` (branche `cmp byte [r14+0x28],0` = `_isPerspectiveFlipped`).

### 10.5 `FlipPerspective`

```csharp
public void FlipPerspective(bool flipPerspective)
{
    _isPerspectiveFlipped = flipPerspective;
    UpdatePositionBuffer();
    UpdateVelocityBuffer();
    UpdateRotationBuffer();
    UpdateAimingRotationBuffer();
}
```

Preuve : `0x18378BE90`. Les `Populate*` appliquent un `xorps` avec le masque de
signe `-0.0f` en chaque lane (constante `0x1864E5E00` = `00000080`×4) ; après
réassemblage via `unpcklps`, un vecteur position/vélocité devient **`(-x, y, -z)`**
(négation de X et Z, Y conservé = symétrie par rapport à l'axe Y / rotation 180°
autour de Y).

### 10.6 `GatherMetrics`

```csharp
public SimFrameComponentBufferUsageMetrics GatherMetrics()
{
    var metrics = new SimFrameComponentBufferUsageMetrics();
    metrics.Capture(HealthBuffer,            "HealthBuffer");
    metrics.Capture(HQDataBuffer,            "HQDataBuffer");
    metrics.Capture(TechInfoBuffer,          "TechInfoBuffer");
    metrics.Capture(LoadCapacityBuffer,      "LoadCapacityBuffer");
    metrics.Capture(ResourceBuildingBuffer,  "ResourceBuildingBuffer");
    metrics.Capture(SelfDestructAuthorizationBuffer, "SelfDestructAuthorizationBuffer");
    metrics.Capture(CommandsBuffer,          "CommandsBuffer");
    metrics.Capture(AbilityChargesBuffer,    "AbilityChargesBuffer");
    metrics.Capture(StatusEffectsBuffer,     "StatusEffectsBuffer");
    metrics.Capture(PositionBuffer,          "PositionBuffer");
    metrics.Capture(RotationBuffer,          "RotationBuffer");
    metrics.Capture(AimingRotationBuffer,    "AimingRotationBuffer");
    metrics.Capture(VelocityBuffer,          "VelocityBuffer");
    metrics.Capture(StateBuffer,             "StateBuffer");
    metrics.Capture(ArmyBuffer,              "ArmyBuffer");
    metrics.Capture(TypeBuffer,              "TypeBuffer");
    metrics.Capture(TargetsBuffer,           "TargetsBuffer");
    metrics.Capture(LabelBuffer,             "LabelBuffer");
    metrics.Capture(PresentationLabelBuffer, "PresentationLabelBuffer");
    metrics.Capture(ActivationDataBuffer,    "ActivationDataBuffer");
    metrics.Capture(SetupElapsedTimeBuffer,  "SetupElapsedTimeBuffer");
    metrics.Capture(SpatialClustersBuffer,   "SpatialClustersBuffer");
    metrics.Capture(AttackCycleInfoBuffer,   "AttackCycleInfoBuffer");
    metrics.Capture(ArmyResourcesBuffer,     "ArmyResourcesBuffer");
    metrics.Capture(_hitByData,              "HitByData");
    metrics.Capture(_insufficiencies,        "Insufficiencies");
    return metrics;
}
```

Preuve : `0x18378BEE0` (dictionnaire `Dictionary<string,BufferMetrics>`, noms
exacts visibles dans les chaînes).

### 10.7 `SimFrameComponentBufferUsageMetrics` / `BufferMetrics`

```csharp
public sealed class SimFrameComponentBufferUsageMetrics
{
    private readonly Dictionary<string, BufferMetrics> _metricsMap = new();

    public void Capture<T>(IReadOnlySparseDataSet_Common<T> buffer, string name)
    {
        var m = new BufferMetrics
        {
            CapacityUsed = buffer.Count,
            ReservedCapacity = buffer.IdSet.Capacity,
            MaxValueEncountered = buffer.IdSet.MaxValue,
            ReservedMaxValue = buffer.IdSet.MaxValue,
        };
        _metricsMap[name] = m;
    }

    public void Capture<T>(ComponentArrayBuffer<T> buffer, string name) { /* idem via buffer.Count/IdSet */ }
    public void Capture<T>(FixedCapacityArray<T> buffer, string name) { /* idem via buffer.Count/Capacity */ }

    public void Aggregate(in SimFrameComponentBufferUsageMetrics other)
    { foreach (var kv in other._metricsMap) { if (_metricsMap.TryGetValue(kv.Key, out var m)) m.Aggregate(kv.Value); else _metricsMap[kv.Key] = kv.Value; } }
}

public sealed class BufferMetrics
{
    public int CapacityUsed { get; internal set; }
    public int ReservedCapacity { get; internal set; }
    public int MaxValueEncountered { get; internal set; }
    public int ReservedMaxValue { get; internal set; }
    public int UnusedCapacity => ReservedCapacity - CapacityUsed;
    public int MaxValueDelta => ReservedMaxValue - MaxValueEncountered;
    public float CapacityUsedPercent => ReservedCapacity == 0 ? 0f : (float)CapacityUsed / ReservedCapacity;
    public float MaxValueDeltaPercent  => ReservedMaxValue == 0 ? 0f : (float)MaxValueDelta / ReservedMaxValue;

    public void Aggregate(in BufferMetrics other)
    {
        CapacityUsed         = Math.Max(CapacityUsed, other.CapacityUsed);
        ReservedCapacity     = Math.Max(ReservedCapacity, other.ReservedCapacity);
        MaxValueEncountered  = Math.Max(MaxValueEncountered, other.MaxValueEncountered);
        ReservedMaxValue     = Math.Max(ReservedMaxValue, other.ReservedMaxValue);
    }
}
```

Preuves : `SimFrameComponentBufferUsageMetrics.Aggregate` `0x183793540`,
`ToString` `0x183793870`, ctor `0x183793A10` ; `BufferMetrics.Aggregate`
`0x183793CA0`, `get_UnusedCapacity` `0x183793C20`.

### 10.8 `EntityComponentBuffers`

```csharp
public sealed class EntityComponentBuffers
{
    public const uint InvalidEntityId = uint.MaxValue;

    public uint EntityId { get; private set; }                                  // +0x10
    private IReadOnlySimFrameComponentBuffers _lastFrameBuffers;                 // +0x18
    private IReadOnlySimFrameComponentBuffers _currentFrameBuffers;             // +0x20

    // ArmyId : 0x1F si absent
    public uint ArmyId
        => _currentFrameBuffers.ArmyBuffer.TryGet(EntityId) ?? 0x1Fu;

    public IntKey<UnitType> UnitType
        => _currentFrameBuffers.TypeBuffer[EntityId];               // lève si absent

    public EntityState State
        => _currentFrameBuffers.StateBuffer.TryGet(EntityId) ?? (EntityState)uint.MaxValue;

    public EntityState PrevState
        => _lastFrameBuffers.StateBuffer.TryGet(EntityId) ?? (EntityState)uint.MaxValue;

    public Vector3 LocationAtFrameEnd
        => _currentFrameBuffers.PositionBuffer.TryGet(EntityId) ?? Vector3.zero;

    public Vector3 LocationAtFrameStart
        => State == (EntityState)0x0E
            ? LocationAtFrameEnd
            : _lastFrameBuffers.PositionBuffer.TryGet(EntityId) ?? LocationAtFrameEnd;

    public Quaternion RotationAtFrameEnd
        => _currentFrameBuffers.RotationBuffer.TryGet(EntityId) ?? Quaternion.identity;

    public Quaternion RotationAtFrameStart
        => State == (EntityState)0x0E
            ? RotationAtFrameEnd
            : _lastFrameBuffers.RotationBuffer.TryGet(EntityId) ?? RotationAtFrameEnd;

    public Vector3 VelocityAtFrameEnd
        => _currentFrameBuffers.VelocityBuffer.TryGet(EntityId) ?? Vector3.zero;

    public Nullable<ResourceBuildingData> ResourceBuildingData
        => _currentFrameBuffers.ResourceBuildingBuffer.TryGet(EntityId);

    public Nullable<TechInfo> TechInfo
        => _currentFrameBuffers.TechInfoBuffer.TryGet(EntityId);

    public void Initialize(uint entityId, IReadOnlySimFrameComponentBuffers current)
    {
        EntityId = entityId;
        SimFrameUpdate(current, current);   // les deux vues pointent la frame initiale
    }

    // SimFrameUpdate (0x183110D50) : corps PROUVÉ — deux stores
    //   _lastFrameBuffers (+0x18) = last
    //   _currentFrameBuffers (+0x20) = current   (barrière d'écriture GC)
    public void SimFrameUpdate(IReadOnlySimFrameComponentBuffers last,
                               IReadOnlySimFrameComponentBuffers current)
    {
        _lastFrameBuffers = last;
        _currentFrameBuffers = current;
    }
}
```

Preuves : `get_ArmyId` `0x183C6E950` (repli `0x1F`), `get_UnitType`
`0x183C6EA00`, `get_LocationAtFrameStart` `0x183C6EA90` (comparaison
`State == 0x0E`), `get_LocationAtFrameEnd` `0x183C6EB90` (repli
`Vector3.zero`), `get_RotationAtFrameStart` `0x183C6ECB0`,
`get_RotationAtFrameEnd` `0x183C6EDB0` (repli `Quaternion.identity`),
`get_VelocityAtFrameEnd` `0x183C6EED0`, `get_ResourceBuildingData`
`0x183C6EFF0`, `get_TechInfo` `0x183C6F090`, `get_State` `0x183C6F130`,
`get_PrevState` `0x183C6F1E0`, `Initialize` `0x183C6E940`.

### 10.9 `SimFrameComponentBuffersExtensions`

```csharp
public static uint GetHeadQuartersId(this IReadOnlySimFrameComponentBuffers buffers, uint armyId)
{
    foreach (var (hqId, _) in buffers.HQDataBuffer)
    {
        if (buffers.ArmyBuffer[hqId] == armyId) return hqId;
    }
    return uint.MaxValue;
}

public static bool TryGetArmyTechInfo(this IReadOnlySimFrameComponentBuffers buffers,
                                      uint armyId, out TechInfo techInfo)
{
    uint hq = buffers.GetHeadQuartersId(armyId);
    if (hq == uint.MaxValue) { techInfo = default; return false; }
    return buffers.TechInfoBuffer.TryGetValue(hq, out techInfo);
}

public static Nullable<SimAbilityCharge> TryGetAbilityCharge(
    this IReadOnlySimFrameComponentBuffers buffer, uint entityId, uint abilityId)
{
    if (!buffer.AbilityChargesBuffer.TryGetValue(entityId, out ReadOnlySpan<SimAbilityCharge> charges))
        return null;
    foreach (SimAbilityCharge c in charges)
        if (c.AbilityId == abilityId) return c;
    return null;
}

public static Nullable<StatusEffectData> TryGetEntityStatus(
    this IReadOnlySimFrameComponentBuffers buffer, uint entityId, uint statusId)
{
    if (!buffer.StatusEffectsBuffer.TryGetValue(entityId, out ReadOnlySpan<StatusEffectData> statuses))
        return null;
    foreach (StatusEffectData s in statuses)
        if (s.StatusId == statusId) return s;
    return null;
}

public static bool HaveLabelsChangedThisSimFrame(
    this IReadOnlySimFrameCollection frames, uint entityId)
{
    var cur = frames.Current;
    var prev = frames.Previous;

    uint uCur  = cur.LabelBuffer.TryGet(entityId)?.Value  ?? 0;
    uint uPrev = prev.LabelBuffer.TryGet(entityId)?.Value ?? 0;
    uint pCur  = cur.SimPresentationLabelsBuffer.TryGet(entityId)?.Value  ?? 0;
    uint pPrev = prev.SimPresentationLabelsBuffer.TryGet(entityId)?.Value ?? 0;

    return uCur != uPrev || pCur != pPrev;
}
```

Preuves : `GetHeadQuartersId` `0x183C6F290` (itère `HQDataBuffer`, lit
`ArmyBuffer[entityId]`, compare à `armyId`, repli `0xFFFFFFFF`),
`TryGetArmyTechInfo` `0x183C6F480`, `TryGetAbilityCharge` `0x183C6F5A0`
(itère `AbilityChargesBuffer`, compare `GetUint` = `AbilityId`),
`TryGetEntityStatus` `0x183C6F800` (compare `StatusId`),
`HaveLabelsChangedThisSimFrame` `0x183C6F9D0` (compare `LabelBuffer` et
`SimPresentationLabelsBuffer` entre `Current` et `Previous`).

### 10.10 `ComponentArrayBuffer` : `UpdateCommandsBuffer`, `UpdateAbilityChargesBuffer`, `UpdateStatusEffectsBuffer`

```csharp
private void UpdateCommandsBuffer()
{
    EntityCommands t = Require(_simFrame.Commands);          // get_Commands()
    ArrayRange lookup = Require(t.Lookup);                   // get_Lookup()
    ComponentBufferExtensions.Fill_Unchecked(_rangeBuffer: CommandsBuffer._rangeBuffer,
                                             lookup, "CommandsBuffer");
    for (int i = 0; i < t.Count; i++)
        CommandsBuffer.MapRange(t.EntityId(i), lookup.Range(i));
}

private void UpdateAbilityChargesBuffer()
{
    EntityAbilityChargesBuffer t = Require(_simFrame.Charges);
    ArrayRange lookup = Require(t.Lookup);
    ComponentBufferExtensions.Fill_Unchecked(AbilityChargesBuffer._rangeBuffer, lookup, "AbilityChargesBuffer");
    for (int i = 0; i < t.Count; i++)
        AbilityChargesBuffer.MapRange(t.EntityId(i), lookup.Range(i));
}

private void UpdateStatusEffectsBuffer()
{
    EntityStatusEffectsBuffer t = Require(_simFrame.StatusEffects);
    ArrayRange lookup = Require(t.Lookup);
    ComponentBufferExtensions.Fill_Unchecked(StatusEffectsBuffer._rangeBuffer, lookup, "StatusEffectsBuffer");
    for (int i = 0; i < t.Count; i++)
        StatusEffectsBuffer.MapRange(t.EntityId(i), lookup.Range(i));
}
```

Preuves : `UpdateCommandsBuffer` `0x18378EE50` (`get_Commands`,
`get_Lookup`, `Fill_Unchecked(ComponentBuffer<Range>, ArrayRange,
"CommandsBuffer")`, `Commands(i)` par élément) ; `UpdateAbilityChargesBuffer`
`0x18378F1F0` ; `UpdateStatusEffectsBuffer` `0x18378F590`.

### 10.11 Buffers managés restants

```csharp
private void UpdateHealthBuffers()
{
    EntityHealthBuffer t = Require(_simFrame.Health);
    HealthBuffer.Clear();
    foreach (var (id, cur, max) in t.Entries)
        HealthBuffer[id] = (cur, max);                 // (currentHealth, maxHealth)
}

private void UpdateHQDataBuffer()      { HQDataBuffer.Fill(Require(_simFrame.Hq).Entries); }
private void UpdateTechInfoBuffer()    { TechInfoBuffer.Fill(Require(_simFrame.TechInfos).Entries); }
private void UpdateLoadCapacityBuffer(){ LoadCapacityBuffer.Fill(Require(_simFrame.Capacities).Entries); }
private void UpdateResourceBuildingDataBuffer()
                                       { ResourceBuildingBuffer.Fill(Require(_simFrame.ResourceBuildings).Entries); }
private void UpdateSelfDestructAuthorizationBuffer()
                                       { SelfDestructAuthorizationBuffer.Fill(Require(_simFrame.SelfDestructAuthorizations).Entries); }
private void UpdateArmyResourcesBuffer(){ ArmyResourcesBuffer.Fill(Require(_simFrame.ArmyResources).Entries); }
private void UpdateAttackCycleInfoBuffer(){ AttackCycleInfoBuffer.Fill(Require(_simFrame.AttackCycles).Entries); }

private void UpdateHitByData()
{
    HitByBuffer t = Require(_simFrame.HitEvents);
    _hitByData.Clear();
    foreach (HitByData h in t.Entries) _hitByData.Add(new HitByEventData { /* VictimId, HitById, SourceType, AbilityId, IsProjectileHit, IsSplashHit */ });
}

private void UpdateInsufficienciesBuffer()
{
    InsufficienciesBuffer t = Require(_simFrame.Insufficiencies);
    _insufficiencies.Clear();
    foreach (Insufficiency e in t.Entries) _insufficiencies.Add(e);
}

private void UpdateSetupBuffers()
{
    SetupTimeBuffer t = Require(_simFrame.SetupTimes);
    SetupElapsedTimeBuffer.Clear();
    SetupElapsedTimeBuffer.Fill_Unchecked(t.Ids, t.Values);
}

private void UpdateSimStatsBuffer()  { SimStats = Require(_simFrame.SimStats); }
private void UpdateBalanceOfPower()  { BalanceOfPower = Require(_simFrame.BalanceOfPower); }
private void UpdateGameState()       { GameState = Require(_simFrame.GameState); }
```

Preuves : `UpdateHealthBuffers` `0x18378D560` (`get_Health`),
`UpdateHQDataBuffer` `0x18378F9A0` (`get_Hq` + `HqData(i)`),
`UpdateTechInfoBuffer` `0x18378EB80` (`get_TechInfos` + `TechInfo(i)`),
`UpdateLoadCapacityBuffer` `0x18378E8B0` (`get_Capacities`),
`UpdateResourceBuildingDataBuffer` `0x1837904B0` (`get_ResouceBuildings`),
`UpdateSelfDestructAuthorizationBuffer` `0x183790D10`,
`UpdateArmyResourcesBuffer` `0x183790210` (`get_ArmyResources`),
`UpdateAttackCycleInfoBuffer` `0x183793180` (`get_AttackCycles`),
`UpdateHitByData` `0x18378FC70` (`get_HitEvents`),
`UpdateInsufficienciesBuffer` `0x183790A20` (`get_Insufficiencies`),
`UpdateSetupBuffers` `0x183792D60` (`get_SetupTimes`),
`UpdateSimStatsBuffer` `0x183791090` (`get_SimStats`),
`UpdateBalanceOfPower` `0x183790150`, `UpdateGameState` `0x183790960`
(`get_GameState`).