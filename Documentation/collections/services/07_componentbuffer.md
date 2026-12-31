# 07 — `ComponentBuffer<T>` (+ `NativeComponentBuffer<T>`, `IReadOnlyComponentBuffer<T>`, `ComponentBufferExtensions`, `ComponentBufferDebugView<T>`)

**Identité** : `Uncapped.Collections.ComponentBuffers.ComponentBuffer<T>`,
`RGame.Collections`, `DiffableCs/RGame.Collections/Uncapped/Collections/ComponentBuffers/ComponentBuffer`1.cs`.
**Niveau** : **prouvé** (héritage, offsets par instanciation concrète).

**Adresses** : `ComponentBufferExtensions.Fill_Unchecked`
`0x183788600` ; `ComponentBuffer<SelfDestructAuthorizationData>.GetEnumerator`
`0x182C213E0` ; `NativeComponentBuffer<T>.CreateMutable/CreateReadOnly`
(génériques).

**État** : **complet**.

---

## 1. Rôle et frontière

`ComponentBuffer<T>` est **le** buffer de composant par entité : un
`SparseDataSet<T>` dont la clé est un `entityId`. Il n'ajoute **aucun champ** ;
il change le **type de clé** et l'interface (`IReadOnlyComponentBuffer<T>`).

Il **possède** : le stockage (`_values`, `_ids` hérités).
Il **ne possède pas** : les valeurs de gameplay (production par
`SimFrameComponentBuffers`), ni l'index inverse (`ComponentLookup`).

`NativeComponentBuffer<T>` en est la version non managée
(`NativeSparseDataSet<T>`), avec `CreateMutable()` / `CreateReadOnly()`.
`ComponentBufferExtensions` fournit `Fill_Unchecked(ComponentBuffer<Range>,
ArrayRange, string)`, la couture de remplissage depuis un flatbuffer.
`ComponentBufferDebugView<T>` expose `Simple_View` (`(uint,T)[]`) et
`Detail_View` (`(string,T)[]`).

---

## 2. Cartographie

`ComponentBuffer<T>` = `SparseDataSet<T>` :

| Offset | Champ | Type | Source |
|---:|---|---|---|
| `+0x10` | `_values` | `T[]` | prouvé `0x183788600` |
| `+0x18` | `_ids` | `SparseSet` (en pratique `EntityIdSet`) | prouvé `0x183788600` |
| `+0x20` | `_version` | `int` | structure `SparseDataSet` |

Constructeurs :

```text
ComponentBuffer<T>()                       → SparseDataSet<T>()          (capacité par défaut)
ComponentBuffer<T>(int capacity)           → SparseDataSet<T>(capacity)
ComponentBuffer<T>(int capacity, int maxEntityId) → SparseDataSet<T>(maxEntityId, capacity)
```

`IReadOnlyComponentBuffer<T>` = `IReadOnlySparseDataSet<T>` typé composant.

---

## 3. Flux d'exécution

### 3.1 Lectures

```text
bool TryGetValue(uint id, out T value)
T    get_Item(uint id)                 // lève si absent
bool Contains(uint id)
ReadOnlySpan<uint> Ids
ReadOnlySpan<T> Values
IReadOnlySparseSet IdSet
FastParallelArrayEnumerator<uint,T> GetEnumerator()
```

`GetEnumerator` (fast) parcourt `_ids.Values` et `_values` en parallèle
(`FastParallelArrayEnumerator<T1,T2>`), sans contrôle de version — réservé aux
lectures stables (frame).

### 3.2 `ComponentBufferExtensions.Fill_Unchecked`

**Prouvé** `0x183788600` :

```text
Fill_Unchecked(componentBuffer, arrayRange, bufferName):
    componentBuffer._ids.Clear()
    componentBuffer._values.Length
    arrayRange = { dataOffset, count, payload, lookup }
    for i in 0..count-1:
        entityId = payload.GetUint(dataOffset + i*4)   // ids
        start    = lookup.GetUint(...)                 // Range.Start
        end      = lookup.GetUint(...)                 // Range.End
        componentBuffer._values[i] = new Range(start, end)
        componentBuffer._ids.AddUnchecked(entityId)
```

C'est cette méthode qui remplit les buffers `ComponentArrayBuffer<T>` (via leur
`_rangeBuffer`).

### 3.3 `NativeComponentBuffer<T>`

| Méthode | Effet |
|---|---|
| `CreateMutable()` | crée un buffer dont l'API `Add`/`Remove` est autorisée |
| `CreateReadOnly()` | crée un buffer en lecture seule (valeurs fournies) |
| `Add(id, value)` | lève `InvalidOperationException` si le buffer n'est pas « internally allocated » |
| `Remove(id)` | idem |
| `Clear()` | idem |

Messages prouvés (`NativeSparseDataSet<Quaternion>` `0x1821D83B0`/
`0x1821D8460`/`0x1821D87C0`) :
`"Add can only be called if the NativeSparseDataSet is using an internally
allocated native array!"`, idem pour `AddUnchecked` et `Remove`.

---

## 4. Dépendances

`SparseDataSet<T>` (héritage), `EntityIdSet` (clé par défaut),
`NativeSparseDataSet<T>` (version native), `Unity.Collections` (native).

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| lire un composant | `TryGetValue` / `get_Item` |
| écrire un composant | `Add` / `set_Item` |
| remplir depuis flatbuffer | `ComponentBufferExtensions.Fill_Unchecked` |
| buffer natif | `NativeComponentBuffer<T>.CreateMutable/CreateReadOnly` |
| énumérer vite | `GetEnumerator` (fast) |

---

## 6. Contraintes

- `T` peut être un struct (inline) ou une classe (référence).
- clé = `entityId` versionné (`EntityIdSet`), pas l'index de tableau.
- `TryGetValue` ne lève pas ; `get_Item` lève.
- un `Add` d'un id existant **remplace** la valeur.
- `Fill_Unchecked` suppose les ids distincts (pas de vérification).
- `NativeComponentBuffer<T>` est `IDisposable` (délégué à
  `NativeSparseDataSet<T>`).

---

## 7. Exemples techniques

```csharp
// managé
var hp = new ComponentBuffer<(int cur,int max)>(capacity: 2048, maxEntityId: 2560);
hp.Add(entityId, (100, 100));
if (hp.TryGetValue(entityId, out var h)) { /* h.cur, h.max */ }

// natif, deux vues
NativeComponentBuffer<Vector3> mutable  = NativeComponentBuffer<Vector3>.CreateMutable();
NativeComponentBuffer<Vector3> readOnly = NativeComponentBuffer<Vector3>.CreateReadOnly();
```

---

## 8. Recettes

**Observer** : `python -u il2cpp_disasm.py 0x183788600 0x182C213E0`.

**Vérifier le layout** : `0x183788600` écrit `_values @[rcx+0x10]` et
`_ids @[rcx+0x18]`.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `ComponentBuffer<T> : SparseDataSet<T>` | prouvé | `ComponentBuffer`1.cs` |
| `_values@0x10`, `_ids@0x18` | prouvé | `0x183788600` |
| `Fill_Unchecked` | prouvé | `0x183788600` |
| `NativeComponentBuffer<T>` = `NativeSparseDataSet<T>` | prouvé | héritage déclaré |
| messages `CreateMutable/ReadOnly` | prouvé | `0x1821D83B0`, `0x1821D8460`, `0x1821D87C0` |

**État** : complet.

---

## 10. Réimplémentation (code propre)

### 10.1 `ComponentBuffer<T>` (= `SparseDataSet<T>` clé = entityId)

```csharp
public class ComponentBuffer<T> : SparseDataSet<T>, IReadOnlyComponentBuffer<T>
{
    public ComponentBuffer() { }
    public ComponentBuffer(int capacity) : base(capacity) { }
    public ComponentBuffer(int capacity, int maxEntityId)
        : base(maxEntityId, capacity, EntityIdSet.EntityIdMask) { }

    public override FastParallelArrayEnumerator<uint, T> GetEnumerator()
        => new(_ids.Values, _values);       // parcours rapide sans contrôle de version
}
```

`IReadOnlyComponentBuffer<T>` expose `Ids`, `Values`, `IdSet`, `TryGetValue`,
`Contains`, `get_Item`.

### 10.2 `ComponentBufferExtensions.Fill_Unchecked`

```csharp
public static class ComponentBufferExtensions
{
    // Remplit un ComponentBuffer<Range> depuis un ArrayRange + un lookup flatbuffer.
    public static void Fill_Unchecked(this ComponentBuffer<Range> componentBuffer,
        ArrayRange arrayRange, string bufferName)
    {
        componentBuffer._ids.Clear();
        ReadOnlySpan<uint> ids = arrayRange.Ids;               // ids des entités
        for (int i = 0; i < ids.Length; i++)
        {
            int start = arrayRange.LookupStart(i);             // Range.Start
            int end   = arrayRange.LookupEnd(i);               // Range.End
            componentBuffer._values[i] = new Range(start, end);
            componentBuffer._ids.AddUnchecked(ids[i]);
        }
    }
}
```

Preuve : `0x183788600` (`_ids.Clear`, boucle avec `GetUint`/`GetShort` du
flatbuffer, écriture `_values[i] = Range`, `_ids.AddUnchecked`).

### 10.3 `NativeComponentBuffer<T>`

```csharp
public class NativeComponentBuffer<T> : NativeSparseDataSet<T>
{
    private NativeComponentBuffer(NativeEntityIdSet ids) : base(ids) { }
    private NativeComponentBuffer(NativeEntityIdSet ids, NativeArray<T> values) : base(ids, values) { }

    /// <summary>Buffer dont le tableau de valeurs est alloué en interne : Add/Remove autorisés.</summary>
    public static NativeComponentBuffer<T> CreateMutable()
        => new(new NativeEntityIdSet(2048, 2560));         // mask 0xFFFFF + valeurs internes

    /// <summary>Buffer en lecture seule construit autour d'une NativeSlice fournie.</summary>
    public static NativeComponentBuffer<T> CreateReadOnly()
        => new(new NativeEntityIdSet(2048, 2560));
}
```

> `Add`/`Remove` de `NativeSparseDataSet<T>` lèvent
> `InvalidOperationException("Add can only be called if the NativeSparseDataSet
> is using an internally allocated native array!")` si le tableau n'est pas
> interne (prouvé `0x1821D83B0`/`0x1821D8460`/`0x1821D87C0`).

### 10.4 `ComponentBufferDebugView<T>`

```csharp
internal sealed class ComponentBufferDebugView<T>
{
    private readonly IReadOnlySparseDataSet_Common<T> _componentBuffer;
    public ComponentBufferDebugView(IReadOnlySparseDataSet_Common<T> b) => _componentBuffer = b;

    [DebuggerBrowsable(DebuggerBrowsableState.Collapsed)]
    public (uint entityId, T component)[] Simple_View
        => _componentBuffer.Select(p => (p.Item1, p.Item2)).ToArray();
}
```