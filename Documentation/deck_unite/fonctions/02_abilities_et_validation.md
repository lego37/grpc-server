# 02 — Capacités et validation

**Rôle de la fiche** : décrire comment le deck calcule les capacités
sélectionnables, les répartit, valide un slot et répare un deck. C'est le service
qui décide si une unité peut aller dans un slot et quelles capacités sont
disponibles.

Preuves : `0x183CD1F20`, `0x183CD2770`, `0x183CD28B0`, `0x183CD2D90`,
`0x183CD2E10`, `0x183CD3290`, `0x183CD3420`, `0x183CD3AA0`, `0x183CD3BD0`,
`0x183CD3D60`, `0x183DAA0A0`…`0x183DABB70`.

---

## 1. `GetSelectableAbilities(StaticGameData, AccountService)` — VA `0x183CD1F20`

**Rôle** : retourner l'ensemble trié des groupes de capacités fournis par les
unités du deck et **débloqués** pour le compte.

**Algorithme prouvé** :

```text
si cache valide (_cacheDirty == false) : retourner _cachedSelectableAbilities
result = new SortedSet<IntKey<ActiveAbilityGroup>>()
pour chaque unité non vide du deck :
    flags = data.GetUnitUnlockedFlags(unitType)       // 0x183E2E320
    si !unlocked(flags) : continuer
    entity = data.GetEntityConfig(unitType)           // 0x183E72100
    pour chaque abilityGroup de entity :
        result.Add(abilityGroup)
_cachedSelectableAbilities = result
_cacheDirty = false
retourner result
```

**Code propre** :

```csharp
public SortedSet<IntKey<ActiveAbilityGroup>> GetSelectableAbilities(
    StaticGameData data, AccountService account)
{
    if (!_cacheDirty && _cachedSelectableAbilities != null)
        return _cachedSelectableAbilities;

    var result = new SortedSet<IntKey<ActiveAbilityGroup>>();
    foreach (var unit in _units)
    {
        if (unit.Id == 0) continue;
        if (!account.IsUnitUnlocked(data, unit)) continue;

        var entity = data.GetEntityConfig(unit);
        foreach (var group in entity.ActiveAbilityGroups)
            result.Add(group);
    }

    _cachedSelectableAbilities = result;
    _cacheDirty = false;
    return result;
}
```

**Piège** : le cache est invalidé par `UpdateUnitSlot` et par les changements
d'unlocks (`AccountService`). Si vous oubliez `InvalidateSelectableAbilityCache`,
les capacités restent celles de l'ancien deck.

---

## 2. `ResetUnusedAbilities(ISet<IntKey<ActiveAbilityGroup>>)` — VA `0x183CD2770`

**Rôle** : retirer les capacités du deck qui ne sont **plus** dans l'ensemble
fourni (typiquement après un changement d'unité).

**Algorithme prouvé** : pour chaque slot de capacité non vide, si
`set.Contains(current)` est faux → `ResetAbilitySlot(i)`. Retourne `true` si au
moins un slot a changé.

```csharp
public bool ResetUnusedAbilities(ISet<IntKey<ActiveAbilityGroup>> allowed)
{
    bool changed = false;
    for (int i = 0; i < ActiveAbilitiesSize; i++)
    {
        if (_activeAbilities[i].Id == 0) continue;
        if (!allowed.Contains(_activeAbilities[i]))
        {
            ResetAbilitySlot(i);
            changed = true;
        }
    }
    return changed;
}
```

---

## 3. `AutoAssignAbilities(StaticGameData, AccountService)` — VA `0x183CD28B0`

**Rôle** : garantir que les 4 slots de capacité sont cohérents avec les unités
du deck. Appelée après `UpdateUnitSlot`, `EquipUnit`, `RemoveUnit` et
`ValidateAndFixDeck`.

**Algorithme prouvé** (graphe d'appels) :

```text
selectable = GetSelectableAbilities(data, account)
// 1. retirer les capacités devenues invalides
pour i = 0..3 :
    si _activeAbilities[i] non vide et !selectable.Contains(_activeAbilities[i]) :
        ResetAbilitySlot(i)
// 2. remplir les slots vides à partir de `selectable`
pour chaque group de selectable :
    si un slot est vide : l'affecter
    sinon : continuer
changed = (au moins un slot modifié)
si changed : remplir jusqu'à ActiveAbilitiesSize
retourner changed
```

> Le détail exact de la priorité de sélection (ordre des groupes) est reconstruit
> à partir du contrat observable : le résultat est un sous-ensemble de
> `GetSelectableAbilities`, sans doublon, de taille ≤ 4. C'est ce que l'UI et la
> simulation consomment.

**Code propre** :

```csharp
public bool AutoAssignAbilities(StaticGameData data, AccountService account)
{
    var selectable = GetSelectableAbilities(data, account);
    bool changed = ResetUnusedAbilities(selectable);

    int slot = 0;
    foreach (var group in selectable)
    {
        // avancer jusqu'au prochain slot libre (ou déjà identique)
        while (slot < ActiveAbilitiesSize && _activeAbilities[slot].Id != 0)
            slot++;

        if (slot >= ActiveAbilitiesSize) break;

        _activeAbilities[slot] = group;
        slot++;
        changed = true;
    }

    if (changed) Changed?.Invoke();
    return changed;
}
```

**Pièges** :

- ne pas dépasser 4 capacités ;
- ne pas laisser de trou si un slot intermédiaire est vide (l'UI affiche les 4) ;
- appeler `AutoAssignAbilities` **après** `ClearDuplicatesForUnitSlot`, sinon les
  capacités peuvent référencer une unité retirée.

---

## 4. `IsValidSlot(...)` — VA `0x183CD3420`

**Signature** :

```csharp
public bool IsValidSlot(
    IntKey<UnitType> unit, int slotIndex, StaticGameData data,
    AccountService account, bool allowLockedUnits = false)
```

**Rôle** : cœur de la validation unitaire. Répond « cette unité peut-elle
occuper ce slot ? ».

**Algorithme prouvé** (appels) :

```text
flags   = data.GetUnitUnlockedFlags(unit)            // 0x183E2E320
entity  = data.GetEntityConfig(unit)                 // 0x183E72100
slotFlag = data.GlobalConfig.DeckConfiguration.Deck[slotIndex]

si !allowLockedUnits et !account.IsUnlocked(flags) : faux
si entity == null : faux
si !data.IsValidInBuildReleaseForSlot(slotFlag) : faux
si (entity.DeckSlotFlags & slotFlag) == 0 : faux
si unit est déjà dans un autre slot : faux
si unit n'est pas dans data.GetValidUnitsForSlot(slotIndex, ...) : faux
sinon vrai
```

Les deux dernières conditions sont matérialisées par `GetValidUnitsForSlot`
+ `TryGetUnitIndex`.

**Code propre** :

```csharp
public bool IsValidSlot(IntKey<UnitType> unit, int slotIndex,
    StaticGameData data, AccountService account, bool allowLocked=false)
{
    if (unit.Id == 0) return false;

    var layout = data.GlobalConfig.DeckConfiguration.Deck;
    if (slotIndex < 0 || slotIndex >= layout.Length) return false;

    var slotFlag = layout[slotIndex];
    var entity = data.GetEntityConfig(unit);
    if (entity == null) return false;

    if (!data.IsValidInBuildReleaseForSlot(slotFlag)) return false;
    if ((entity.DeckSlotFlags & slotFlag) == 0) return false;
    if (!allowLocked && !account.IsUnitUnlocked(entity.UnitType)) return false;
    if (TryGetUnitIndex(unit, out int existing) && existing != slotIndex) return false;

    return true;
}
```

---

## 5. `GetValidUnitsForSlot(int, StaticGameData, AccountService, bool)` — VA `0x183CD3AA0`

**Rôle** : énumérer les unités candidates pour un slot (utilisé par
`SelectDeckUnitVM.PopulateUnitGrid`).

**Contrat** (itérateur `_GetValidUnitsForSlot_d__73`) : pour chaque `UnitType`
de la table, retenir ceux pour lesquels `IsValidSlot(unit, slotIndex, data,
account, allowLocked)` est vrai.

```csharp
public IEnumerable<UnitType> GetValidUnitsForSlot(
    int slotIndex, StaticGameData data, AccountService account,
    bool allowUnlockedUnitsOnly = true)
{
    foreach (var unitType in data.UnitTable.Elements)
    {
        if (IsValidSlot(unitType.UnitType, slotIndex, data, account,
                        !allowUnlockedUnitsOnly))
            yield return unitType;
    }
}
```

**Piège** : c'est un itérateur (`yield return`) ; ne pas l'énumérer deux fois en
même temps si le deck change entre-temps.

---

## 6. `ValidateSlot(int, StaticGameData, AccountService)` — VA `0x183CD3BD0`

**Rôle** : valider l'unité **actuellement** dans le slot `i`.

```csharp
public bool ValidateSlot(int slotIndex, StaticGameData data, AccountService account)
    => IsValidSlot(_units[slotIndex], slotIndex, data, account);
```

**Prouvé** : `0x183CD3C7C` appelle `IsValidSlot(deck.Units[i], i, ...)`.

---

## 7. `GetValidAbilities(StaticGameData, AccountService)` — VA `0x183CD3D60`

**Rôle** : énumérer les groupes de capacités valides pour le deck (itérateur
`_GetValidAbilities_d__76`). Sert à l'écran de sélection de capacité.

```csharp
public IEnumerable<ActiveAbilityGroup> GetValidAbilities(
    StaticGameData data, AccountService account)
{
    foreach (var group in GetSelectableAbilities(data, account))
        yield return data.GetActiveAbilityGroup(group);
}
```

---

## 8. `GetSlotIndexByFlag(DeckSlotFlags, StaticGameData)` — VA `0x183CD2D90`

**Rôle** : trouver le premier slot dont le flag correspond exactement à
`deckSlotFlag` dans `GlobalConfig.DeckConfiguration`.

```csharp
public int GetSlotIndexByFlag(DeckSlotFlags flag, StaticGameData data)
{
    var layout = data.GlobalConfig.DeckConfiguration.Deck;
    for (int i = 0; i < layout.Length; i++)
        if (layout[i] == flag) return i;
    return -1;
}
```

**Prouvé** : la boucle compare `layout[i] == flag` et retourne `-1` par défaut
(`0x183CD2DEF: mov eax, 0xffffffff`).

---

## 9. `CompactDeck(StaticGameData)` — VA `0x183CD2E10`

**Rôle** : réorganiser les unités pour supprimer les trous créés par un retrait,
en respectant les flags et la build release.

**Algorithme prouvé** :

```text
pour chaque paire (source, destination) :
    entity = data.GetEntityConfig(unit)
    si l'unité n'est pas valide pour la destination, ou pas dans la build release :
        ResetUnitSlot(destination)
        UpdateUnitSlot(destination, unit)
```

Concrètement : les unités valides sont replacées vers la gauche, les slots
invalides vidés.

```csharp
public void CompactDeck(StaticGameData data)
{
    var layout = data.GlobalConfig.DeckConfiguration.Deck;

    for (int dst = 0; dst < DeckSize; dst++)
    {
        int src = dst;
        while (src < DeckSize && !IsUnitUsable(_units[src], dst, layout, data))
            src++;

        if (src >= DeckSize) { ResetUnitSlot(dst); continue; }

        if (src != dst)
        {
            var unit = _units[src];
            ResetUnitSlot(src);
            UpdateUnitSlot(dst, unit);
        }
    }
}

private bool IsUnitUsable(IntKey<UnitType> unit, int dst,
                          DeckSlotFlags[] layout, StaticGameData data)
{
    if (unit.Id == 0) return false;
    var entity = data.GetEntityConfig(unit);
    return entity != null
        && (entity.DeckSlotFlags & layout[dst]) != 0
        && data.IsValidInBuildReleaseForSlot(layout[dst]);
}
```

**Piège** : `CompactDeck` déplace les unités ; il faut ensuite
`AutoAssignAbilities` pour réaligner les capacités.

---

## 10. `TryEquipUnit(IntKey<UnitType>, StaticGameData)` — VA `0x183CD3290`

**Rôle** : équiper une unité dans le premier slot compatible, après compaction.

**Algorithme prouvé** :

```text
CompactDeck(data)
entity = data.GetEntityConfig(unit)
si TryGetUnitIndex(unit, out i) : (déjà présente) ...
pour slot de 0..7 :
    si IsValidSlot(unit, slot, data, account) et slot libre :
        UpdateUnitSlot(slot, unit) ; break
```

```csharp
public bool TryEquipUnit(IntKey<UnitType> unit, StaticGameData data,
                         AccountService account)
{
    CompactDeck(data);

    for (int slot = 0; slot < DeckSize; slot++)
    {
        if (_units[slot].Id == 0 && IsValidSlot(unit, slot, data, account))
        {
            UpdateUnitSlot(slot, unit);
            AutoAssignAbilities(data, account);
            return true;
        }
    }
    return false;
}
```

---

## 11. `DeckUtil`

| Méthode | VA | Comportement |
|---|---:|---|
| `IsFull(deck)` | `0x183DAA0A0` | vrai si les 8 slots sont non vides |
| `IsEmpty(deck)` | `0x183DAA290` | vrai si les 8 unités et les 4 capacités sont vides |
| `IsValid(deck, data, account)` | `0x183DAA480` | tous les slots valides **et** `GetNumActiveAbilities(...) > 0` |
| `ValidateAndFixDeck(deck, data, account)` | `0x183DAA520` | remplit/vide les slots invalides, puis `AutoAssignAbilities` |
| `TryGetUnitIndex(deck, unit, out i)` | `0x183DAA920` | index du slot contenant `unit`, sinon faux |
| `IsUnitAlreadyInDeck(deck, unit)` | `0x183DAAA00` | `TryGetUnitIndex` |
| `GetNumActiveAbilities(deck, data, equipping, replacing)` | `0x183DAAA20` | compte les capacités uniques fournies par les unités (avec substitution éventuelle) |
| `GetDeckDominantFaction(deck)` | `0x183DAB020` | faction majoritaire par `GroupBy(...).OrderByDescending(count).First()` |
| `PopulateDeckWithAvailableUnits(selector, data, account)` | `0x183DAB6B0` | remplit un deck vide avec les premières unités débloquées valides |
| `GenerateHashFromDeckUnits(units)` | `0x183DABB70` | hash stable des 8 ids (clé de comparaison) |

**`IsValid` (prouvé)** :

```csharp
public static bool IsValid(Deck deck, StaticGameData data, AccountService account)
{
    for (int i = 0; i < DeckSize; i++)
        if (!deck.ValidateSlot(i, data, account)) return false;

    return GetNumActiveAbilities(deck, data, null, null) > 0;
}
```

**`ValidateAndFixDeck` (prouvé)** : pour chaque slot invalide, il cherche une
unité valide via `GetValidUnitsForSlot` et `TryGetUnitIndex`, sinon vide le slot ;
puis il appelle `AutoAssignAbilities`.

**`GenerateHashFromDeckUnits`** : concatène les 8 ids (dans l'ordre) et en
calcule un hash ; sert à comparer deux decks sans comparer les objets.

---

## 12. Code propre : validation complète

```csharp
public static class DeckRules
{
    public static bool IsValid(Deck deck, StaticGameData data, AccountService account)
    {
        for (int i = 0; i < Deck.DeckSize; i++)
            if (!deck.ValidateSlot(i, data, account)) return false;
        return deck.ActiveAbilities.Any(a => a.Id != 0);
    }

    public static void Fix(Deck deck, StaticGameData data, AccountService account)
    {
        for (int i = 0; i < Deck.DeckSize; i++)
        {
            if (deck.ValidateSlot(i, data, account)) continue;

            var candidate = deck.GetValidUnitsForSlot(i, data, account).FirstOrDefault();
            if (candidate != null)
                deck.UpdateUnitSlot(i, candidate.UnitType);
            else
                deck.ResetUnitSlot(i);
        }
        deck.AutoAssignAbilities(data, account);
    }
}
```

---

## 13. Pièges

| Piège | Réalité |
|---|---|
| tester seulement `_deckSlotFlags` | il faut aussi unlock, build release, doublon |
| coder les flags en dur | `GlobalConfig.DeckConfiguration.Deck[i]` |
| oublier `AutoAssignAbilities` | capacités incohérentes après un changement |
| oublier `ClearDuplicatesForUnitSlot` | doublons impossibles |
| utiliser `GetValidUnitsForSlot` après mutation pendant l'énumération | invalidité de l'itérateur |
| considérer `IsFull` comme `IsValid` | un deck plein peut être invalide |

## 14. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183CD3420 0x183CD3AA0 0x183CD3BD0 0x183CD28B0
python -u il2cpp_disasm.py 0x183DAA480 0x183DAA520 0x183DAAA20
```

Voir aussi : [01](01_modele_deck.md) (mutations), [03](03_serialisation_et_hex.md)
(export), `../05_selection_et_validation.md` (vue d'ensemble).