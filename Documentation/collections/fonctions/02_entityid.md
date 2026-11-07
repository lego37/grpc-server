# 02 — Identité versionnée (`EntityIdSet`)

**Rôle** : encodage/décodage des `entityId` (20 bits id local + 12 bits
version).
**Niveau** : **prouvé**.

| Méthode | VA |
|---|---|
| `EntityIdSet.CreateVersionedId(uint version, uint localId)` | `0x1837863E0` |
| `EntityIdSet.GetMaskedId(uint entityId)` | `0x1832B8EF0` (alias `Unpack12_20Low`) |
| `EntityIdSet.GetVersionNum(uint entityId)` | `0x1832B8EE0` (alias `Unpack12_20Hi`) |
| `EntityIdSet()` | `0x1837863F0` |
| `EntityIdSet(int)` | `0x183786410` |
| `EntityIdSet(int, int)` | `0x183786420` |

---

## 1. Encodage

```text
CreateVersionedId(version, localId):
    return (version << 20) | (localId & 0xFFFFF)
```

Désassemblage : `shl ecx, 0x14` puis `or ecx, edx`.

Layout des 32 bits :

```text
 31          20 19                    0
+--------------+-----------------------+
|  version(12) |      localId(20)      |
+--------------+-----------------------+
```

## 2. Décodage

```text
GetMaskedId(id)   = id & 0xFFFFF          // id local (20 bits)
GetVersionNum(id) = id >> 20              // version (12 bits)
```

## 3. Constantes

| Constante | Valeur |
|---|---:|
| `DefaultCapacity` | 2048 |
| `DefaultMaxEntityId` | 2560 |
| `EntityIdMask` | `0xFFFFF` |
| `EntityVersionMask` | `0xFFF00000` |

## 4. Constructeurs

```text
EntityIdSet()                        → EntityIdSet(2048, 2560)
EntityIdSet(capacity)                → EntityIdSet(capacity, 2560)
EntityIdSet(capacity, maxEntityId)   → SparseSet(maxEntityId, capacity, 0xFFFFF)
```

**Prouvé** : `0x183786420` charge `TypeInfo:SparseSet` et l'appelle avec le
masque.

---

## 5. Usage

`UnitSet._entityIds`, `UnitSelectionSet._subsetsByType`, `ComponentLookup`
(qui crée des `EntityIdSet(2048, 2560)`) et, plus généralement, tout buffer de
composant indexé par entité.

`Lookup` masque automatiquement la version : l'index dense ne dépend que de
l'id local.

---

## 6. Pièges

- ne jamais utiliser l'id complet comme index de tableau ; passer par
  `GetMaskedId`/`Lookup`.
- deux versions du même id local **collisionnent** dans le set si l'ancien n'a
  pas été retiré → `SparseSetCollisionException`.
- id local ≥ `2^20` ou version ≥ `2^12` : troncature silencieuse.
- `DefaultMaxEntityId = 2560` : `Add` lève au-delà.

---

## 7. Preuves

| Fait | VA |
|---|---|
| `(version<<20)|localId` | `0x1837863E0` |
| masque 20 bits | `0x1832B8EF0` |
| décalage 20 bits | `0x1832B8EE0` |
| ctor masque | `0x183786420` |

**État** : complet.