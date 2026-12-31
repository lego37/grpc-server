# 11 — Tables, clés et `IntegerElement`

**Rôle** : décrire le mécanisme d'indexation par clé entière, utilisé par
**toutes** les tables du jeu.

---

## 1. Vue d'ensemble

```text
IntTable<TElement, TTable> (ScriptableObject, IIntTable)
    _elements : TElement[]              // +0x20
    _fastLookUp : Dictionary<uint,TElement>  // +0x18
        ▲
        │ contient
IntKey<TElement> (struct) { uint _id }   // clé sérialisée (4 octets)
        ▲
        │ résolue via
IntegerElement<TElement, TTable> (abstrait, IIntegerElement)
    _edit : bool   // +0x10
    _id   : uint   // +0x14
    Key => new IntKey<TElement>(_id)
```

---

## 2. `IntKeyConsts`

| Constante | Valeur | Sens |
|---|---:|---|
| `InvalidKeyId` | `0` | clé invalide |
| `CustomKeyId` | `4294967295` (`0xFFFFFFFF`) | clé « custom » |

`IntKey<TElement>.InvalidKey` (id 0) et `IntKey<TElement>.CustomKey` (id max)
sont les `static readonly` correspondants.

---

## 3. `IntKey<TElement>` (struct)

| Membre | Type | Note |
|---|---|---|
| `_id` | uint | `[SerializeField]` |
| `ID` | uint | `get_ID` |
| `Name` | string | nom résolu via la table |
| `TableType` | `Type` (static) | type de table associé |
| `InvalidKey` / `CustomKey` | `IntKey<TElement>` | static |
| `IsValid()` | bool | `_id != 0` |
| `ToProto()` | uint | renvoie `_id` |
| `op_Equality` / `op_Inequality` | bool | comparaison des `_id` |
| `CompareTo` / `Equals` / `GetHashCode` | — | sur `_id` |

### `IntKey.Name` — `0x1818FCB40`

| Cas | Résultat |
|---|---|
| table résolue, id trouvé | `GetName()` de l'élément |
| `_id == 0xFFFFFFFF` | `"Custom Key"` |
| `_id == 0` | `"INVALID_SELECTION"` |
| table absente / id inconnu | `"[Invalid Key {0}]"` (formaté avec `_id`) |

Preuve : chaînes `0x186B2F798` (`"Custom Key"`), `0x186B2F7B8`
(`"ID = {0} (IntKey<{1}>)"`), `0x186B2F7A8` (`"[Invalid Key {0}]"`),
`0x186B2F6F8` (`"INVALID_SELECTION"`).

### `IntKey.IsValid` — `0x1818FD140`

`IsValid()` vérifie la validité de l'id (non nul) ; `ToProto` (`0x1818FC940`)
renvoie l'id (`uint`).

---

## 4. `IntegerElement<TElement, TTable>` (abstrait)

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `_edit` | bool |
| `0x14` | `_id` | uint |

| Méthode | VA | Comportement prouvé |
|---|---|---|
| `get_ID` | `0x180856A20` | `return [rcx+0x14]` (l'`_id`) |
| `get_Key` | (partagé) | `new IntKey<TElement>(_id)` |
| `get_IsMarkedForEdit` | `0x18090FD60` | `return [rcx+0x10]` (le bool `_edit`) |
| `SetIsMarkedForEdit(bool)` | `0x18080CCA0` | `[rcx+0x10] = value` |
| `OnDuplicateKeyFound(uint)` | `0x180856A30` | `[rcx+0x14] = newKey` |
| `GetName()` | abstrait | implémenté par la table concrète |

Preuves : `get_ID` = `mov eax,[rcx+0x14]; ret` ; `OnDuplicateKeyFound` =
`mov [rcx+0x14], edx; ret` ; `SetIsMarkedForEdit` = `mov [rcx+0x10], dl; ret`.

---

## 5. `IntTable<TElement, TTable>` (abstrait, `ScriptableObject`)

| Offset | Champ | Type |
|---:|---|---|
| `0x18` | `_fastLookUp` | `Dictionary<uint, TElement>` |
| `0x20` | `_elements` | `TElement[]` |

Constantes : `InvalidName = "INVALID_SELECTION"`,
`InvalidNameID0 = "0 - INVALID_SELECTION"`.

| Méthode | VA | Rôle |
|---|---|---|
| `Contains(uint)` | `0x1818FE070` | test d'existence |
| `GetElementByID(uint)` | `0x1818FE120` | résout via `_fastLookUp`/`_elements` |
| `GetMaxId(TElement)` | `0x1818FDBC0` | id maximum |
| `RebuildFastLookup()` | `0x1818FDFA0` | reconstruit `_fastLookUp` (clé = `element._id`@`+0x14`) |
| `TryFindFirstIdMatching(Predicate<TElement>, out uint)` | `0x1818FDDA0` | recherche par prédicat |
| `FirstElementName` / `HasCustomKey` | — | éditeur |

Preuve `RebuildFastLookup` : itère `_elements` (`[rsi+0x20]`), lit
`element._id` (`[rdx+0x14]`), insère dans `_fastLookUp` (`[rsi+0x18]`).

---

## 6. Interfaces

```csharp
public interface IIntegerElement : IComparable
{
    uint ID { get; }        // get_ID
    string GetName();
}
public interface IIntKey
{
    uint ID { get; }        // get_ID
    string Name { get; }    // get_Name
    uint ToProto();
}
public interface IIntTable
{
    IIntegerElement[] Elements { get; }
    Type ElementType { get; }
    Type TableType { get; }
    string FirstElementName { get; }
    bool HasCustomKey { get; }
    bool Contains(uint id);
    IIntegerElement GetElementByID(uint id);
    void RebuildFastLookup();
}
```

`IntTable` implémente explicitement `IIntTable.Elements` / `ElementType` /
`TableType` / `GetElementByID`.

---

## 7. Attributs d'aide à l'éditeur

| Attribut | Champs | Rôle |
|---|---|---|
| `IntKeyTypeSelectorAttribute` | — | sélecteur de type de clé |
| `IntKeyValueDropdownSourceAttribute` | `DropdownValuesGetter`@`0x10` | source du dropdown |

---

## 8. Réimplémentation

```csharp
[Serializable]
public struct IntKey<TElement> : IIntKey, IComparable<IntKey<TElement>>, IEquatable<IntKey<TElement>>
{
    [SerializeField] private uint _id;                     // 0x0
    public uint ID => _id;
    public uint ToProto() => _id;
    public bool IsValid() => _id != 0;
    public string Name => /* résolution via Statics. StaticTables.GetTable(TableType) */;
    public int CompareTo(IntKey<TElement> other) => _id.CompareTo(other._id);
}

public abstract class IntegerElement<TElement, TTable> : IIntegerElement
    where TElement : IntegerElement<TElement, TTable>
    where TTable : IntTable<TElement, TTable>
{
    [SerializeField] private bool _edit;                   // 0x10
    [SerializeField] private uint _id;                     // 0x14
    public uint ID => _id;
    public IntKey<TElement> Key => new IntKey<TElement>(_id);
    public bool IsMarkedForEdit => _edit;
    protected void SetIsMarkedForEdit(bool edit) => _edit = edit;
    public void OnDuplicateKeyFound(uint newKey) => _id = newKey;
    public abstract string GetName();
}

public abstract class IntTable<TElement, TTable> : ScriptableObject, IIntTable
{
    private Dictionary<uint, TElement> _fastLookUp;        // 0x18
    [SerializeField] protected TElement[] _elements;       // 0x20

    public void RebuildFastLookup()
    {
        _fastLookUp = new Dictionary<uint, TElement>();
        foreach (var e in _elements)
            if (e != null) _fastLookUp[e.ID] = e;
    }
    public bool Contains(uint id) => _fastLookUp != null && _fastLookUp.ContainsKey(id);
    public TElement GetElementByID(uint id)
        => _fastLookUp != null && _fastLookUp.TryGetValue(id, out var e) ? e : null;
}
```

---

## 9. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `IntegerElement.get_ID` lit `+0x14` | prouvé | `0x180856A20` |
| `OnDuplicateKeyFound` écrit `+0x14` | prouvé | `0x180856A30` |
| `SetIsMarkedForEdit` écrit `+0x10` | prouvé | `0x18080CCA0` |
| `IntTable.RebuildFastLookup` clé = `_id` | prouvé | `0x1818FDFA0` |
| `IntKey.Name` : `Custom Key`/`INVALID_SELECTION`/`[Invalid Key]` | prouvé | `0x1818FCB40` |
| constantes d'invalidité | prouvé | `IntKeyConsts.cs` |

**État** : complet.

---

## 10. Voir aussi

- [`services/04_tables_et_cles.md`](services/04_tables_et_cles.md)
- [`fonctions/03_tables_et_cles.md`](fonctions/03_tables_et_cles.md)
- [`../collections/`](../collections/README.md) (LOT-02)