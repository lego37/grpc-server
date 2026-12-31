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
| `Dictionary<IntKey<UnitType>, LedUnitSet>` | ordre d'itération non garanti | dump managé |

---

## 2. IL2CPP / code générique

**Contrainte** : les méthodes des types génériques (`SparseDataSet<T>`,
`NativeSparseDataSet<T>`, `RingBuffer<T>`, `FixedCapacityArray<T>`, `Pool<T>`,
`PriorityQueue<,>`, `OrderedDictionary<,>`, `ImmutableList<T>`) sont
**partagées** (ou inlinées) et **n'apparaissent pas** dans `names_index.tsv`.

**Résolution (prouvée)** : `serveur/Il2CppInspector_output/il2cpp.json`
contient la table `addressMap` avec une entrée `{virtualAddress, name, signature,
dotNetSignature, group}` pour **chaque** instanciation générique
(`constructedGenericMethods`). On lit donc l'**adresse** de chaque corps
générique, puis on le désassemble normalement (`il2cpp_disasm.py`).

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u find_group.py "Collections/Pool"      # adresse de chaque méthode
python -u il2cpp_disasm.py 0x1822BB710          # GetRaw
```

Instanciations concrètes utilisées comme preuve :

| Instanciation | Méthodes prouvées (VA) |
|---|---|
| `RingBuffer<System.Object>` | ctor `0x182505110`, `Push` `0x1825053C0`, `Pop` `0x182505320`, `TryGet` `0x1825051C0`, `Clear` `0x182505610`, `Contains` `0x182505550` |
| `Pool<System.Object>` | `Init` `0x1822BB580`, `GetRaw` `0x1822BB710`, `Get` `0x1822BBC50`, `Release` `0x1822BB790`, `Reserve` `0x1822BB820` |
| `PriorityQueue<System.Int32,System.Single>` | `Enqueue` `0x1822DD260`, `Dequeue` `0x1822DD4E0`, `Peek` `0x1822DD460`, `Heapify` `0x1822DE4C0` |
| `FixedCapacityArray<System.Object>` | `Add` `0x181713870`, `RemoveAt` `0x1817138B0`, `CopyFrom` `0x181713C10`, `Clear` `0x181713B10` |
| `SparseDataSet<System.Int32>` / `<System.Object>` | `Add` `0x1825E4270`, `Remove` `0x1825E5020`, `TryGetValue` `0x1825DA3F0` |
| `NativeSparseDataSet<System.Single>` | `Add` `0x1821D96B0`, `AddUnchecked` `0x1821D9600`, `TryGet` `0x1821D97F0`, `MarshallForJob` `0x1821D81C0` |
| `OrderedDictionary<,>` | `Add` `0x182275EC0`, `get_Item` `0x1822766B0`, `Insert` `0x182275020`, `GetAt` `0x182274A20` |
| `ImmutableList<>` | ctor `0x1818AE9F0`, `get_Item` `0x1818AEAE0` |
| `FastParallelArrayEnumerator<System.UInt32,System.Int32>` | `MoveNext` `0x1816F4370` |
| `ComponentBuffer<Range>`, `ComponentArrayBuffer<StatusEffectData>`, `NativeSparseDataSet<Quaternion>` | `0x183788600`, `0x182C1C3B0`, `0x1821D7F90` |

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

## 7. Ce qui n'est pas dérivable des artefacts seuls

Tout le **contrat, les structures et les algorithmes** sont dérivés (voir
`00_sources_et_preuves.md` §6, aucune limite ouverte). Il ne reste que des
**mesures** :

| Non mesuré ici | Raison | Contournement |
|---|---|---|
| valeurs runtime (positions, PV, statuts réels) | état de simulation | lancer le jeu + Frida |
| exécution du code managé hors du build | IL2CPP natif | harnais Frida sur `GameAssembly.dll` |
| ordre d'itération du `Dictionary<IntKey<UnitType>,…>` | non garanti par .NET | trier explicitement |
| valeurs backend retail | backend non livré | FrontEmu / protos |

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
