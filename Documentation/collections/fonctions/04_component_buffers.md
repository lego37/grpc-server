# 04 — Buffers de composants (`ComponentArrayBuffer`, frame, `RingBuffer`)

**Rôle** : algorithmes de remplissage, lecture et rotation des buffers de
composants et de frame.
**Niveau** : **prouvé**.

| Méthode | VA |
|---|---|
| `ComponentArrayBuffer<T>.AddValuesAndMapRange(uint, IEnumerable<T>)` | `0x182C1C3B0` |
| `ComponentArrayBuffer<T>.MapRange(uint, Range)` | `0x182C1C300` |
| `ComponentArrayBuffer<T>.Remove(uint, bool)` | `0x182C1CCD0` |
| `ComponentArrayBuffer<T>.TryGetValue(uint, out ReadOnlySpan<T>)` | `0x182C1CA00` |
| `ComponentArrayBuffer<T>.Clear()` | `0x182C1D010` |
| `ComponentArrayBuffer<T>.Contains(uint)` | `0x182C1CC50` |
| `ComponentArrayBuffer<T>..ctor(int,int)` | `0x182C1D1C0` |
| `ComponentBufferExtensions.Fill_Unchecked(ComponentBuffer<Range>, ArrayRange, string)` | `0x183788600` |
| `ComponentLookup.Rebuild()` | `0x183788CD0` |
| `SimFrameComponentBuffers.Update(bool)` | `0x18378B170` |
| `SimFrameComponentBuffers.FlipPerspective(bool)` | `0x18378BE90` |
| `SimFrameComponentBuffers.PopulateVectorBuffer(...)` | `0x18378CB90` |
| `SimFrameComponentBuffers.PopulateQuaternionBuffer(...)` | `0x18378C7D0` |
| `RingBuffer<T>.Pop()` | `0x1804CB580` |

---

## 1. `ComponentArrayBuffer<T>`

### 1.1 Constructeur — `0x182C1D1C0`

```text
_rangeBuffer        = new ComponentBuffer<Range>(rangeCapacity)          // @0x10
_allComponentValues = new FixedCapacityArray<T>(allComponentValuesCapacity) // @0x18
_version            = 0                                                  // @0x20
```

### 1.2 `AddValuesAndMapRange(id, values) : int` — `0x182C1C3B0`

```text
start = _allComponentValues.Count
pour chaque v in values: _allComponentValues.Add(v)
end = _allComponentValues.Count
if _rangeBuffer.Contains(id):
    _rangeBuffer[id] = new Range(start, end)      // MapRange
else:
    _rangeBuffer.Add(id, new Range(start, end))
return start
```

### 1.3 `TryGetValue(id, out ReadOnlySpan<T>)` — `0x182C1CA00`

```text
if _rangeBuffer._ids.Lookup(id, out index) != Found:
    value = default ; return false
r      = _rangeBuffer._values[index]              // Range(start,end)
data   = _allComponentValues._data
value  = new ReadOnlySpan<T>(&data[r.Start], r.End - r.Start)
return true
```

### 1.4 `Remove(id, removeComponentValues)` — `0x182C1CCD0`

```text
if _rangeBuffer._ids.Lookup(id, out index) != Found: return false
r = _rangeBuffer._values[index]
if removeComponentValues:
    Array.Copy(_allComponentValues._data, r.End,
               _allComponentValues._data, r.Start,
               _allComponentValues.Count - r.End)
    _allComponentValues.Count -= (r.End - r.Start)
_rangeBuffer._ids.RemoveUnchecked(id, index)
_version++
return true
```

### 1.5 `Clear()` — `0x182C1D010`

```text
_rangeBuffer.Clear()
_allComponentValues.Count = 0
Array.Clear(_allComponentValues._data, 0, _allComponentValues._data.Length)
_version++
```

---

## 2. `ComponentBufferExtensions.Fill_Unchecked` — `0x183788600`

```text
componentBuffer._ids.Clear()
for i in 0..count-1:
    entityId = payload.GetUint(dataOffset + i*4)
    start    = lookup.GetUint(...)
    end      = lookup.GetUint(...)
    componentBuffer._values[i] = new Range(start, end)
    componentBuffer._ids.AddUnchecked(entityId)
```

Utilisé par `SimFrameComponentBuffers.UpdateCommandsBuffer`
(`0x18378EE50`) et les deux autres `Update*Buffer` de type
`ComponentArrayBuffer<T>`.

---

## 3. `ComponentLookup.Rebuild()` — `0x183788CD0`

```text
for each set in _entitiesByValue: set._version++ ; set.Count = 0
enumerate _componentBuffer:
    set = _entitiesByValue[value]
    if set == null: set = new EntityIdSet(2048, 2560, 0xFFFFF)
    set.AddUnchecked(entityId)
```

---

## 4. `SimFrameComponentBuffers.Update` — `0x18378B170`

Remplit, dans l'ordre, les 30+ buffers depuis le flatbuffer `SimFrame`
(liste en [`../02_flux_execution.md`](../02_flux_execution.md) §3).

`FlipPerspective(bool)` `0x18378BE90` écrit `_isPerspectiveFlipped` puis
rappelle les 4 `Update*` de position/vélocité/rotation.

`PopulateVectorBuffer` `0x18378CB90` :

```text
dest.Clear()
dest._ids.Fill_Unchecked(entitySpan)
for i in 0..dataLength-1:
    v = read Vector3(dataOffset + i*12)
    if _isPerspectiveFlipped (@+0x28): v = flip(v)   // xorps masque de signe
    dest[i] = v
```

---

## 5. `RingBuffer<T>.Pop` — `0x1804CB580`

```text
if Count == 0: throw InvalidOperationException("Ring buffer is empty!")
value = _buffer[_head]
_head = (_head + 1) % _buffer.Length
Count--
return value
```

Appelé par `SimFrameCollection.PopFrame` (`0x183789540`) et `TryPopFrame`
(`0x183789590`).

---

## 6. Pièges

- `TryGetValue` renvoie un **span** sur `_allComponentValues._data` : invalidé
  par tout `Remove`/`Add`.
- `Remove(id, true)` compacte : les index suivants changent.
- `_allComponentValues` capacité fixe : `Add` lève au-delà.
- `Update` doit précéder toute lecture de frame.
- `Pop` lève sur anneau vide : préférer `TryPopFrame`.

---

## 7. Preuves

| Fait | VA |
|---|---|
| layout `ComponentArrayBuffer` | `0x182C1D1C0`, `0x182C1CA00`, `0x182C1CCD0` |
| `Fill_Unchecked` | `0x183788600`, `0x18378EE50` |
| `Rebuild` | `0x183788CD0` |
| ordre `Update` | `0x18378B170` |
| flip conditionnel | `0x18378CB90` |
| `RingBuffer.Pop` | `0x1804CB580` |

**État** : complet.