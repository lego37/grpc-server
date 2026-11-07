# 14 — Structures génériques (`FixedCapacityArray`, `RingBuffer`, `Pool`, `PriorityQueue`, `OrderedDictionary`, …)

**Identité** : `Uncapped.Collections.*`, `RGame.Collections`.
**Niveau** : **prouvé (structure / signatures)** — corps génériques non indexés,
sauf `RingBuffer.Pop` et `FixedCapacityArray` (prouvés par instanciation).

**État** : **complet**.

Types couverts : `FixedCapacityArray<T>`, `FixedCapacityArrayView<T>`,
`ImmutableList<T>`, `IndexSetCollection`,
`OrderedDictionary<TKey,TValue>`, `KeysCollection`, `ValuesCollection`,
`Enumerator` (×2), `Pool<T>`, `PriorityQueue<TElement,TPriority>`,
`UnorderedItemsCollection`, `Enumerator`, `PriorityQueueDebugView<,>`,
`RingBuffer<T>`, `FastParallelArrayEnumerator<T1,T2>`.

---

## 1. `FixedCapacityArray<T>`

**Rôle** : tableau à capacité fixe, base de `ComponentArrayBuffer` et de
`_hitByData`/`_insufficiencies`.

| Offset | Champ | Type | Source |
|---:|---|---|---|
| `+0x10` | `<Count>` | `int` | `0x182C1CA00`, `0x182C1D1C0` |
| `+0x18` | `_data` | `T[]` (`Capacity == _data.Length`) | `0x182C1CA00` |

API : `Add(T)`, `Clear()`, `CopyFrom(ReadOnlySpan<T>, bool allowResize)`,
`Remove(T)`, `RemoveAt(int)`, `RemoveRange(Range)`, `get_Item`/`set_Item`,
`Span`, `Memory`, `Count`, `Capacity`.

`CopyFrom` lève `ArgumentOutOfRangeException` avec le message
`"Unable to copy values with length {0} to {1} because it exceeds its max
capacity ({2})"` (prouvé par le corps partagé `0x1811FCA60`, chaîne
`"FixedCapacityArray"`).

`FixedCapacityArrayView<T>` : proxy de débogueur exposant `View : T[]`.

---

## 2. `RingBuffer<T>`

**Rôle** : tampon circulaire, base de `SimFrameCollection`.

| Offset | Champ | Type | Source |
|---:|---|---|---|
| `+0x10` | `_head` | `int` | `Pop` `0x1804CB580` |
| `+0x14` | `_tail` | `int` | `Push` |
| `+0x18` | `_mostRecent` | `int` | `SimFrameCollection.get_Current` |
| `+0x20` | `_buffer` | `T[]` | `Pop`, ctor |
| `+0x28` | `<Count>` | `int` | `Pop` |
| `+0x2C` | `<WillOverwrite>` | `bool` | ctor |

API : `RingBuffer(int capacity, bool overwrite)`, `Push(T)`, `Pop()`,
`Peek()`, `TryGet(int index, out T)`, `Clear()`, `Contains`, `CopyTo`,
`First`/`Last`/`Penultimate`, `IsFull`, `Capacity`, `Count`, `WillOverwrite`.

`Pop` (prouvé) :

```text
if Count == 0: throw InvalidOperationException("Ring buffer is empty!")
value = _buffer[_head]
_head = (_head + 1) % _buffer.Length
Count--
return value
```

`Push` : écrit à `_tail`, avance `_tail`, met `_mostRecent = _tail`, incrémente
`Count` (ou écrase la plus ancienne si `WillOverwrite`).

---

## 3. `Pool<T>` (abstraite)

**Rôle** : pool d'objets avec suivi.

| Champ | Type |
|---|---|
| `_typeTemplate` | `T` |
| `_maxObjectCount` | `int` |
| `_availableObjects` | `Stack<T>` |
| `_collectionCheck` | `bool` |
| `_createdObjectTracker` | `HashSet<T>` |
| `_outstandingObjects` | `HashSet<PoolObject<T>>` |

API : `Init(maxObjects, poolType, defaultCapacity, collectionCheck)`,
`Get()`, `GetRaw()`, `Release(PoolObject<T>)`, `Release(T)`, `ReleaseAll()`,
`Reserve(int, Action<T>)`, `CreatePooledItem()` / `OnDestroyPoolObject` /
`OnReleasedToPool` / `OnTakeFromPool` (abstraits), `CountActive/CountAll/CountInactive`.

Défauts : `maxObjects = 2147483647`, `defaultCapacity = 2000`,
`collectionCheck = false`.

---

## 4. `PriorityQueue<TElement,TPriority>`

**Rôle** : tas 4-aire (`Arity = 4`, `Log2Arity = 2`).

| Champ | Type |
|---|---|
| `_nodes` | `(TElement,TPriority)[]` |
| `_comparer` | `IComparer<TPriority>` |
| `_unorderedItems` | `UnorderedItemsCollection<TElement,TPriority>` |
| `_size` | `int` |
| `_version` | `int` |

API : `Enqueue`, `Dequeue`, `Peek`, `TryDequeue`, `TryPeek`, `EnqueueDequeue`,
`EnqueueRange`, `Clear`, `EnsureCapacity`, `TrimExcess`, `UnorderedItems`.

Méthodes internes : `Heapify`, `MoveUpDefaultComparer`/`MoveUpCustomComparer`,
`MoveDownDefaultComparer`/`MoveDownCustomComparer`, `GetParentIndex`,
`GetFirstChildIndex`, `Grow`, `RemoveRootNode`,
`InitializeComparer` (défaut = `Comparer<TPriority>.Default`).

> **Pas de champ d'ordre d'insertion** : à priorité égale, l'ordre de sortie
> n'est **pas** FIFO.

`UnorderedItemsCollection` : vue `IReadOnlyCollection<(TElement,TPriority)>`.
`PriorityQueueDebugView<,>` : proxy triant les items.

---

## 5. `OrderedDictionary<TKey,TValue>`

**Rôle** : dictionnaire qui **conserve l'ordre d'insertion**.

| Champ | Type |
|---|---|
| `_innerList` | `List<KeyValuePair<TKey,TValue>>` |
| `_innerDictionary` | `Dictionary<TKey,TValue>` |
| `_comparer` | `IEqualityComparer<TKey>` |

API : `Add`, `Insert(int,key,value)`, `Remove`, `TryGetValue`, `ContainsKey`,
`Clear`, `GetAt(int)`, `SetAt(int,value)`, `get_Item`/`set_Item`, `Keys`,
`Values`, `Count`, `CopyTo`.

`KeysCollection` / `ValuesCollection` (nested) : vues `ICollection<TKey>` /
`ICollection<TValue>` en lecture seule (les `Add`/`Remove` d'interface lèvent
`NotSupportedException`).

`Enumerator` (×2) : itèrent les `KeyValuePair` / clés / valeurs dans l'ordre.

---

## 6. `ImmutableList<T>`

**Rôle** : vue `IReadOnlyList<T>` sur une `List<T>` (`_innerList`).

API : `Count`, `get_Item`, `Contains(T)`, `GetEnumerator`.

---

## 7. `IndexSetCollection`

**Rôle** : ensemble indexé d'ensembles, avec caches d'appartenance.

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_indexSetStorage` | `List<IReadOnlySparseSet>` |
| `+0x18` | `_addCache` | `List<List<int>>` |
| `+0x20` | `_removeCache` | `List<List<int>>` |

Constantes : `InvalidSetId = -1`, `InitialSetId = 0`.

API : `AddToSet(uint indexToAdd, int setId)`, `RemoveFromSet(uint, int)`,
`GetSet(int setID)`, `GetOrCreateSetFromIDs(HashSet<uint>)`, `Clear`.
Les sets créés sont des `SparseSet.EncapsulateImmutable(...)`.

---

## 8. `FastParallelArrayEnumerator<T1,T2>`

**Rôle** : énumère deux `ReadOnlySpan` en parallèle (`IsByRefLike`).

| Champ | Type |
|---|---|
| `_span1` | `ReadOnlySpan<T1>` |
| `_span2` | `ReadOnlySpan<T2>` |
| `_index` | `int` |
| `_currentValue` | `(T1,T2)` |

Ctors : `(T1[] array1, T2[] array2)` et `(ReadOnlySpan<T1>, ReadOnlySpan<T2>)`.
Utilisé par `NativeSparseDataSet<T>.GetEnumerator` (parcourt `_ids.Values` et
`_valuesArray`) et `ComponentBuffer<T>.GetEnumerator`.

---

## 9. Flux / dépendances

| Type | Dépend de |
|---|---|
| `FixedCapacityArray<T>` | `Array`, `Span<T>` |
| `RingBuffer<T>` | `Array` |
| `Pool<T>` | `Stack<T>`, `HashSet<T>` |
| `PriorityQueue<,>` | `IComparer<TPriority>` |
| `OrderedDictionary<,>` | `List<KeyValuePair<,>>`, `Dictionary<,>` |
| `IndexSetCollection` | `IReadOnlySparseSet`, `SparseSet.EncapsulateImmutable` |
| `FastParallelArrayEnumerator<T1,T2>` | `ReadOnlySpan<T>` |

---

## 10. Points d'entrée / contraintes

| Objectif | Point | Contrainte |
|---|---|---|
| tableau borné | `FixedCapacityArray<T>(capacity)` | `Add` lève au-delà de `Capacity` |
| anneau | `RingBuffer<T>(capacity, overwrite)` | `Pop` lève si vide |
| pool | `Pool<T>.Init(...)` | `CreatePooledItem`/callbacks à surcharger |
| tas | `PriorityQueue<,>` | pas de FIFO à priorité égale |
| ordre stable | `OrderedDictionary<,>` | double structure (coût mémoire) |
| index inverse | `IndexSetCollection` | `setId` doit être valide |

---

## 11. Exemples techniques

```csharp
var arr = new FixedCapacityArray<float>(capacity: 1024);
arr.Add(1f);

var ring = new RingBuffer<SimFrameComponentBuffers>(8, overwrite: true);
ring.Push(frame);
if (ring.TryGet(0, out var first)) { /* ... */ }

var pq = new PriorityQueue<int, float>();
pq.Enqueue(42, 1.5f);
int e = pq.Dequeue();

var od = new OrderedDictionary<string, int>();
od.Add("a", 1); od.Insert(0, "b", 2);
string key0 = od.GetAt(0);        // "b"
```

---

## 12. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `FixedCapacityArray` `Count@0x10`, `_data@0x18` | prouvé | `0x182C1CA00`, `0x182C1D1C0` |
| `RingBuffer` champs + `Pop` | prouvé | `0x1804CB580` |
| `PriorityQueue` 4-aire | prouvé | constantes `Arity=4`, `Log2Arity=2` (dump) |
| `OrderedDictionary` double structure | prouvé | dump managé |
| `IndexSetCollection` caches | prouvé | dump managé |
| `FastParallelArrayEnumerator` | prouvé | dump managé |

**État** : complet (structures et signatures) ; corps des méthodes génériques
non indexés (voir [`../05_contraintes.md`](../05_contraintes.md) §2).