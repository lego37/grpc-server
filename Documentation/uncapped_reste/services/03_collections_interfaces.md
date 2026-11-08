# RGame.Collections / RGame.Interfaces — types `Uncapped` restants

**Identité** : 10 type(s) — **observé** (stubs `DiffableCs`, `il2cpp.json`).
**Sources** : `DiffableCs/<assembly>/Uncapped/*.cs` ; `serveur/analysis/_lot23_inventory.json`.

Chaque entrée donne la **déclaration exacte**, les champs (offset) et les membres : c'est le contrat pour écrire du code. La « nature » est *observée* (nom + membres) ; aucun comportement n'est affirmé sans désassemblage.

| Type | Nature | Usage |
|---|---|---|
| `DebugRendererLabelCache` | classe dérivant de `LabelSetCache<DebugRendererLabelType>` | compilé (`RGame.Collections.dll/Uncapped/DebugRendererLabelCache`) |
| `DebugRendererLabelType` | structure de données (0 champ(s), 0 membre(s)) | cité par 1 fichier(s) de jeu ; compilé (`RGame.Collections.dll/Uncapped/DebugRendererLabelType`) |
| `GenericRandomSelector` | classe (2 champ(s), 2 membre(s)) | cité par 3 fichier(s) de jeu |
| `ICachedLabelType` | contrat d'interface (1 membre(s)) | cité par 4 fichier(s) de jeu |
| `ILabelAccess` | contrat d'interface (1 membre(s)) | cité par 2 fichier(s) de jeu |
| `IScheduler` | contrat d'interface (1 membre(s)) | cité par 3 fichier(s) de jeu |
| `IScheduleTask` | contrat d'interface (2 membre(s)) | cité par 4 fichier(s) de jeu |
| `RandomStyleExtensions` | classe statique d'utilitaires (1 membre(s)) | compilé (`RGame.Collections.dll/Uncapped/RandomStyleExtensions`) |
| `SimFrameComponentBuffersPool` | classe (3 champ(s), 5 membre(s)) | cité par 1 fichier(s) de jeu ; compilé (`RGame.Collections.dll/Uncapped/SimFrameComponentBuffersPool`) |
| `SparseDataSetExtensions` | classe statique d'utilitaires (2 membre(s)) | compilé (`RGame.Collections.dll/Uncapped/SparseDataSetExtensions`) |

---

### `DebugRendererLabelCache`

**Déclaration** : `public class DebugRendererLabelCache : LabelSetCache<DebugRendererLabelType>`
**Source** : `DiffableCs/RGame.Collections/Uncapped/DebugRendererLabelCache.cs`
**Nature** : classe dérivant de `LabelSetCache<DebugRendererLabelType>` — *observé* (nom + membres)
**Usage** : compilé (`RGame.Collections.dll/Uncapped/DebugRendererLabelCache`)

```csharp
public DebugRendererLabelCache()
```

---

### `DebugRendererLabelType`

**Déclaration** : `public struct DebugRendererLabelType : ICachedLabelType`
**Source** : `DiffableCs/RGame.Collections/Uncapped/DebugRendererLabelType.cs`
**Nature** : structure de données (0 champ(s), 0 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 1 fichier(s) de jeu ; compilé (`RGame.Collections.dll/Uncapped/DebugRendererLabelType`)

Cité par : `RGame.Collections/Uncapped/DebugRendererLabelCache.cs`

---

### `GenericRandomSelector`

**Déclaration** : `public class GenericRandomSelector`
**Source** : `DiffableCs/RGame.Collections/Uncapped/GenericRandomSelector`1.cs`
**Nature** : classe (2 champ(s), 2 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 3 fichier(s) de jeu

| Champ | Type | Offset |
|---|---|---|
| `_indexGenerator` | `RandomCollection` | `0x0` |
| `_objects` | `T[]` | `0x0` |

```csharp
public GenericRandomSelector`1(T[] objects, ref Int32[] weights, int dontRepeatLastNClips, RandomStyle defaultRandomStyle, string debugName)
public T NextItem()
```

Cité par : `RGame/Uncapped/RandomConfig`1.cs`, `RGame/Uncapped/RandomEventConfig.cs`, `RGame/Uncapped/SpawnPrefabEventConfig.cs`

---

### `ICachedLabelType`

**Déclaration** : `public interface ICachedLabelType`
**Source** : `DiffableCs/RGame.Collections/Uncapped/ICachedLabelType.cs`
**Nature** : contrat d'interface (1 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 4 fichier(s) de jeu

```csharp
public uint get_TypeValue()
```

Cité par : `RGame.Collections/Uncapped/DebugRendererLabelType.cs`, `RGame.Collections/Uncapped/PresentationLabelType.cs`, `RGame.Collections/Uncapped/SimPresentationLabelType.cs`, `RGame.Collections/Uncapped/UnitLabelType.cs`

---

### `ILabelAccess`

**Déclaration** : `public interface ILabelAccess`
**Source** : `DiffableCs/RGame.Collections/Uncapped/ILabelAccess`1.cs`
**Nature** : contrat d'interface (1 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 2 fichier(s) de jeu

```csharp
public IReadOnlySparseSet GetLabels(CachedLabelSet<TType> setID)
```

Cité par : `RGame.Collections/Uncapped/LabelSetCache`1.cs`, `RGame.Collections/Uncapped/PresentationLabelCache.cs`

---

### `IScheduler`

**Déclaration** : `public interface IScheduler`
**Source** : `DiffableCs/RGame.Interfaces/Uncapped/IScheduler.cs`
**Nature** : contrat d'interface (1 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 3 fichier(s) de jeu

```csharp
public void Schedule(IScheduleTask task, float delay)
```

Cité par : `RGame/Uncapped/IGameDependenciesProvider.cs`, `RGame/Uncapped/RGameSingleton.cs`, `RGame/Uncapped/SimTimeScheduler.cs`

---

### `IScheduleTask`

**Déclaration** : `public interface IScheduleTask`
**Source** : `DiffableCs/RGame.Interfaces/Uncapped/IScheduleTask.cs`
**Nature** : contrat d'interface (2 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 4 fichier(s) de jeu

```csharp
public void DoTask()
public void Reset()
```

Cité par : `RGame.Interfaces/Uncapped/IScheduler.cs`, `RGame/Uncapped/ObjectiveFramework/ReleasePopup.cs`, `RGame/Uncapped/ReleasePoolObjectTask`1.cs`, `RGame/Uncapped/SimTimeScheduler.cs`

---

### `RandomStyleExtensions`

**Déclaration** : `public static class RandomStyleExtensions`
**Source** : `DiffableCs/RGame.Collections/Uncapped/RandomStyleExtensions.cs`
**Nature** : classe statique d'utilitaires (1 membre(s)) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Collections.dll/Uncapped/RandomStyleExtensions`)

```csharp
public static bool CanRepeat(RandomStyle randomStyle)
```

---

### `SimFrameComponentBuffersPool`

**Déclaration** : `public class SimFrameComponentBuffersPool`
**Source** : `DiffableCs/RGame.Collections/Uncapped/SimFrameComponentBuffersPool.cs`
**Nature** : classe (3 champ(s), 5 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 1 fichier(s) de jeu ; compilé (`RGame.Collections.dll/Uncapped/SimFrameComponentBuffersPool`)

| Champ | Type | Offset |
|---|---|---|
| `_poolLock` | `object` | `0x10` |
| `_framePool` | `Stack<SimFrameComponentBuffers>` | `0x18` |
| `_sizeHint` | `int` | `0x20` |

```csharp
public SimFrameComponentBuffersPool()
public void DisposeFrames()
public SimFrameComponentBuffers GetFrame()
public void Initialize(int frameSize)
public void ReturnFrame(SimFrameComponentBuffers frame)
```

Cité par : `RGame/Uncapped/Simulation.cs`

---

### `SparseDataSetExtensions`

**Déclaration** : `public static class SparseDataSetExtensions`
**Source** : `DiffableCs/RGame.Collections/Uncapped/SparseDataSetExtensions.cs`
**Nature** : classe statique d'utilitaires (2 membre(s)) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Collections.dll/Uncapped/SparseDataSetExtensions`)

```csharp
public static FastParallelArrayEnumerator<UInt32, T> GetFastEnumerator(SparseDataSet<T> sparseSet)
public static Nullable<T> TryGet(IReadOnlySparseDataSet<T> set, uint id)
```

---

