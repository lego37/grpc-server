# 01 — Modèle `Deck` : slots, mutations, doublons

**Rôle de la fiche** : décrire le comportement exact de la classe `Uncapped.Deck`
(structure, lecture/écriture des slots, copie, doublons) et donner une
réimplémentation propre. Le format de sérialisation est dans
[03_serialisation_et_hex.md](03_serialisation_et_hex.md) ; les capacités et la
validation dans [02_abilities_et_validation.md](02_abilities_et_validation.md).

---

## 1. Structure et offsets

| Offset | Champ | Type | Rôle |
|---:|---|---|---|
| `0x10` | `_name` | `string` | nom libre (ex. `"SelectedDeck"`) |
| `0x18` | `_cachedSelectableAbilities` | `SortedSet<IntKey<ActiveAbilityGroup>>` | cache des capacités sélectionnables |
| `0x20` | `_cacheDirty` | `bool` | invalide le cache |
| `0x28` | `Changed` | `Action` | notifie toute mutation |
| `0x30` | `_units` | `IntKey<UnitType>[8]` | 8 slots d'unité |
| `0x38` | `_activeAbilities` | `IntKey<ActiveAbilityGroup>[4]` | 4 slots de capacité |
| `0x40` | `_deckStringBuilder` | `StringBuilder` | cache du code hex |

```csharp
public sealed class Deck
{
    public const int DeckSize = 8;
    public const int ActiveAbilitiesSize = 4;

    private string _name = "";
    private SortedSet<IntKey<ActiveAbilityGroup>> _cachedSelectableAbilities;
    private bool _cacheDirty = true;
    public Action Changed;

    private IntKey<UnitType>[] _units = new IntKey<UnitType>[8];
    private IntKey<ActiveAbilityGroup>[] _activeAbilities = new IntKey<ActiveAbilityGroup>[4];
    private StringBuilder _deckStringBuilder;
}
```

`IntKey<T>` est une struct de 4 octets portant un `uint _id` ; `_id: 0` signifie
**absence** (ce n'est jamais une unité).

---

## 2. Constructeur

**Signature** : `Deck()` — VA `0x183CD56A0`.

**Rôle** : allouer les deux tableaux à leur taille fixe et laisser les slots à 0.

```csharp
public Deck()
{
    _units = new IntKey<UnitType>[DeckSize];
    _activeAbilities = new IntKey<ActiveAbilityGroup>[ActiveAbilitiesSize];
    _cacheDirty = true;
}
```

> Ne jamais remplacer ces tableaux par des `List<>` : `ToHexString`,
> `CopyFromDeck` et `GetValidUnitsForSlot` supposent une longueur fixe.

---

## 3. Indexeur et propriétés `DeckSlotN`

**Signatures** :

```csharp
public uint this[int slotIndex] { get; set; }   // 0..7 uniquement
public uint DeckSlot0 { get; set; } ... DeckSlot7 { get; set; }
public uint AbilitySlot1 { get; set; } ... AbilitySlot4 { get; set; }
```

**Prouvé** (`get_Item`, VA `0x183CD0710`) : c'est un `switch` sur `slotIndex`
0..7 qui renvoie `_units[i]._id` ; tout autre index lève
`ArgumentOutOfRangeException("slotIndex", "Invalid slot index")`. L'indexeur
**ne couvre pas** les capacités.

**Code propre** :

```csharp
public uint this[int slotIndex]
{
    get => slotIndex is >= 0 and < DeckSize
        ? _units[slotIndex].Id
        : throw new ArgumentOutOfRangeException(nameof(slotIndex), "Invalid slot index");
    set
    {
        if (slotIndex is < 0 or >= DeckSize)
            throw new ArgumentOutOfRangeException(nameof(slotIndex), "Invalid slot index");
        UpdateUnitSlot(slotIndex, new IntKey<UnitType>(value));
    }
}

public uint DeckSlot0 { get => this[0]; set => this[0] = value; }
// ... DeckSlot7
public uint AbilitySlot1 { get => _activeAbilities[0].Id; set => UpdateAbilitySlot(0, new(value)); }
// ... AbilitySlot4
```

---

## 4. `get_IsEmpty` — VA `0x183CD0C30`

**Rôle** : vrai si **les 8 unités et les 4 capacités** sont à `_id: 0`.

```csharp
public bool IsEmpty
{
    get
    {
        foreach (var u in _units) if (u.Id != 0) return false;
        foreach (var a in _activeAbilities) if (a.Id != 0) return false;
        return true;
    }
}
```

**Piège** : un deck avec 8 unités mais 0 capacité n'est pas vide ; il n'est pas
valide non plus (voir [02](02_abilities_et_validation.md)).

---

## 5. `UpdateUnitSlot(int, IntKey<UnitType>)` — VA `0x183CD1560`

**Rôle** : écrire un slot d'unité, retirer les doublons, notifier.

**Algorithme prouvé** :

```text
_units[index] = unit
_cacheDirty = true                 // offset +0x20
ClearDuplicatesForUnitSlot(index)  // 0x183CD2430
Changed?.Invoke()                  // offset +0x28
```

**Code propre** :

```csharp
public void UpdateUnitSlot(int index, IntKey<UnitType> unit)
{
    if (index is < 0 or >= DeckSize) throw new ArgumentOutOfRangeException(nameof(index));
    _units[index] = unit;
    _cacheDirty = true;
    ClearDuplicatesForUnitSlot(index);
    Changed?.Invoke();
}
```

**Pièges** :

- `Changed` est levé **après** le nettoyage : les abonnés voient un deck cohérent ;
- `ClearDuplicatesForUnitSlot` peut modifier d'autres slots, donc l'ordre
  (écriture → dédoublonnage → notification) est important ;
- cette méthode ne vérifie **pas** la validité du slot (flag, unlock) : c'est le
  rôle de `IsValidSlot`/`TryEquipUnit` ([02](02_abilities_et_validation.md)).

---

## 6. `UpdateAbilitySlot(int, IntKey<ActiveAbilityGroup>)` — VA `0x183CD1BF0`

**Algorithme prouvé** :

```text
_activeAbilities[index] = ability
ClearDuplicatesForAbilitySlot(index)
Changed?.Invoke()
```

Remarque : contrairement à `UpdateUnitSlot`, elle ne met pas `_cacheDirty` à
`true` (le cache ne concerne que les unités).

```csharp
public void UpdateAbilitySlot(int index, IntKey<ActiveAbilityGroup> ability)
{
    if (index is < 0 or >= ActiveAbilitiesSize) throw new ArgumentOutOfRangeException(nameof(index));
    _activeAbilities[index] = ability;
    ClearDuplicatesForAbilitySlot(index);
    Changed?.Invoke();
}
```

---

## 7. `ResetUnitSlot(int)` / `ResetAbilitySlot(int)`

**Rôle** : vider un slot (`_id: 0`) et notifier.

**Prouvé** (`0x183CD1CE0`, `0x183CD1D30`) : écrit la valeur par défaut puis
invoque `Changed`. `ResetAbilitySlot` borne l'index sur la taille des capacités.

```csharp
public void ResetUnitSlot(int index)
{
    _units[index] = default;
    Changed?.Invoke();
}

public void ResetAbilitySlot(int index)
{
    _activeAbilities[index] = default;
    Changed?.Invoke();
}
```

> Ces deux méthodes sont appelées par les nettoyages de doublons et par
> `LoadFromHexString` quand un token est absent/invalide.

---

## 8. `SwapAbilities(int, int)` — VA `0x183CD1C50`

**Rôle** : échanger deux capacités (drag & drop de l'écran de deck).

**Algorithme prouvé** : vérifie les deux index, échange les deux entrées du
tableau, puis invoque `Changed`. Aucun autre effet.

```csharp
public void SwapAbilities(int a, int b)
{
    if (a is < 0 or >= ActiveAbilitiesSize || b is < 0 or >= ActiveAbilitiesSize)
        throw new ArgumentOutOfRangeException();
    (_activeAbilities[a], _activeAbilities[b]) = (_activeAbilities[b], _activeAbilities[a]);
    Changed?.Invoke();
}
```

---

## 9. `CopyFromDeck(Deck fromDeck)` — VA `0x183CD19C0`

**Rôle** : copier **profondément** un deck dans l'instance courante, sans
remplacer la référence. C'est la clé de `ClientDeckSelector.SetDeck`.

**Algorithme prouvé** : copie `_name`, les 8 `IntKey<UnitType>` et les 4
`IntKey<ActiveAbilityGroup>` (valeurs, pas références), met le cache à jour, puis
invoque `Changed`. Les tableaux existants sont réutilisés (pas de réallocation).

```csharp
public void CopyFromDeck(Deck fromDeck)
{
    if (fromDeck == null) throw new ArgumentNullException(nameof(fromDeck));
    _name = fromDeck._name;
    Array.Copy(fromDeck._units, _units, DeckSize);
    Array.Copy(fromDeck._activeAbilities, _activeAbilities, ActiveAbilitiesSize);
    _cacheDirty = true;
    Changed?.Invoke();
}
```

**Piège** : `CopyFromDeck` **ne valide pas** le deck source ; un deck importé
doit passer par `DeckUtil.ValidateAndFixDeck` avant d'être copié.

---

## 10. `IsUnitDuplicatedInDeck(IntKey<UnitType>)` — VA `0x183CD1DD0`

**Rôle** : vrai si l'unité apparaît **au moins deux fois** dans les 8 slots.

**Algorithme prouvé** : parcourt `_units`, compte les occurrences, retourne
`count > 1` (le comparateur est `IntKey<UnitType>.Equals`).

```csharp
public bool IsUnitDuplicatedInDeck(IntKey<UnitType> unit)
{
    if (unit.Id == 0) return false;
    int count = 0;
    foreach (var u in _units)
        if (u.Id == unit.Id && ++count > 1) return true;
    return false;
}
```

---

## 11. `ClearDuplicatesForUnitSlot(int slotIndex)` — VA `0x183CD2430`

**Rôle** : après avoir écrit un slot, retirer la **même unité** de tous les
autres slots.

**Algorithme prouvé** :

```text
target = _units[slotIndex]
si target est vide (0 ou -1) : return
pour j = 0 .. 7 :
    si j == slotIndex : continuer
    si _units[j] == target : ResetUnitSlot(j)
```

**Code propre** :

```csharp
public void ClearDuplicatesForUnitSlot(int slotIndex)
{
    var target = _units[slotIndex];
    if (target.Id == 0) return;
    for (int j = 0; j < DeckSize; j++)
        if (j != slotIndex && _units[j].Id == target.Id)
            ResetUnitSlot(j);
}
```

`ClearDuplicatesForAbilitySlot` (`0x183CD25D0`) applique exactement le même
principe aux 4 capacités.

---

## 12. `InvalidateSelectableAbilityCache()`

**Rôle** : forcer `GetSelectableAbilities` à recalculer (`_cacheDirty = true`).

```csharp
public void InvalidateSelectableAbilityCache() => _cacheDirty = true;
```

Appelée notamment quand les unlocks changent (`AccountService`).

---

## 13. Règles de mise en œuvre

1. Toute mutation de slot termine par `Changed?.Invoke()`.
2. `_units` et `_activeAbilities` sont **toujours** de taille 8 et 4.
3. `_id: 0` est refusé par `IsUnitDuplicatedInDeck` et ignoré par les nettoyages.
4. `CopyFromDeck` ne réalloue pas et ne valide pas.
5. Le cache de capacités est invalidé par `UpdateUnitSlot` et par les changements
   d'unlocks.

## 14. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183CD1560 0x183CD1BF0 0x183CD19C0 0x183CD1C50 0x183CD1DD0 0x183CD2430
python -u il2cpp_disasm.py 0x183CD0710   # indexeur : switch 0..7, exception sinon
```

Attendu : voir `_units` en `+0x30`, `_cacheDirty` en `+0x20`, `Changed` en
`+0x28`, et `ClearDuplicatesForUnitSlot` appelé depuis `UpdateUnitSlot`.

Voir aussi : [02](02_abilities_et_validation.md) (capacités/validation),
[03](03_serialisation_et_hex.md) (JSON, protobuf, hex),
`../03_modele_de_donnees.md` (vue statique).