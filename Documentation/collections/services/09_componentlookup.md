# 09 — `ComponentLookup`

**Identité** : `Uncapped.Collections.ComponentBuffers.ComponentLookup`,
`RGame.Collections`,
`DiffableCs/RGame.Collections/Uncapped/Collections/ComponentBuffers/ComponentLookup.cs`.
**Niveau** : **prouvé**.

**Adresses** : ctor (générique non indexé), `Rebuild` `0x183788CD0`,
`GetOrCreateEntitySet` `0x183788A80`, `GetEntitiesByValue` `0x183788BB0`,
`GetEntitySetByValue` `0x183788C50`.

**État** : **complet**.

---

## 1. Rôle et frontière

`ComponentLookup` est un **index inverse** : pour une valeur `uint` d'un
composant (ex. `SpatialCluster`), il donne l'ensemble des `entityId` qui
portent cette valeur. Il est construit à partir d'un
`IReadOnlyComponentBuffer<uint>`.

Il **possède** : `_entitiesByValue` (`EntityIdSet[]`), `_componentBuffer`.
Il **ne possède pas** : le buffer source (lu), ni les valeurs elles-mêmes.

Utilisé par `UnitSelectionSet` pour indexer les clusters spatiaux
(`_localSpatialClusterLookup`).

---

## 2. Cartographie

| Offset | Champ | Type | Source |
|---:|---|---|---|
| `+0x10` | `_entitiesByValue` | `EntityIdSet[]` (taille `maxValue+1`) | `Rebuild` `0x183788CD0` |
| `+0x18` | `_componentBuffer` | `IReadOnlyComponentBuffer<UInt32>` | `Rebuild` `0x183788CD0` |

Constructeur :

```text
ComponentLookup(IReadOnlyComponentBuffer<uint> componentBuffer, uint maxValue)
  _entitiesByValue = new EntityIdSet[maxValue + 1]
  _componentBuffer = componentBuffer
```

---

## 3. Flux d'exécution

### 3.1 `Rebuild()` — prouvé `0x183788CD0`

```text
for each set in _entitiesByValue:
    if set != null:
        set._version++        // invalide les énumérateurs
        set.Count = 0         // vide

enumerate _componentBuffer:            // IReadOnlyComponentBuffer<uint>
    for each (entityId, value):
        set = _entitiesByValue[value]
        if set == null:
            set = GetOrCreateEntitySet(value)    // new EntityIdSet(2048, 2560, 0xFFFFF)
            _entitiesByValue[value] = set
        set.AddUnchecked(entityId)               // slot vtable 0x358
```

Désassemblage : `[rbp+0x10]` = `_entitiesByValue`, boucle de nettoyage
(`inc [set+0x20] ; [set+0x10]=0`), `[rbp+0x18]` = `_componentBuffer`,
`mov edx,0xa00 ; mov r8d,0x800 ; mov r9d,0xfffff ; call SparseSet(Int32,Int32,UInt32)`
pour la création, puis `AddUnchecked(entityId)`.

### 3.2 `GetOrCreateEntitySet(uint value)` — `0x183788A80`

```text
set = _entitiesByValue[value]
if set == null:
    set = new EntityIdSet(DefaultCapacity=2048, DefaultMaxEntityId=2560)
    _entitiesByValue[value] = set
return set
```

### 3.3 `GetEntitiesByValue(uint value)` — `0x183788BB0`

```text
set = _entitiesByValue[value]
return set == null ? ReadOnlySpan<uint>.Empty : set.Values   // dense span
```

### 3.4 `GetEntitySetByValue(uint value)` — `0x183788C50`

```text
set = _entitiesByValue[value]
return set ?? SparseSet.Empty
```

---

## 4. Dépendances

`EntityIdSet` (stockage), `IReadOnlyComponentBuffer<uint>` (source),
`SparseSet.Empty` (cas vide).

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| (re)construire l'index | `Rebuild()` |
| lire les entités d'une valeur | `GetEntitiesByValue` |
| lire l'ensemble | `GetEntitySetByValue` |
| créer à la demande | `GetOrCreateEntitySet` |

---

## 6. Contraintes

- `_entitiesByValue` a `maxValue+1` entrées ; un `value` hors borne lève à
  l'accès.
- `Rebuild` doit être rappelé après toute mutation du buffer source.
- `GetEntitiesByValue` renvoie le **tableau dense** : l'ordre n'est pas stable.
- le `Rebuild` crée des `EntityIdSet(2048,2560)` : au-delà de 2560 entités par
  valeur → `OutOfRange`.
- pas de thread-safety.

---

## 7. Exemples techniques

```csharp
var lookup = new ComponentLookup(frame.SpatialClustersBuffer, maxValue: 4096);
lookup.Rebuild();

ReadOnlySpan<uint> entities = lookup.GetEntitiesByValue(clusterId);
foreach (uint e in entities) { /* ... */ }

IReadOnlySet<uint> set = lookup.GetEntitySetByValue(clusterId);
```

---

## 8. Recettes

**Observer** : `python -u il2cpp_disasm.py 0x183788CD0 0x183788A80 0x183788BB0 0x183788C50`.

**Reproduire** : remplir un `ComponentBuffer<uint>` de test, appeler
`Rebuild`, vérifier que `GetEntitiesByValue(v)` contient exactement les ids
dont la valeur vaut `v`.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| 2 champs `+0x10`/`+0x18` | prouvé | `0x183788CD0` |
| `Rebuild` nettoie puis réindexe | prouvé | `0x183788CD0` |
| `EntityIdSet(2048,2560,0xFFFFF)` | prouvé | `0x183788CD0`, `0x183788A80` |
| `GetEntitiesByValue` = `Values` | prouvé | `0x183788BB0` |
| `GetEntitySetByValue` = `?? Empty` | prouvé | `0x183788C50` |

**État** : complet.

---

## 10. Réimplémentation (code propre)

```csharp
public sealed class ComponentLookup
{
    private readonly EntityIdSet[] _entitiesByValue;
    private readonly IReadOnlyComponentBuffer<uint> _componentBuffer;

    public ComponentLookup(IReadOnlyComponentBuffer<uint> componentBuffer, uint maxValue)
    {
        _entitiesByValue = new EntityIdSet[maxValue + 1];
        _componentBuffer = componentBuffer;
        Rebuild();
    }

    public void Rebuild()
    {
        // 1) vider les ensembles existants (version++ invalide les énumérateurs)
        foreach (EntityIdSet set in _entitiesByValue)
        {
            if (set == null) continue;
            set._version++;
            set.Count = 0;
        }

        // 2) réindexer : pour chaque paire (entityId, value), ajouter entityId
        //    dans l'ensemble de `value`
        foreach (var (entityId, value) in _componentBuffer)
        {
            EntityIdSet set = _entitiesByValue[value];
            if (set == null)
            {
                set = new EntityIdSet(2048, 2560);   // mask 0xFFFFF
                _entitiesByValue[value] = set;
            }
            set.AddUnchecked(entityId);
        }
    }

    private EntityIdSet GetOrCreateEntitySet(uint value)
    {
        EntityIdSet set = _entitiesByValue[value];
        if (set == null)
            _entitiesByValue[value] = set = new EntityIdSet(2048, 2560);
        return set;
    }

    public ReadOnlySpan<uint> GetEntitiesByValue(uint value)
    {
        EntityIdSet set = _entitiesByValue[value];
        return set == null ? ReadOnlySpan<uint>.Empty : set.Values;
    }

    public IReadOnlySet<uint> GetEntitySetByValue(uint value)
        => (IReadOnlySet<uint>)_entitiesByValue[value] ?? SparseSet.Empty;
}
```

**Preuves** : ctor `0x183788960` (`new EntityIdSet[maxValue+1]`, `_componentBuffer`
à `+0x18`, puis `jmp Rebuild`), `Rebuild` `0x183788CD0` (boucle de nettoyage
`_version++`/`Count=0`, puis itération `_componentBuffer` avec
`EntityIdSet(2048,2560,0xFFFFF)` et `AddUnchecked`), `GetOrCreateEntitySet`
`0x183788A80`, `GetEntitiesByValue` `0x183788BB0`, `GetEntitySetByValue`
`0x183788C50`.