# 05 — Contraintes

**Rôle** : lister ce qui borne l'usage de ces collections (Unity, IL2CPP,
mémoire non managée, structs, threading, build), et ce qui est **impossible**
avec les artefacts disponibles.

**Niveau** : **prouvé** (signatures, champs, appels) sauf mention.

---

## 1. Contraintes moteur / Unity

| Contrainte | Détail | Preuve |
|---|---|---|
| `NativeArray<T>` / `NativeSlice<T>` | mémoire non managée Unity ; `Dispose` obligatoire | `NativeSparseSet : IDisposable`, `NativeSparseDataSet<T> : IDisposable` |
| `ReadOnly<T>` | vue lecture seule pour jobs | `NativeSparseSetJobData<T>._sparse` `[ReadOnly]` |
| `Burst`/Jobs | `MarshallForJob()` renvoie une struct blittable | `NativeSparseSetJobData<T>` |
| `Span<T>`/`Memory<T>` | API de lecture moderne ; pas d'allocation | `FixedCapacityArray<T>.Span/Memory`, `ComponentArrayBuffer<T>.get_Item` |
| `Range` (`System.Range`) | `ComponentArrayBuffer` indexe par `Range` | `ComponentBuffer<Range> _rangeBuffer` |
| pas de `Dictionary<TKey,TValue>` non ordonné pour la sélection | `UnitSelectionSet` utilise `Dictionary<IntKey<UnitType>, LedUnitSet>` (ordre non garanti) | dump managé |

---

## 2. IL2CPP / code générique

**Contrainte majeure** : les méthodes des types génériques
(`SparseDataSet<T>`, `NativeSparseDataSet<T>`, `RingBuffer<T>`,
`FixedCapacityArray<T>`, `Pool<T>`, `PriorityQueue<,>`, `OrderedDictionary<,>`,
`ImmutableList<T>`) sont **partagées** (ou inlinées) et **n'apparaissent pas**
dans `names_index.tsv`. Conséquence :

- on ne peut pas désassembler `SparseDataSet<T>.Add` par son nom ;
- on **doit** passer par une **instanciation concrète** (type valeur) ou par un
  appel depuis une méthode non générique.

Instanciations concrètes indexées utilisables comme preuve :

| Méthode | VA | Prouve |
|---|---|---|
| `ComponentBuffer<Range>.Fill_Unchecked` | `0x183788600` | `SparseDataSet<T>._values @0x10`, `._ids @0x18` |
| `ComponentArrayBuffer<StatusEffectData>.AddValuesAndMapRange` | `0x182C1C3B0` | layout `ComponentArrayBuffer` |
| `ComponentArrayBuffer<StatusEffectData>.TryGetValue` | `0x182C1CA00` | `FixedCapacityArray.Count @0x10`, `._data @0x18` |
| `ComponentArrayBuffer<StatusEffectData>.Remove` | `0x182C1CCD0` | `_version @0x20` |
| `NativeSparseDataSet<Quaternion>` ctors | `0x1821D7F90`/`0x1821D8030`/`0x1821D7FC0` | layout `NativeSparseDataSet` |
| `RingBuffer<…>.Pop` (appelé par `PopFrame`) | `0x1804CB580` | layout `RingBuffer` |

---

## 3. Fixes vs dynamiques

| Aspect | Contrainte |
|---|---|
| `_sparse` | taille `maxValue+1` **fixe à la construction** ; `OutOfRange` si `(id & mask) >= maxValue` |
| `_dense` | taille `capacity` **fixe** ; `Add` lève si `Count >= Capacity` |
| `_values` (`SparseDataSet<T>`) | taille `maxValue+1` fixe |
| `FixedCapacityArray<T>` | capacité = `_data.Length` **fixe** ; pas de `resize` sauf `CopyFrom(..., allowResize:true)` |
| buffers de frame | capacité réservée à la construction du `SimFrameComponentBuffers` |
| `NativeArray` de frame | libérés par `Dispose`, pas de GC |

---

## 4. Structs vs classes

| Type | Genre | Conséquence |
|---|---|---|
| `HitByEventData`, `StatusEffectData`, `SelfDestructAuthorizationData` | struct | copiées par valeur, layout blittable |
| `SelectedEntitiesOfType`, `SelectedEntitiesWithAbility`, `SelectedUnitTypes`, `SelectedUnitTypeAndAbilities`, `Selected*Enumerator` | struct | retournées par valeur, pas d'allocation |
| `NativeSparseSetJobData<T>`, `FastParallelArrayEnumerator<T1,T2>`, `SlowEnumerator<T>`, `AbstractSparseSet.Enumerator` | struct | itérateurs/Jobs |
| `ComponentBuffer<T>` (T struct) | class + T[] | les valeurs sont **inline** dans le tableau |
| `ComponentBuffer<T>` (T class) | class + T[] | le tableau stocke des références |

`Range` (struct) comme type de `_rangeBuffer` : chaque entrée = 8 octets
(`Start`,`End`), copies par valeur.

---

## 5. Capacités par défaut

| Constante | Valeur | Où |
|---|---:|---|
| `EntityIdSet.DefaultCapacity` | 2048 | `EntityIdSet` |
| `EntityIdSet.DefaultMaxEntityId` | 2560 | `EntityIdSet` |
| `EntityIdSet.EntityIdMask` | `1048575` (`0xFFFFF`) | 20 bits |
| `EntityIdSet.EntityVersionMask` | `4293918720` (`0xFFF00000`) | 12 bits |
| `PriorityQueue.Arity` | 4 | tas 4-aire |
| `PriorityQueue.Log2Arity` | 2 | `log2(4)` |
| `EntityComponentBuffers.InvalidEntityId` | `4294967295` (`0xFFFFFFFF`) | sentinelle |
| `IndexSetCollection.InvalidSetId` | -1 | sentinelle |
| `IndexSetCollection.InitialSetId` | 0 | — |
| `Pool.Init(maxObjects=2147483647, defaultCapacity=2000)` | — | défauts |
| `NativeSparseSet` frame (via `ComponentLookup`) | capacity `0x800`/maxEntityId `0xA00`/mask `0xFFFFF` | `ComponentLookup.Rebuild` |

---

## 6. Threading / durée de vie

| Contrainte | Portée |
|---|---|
| accès non managé **non** thread-safe par défaut | `NativeSparseSet`, `NativeSparseDataSet<T>` |
| `MarshallForJob` produit une vue `ReadOnly` pour jobs | jobs systèmes |
| `_version` détecte une mutation pendant l'énumération | `SparseSet`, `SparseDataSet<T>`, `UnitSet`, `ComponentArrayBuffer<T>` |
| `SimFrameComponentBuffers.Dispose` libère les `NativeArray` de la frame | à appeler en fin de vie de la frame |
| `UnitSelectionSet.Count` exige une frame courante | sinon log « Timing error » |

---

## 7. Ce qui est impossible avec les artefacts

| Impossible | Raison | Contournement |
|---|---|---|
| désassembler un corps générique par nom | code partagé | instanciation concrète / ctor |
| lire un champ privé sans offset prouvé | pas de PDB | désassembler un ctor/une méthode |
| observer `EntityComponentBuffers.SimFrameUpdate` | VA fusionnée (`0x183110D50`) | lire via ses propriétés |
| garantir l'ordre du `Dictionary<IntKey<UnitType>,…>` | ordre d'itération non garanti | trier explicitement |
| reproduire une valeur runtime sans partie | état de simulation | lancer le jeu + Frida |
| exécuter le code managé hors du build | IL2CPP natif | harnais Frida sur `GameAssembly.dll` |

---

## 8. Contraintes de schéma flatbuffer

`SimFrameComponentBuffers.Update` lit les tables via
`Nullable<EntityIntBuffer> get_ArmyIds()` etc. Une **erreur de schéma**
(champ renommé/déplacé) fait lever `ThrowInvalidOperationException_NoValue()`
ou renvoyer des valeurs nulles silencieusement. Les schémas sont dans
[`../reseau_et_steam/rgame_generated/06_sim_et_flatbuffers.md`](../reseau_et_steam/rgame_generated/06_sim_et_flatbuffers.md).

---

## 9. Voir aussi

- [`07_pieges_et_limites.md`](07_pieges_et_limites.md)
- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)
