# 04 — `EntityIdSet` (+ `EntityIdSetDebugView`)

**Identité** : `Uncapped.Collections.EntityIdSet`, `RGame.Collections`,
`DiffableCs/RGame.Collections/Uncapped/Collections/EntityIdSet.cs`.
**Niveau** : **prouvé**.

**Adresses** : ctors `EntityIdSet()` `0x1837863F0`,
`EntityIdSet(Int32)` `0x183786410`, `EntityIdSet(Int32,Int32)` `0x183786420`,
`CreateVersionedId` `0x1837863E0`, `GetMaskedId` `0x1832B8EF0`,
`GetVersionNum` `0x1832B8EE0`.

**État** : **complet**.

---

## 1. Rôle et frontière

`EntityIdSet` est un `SparseSet` spécialisé dans les **identifiants
d'entités versionnés** : un `entityId` de 32 bits = **20 bits d'id local** +
**12 bits de version**. La version permet de détecter les ids périmés (une
entité supprimée puis recréée avec le même id local a une version différente).

Il **possède** : la fabrique `CreateVersionedId` et les décodeurs
`GetMaskedId`/`GetVersionNum`.
Il **ne possède pas** : le stockage (hérité de `SparseSet`), ni la logique de
durée de vie des entités (`UnitManager`).

`EntityIdSetDebugView` affiche `id` + version (`"entity "`, `" | ver."`) via
`Simple_View` et `Detail_View`.

---

## 2. Cartographie

| Élément | Valeur / Offset | Source |
|---|---|---|
| `DefaultCapacity` | `2048` | const |
| `DefaultMaxEntityId` | `2560` | const |
| `EntityIdMask` | `1048575` (`0xFFFFF`) | const — 20 bits |
| `EntityVersionMask` | `4293918720` (`0xFFF00000`) | const — 12 bits |
| `_dense`/`_sparse`/`Count`/… | hérités de `SparseSet` | prouvé |

Ctors :

```text
EntityIdSet()                    → EntityIdSet(DefaultCapacity, DefaultMaxEntityId)
EntityIdSet(capacity)            → EntityIdSet(capacity, DefaultMaxEntityId)
EntityIdSet(capacity, maxEntityId) → SparseSet(maxEntityId, capacity, EntityIdMask)
```

**Prouvé** : `0x183786410` appelle `0x183786420` ; `0x183786420` construit un
`SparseSet` avec le masque `0xFFFFF`.

---

## 3. Flux d'exécution

### 3.1 Identité versionnée — prouvé `0x1837863E0`

```text
CreateVersionedId(version, localId):
    return (version << 20) | (localId & 0xFFFFF)
```

Désassemblage : `shl ecx, 0x14` puis `or ecx, edx`.

`GetMaskedId(entityId)` `0x1832B8EF0` = `entityId & 0xFFFFF`
(alias `Unpack12_20Low`).
`GetVersionNum(entityId)` `0x1832B8EE0` = `entityId >> 20`
(alias `Unpack12_20Hi`).

### 3.2 Ajout / retrait

Hérités de `SparseSet` : `Add`, `Remove`, `Contains`, `GetIndex`,
`TryFindIndex`. Le `ValueMask` étant `0xFFFFF`, la partie version est **masquée
avant indexation** : deux ids de même id local mais de versions différentes
tombent dans la **même case** : le deuxième ajout déclenche une **collision**
si l'id local masqué est identique mais la valeur complète diffère
→ `SparseSetCollisionException`. En pratique `UnitManager` retire l'ancien id
avant d'ajouter le nouveau.

---

## 4. Dépendances

`SparseSet` (héritage), `Unit` (`EntityId` @`+0x14C`), `UnitManager`,
`ComponentLookup` (qui crée des `EntityIdSet(2048,2560)`).

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| fabriquer un id | `EntityIdSet.CreateVersionedId` |
| extraire l'id local | `GetMaskedId` |
| extraire la version | `GetVersionNum` |
| détecter un id périmé | `GetVersionNum(cur) != GetVersionNum(ref)` |

---

## 6. Contraintes

- id local **max 20 bits** (`< 1 048 576`) ; au-delà, la partie haute est
  tronquée.
- version **max 12 bits** (`< 4096`) ; elle revient à 0 au-delà.
- `DefaultMaxEntityId = 2560` : au-delà, `OutOfRange` → exception à l'`Add`.
- un id versionné complet ne doit **jamais** être utilisé comme index de
  tableau : toujours passer par `GetMaskedId` (c'est ce que fait `Lookup`).

---

## 7. Exemples techniques

```csharp
uint id = EntityIdSet.CreateVersionedId(version: 7, localId: 1234);
// id = (7 << 20) | 1234 = 7341234

uint local   = EntityIdSet.GetMaskedId(id);   // 1234
uint version = EntityIdSet.GetVersionNum(id); // 7

var set = new EntityIdSet();                  // 2048 / 2560 / 0xFFFFF
int index;
set.Add(id, out index);
```

---

## 8. Recettes

**Observer** : `python -u il2cpp_disasm.py 0x1837863E0 0x1832B8EF0 0x1832B8EE0 0x183786420`.

**Reproduire un id périmé** : créer un id version 1, le retirer, recréer un id
local identique version 2 ; comparer `GetVersionNum`.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| encodage 20/12 bits | prouvé | `0x1837863E0` |
| `GetMaskedId`/`GetVersionNum` | prouvé | `0x1832B8EF0`, `0x1832B8EE0` |
| constantes | prouvé | dump managé (`Field offset`) |
| ctor masque `0xFFFFF` | prouvé | `0x183786420` |
| collision de version | prouvé | `AbstractSparseSet.Add` `0x183781CE0` |

**État** : complet.

---

## 10. Réimplémentation (code propre)

```csharp
public class EntityIdSet : SparseSet
{
    public const int DefaultCapacity    = 2048;
    public const int DefaultMaxEntityId = 2560;
    public const uint EntityIdMask      = 0xFFFFF;      // 20 bits
    private const uint EntityVersionMask = 0xFFF00000;  // 12 bits

    public EntityIdSet() : this(DefaultCapacity, DefaultMaxEntityId) { }
    public EntityIdSet(int capacity) : this(capacity, DefaultMaxEntityId) { }

    public EntityIdSet(int capacity, int maxEntityId)
        : base(maxEntityId, capacity, EntityIdMask) { }

    public static uint CreateVersionedId(uint version, uint localId)
        => (version << 20) | (localId & EntityIdMask);

    public static uint GetMaskedId(uint entityId)   => entityId & EntityIdMask;
    public static uint GetVersionNum(uint entityId) => entityId >> 20;
}
```

### 10.1 `EntityIdSetDebugView`

```csharp
internal sealed class EntityIdSetDebugView
{
    private readonly IReadOnlySparseSet _sparseSet;
    public EntityIdSetDebugView(SparseSet sparseSet) => _sparseSet = sparseSet;

    public uint[] Simple_View => _sparseSet.Values.ToArray();

    public string[] Detail_View
    {
        get
        {
            var result = new string[_sparseSet.Count];
            for (int i = 0; i < result.Length; i++)
            {
                uint id = _sparseSet.Values[i];
                result[i] = $"entity {EntityIdSet.GetMaskedId(id)} | ver.{EntityIdSet.GetVersionNum(id)}";
            }
            return result;
        }
    }
}
```

Preuves : `CreateVersionedId` `0x1837863E0`, `GetMaskedId` `0x1832B8EF0`,
`GetVersionNum` `0x1832B8EE0`, ctor masque `0x183786420` ; `Detail_View`
`0x1837855B0` (chaînes `"entity "`, `" | ver."`).
