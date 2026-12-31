# Services — les 77 types de `Uncapped.Collections` + `ComponentBuffers`

**Rôle** : une fiche par famille de types, couvrant **tous** les types du lot
LOT-02. Chaque fiche suit le contrat
[`../../LEDGER/00_contrat_de_documentation.md`](../../LEDGER/00_contrat_de_documentation.md)
et donne : rôle, cartographie, flux, dépendances, points d'entrée, contraintes,
exemples techniques, recettes, preuves.

**Ordre de lecture** : [`../01_cartographie_stack.md`](../01_cartographie_stack.md)
puis la fiche de la famille.

| # | Fiche | Types couverts | État |
|---:|---|---|---|
| 01 | [abstractsparseset](01_abstractsparseset.md) | `AbstractSparseSet`, `BitHelper`, `LookupResult`, `Enumerator`, `IReadOnlySparseSet`, `IReadOnlySet` | **complet** |
| 02 | [sparseset](02_sparseset.md) | `SparseSet`, `SparseSetCollisionException`, `SparseSetDebugView`, `ISparseDataSet_Common` | **complet** |
| 03 | [nativesparseset](03_nativesparseset.md) | `NativeSparseSet`, `NativeEntityIdSet`, `NativeSparseSetJobData`, `IReadOnlyNativeSparseDataSet`, `NativeSliceExtensions` | **complet** |
| 04 | [entityidset](04_entityidset.md) | `EntityIdSet`, `EntityIdSetDebugView` | **complet** |
| 05 | [sparsedataset](05_sparsedataset.md) | `SparseDataSet`, `SlowEnumerator`, `SparseDataSetDebugView`, `IReadOnlySparseDataSet`, `IReadOnlySparseDataSet_Common` | **complet** |
| 06 | [nativesparsedataset](06_nativesparsedataset.md) | `NativeSparseDataSet`, `SlowEnumerator`, `NativeSparseSetJobData` | **complet** |
| 07 | [componentbuffer](07_componentbuffer.md) | `ComponentBuffer`, `NativeComponentBuffer`, `IReadOnlyComponentBuffer`, `ComponentBufferExtensions`, `ComponentBufferDebugView` | **complet** |
| 08 | [componentarraybuffer](08_componentarraybuffer.md) | `ComponentArrayBuffer`, `Enumerator`, `IReadOnlyComponentArrayBuffer`, `ComponentArrayBufferDebugView` | **complet** |
| 09 | [componentlookup](09_componentlookup.md) | `ComponentLookup` | **complet** |
| 10 | [simframe_buffers](10_simframe_buffers.md) | `SimFrameComponentBuffers`, `IReadOnlySimFrameComponentBuffers`, `SimFrameComponentBuffersExtensions`, `SimFrameComponentBufferUsageMetrics`, `BufferMetrics`, `EntityComponentBuffers`, `HitByEventData`, `StatusEffectData`, `SelfDestructAuthorizationData` | **complet** |
| 11 | [simframecollection](11_simframecollection.md) | `SimFrameCollection`, `IReadOnlySimFrameCollection` | **complet** |
| 12 | [unitset](12_unitset.md) | `UnitSet`, `UnitSetDebugView`, `IReadOnlyUnitSet` | **complet** |
| 13 | [unitselectionset](13_unitselectionset.md) | `UnitSelectionSet`, `LedUnitSet`, `SelectedEntitiesOfType(Enumerator)`, `SelectedEntitiesWithAbility(Enumerator)`, `SelectedUnitTypes(Enumerator)`, `SelectedUnitTypeAndAbilities`, `SelectedUnitTypesAndAbilitiesEnumerator`, `IReadOnlyUnitSelectionSet` | **complet** |
| 14 | [generiques](14_generiques.md) | `FixedCapacityArray`, `FixedCapacityArrayView`, `ImmutableList`, `IndexSetCollection`, `OrderedDictionary`, `KeysCollection`, `ValuesCollection`, `Pool`, `PriorityQueue`, `UnorderedItemsCollection`, `PriorityQueueDebugView`, `RingBuffer`, `FastParallelArrayEnumerator` | **complet** |

**Total couvert** : 77 types (56 + 21).

**Renvois** : l'**usage** de ces buffers par les systèmes est dans
[`../../systems/`](../../systems/README.md) ; la production des flatbuffers par
`Simulation` est dans [`../../HDRP/02_simulation_native.md`](../../HDRP/02_simulation_native.md).
