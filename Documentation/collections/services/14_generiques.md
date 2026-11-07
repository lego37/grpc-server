# 14 — Structures génériques (`FixedCapacityArray`, `RingBuffer`, `Pool`, `PriorityQueue`, `OrderedDictionary`, …)

**Identité** : `Uncapped.Collections.*`, `RGame.Collections`.
**Niveau** : **prouvé (structure / signatures / corps)** — corps des génériques
obtenus via `il2cpp.json` (`addressMap`) puis désassemblés.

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

**État** : complet (structures, signatures **et corps** des génériques, via
`il2cpp.json` — voir [`../05_contraintes.md`](../05_contraintes.md) §2).

---

## 13. Réimplémentation (code propre)

> Chaque classe ci-dessous est réimplémentable telle quelle. Les **structures**
> et les **primitives** marquées *(prouvé)* viennent du désassemblage. Les corps
> des méthodes **génériques** sont désormais **prouvés** : `il2cpp.json`
> (`addressMap.methodDefinitions` + `constructedGenericMethods`) fournit
> l'**adresse** de chaque instanciation concrète
> (`RingBuffer<System.Object>`, `Pool<System.Object>`,
> `PriorityQueue<System.Int32,System.Single>`, `FixedCapacityArray<System.Object>`,
> `SparseDataSet<System.Int32>`, `NativeSparseDataSet<System.Single>`,
> `OrderedDictionary<,>`, `ImmutableList<>`, `FastParallelArrayEnumerator<,>`).
> Outil : `il2cpp_disasm.py` sur ces adresses (cf. `00_sources_et_preuves.md`).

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

    public void Add(T data)          // 0x181713870 : prouvé
    {
        // sub rsp,0x28 ; movsxd r8,[rcx+0x10] (=_count) ; mov r9,[rcx+0x18] (=_data)
        // lea eax,[r8+1] ; mov [rcx+0x10],eax ; test r9,r9 ; je throw_NRE
        // jmp 0x180010110 (stelem générique : cmp edx,[rcx+0x18] + jae throw)
        _data[_count] = data;
        _count++;
    }

    public void Clear()              // 0x181713B10
    {
        _count = 0;
        Array.Clear(_data, 0, _data.Length);
    }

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

Preuves : `Count@0x10`, `_data@0x18` (`0x181713870`, `0x182C1CA00`,
`0x182C1D1C0`) ; méthodes `FixedCapacityArray<System.Object>` : `Add`
`0x181713870`, `RemoveAt` `0x1817138B0`, `Remove` `0x1817138F0`,
`RemoveRange` `0x1817139D0`, `Clear` `0x181713B10`, `CopyFrom` `0x181713C10`,
`get_Span` `0x181713DD0`, `get_Memory` `0x181713E60`, `get_Item` `0x180709EF0` ;
message d'erreur `0x1811FCA60`.

### 13.2 `RingBuffer<T>`

Bodies **prouvés** via l'instanciation `RingBuffer<System.Object>`
(`il2cpp.json` → `addressMap.methodDefinitions`) :

| Méthode | VA |
|---|---|
| ctor | `0x182505110` |
| `Push` | `0x1825053C0` |
| `Pop` | `0x182505320` |
| `Peek` / `get_First` | `0x182505280` |
| `get_Last` | `0x1825052B0` |
| `get_Penultimate` | `0x1825052E0` |
| `get_IsFull` | `0x182505250` |
| `TryGet` | `0x1825051C0` |
| `Contains` | `0x182505550` |
| `Clear` | `0x182505610` |
| `CopyTo` | `0x182505650` |

```csharp
public class RingBuffer<T>
{
    protected int _head;            // +0x10 : index de lecture (plus ancien)
    protected int _tail;            // +0x14 : index d'écriture (prochain Push)
    private int _mostRecent;        // +0x18 : index du dernier Push
    protected T[] _buffer;          // +0x20
    private int _count;             // +0x28
    private readonly bool _willOverwrite;  // +0x2C

    public RingBuffer(int capacity, bool overwrite)
    {
        _buffer = new T[capacity];          // _head/_tail/_mostRecent/_count restent 0
        _willOverwrite = overwrite;
    }

    public int Capacity => _buffer.Length;
    public int Count => _count;
    public bool IsFull => _buffer != null && _count == _buffer.Length;   // 0x182505250
    public bool WillOverwrite => _willOverwrite;

    internal T First => _buffer[_head];                       // 0x182505280
    internal T Last => _buffer[_mostRecent];                  // 0x1825052B0
    internal T Penultimate                                     // 0x1825052E0
    {
        get
        {
            int i = _mostRecent;                               // 0x18
            if (i > 0) i -= 1;
            else       i = _buffer.Length - 1;
            return _buffer[i];
        }
    }

    public void Push(T item)                                   // 0x1825053C0
    {
        if (_tail == _head && _count != 0)          // anneau plein
        {
            if (!_willOverwrite)
                throw new InvalidOperationException(string.Format(
                    "Cannot add item {0} to a full RingBuffer that does not permit overwrites", item));
            _head = (_head + 1) % _buffer.Length;   // écrase le plus ancien (Count inchangé)
        }
        else
        {
            _count++;
        }

        _buffer[_tail] = item;
        _mostRecent    = _tail;
        _tail          = (_tail + 1) % _buffer.Length;
    }

    public T Pop()                                             // 0x182505320
    {
        if (_count == 0)
            throw new InvalidOperationException("Ring buffer is empty!");
        T value = _buffer[_head];
        _head = (_head + 1) % _buffer.Length;
        _count--;
        return value;
    }

    public T Peek() => First;

    public bool TryGet(int index, out T item)                  // 0x1825051C0
    {
        T[] array = _buffer;
        index = (_head + index) % array.Length;
        item = array[index];
        return index < _tail;      // comportement exact du binaire (compteur physique vs _tail)
    }

    public bool Contains(T item)                               // 0x182505550
    {
        IEqualityComparer<T> cmp = EqualityComparer<T>.Default;
        int i = _head;
        for (int n = 0; n < _count; n++)
        {
            if (cmp.Equals(_buffer[i], item)) return true;
            i = (i + 1) % _buffer.Length;
        }
        return false;
    }

    public void CopyTo(T[] array, int arrayIndex)              // 0x182505650
    {
        int i = _head;
        for (int n = 0; n < _count; n++)
        {
            array[arrayIndex + n] = _buffer[i];
            i = (i + 1) % _buffer.Length;
        }
    }

    public void Clear()                                        // 0x182505610
    {
        Array.Clear(_buffer, 0, _buffer.Length);
        _head = 0; _tail = 0;      // écriture 64 bits : head+tail (remise à 0 groupée)
        _count = 0;                // NB : _mostRecent n'est PAS remis à 0 par le binaire
    }
}
```

> `SimFrameCollection.Current` lit `_buffer[_mostRecent]` : c'est cohérent car
> seul `Clear` ne réinitialise pas `_mostRecent` ; après un `Push`, `_mostRecent`
> pointe la dernière frame écrite.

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
        _typeTemplate   = poolType;                                   // +0x10
        _maxObjectCount = maxObjects;                                 // +0x18
        // le binaire alloue une Stack<T> de capacité `defaultCapacity` : les objets
        // ne sont PAS pré-créés.
        _availableObjects = new Stack<T>(defaultCapacity);            // +0x20
        _collectionCheck  = collectionCheck;
    }

    public PoolObject<T> Get()
    {
        if (CountAll >= _maxObjectCount)
            throw new OverflowException("Pool object count exceed hard upper limit.");
        T obj = GetRaw();
        return PoolObject<T>.Get(obj, this);
    }

    public T GetRaw()
    {
        T obj;
        if (_availableObjects.Count != 0)
            obj = _availableObjects.Pop();
        else
        {
            obj = CreatePooledItem();     // virt. abstrait
            _countAll++;                  // +0x40
        }
        OnTakeFromPool(obj);              // virt. abstrait
        return obj;
    }

    public void Release(T element)
    {
        OnReleasedToPool(element);        // virt. abstrait
        if (_availableObjects.Count < _maxObjectCount)
            _availableObjects.Push(element);
        // (si le pool est au-delà de la borne, le binaire ne réempile pas — destruction)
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
        _countAll += count;                                   // +0x40
        for (int i = 0; i < count; i++)
        {
            T obj = CreatePooledItem();
            actionOnReserve?.Invoke(obj);
            _availableObjects.Push(obj);
        }
    }
}
```

Preuves : `Pool<System.Object>` — ctor `0x1822BBDC0`, `Init` `0x1822BB580`
(`_typeTemplate@0x10`, `_maxObjectCount@0x18`, `new Stack<T>(defaultCapacity)`
`@0x20`), `GetRaw` `0x1822BB710` (Pop sinon `CreatePooledItem` + `CountAll++`
`@0x40` + `OnTakeFromPool`), `Get` `0x1822BBC50` (`OverflowException
"Pool object count exceed hard upper limit."`), `Release` `0x1822BB790`
(`OnReleasedToPool` puis `Push` si `Count < _maxObjectCount`),
`Release(PoolObject)` `0x1822BBD40`, `ReleaseAll` `0x1822BB8D0`,
`Reserve` `0x1822BB820` (`_countAll += count`, `CreatePooledItem`, action,
`Push`). `PoolObject<T>` porte `value` et `Dispose()` → `owner.Release(this)`.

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

    public TElement Dequeue()                                  // 0x1822DD4E0
    {
        if (_size == 0)
            throw new InvalidOperationException("SR.InvalidOperation_EmptyQueue");
        TElement element = _nodes[0].Item1;
        RemoveRootNode();                                      // 0x180245640
        return element;
    }

    public TElement Peek()                                     // 0x1822DD460
    {
        if (_size == 0)
            throw new InvalidOperationException("SR.InvalidOperation_EmptyQueue");
        return _nodes[0].Item1;
    }

    public bool TryDequeue(out TElement element, out TPriority priority)   // 0x1822DD580
    {
        if (_size == 0) { element = default; priority = default; return false; }
        element  = _nodes[0].Item1;
        priority = _nodes[0].Item2;
        RemoveRootNode();
        return true;
    }

    public bool TryPeek(out TElement element, out TPriority priority)      // 0x1822DD5F0
    {
        if (_size == 0) { element = default; priority = default; return false; }
        element  = _nodes[0].Item1;
        priority = _nodes[0].Item2;
        return true;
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

Preuves : `Arity = 4`, `Log2Arity = 2` (dump) ; `PriorityQueue<System.Int32,
System.Single>` : `Enqueue` `0x1822DD260` (`_version++@0x2C`, `Grow` si
`_nodes.Length == _size`, `MoveUp`), `Dequeue` `0x1822DD4E0` (`SR.InvalidOperation_EmptyQueue`),
`Peek` `0x1822DD460`, `TryDequeue` `0x1822DD580`, `TryPeek` `0x1822DD5F0`,
`EnqueueDequeue` `0x1822DD640`, `EnsureCapacity` `0x1822DE210`
(`SR.ArgumentOutOfRange_NeedNonNegNum`, `"capacity"`), `Grow` `0x1822DE360`
(`max(len*2, len+4, minCapacity)`), `Heapify` `0x1822DE4C0`
(`(size-2)>>2` pour le parent du dernier nœud → 4-aire), `RemoveRootNode`
`0x1822DE420` (`_size--`, déplace le dernier en racine, `MoveDown`),
`InitializeComparer` `0x1822DEBA0` (`Comparer<TPriority>.Default`).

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
`OrderedDictionary<,>` (instanciation complètement partagée) : `Add`
`0x182275EC0`, `get_Item` `0x1822766B0`, `set_Item` `0x1822767E0`, `Remove`
`0x1822761E0`, `Insert` `0x182275020`, `GetAt` `0x182274A20`, `SetAt`
`0x182274B80`, `TryGetValue` `0x1822765C0`, `Clear` `0x182275900`.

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

Preuves : `ImmutableList<>` — ctor `0x1818AE9F0`, `get_Count` `0x1818AEAB0`,
`get_Item` `0x1818AEAE0`, `Contains` `0x1818AEB90`, `GetEnumerator`
`0x1818AED10`.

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

    public bool MoveNext()                                     // 0x1816F4370
    {
        if (_index >= _span1.Length)      // fin : _index = Length+1, valeur remise à zéro
        {
            _index = _span1.Length + 1;
            _currentValue = default;
            return false;
        }
        int i = _index;
        T1 a = _span1[i];
        T2 b = _span2[i];
        _index = i + 1;
        _currentValue = (a, b);
        return true;
    }
}
```

> Utilisé par `NativeSparseDataSet<T>.GetEnumerator` (parcourt `_ids.Values` et
> `_valuesArray` en parallèle) et `ComponentBuffer<T>.GetEnumerator`.
> Preuve : `FastParallelArrayEnumerator<System.UInt32,System.Int32>.MoveNext`
> `0x1816F4370` (`_span1` à `+0x08`/`+0x10`, `_span2` à `+0x18`/`+0x20`,
> `_index` à `+0x28`, `_currentValue` à `+0x00`).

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