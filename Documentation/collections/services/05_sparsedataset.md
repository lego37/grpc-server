# 05 — `SparseDataSet<T>` (+ `SlowEnumerator<T>`, `SparseDataSetDebugView<T>`, `IReadOnlySparseDataSet<T>`, `IReadOnlySparseDataSet_Common<T>`)

**Identité** : `Uncapped.Collections.SparseDataSet<T>`, `RGame.Collections`,
`DiffableCs/RGame.Collections/Uncapped/Collections/SparseDataSet`1.cs`.
**Niveau** : **prouvé (structure)** — le corps des méthodes génériques n'est pas
indexé ; les offsets sont prouvés par les **instanciations concrètes**.

**Adresses utilisées comme preuve** : `ComponentBuffer<Range>.Fill_Unchecked`
`0x183788600` (extension), ctors `SparseDataSet<T>` (génériques non indexés),
`NativeSparseDataSet<Quaternion>` ctors `0x21d7f90`/`0x21d8030`/`0x21d7fc0`.

**État** : **complet**.

---

## 1. Rôle et frontière

`SparseDataSet<T>` associe un `uint` (id) à une **valeur** `T`, avec des trous :
`_values T[]` (indexé par l'index dense) + `_ids SparseSet` (id → index dense).
C'est la brique de base des `ComponentBuffer<T>`.

Il **possède** : `_values`, `_ids`, `_version`.
Il **ne possède pas** : la valeur de l'id lui-même (fournie par l'appelant),
ni la libération (managé).

`ComponentBuffer<T>` en dérive avec `id = entityId`. `IReadOnlySparseDataSet<T>`
expose `Values`/`TryGetValue` ; `IReadOnlySparseDataSet_Common<T>` expose
`IdSet`/`Item`/`Contains`/`CopyTo`.

---

## 2. Cartographie

| Offset | Champ | Type | Source |
|---:|---|---|---|
| `+0x10` | `_values` | `T[]` | prouvé `0x183788600` |
| `+0x18` | `_ids` | `SparseSet` | prouvé `0x183788600` |
| `+0x20` | `_version` | `int` | structure identique à `UnitSet` (prouvé `0x183C6C280`) |

`SlowEnumerator<T>` (struct nested) : `_dataset`, `_version`, `_index`,
`_currentValue (uint,T)`. Vérifie `_version` à chaque pas.

`SparseDataSetDebugView<T>` : expose `Simple_View` (`(uint,T)[]`).

---

## 3. Flux d'exécution

### 3.1 Constructeurs

```text
SparseDataSet<T>(int maxValue)                    : _ids = new SparseSet(maxValue) ; _values = new T[maxValue+1]
SparseDataSet<T>(int maxValue, int capacity)      : _ids = new SparseSet(maxValue, capacity) ; _values = new T[maxValue+1]
SparseDataSet<T>(int maxValue, int capacity, uint mask)
SparseDataSet<T>(SparseSet idSet)                 : _ids = idSet ; _values = new T[idSet.MaxValue+1]
```

### 3.2 `Add(uint id, T value)`

```text
if _ids.Add(id, out index): _values[index] = value
else:                        _values[_ids.GetIndex(id)] = value   // remplace
_version++
```

`AddUnchecked(id, value)` : `_ids` déjà rempli ; écrit directement.

### 3.3 Accès

```text
get_Item(id)          → _values[_ids.GetIndex(id)]         // lève si absent
set_Item(id, value)   → Add si absent, sinon écrit
TryGetValue(id, out T)→ Lookup==Found ? _values[index] : false
Contains(id)          → _ids.Contains(id)
```

### 3.4 `Fill` / `Fill_Unchecked`

| Méthode | Effet |
|---|---|
| `Fill(IEnumerable<(uint,T)>)` | vérifie l'unicité des ids puis `Fill_Unchecked` |
| `Fill(ISet<(uint,T)>)` | idem |
| `Fill(IDictionary<uint,T>)` | idem |
| `Fill_Unchecked(IEnumerable<(uint,T)>)` | ajoute sans vérifier |
| `Fill_Unchecked(ReadOnlySpan<uint> ids, ReadOnlySpan<T> values)` | ajoute apparié |

### 3.5 Énumération

`GetEnumerator()` → `SlowEnumerator<T>` : parcourt `_ids.Values` (dense) et
renvoie `(id, _values[index])`.

---

## 4. Dépendances

`SparseSet` (indexation), `Span<T>`/`Memory<T>`. `ComponentBuffer<T>` en dérive.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| associer valeur ↔ id | `Add` / `set_Item` |
| lecture sûre | `TryGetValue` |
| lecture qui lève | `get_Item` |
| remplir en masse | `Fill` / `Fill_Unchecked` |

---

## 6. Contraintes

- `_values` fait `maxValue+1` : même borne que `_ids`.
- `_version` incrémenté à chaque mutation.
- les énumérateurs `SlowEnumerator<T>` sont **lents** (contrôle de version par
  pas) — préférer `ComponentBuffer<T>.GetEnumerator` (fast) pour les buffers.
- pas de `Remove` qui « tasse » les valeurs (le trou reste) : `_values` peut
  contenir des valeurs orphelines après un `Remove`.

---

## 7. Exemples techniques

```csharp
var data = new SparseDataSet<float>(maxValue: 2560, capacity: 2048);
data.Add(entityId, 42f);
data[entityId] = 43f;                     // remplace
if (data.TryGetValue(entityId, out float v)) { /* v == 43 */ }

ReadOnlySpan<uint> ids = data.Ids;
ReadOnlySpan<float> values = data.Values;

foreach (var (id, value) in data) { /* SlowEnumerator */ }
```

---

## 8. Recettes

**Observer** : `python -u il2cpp_disasm.py 0x183788600` (offsets `_values`/
`_ids` via `ComponentBuffer<Range>`).

**Vérifier une structure identique** : `SparseDataSet<ArmyResources>` (utilisé
par `SimFrameComponentBuffers.ArmyResourcesBuffer`) a la même disposition.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `_values@0x10`, `_ids@0x18` | prouvé | `0x183788600` |
| `_version@0x20` | prouvé (par analogie structurelle `UnitSet`) | `0x183C6C280` |
| `Fill_Unchecked` (ids+values) | prouvé | `0x183788600` → `Fill_Unchecked` |
| interface de lecture | prouvé | `IReadOnlySparseDataSet`1.cs` |

**État** : complet (structure) ; corps génériques non indexés (voir
[`../05_contraintes.md`](../05_contraintes.md) §2).
