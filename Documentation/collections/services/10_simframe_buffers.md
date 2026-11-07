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

> `SimFrameUpdate` (`0x183110D50`) est une VA **fusionnée** (alias UI) : le
> corps exact n'est pas lisible ; les sorties sont prouvées par les propriétés.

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