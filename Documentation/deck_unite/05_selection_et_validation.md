# 05 — Sélection et validation des unités

**Rôle** : expliquer quelles unités sont valides dans quels slots, comment le jeu filtre les candidats, choisit les capacités et valide un deck avant une partie.

---

## 1. Les trois sources de vérité

| Source | Ce qu'elle donne | Où |
|---|---|---|
| `GlobalConfig.DeckConfiguration.Deck[8]` | flag attendu par chaque slot | `GlobalConfigDefinition._deckConfiguration` |
| `UnitDefinition._deckSlotFlags` | flags acceptés par l'unité | asset `UnitDefinition_*` |
| `AccountService` / `IEntitlementEnforced` | unité débloquée ? | `UnitDefinition.EntitlementKey` |

Un slot est valide si les **trois** concordent, plus les règles de doublon et de build release.

---

## 2. `DeckSlotFlags`

Voir [03](03_modele_de_donnees.md) §2.3 pour les valeurs (et §2.2 pour le layout réel des 8 slots). Rappel :

```text
Core=1  AdvancedCore=2  Foundry=4  AdvancedFoundry=8
Starforge=16  AdvancedStarforge=32  Wild=64
WildAnyFoundry=128  WildAnyStarforge=256
```

Unité **Gunbot** : `_deckSlotFlags = 1` → uniquement `DeckSlotCore`.

---

## 3. API de `Deck`

### 3.1 `GetValidUnitsForSlot`

```csharp
public IEnumerable<UnitType> GetValidUnitsForSlot(
    int slotIndex,
    StaticGameData staticGameData,
    AccountService accountService,
    bool allowUnlockedUnitsOnly = true)
```

Algorithme (prouvé par la structure IL + les champs) :

```text
flag = GlobalConfig.DeckConfiguration.Deck[slotIndex]
pour chaque unitType de UnitTable :
    unit = unitType.UnitDefinition
    si (unit._deckSlotFlags & flag) == 0 : continuer
    si IsUnitDuplicatedInDeck(unitType) : continuer
    si allowUnlockedUnitsOnly && !accountService.IsUnlocked(unit.EntitlementKey) : continuer
    si !IsValidInBuildReleaseForSlot(unit._deckSlotFlags) : continuer
    yield unitType
```

`IsValidInBuildReleaseForSlot(DeckSlotFlags)` est fourni par `StaticGameData`/`BuildRelease` (selon la release courante).

### 3.2 `ValidateSlot`

```csharp
public bool ValidateSlot(int slotIndex, StaticGameData data, AccountService account)
```

Vérifie que l'unité **actuellement** dans le slot est encore valide (flags, unlock, build release). Utilisé par `UnitDeckSlotVM.IsUnitValidForSlot` et `ValidateDeckVM`.

### 3.3 `IsValidSlot` (privé)

```csharp
private bool IsValidSlot(IntKey<UnitType> unit, int slotIndex,
                         StaticGameData data, AccountService account,
                         bool allowLockedUnits = false)
```

Cœur de la validation unitaire. `allowLockedUnits` sert aux modes debug/IA.

### 3.4 `AutoAssignAbilities`

```csharp
public bool AutoAssignAbilities(StaticGameData data, AccountService account)
```

Remplit les 4 slots de capacités à partir des unités du deck, via `GetSelectableAbilities` (cache `SortedSet<IntKey<ActiveAbilityGroup>>`, invalidé par `InvalidateSelectableAbilityCache`). Retourne `true` si le deck a changé.

### 3.5 `ClearDuplicatesForUnitSlot` / `ClearDuplicatesForAbilitySlot`

Avant d'équiper, le jeu retire les doublons des autres slots. C'est ce qui permet le **swap** implicite : équiper une unité déjà présente la déplace.

### 3.6 `ResetUnusedAbilities`

Après un changement d'unités, les capacités qui ne sont plus fournies par aucune unité sont retirées, puis `AutoAssignAbilities` complète.

---

## 4. `DeckUtil`

```csharp
public static class DeckUtil
{
    public static bool IsEmpty(Deck deck);
    public static bool IsFull(Deck deck);
    public static bool IsValid(Deck deck, StaticGameData data, AccountService account);
    public static bool ValidateAndFixDeck(Deck deck, StaticGameData data, AccountService account);
    public static void PopulateDeckWithAvailableUnits(IDeckSelector selector, StaticGameData data, AccountService account);
    public static bool IsUnitAlreadyInDeck(Deck deck, IntKey<UnitType> unit);
    public static bool TryGetUnitIndex(Deck deck, IntKey<UnitType> unit, out int index);
    public static int GetNumActiveAbilities(Deck deck, StaticGameData data,
                                            EntityConfig equipping, EntityConfig replacing);
    public static IntKey<FactionType> GetDeckDominantFaction(Deck deck);
    public static string GenerateHashFromDeckUnits(IntKey<UnitType>[] units);
}
```

| Méthode | Usage |
|---|---|
| `IsValid` | bouton « jouer » actif ? |
| `ValidateAndFixDeck` | répare un deck importé/sauvegardé |
| `PopulateDeckWithAvailableUnits` | remplit un deck vide (premade/IA) |
| `IsUnitAlreadyInDeck` | doublon |
| `GetNumActiveAbilities` | preview d'abilities avant équipement |
| `GenerateHashFromDeckUnits` | clé de comparaison/debug |

---

## 5. `ValidateDeckVM` et `ValidateSelectedDeckVM`

`ValidateDeckVM` (script `-1826870752`) porte `IsDeckValid` et alimente `1vAIButton` :

```text
ValidateDeckVM.IsDeckValid ─────────────┐
                                        ├─ BindableBoolLogicOperator → 1vAIButton.interactable
GameActivityVM.IsInQueueOrActiveGameOrParty ─┘
```

`ValidateSelectedDeckVM` (`Create()`) valide le deck sélectionné pour un mode donné (**limite** : le mode n'est pas porté par le VM ; 1v1/2v2 selon l'appelant).

Voir aussi [`../ui_menus/14_ecrans_deck_shop_battlepass.md`](../ui_menus/14_ecrans_deck_shop_battlepass.md) §3.5.

---

## 6. Sélection d'unité dans l'écran dédié

`SelectDeckUnitVM` utilise `Deck.GetValidUnitsForSlot(slotIndex, ...)` pour remplir les colonnes :

```text
PopulateUnitGrid()
  ├─ ClearGrid()
  ├─ F = GlobalConfig.DeckConfiguration.Deck[slotIndex]
  │    128 (WildAnyFoundry)  → AddSlot(Foundry=4, 128) + AddSlot(AdvancedFoundry=8, 128)
  │    256 (WildAnyStarforge)→ AddSlot(Starforge=16, 256) + AddSlot(AdvancedStarforge=32, 256)
  │    sinon                 → AddSlot(F, parent=0)   // une seule colonne
  ├─ LayoutRebuilder.ForceRebuildLayoutImmediate(...)
  └─ pour chaque unité valide : carte SelectDeckUnitItemVM
```

`AddSlot(DeckSlotFlags slotType, DeckSlotFlags parentSlotType)` crée un `SelectDeckUnitSlotGridVM` avec `SlotType` et `ParentSlotType`. Le nombre de colonnes dépend donc du flag du slot (1 pour un slot normal, 2 pour un wildcard). Voir [07](07_ui_selection_unite.md).

---

## 7. Recette : validation

```csharp
public static bool IsSlotValid(int index, Deck deck, UnitDefinition unit,
                               DeckSlotFlags[] layout, bool unitUnlocked)
{
    if (unit == null) return false;

    var flag = layout[index];
    if ((unit._deckSlotFlags & flag) == 0) return false;

    if (deck.Units.Any(u => u._id == unit.UnitType._id)) return false;

    if (!unitUnlocked) return false;

    return true;
}

public static IEnumerable<UnitDefinition> Candidates(int index, Deck deck,
    IEnumerable<UnitDefinition> all, DeckSlotFlags[] layout, Func<UnitDefinition,bool> unlocked)
{
    foreach (var u in all)
        if (IsSlotValid(index, deck, u, layout, unlocked(u))) yield return u;
}
```

### 7.1 Réparer un deck

```csharp
public static void ValidateAndFix(Deck deck, UnitDefinition[] all,
                                  DeckSlotFlags[] layout, Func<UnitDefinition,bool> unlocked)
{
    for (int i = 0; i < 8; i++)
    {
        var unit = all.FirstOrDefault(u => u.UnitType._id == deck.Units[i]._id);
        if (!IsSlotValid(i, deck, unit, layout, unit != null && unlocked(unit)))
            deck.UpdateUnitSlot(i, default);
    }
    deck.AutoAssignAbilities(...);
}
```

---

## 8. Pièges

| Piège | Réalité |
|---|---|
| tester seulement `_deckSlotFlags` | il faut aussi unlock + build release + doublon |
| coder les 8 flags en dur | ils viennent de `GlobalConfig.DeckConfiguration` |
| croire qu'une unité peut aller dans plusieurs slots | seulement si son flag contient plusieurs bits (wildcards) |
| oublier `ClearDuplicatesForUnitSlot` | doublons impossibles |
| oublier `AutoAssignAbilities` après un changement | capacités incohérentes |
| utiliser `ValidateDeckVM` pour un deck vide | il attend 8 unités + 4 capacités |
| confondre `IsValid` et `ValidateSlot` | global vs unitaire |

---

## 9. Voir aussi

- Modèle : [03_modele_de_donnees.md](03_modele_de_donnees.md)
- Écran de sélection : [07_ui_selection_unite.md](07_ui_selection_unite.md)
- Bindy du bouton : [`../ui_menus/14_ecrans_deck_shop_battlepass.md`](../ui_menus/14_ecrans_deck_shop_battlepass.md) §3.5