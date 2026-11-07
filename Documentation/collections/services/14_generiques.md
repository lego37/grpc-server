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

---

## 13. Réimplémentation (code propre)

> Chaque classe ci-dessous est réimplémentable telle quelle. Les **structures**
> et les **primitives** marquées *(prouvé)* viennent du désassemblage ; le reste
> est le code standard correspondant à la signature prouvée.

### 13.1 `FixedCapacityArray<T>`

```csharp
public sealed class FixedCapacityArray<T>
{
    private int _count;          // +0x10
    private T[] _data;           // +0x18

    public FixedCapacityArray(int capacity) => _data = new T[capacity];

    public int Capacity => _data.Length;
    public int Count { get => _count; internal set => _count = value; }

    public T this[int index] { get => _data[index]; set => _data[index] = value; }
    public Span<T> Span => _data.AsSpan(0, _count);
    public Memory<T> Memory => _data.AsMemory(0, _count);

    public void Add(T data)
    {
        if (_count >= _data.Length)
            throw new InvalidOperationException(             // message prouvé 0x1811FCA60
                $"Unable to copy values with length {_count + 1} to FixedCapacityArray " +
                $"because it exceeds its max capacity ({_data.Length})");
        _data[_count++] = data;
    }

    public void Clear() => _count = 0;

    public void RemoveAt(int index)
    {
        Array.Copy(_data, index + 1, _data, index, _count - index - 1);
        _data[--_count] = default;
    }

    public void RemoveRange(Range range)
    {
        var (offset, length) = range.GetOffsetAndLength(_count);
        Array.Copy(_data, offset + length, _data, offset, _count - offset - length);
        Array.Clear(_data, _count - length, length);
        _count -= length;
    }

    public bool Remove(T value)
    {
        int i = Array.IndexOf(_data, value, 0, _count);
        if (i < 0) return false;
        RemoveAt(i);
        return true;
    }

    public void CopyFrom(ReadOnlySpan<T> values, bool allowResize)
    {
        if (values.Length > _data.Length)
        {
            if (!allowResize)
                throw new ArgumentOutOfRangeException("FixedCapacityArray", string.Format(
                    "Unable to copy values with length {0} to {1} " +
                    "because it exceeds its max capacity ({2})",
                    values.Length, "FixedCapacityArray", _data.Length));
            _data = new T[values.Length];
        }
        values.CopyTo(_data);
        _count = values.Length;
    }
}
```

Preuves : `Count@0x10`, `_data@0x18` (`0x182C1CA00`, `0x182C1D1C0`) ; message
d'erreur `0x1811FCA60`.

### 13.2 `RingBuffer<T>`

```csharp
public class RingBuffer<T>
{
    protected int _head;            // +0x10 : plus ancien
    protected int _tail;            // +0x14 : prochaine écriture
    private int _mostRecent;        // +0x18 : dernier Push
    protected T[] _buffer;          // +0x20
    private int _count;             // +0x28
    private readonly bool _willOverwrite;  // +0x2C

    public RingBuffer(int capacity, bool overwrite)
    {
        _buffer = new T[capacity];
        _willOverwrite = overwrite;
    }

    public int Capacity => _buffer.Length;
    public int Count => _count;
    public bool IsFull => _count == _buffer.Length;
    public bool WillOverwrite => _willOverwrite;

    internal T First => _buffer[_head];
    internal T Last => _buffer[_mostRecent];
    internal T Penultimate => _buffer[(_mostRecent - 1 + _buffer.Length) % _buffer.Length];

    public void Push(T item)
    {
        if (IsFull && !_willOverwrite)
            throw new InvalidOperationException("Ring buffer is full!");
        _buffer[_tail] = item;
        _mostRecent = _tail;
        _tail = (_tail + 1) % _buffer.Length;
        if (IsFull) _head = (_head + 1) % _buffer.Length;   // écrase
        else _count++;
    }

    public T Pop()
    {
        if (_count == 0)
            throw new InvalidOperationException("Ring buffer is empty!");  // prouvé 0x1804CB580
        T value = _buffer[_head];
        _head = (_head + 1) % _buffer.Length;
        _count--;
        return value;
    }

    public T Peek()
    {
        if (_count == 0) throw new InvalidOperationException("Ring buffer is empty!");
        return _buffer[_head];
    }

    public bool TryGet(int index, out T item)
    {
        if (index < 0 || index >= _count) { item = default; return false; }
        item = _buffer[(_head + index) % _buffer.Length];
        return true;
    }

    public bool Contains(T item) => Array.IndexOf(_buffer, item, 0, _buffer.Length) >= 0;
    public void Clear() { _head = _tail = _mostRecent = _count = 0; Array.Clear(_buffer, 0, _buffer.Length); }
    public void CopyTo(T[] array, int arrayIndex)
    {
        for (int i = 0; i < _count; i++) array[arrayIndex + i] = _buffer[(_head + i) % _buffer.Length];
    }
}
```

Preuves : champs et `Pop` `0x1804CB580` ; ctor via `SimFrameCollection`
`0x183789170` (`_buffer = new T[capacity]`, `_willOverwrite` à `+0x2C`).

### 13.3 `Pool<T>` (+ `PoolObject<T>`)

```csharp
public abstract class Pool<T>
{
    protected T _typeTemplate;
    private int _maxObjectCount;
    private readonly Stack<T> _availableObjects = new();
    internal bool _collectionCheck;
    private readonly HashSet<T> _createdObjectTracker = new();
    protected readonly HashSet<PoolObject<T>> _outstandingObjects = new();
    private int _countAll;

    public int CountActive   => _outstandingObjects.Count;
    public int CountInactive => _availableObjects.Count;
    public int CountAll      { get => _countAll; private set => _countAll = value; }
    public int MaxObjectCount => _maxObjectCount;

    protected abstract T CreatePooledItem();
    protected abstract void OnDestroyPoolObject(T obj);
    protected abstract void OnReleasedToPool(T obj);
    protected abstract void OnTakeFromPool(T obj);

    public virtual void Init(int maxObjects = int.MaxValue, T poolType = default,
                             int defaultCapacity = 2000, bool collectionCheck = false)
    {
        _maxObjectCount = maxObjects;
        _typeTemplate = poolType;
        _collectionCheck = collectionCheck;
        for (int i = 0; i < defaultCapacity; i++)
            _availableObjects.Push(CreatePooledItem());
    }

    public PoolObject<T> Get()
    {
        T obj = GetRaw();
        return PoolObject<T>.Get(obj, this);
    }

    public T GetRaw()
    {
        T obj = _availableObjects.Count > 0 ? _availableObjects.Pop() : CreatePooledItem();
        OnTakeFromPool(obj);
        return obj;
    }

    public void Release(T element)
    {
        if (_collectionCheck)
        {
            if (_createdObjectTracker.Contains(element))
                throw new InvalidOperationException(
                    "Trying to release an object that has already been released to the pool.");
            if (!_createdObjectTracker.Add(element))
                throw new InvalidOperationException(
                    "Trying to release an object that is not part of the pool.");
        }
        OnReleasedToPool(element);
        _availableObjects.Push(element);
    }

    public void Release(PoolObject<T> poolObj)
    {
        _outstandingObjects.Remove(poolObj);
        Release(poolObj.value);
    }

    public void ReleaseAll()
    {
        foreach (PoolObject<T> po in new List<PoolObject<T>>(_outstandingObjects))
            po.Dispose();
    }

    public void Reserve(int count, Action<T> actionOnReserve)
    {
        for (int i = 0; i < count; i++) actionOnReserve(CreatePooledItem());
    }
}
```

Preuves : champs et signature `Init(maxObjects=2147483647, poolType=null,
defaultCapacity=2000, collectionCheck=false)` (dump managé). `PoolObject<T>`
porte `value` et un `Dispose()` qui appelle `owner.Release(this)`.

### 13.4 `PriorityQueue<TElement,TPriority>` (tas 4-aire)

```csharp
public class PriorityQueue<TElement, TPriority>
{
    private const int Arity = 4;      // prouvé
    private const int Log2Arity = 2;  // prouvé

    private (TElement, TPriority)[] _nodes = Array.Empty<(TElement, TPriority)>();
    private readonly IComparer<TPriority> _comparer;
    private int _size;
    private int _version;

    private static int GetParentIndex(int i)    => (i - 1) >> Log2Arity;
    private static int GetFirstChildIndex(int i)=> (i << Log2Arity) + 1;

    public void Enqueue(TElement element, TPriority priority)
    {
        if (_size == _nodes.Length) Grow(_size + 1);
        _nodes[_size] = (element, priority);
        MoveUp(_nodes[_size], _size++);
        _version++;
    }

    public TElement Dequeue()
    {
        if (_size == 0) throw new InvalidOperationException("Priority queue is empty.");
        TElement element = _nodes[0].Item1;
        RemoveRootNode();
        return element;
    }

    public TElement Peek()
    {
        if (_size == 0) throw new InvalidOperationException("Priority queue is empty.");
        return _nodes[0].Item1;
    }

    private void MoveUp((TElement, TPriority) node, int nodeIndex)
    {
        int parent = GetParentIndex(nodeIndex);
        while (nodeIndex > 0 && _comparer.Compare(node.Item2, _nodes[parent].Item2) < 0)
        {
            _nodes[nodeIndex] = _nodes[parent];
            nodeIndex = parent;
            parent = GetParentIndex(nodeIndex);
        }
        _nodes[nodeIndex] = node;
    }

    private void RemoveRootNode()
    {
        (TElement, TPriority) last = _nodes[--_size];
        _nodes[_size] = default;
        if (_size > 0)
        {
            // insertion en tête puis MoveDown
            MoveDown(last, 0);
        }
        _version++;
    }

    private void MoveDown((TElement, TPriority) node, int nodeIndex)
    {
        int firstChild = GetFirstChildIndex(nodeIndex);
        while (firstChild < _size)
        {
            int bestChild = firstChild;
            for (int i = 1; i < Arity && firstChild + i < _size; i++)
                if (_comparer.Compare(_nodes[firstChild + i].Item2, _nodes[bestChild].Item2) < 0)
                    bestChild = firstChild + i;
            if (_comparer.Compare(_nodes[bestChild].Item2, node.Item2) >= 0) break;
            _nodes[nodeIndex] = _nodes[bestChild];
            nodeIndex = bestChild;
            firstChild = GetFirstChildIndex(nodeIndex);
        }
        _nodes[nodeIndex] = node;
    }

    private void Grow(int minCapacity)
    {
        int cap = Math.Max(minCapacity, _nodes.Length * 2);
        Array.Resize(ref _nodes, cap);
    }

    private void Heapify()
    {
        for (int i = _size / 2 - 1; i >= 0; i--) MoveDown(_nodes[i], i);
    }
}
```

> **Pas de champ d'ordre d'insertion** : à priorité égale, l'ordre de sortie
> n'est **pas** FIFO (contrainte de conception, cf. `LEDGER/02`).

Preuves : `Arity = 4`, `Log2Arity = 2` (dump) ; noms
`GetParentIndex`, `GetFirstChildIndex`, `MoveUpDefaultComparer`,
`MoveDownDefaultComparer`, `Heapify`, `RemoveRootNode`, `Grow`,
`InitializeComparer` (`Comparer<TPriority>.Default`).

### 13.5 `OrderedDictionary<TKey,TValue>`

```csharp
public class OrderedDictionary<TKey, TValue> : IDictionary<TKey, TValue>
{
    private readonly List<KeyValuePair<TKey, TValue>> _innerList = new();
    private readonly Dictionary<TKey, TValue> _innerDictionary;
    private readonly IEqualityComparer<TKey> _comparer;

    public OrderedDictionary(IEqualityComparer<TKey> comparer = null)
    {
        _comparer = comparer ?? EqualityComparer<TKey>.Default;
        _innerDictionary = new Dictionary<TKey, TValue>(_comparer);
    }

    public TValue this[TKey key]
    {
        get => _innerDictionary[key];
        set
        {
            if (_innerDictionary.TryGetValue(key, out TValue old))
            {
                int i = IndexOfKey(key);
                _innerList[i] = new KeyValuePair<TKey, TValue>(key, value);
            }
            else _innerList.Add(new KeyValuePair<TKey, TValue>(key, value));
            _innerDictionary[key] = value;
        }
    }

    public void Add(TKey key, TValue value)
    {
        _innerDictionary.Add(key, value);
        _innerList.Add(new KeyValuePair<TKey, TValue>(key, value));
    }

    public void Insert(int index, TKey key, TValue value)
    {
        _innerList.Insert(index, new KeyValuePair<TKey, TValue>(key, value));
        _innerDictionary[key] = value;                 // ordre différencié du dictionnaire
    }

    public bool Remove(TKey key)
    {
        if (!_innerDictionary.Remove(key)) return false;
        _innerList.RemoveAll(kv => _comparer.Equals(kv.Key, key));
        return true;
    }

    public TValue GetAt(int index) => _innerList[index].Value;
    public void SetAt(int index, TValue value)
    {
        var kv = _innerList[index];
        _innerList[index] = new KeyValuePair<TKey, TValue>(kv.Key, value);
        _innerDictionary[kv.Key] = value;
    }

    public bool TryGetValue(TKey key, out TValue value) => _innerDictionary.TryGetValue(key, out value);
    public bool ContainsKey(TKey key) => _innerDictionary.ContainsKey(key);
    public int Count => _innerDictionary.Count;
    public void Clear() { _innerList.Clear(); _innerDictionary.Clear(); }
    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() => _innerList.GetEnumerator();
}
```

Preuves : champs `_innerList`, `_innerDictionary`, `_comparer` (dump) ;
méthodes `Add`, `Insert(int,key,value)`, `GetAt`, `SetAt`, `Remove`.

### 13.6 `ImmutableList<T>`

```csharp
public sealed class ImmutableList<T> : IReadOnlyList<T>
{
    private readonly List<T> _innerList;
    public ImmutableList(List<T> innerList) => _innerList = innerList;
    public int Count => _innerList.Count;
    public T this[int index] => _innerList[index];
    public bool Contains(T item) => _innerList.Contains(item);
    public IEnumerator<T> GetEnumerator() => _innerList.GetEnumerator();
}
```

### 13.7 `IndexSetCollection`

```csharp
public class IndexSetCollection
{
    public const int InvalidSetId = -1;
    public const int InitialSetId = 0;

    protected readonly List<IReadOnlySparseSet> _indexSetStorage = new();  // +0x10
    protected readonly List<List<int>> _addCache    = new();               // +0x18
    protected readonly List<List<int>> _removeCache = new();               // +0x20

    private List<int> GetAddSetCache(uint indexToAdd, int setId)    { /* cache add */ }
    private List<int> GetRemoveSetCache(uint indexToRemove, int setId) { /* cache remove */ }

    public int AddToSet(uint indexToAdd, int setId)
    {
        if (setId < 0 || setId >= _indexSetStorage.Count) throw new ArgumentOutOfRangeException();
        List<int> cache = GetAddSetCache(indexToAdd, setId);
        if (!cache.Contains(setId)) { cache.Add(setId); _indexSetStorage[setId].Add(indexToAdd); }
        return setId;
    }

    public int RemoveFromSet(uint indexToRemove, int setId) { /* symétrique */ }

    public int GetOrCreateSetFromIDs(HashSet<uint> set)
    {
        IReadOnlySparseSet created = SparseSet.EncapsulateImmutable(set);
        _indexSetStorage.Add(created);
        return _indexSetStorage.Count - 1;
    }

    public IReadOnlySparseSet GetSet(int setID) => _indexSetStorage[setID];
    public void Clear() { _indexSetStorage.Clear(); _addCache.Clear(); _removeCache.Clear(); }
}
```

Preuves : `AddToSet` `0x183786AF0`, `GetOrCreateSetFromIDs` `0x183786D50`
(utilise `EncapsulateImmutable`), `RemoveFromSet` `0x183787170`, `GetSet`
`0x183787410`, `Clear` `0x183786680`, `GetAddSetCache` `0x183786840`,
`GetRemoveSetCache` `0x183786EC0`.

### 13.8 `FastParallelArrayEnumerator<T1,T2>`

```csharp
[IsByRefLike]
public ref struct FastParallelArrayEnumerator<T1, T2>
{
    private readonly ReadOnlySpan<T1> _span1;
    private readonly ReadOnlySpan<T2> _span2;
    private int _index;
    private (T1, T2) _currentValue;

    public FastParallelArrayEnumerator(T1[] a1, T2[] a2) : this(a1, a2) { }
    public FastParallelArrayEnumerator(ReadOnlySpan<T1> s1, ReadOnlySpan<T2> s2)
    { _span1 = s1; _span2 = s2; _index = -1; }

    public (T1, T2) Current => _currentValue;

    public bool MoveNext()
    {
        if (++_index >= _span1.Length) return false;
        _currentValue = (_span1[_index], _span2[_index]);
        return true;
    }
}
```

> Utilisé par `NativeSparseDataSet<T>.GetEnumerator` (parcourt `_ids.Values` et
> `_valuesArray` en parallèle) et `ComponentBuffer<T>.GetEnumerator`.

### 13.9 `SparseDataSet<T>.SlowEnumerator<T>` (rappel)

```csharp
public struct SlowEnumerator<T> : IEnumerator<(uint id, T value)>
{
    private readonly SparseDataSet<T> _dataset;
    private readonly int _version;
    private int _index;
    private (uint, T) _currentValue;

    public bool MoveNext()
    {
        if (_version != _dataset._version) throw new InvalidOperationException(
            "Collection was modified; enumeration operation may not execute");
        if (++_index >= _dataset.Count) return false;
        _currentValue = (_dataset._ids.Values[_index], _dataset._values[_index]);
        return true;
    }

    public (uint id, T value) Current => _currentValue;
    public void Dispose() { }
}
```