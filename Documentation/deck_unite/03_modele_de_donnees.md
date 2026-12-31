# 03 — Modèle de données du deck

**Rôle** : décrire la représentation exacte d'un deck (8 unités + 4 capacités), les types d'unité, les flags de slot et les configurations globales. C'est la base pour lire/écrire un deck, valider un slot ou sérialiser une sauvegarde.

---

## 1. `Deck`

Classe `Uncapped.Deck`, sérialisée par `JsonUtility` (pas un `ScriptableObject`).

| Offset | Champ | Type | Nom JSON | Rôle |
|---:|---|---|---|---|
| `0x10` | `_name` | `string` | `_name` | nom libre |
| `0x18` | `_cachedSelectableAbilities` | `SortedSet<IntKey<ActiveAbilityGroup>>` | — | cache |
| `0x20` | `_cacheDirty` | `bool` | — | cache |
| `0x28` | `Changed` | `Action` | — | notifie les changements |
| `0x30` | `_units` | `IntKey<UnitType>[8]` | `_units` | 8 unités |
| `0x38` | `_activeAbilities` | `IntKey<ActiveAbilityGroup>[4]` | `_activeAbilities` | 4 capacités |
| `0x40` | `_deckStringBuilder` | `StringBuilder` | — | cache hex |

Constantes :

```csharp
DeckConfiguration.DeckSize          = 8
DeckConfiguration.ActiveAbilitiesSize = 4
```

Accès indexé :

```csharp
public uint Item[int slotIndex] { get; set; }   // 0..7
public uint DeckSlot0 .. DeckSlot7;
public uint AbilitySlot1 .. AbilitySlot4;
public IntKey<UnitType>[] Units { get; }
public IntKey<ActiveAbilityGroup>[] ActiveAbilities { get; }
public bool IsEmpty { get; }
public string Name { get; set; }
```

### 1.1 Méthodes

| Méthode | Rôle |
|---|---|
| `CopyFromDeck(Deck)` | copie profonde des 8+4 slots et du nom |
| `UpdateUnitSlot(int, IntKey<UnitType>)` | écrit un slot d'unité |
| `UpdateAbilitySlot(int, IntKey<ActiveAbilityGroup>)` | écrit un slot de capacité |
| `SwapAbilities(int, int)` | échange deux capacités |
| `ClearDuplicatesForUnitSlot(int)` / `ClearDuplicatesForAbilitySlot(int)` | retire les doublons |
| `AutoAssignAbilities(StaticGameData, AccountService)` | choisit les 4 capacités |
| `TryEquipUnit(IntKey<UnitType>, StaticGameData)` | équipe si valide |
| `ValidateSlot(int, StaticGameData, AccountService)` | slot valide ? |
| `GetValidUnitsForSlot(int, StaticGameData, AccountService, bool allowUnlocked = true)` | unités candidates |
| `GetValidAbilities(...)` | capacités candidates |
| `IsUnitDuplicatedInDeck(IntKey<UnitType>)` | doublon ? |
| `ToProtoBuildtime(Cosmetics)` / `ToProtoRuntime(...)` / `ToProtoShared()` | export protobuf |
| `FromProto(CommonPb.Deck)` / `CreateFromSimDeck(SimDeck)` | import |
| `ToHexString()` / `LoadFromHexString(string, bool isDebug)` | partage de deck |
| `GetDebugDisplayName(int, DeckConfiguration)` | nom lisible |

### 1.2 JSON réel

Extrait du fichier `gameconfig-localuser.toml` (joueur réel) :

```json
{
  "SelectedDeck": {
    "_name": "SelectedDeck",
    "_units": [
      {"_id": 75}, {"_id": 25}, {"_id": 20}, {"_id": 73},
      {"_id": 37}, {"_id": 12}, {"_id": 8},  {"_id": 11}
    ],
    "_activeAbilities": [
      {"_id": 9}, {"_id": 1}, {"_id": 0}, {"_id": 0}
    ]
  },
  "Decks": [
    {
      "_name": "",
      "_units": [{"_id":75},{"_id":74},{"_id":76},{"_id":73},
                 {"_id":77},{"_id":12},{"_id":80},{"_id":11}],
      "_activeAbilities": [{"_id":0},{"_id":0},{"_id":0},{"_id":0}]
    }
  ]
}
```

**Conséquences** :

- `_id: 0` est une **absence** de capacité (ou d'unité), pas un élément valide ;
- l'ordre des `_units` correspond aux slots `0..7` ;
- l'ordre des `_activeAbilities` correspond aux slots `1..4` ;
- le JSON est stocké **en chaîne échappée** dans le TOML.

### 1.3 Protobuf (`CommonPb.Deck`)

```csharp
public const int UnitsFieldNumber = 1;
public const int ActiveAbilityGroupsFieldNumber = 2;
public const int EntitlementsFieldNumber = 3;

RepeatedField<uint> units_;
RepeatedField<uint> activeAbilityGroups_;
RepeatedField<Entitlement> entitlements_;
```

C'est le format réseau (`SaveDeckRequest`, `SaveDecksRequest`), distinct du JSON local.

---

## 2. `DeckConfiguration` et `DeckSlotFlags`

### 2.1 `DeckConfiguration`

```csharp
public class DeckConfiguration
{
    public const int DeckSize = 8;
    public const int ActiveAbilitiesSize = 4;

    [SerializeField] private DeckSlotFlags[] _deck;   // 8 entrées
    public DeckSlotFlags[] Deck { get; }

    public void FromProto(DeckConfig deckConfig);
    public DeckConfig ToProto();
}
```

L'asset vit dans `GlobalConfigDefinition._deckConfiguration` :

```csharp
public class GlobalConfigDefinition : ScriptableObject
{
    private DeckConfiguration _deckConfiguration;      // +0x18
    public DeckConfiguration DeckConfiguration { get; }
}
```

`GlobalConfig.DeckConfiguration.Deck[i]` donne le flag accepté par le slot `i`. **C'est la source de vérité du layout du deck** : ne pas le coder en dur dans une reconstruction.

### 2.2 Layout réel des 8 slots (prouvé)

`GlobalConfigDefinition.asset` sérialise `_deck` comme un tableau de 8 entiers
32 bits (`DeckSlotFlags`), en hexadécimal little-endian. Valeur **identique dans
l'export 2022 et l'export 2026** :

```text
_deck: 01000000 01000000 04000000 10000000 08000000 20000000 80000000 00010000
```

Décodage (little-endian) :

| Slot | Hex | Valeur | `DeckSlotFlags` |
|---:|---|---:|---|
| 0 | `01000000` | `1` | `DeckSlotCore` |
| 1 | `01000000` | `1` | `DeckSlotCore` |
| 2 | `04000000` | `4` | `DeckSlotFoundry` |
| 3 | `10000000` | `16` | `DeckSlotStarforge` |
| 4 | `08000000` | `8` | `DeckSlotAdvancedFoundry` |
| 5 | `20000000` | `32` | `DeckSlotAdvancedStarforge` |
| 6 | `80000000` | `128` | `DeckSlotWildAnyFoundry` |
| 7 | `00010000` | `256` | `DeckSlotWildAnyStarforge` |

Donc le deck retail est : **2 Core, 1 Foundry, 1 Starforge, 1 AdvancedFoundry,
1 AdvancedStarforge, 2 wildcards** (`WildAnyFoundry`, `WildAnyStarforge`). Une
unité `Gunbot` (`_deckSlotFlags = 1`) ne peut aller que dans les slots 0 ou 1.

> Le nom des slots affiché à l'écran (`Core`, `Foundry`, `Starforge`…) vient de
> `UnitSlotClientConfigDefinition._slots`, indexé par flag ; il est cohérent avec
> ce layout.

### 2.3 `DeckSlotFlags`

`Sim.DeckSlotFlags`, `[Flags]` :

| Valeur | Nom | Sens |
|---:|---|---|
| `0` | `DeckSlotNone` | aucun |
| `1` | `DeckSlotCore` | unité de base (core) |
| `2` | `DeckSlotAdvancedCore` | core avancé |
| `4` | `DeckSlotFoundry` | foundry |
| `8` | `DeckSlotAdvancedFoundry` | foundry avancé |
| `16` | `DeckSlotStarforge` | starforge |
| `32` | `DeckSlotAdvancedStarforge` | starforge avancé |
| `64` | `DeckSlotWild` | wildcard |
| `128` | `DeckSlotWildAnyFoundry` | wildcard foundry |
| `256` | `DeckSlotWildAnyStarforge` | wildcard starforge |

Une unité est valide dans un slot si `(unitDefinition._deckSlotFlags & slotFlag) != 0`, avec les règles supplémentaires de `Deck.IsValidSlot` (doublons, unlocks, build release).

### 2.4 `UnitSlotClientConfigDefinition`

```csharp
internal class SlotVisuals {
    public DeckSlotFlags Slot;
    public LocalizedString Name;
    public Sprite Sprite;
}
private List<SlotVisuals> _slots;
public SlotVisuals GetSlotVisuals(DeckSlotFlags deckSlot);
```

C'est la source du **nom et de l'icône** d'un slot vide. Le mapping flag → visuel est un asset (`ClientGlobalConfigDefinition.UnitSlotClientConfig`).

---

## 3. `UnitType` et `UnitDefinition`

### 3.1 `UnitType`

```csharp
public class UnitType : IntegerElement<UnitType, UnitTable>, IEntitlementEnforced
{
    [SerializeField] private string _name;                       // +0x18
    [SerializeField] private UnitDefinition _unitDefinition;     // +0x20

    public string Name { get; }
    public UnitDefinition UnitDefinition { get; }
    public IntKey<Entitlement> GetEntitlement();                 // explicite
}
```

`StaticTables.GetElement<UnitType>(key)` retourne l'élément ; `.UnitDefinition` donne l'asset.

### 3.2 `UnitDefinition`

Champs utiles au deck et à l'aperçu 3D :

| Offset | Champ | Type | Rôle |
|---:|---|---|---|
| `0x18` | `UnitRadius` | `float` | rayon |
| `0x1C` | `UnitType` | `IntKey<UnitType>` | id |
| `0x20` | `DisplayOrder` | `int` | tri |
| `0x48` | `_deckSlotFlags` | `DeckSlotFlags` | slots acceptés |
| `0x4C` | `_createUnitAbilityVisualAsset` | `IntKey<AbilityPresentationElement>` | visuel d'ability |
| `0x50` | `_unitPreview` | `IntKey<UnitPreviewElement>` | sprite de preview |
| `0x54` | `_factoryArmyColors` | `IntKey<CosmeticItem>` | couleurs par défaut |
| `0x58` | `_faction` | `IntKey<FactionType>` | faction |
| `0x5C` | `PreviewFOVOffset` | `float` | offset FOV aperçu |
| `0x60` | `_previewGenerationCameraRotation` | `Quaternion` | rotation de génération |
| `0x70` | `_previewPoseClip` | `AnimationClip` | pose d'aperçu |
| `0x78` | `PrefabAsset` | `AssetReference` | **prefab 3D de l'unité** |
| `0x80` | `InGamePreviewFOVOffset` | `float` | FOV en jeu |
| `0x84` | `Render3DUIPosition` | `Vector3` | position dans le slot 3D UI |
| `0x90` | `Render3DUIEulerAnglesOffset` | `Vector3` | rotation dans le slot |
| `0x9C` | `Render3DUIScale` | `float` | échelle |
| `0xA0` | `Selectable` | `bool` | sélectionnable |
| `0xA1` | `Targetable` | `bool` | ciblable |
| `0xA4` | `SupplyCost` | `float` | supply |
| `0x140` | `EntitlementKey` | `IntKey<Entitlement>` | droit |
| `0xD8` | `_abilities` | `IntKey<Ability>[]` | abilities |

### 3.3 Exemple concret : Gunbot

`UnitDefinition_Gunbot.asset` :

```yaml
UnitType: {_id: 1}
DisplayOrder: 10
_deckSlotFlags: 1                 # DeckSlotCore
_createUnitAbilityVisualAsset: {_id: 18}
_unitPreview: {_id: 0}
_factoryArmyColors: {_id: 25}
_faction: {_id: 6}
PreviewFOVOffset: -0.7
InGamePreviewFOVOffset: -0.74
Render3DUIPosition: {x: -0.14, y: -0.61, z: 0}
Render3DUIEulerAnglesOffset: {x: 0, y: 0, z: 0}
Render3DUIScale: 82
PrefabAsset: {m_AssetGUID: 4f5624a4407d02a48a3add7c1a3075d8}
```

Ce prefab est chargé par `AssetMemoryExtension.LoadUnitAsset` (voir [10](10_chargement_unites_3d.md)).

---

## 4. `EntityConfig` vs `UnitDefinition`

Ne pas les confondre :

| | `UnitDefinition` | `EntityConfig` |
|---|---|---|
| Nature | asset `ScriptableObject` | config simulation (runtime) |
| Sert à | visuel, deck flags, prefab, aperçu | stats, abilities, placement, HQ |
| Accès | `unitType.UnitDefinition` | `StaticGameData.GetEntityConfig(unitType)` |
| Rôle dans le deck | validation + 3D | statistiques affichées, capacités |

Le deck utilise **les deux** : `UnitDefinition` pour la validité et le rendu, `EntityConfig` pour les stats et les capacités.

---

## 5. `DeckUtil`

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
    public static int GetNumActiveAbilities(Deck deck, StaticGameData data, EntityConfig equipping, EntityConfig replacing);
    public static IntKey<FactionType> GetDeckDominantFaction(Deck deck);
    public static string GenerateHashFromDeckUnits(IntKey<UnitType>[] units);
}
```

`IsValid` combine : 8 slots remplis, flags respectés, pas de doublon, unités débloquées, 4 capacités valides.

---

## 6. Recette : modèle minimal

```csharp
[Serializable]
public sealed class DeckData
{
    public string _name = "";
    public UnitRef[] _units = new UnitRef[8];
    public AbilityRef[] _activeAbilities = new AbilityRef[4];
}

[Serializable]
public struct UnitRef { public uint _id; }
[Serializable]
public struct AbilityRef { public uint _id; }

[Serializable]
public sealed class DeckStorageData
{
    public DeckData SelectedDeck;
    public List<DeckData> Decks = new();
}
```

Sérialisation identique au retail :

```csharp
string json = JsonUtility.ToJson(storage, prettyPrint: false);
var back = JsonUtility.FromJson<DeckStorageData>(json);
```

Validation d'un slot :

```csharp
bool IsValid(int slot, UnitDefinition unit, DeckSlotFlags slotFlag, Deck deck)
{
    if (unit == null) return false;
    if ((unit._deckSlotFlags & slotFlag) == 0) return false;
    if (deck.Units.Any(u => u._id == unit.UnitType._id)) return false;
    return true;
}
```

> Le retail ajoute les unlocks (`AccountService`) et les règles de build release ; voir [05](05_selection_et_validation.md).

---

## 7. Pièges

| Piège | Réalité |
|---|---|
| `_id: 0` est une unité | c'est une absence |
| le deck a une taille variable | toujours 8 + 4 |
| `DeckConfiguration` est dans le code | il est dans `GlobalConfigDefinition._deckConfiguration` |
| `UnitType` contient le prefab | le prefab est dans `UnitDefinition.PrefabAsset` |
| `EntityConfig` suffit pour le 3D | il ne contient pas le visuel |
| le JSON local est le format réseau | le réseau utilise `CommonPb.Deck` |
| `IDeckStorage` est utilisable | c'est un stub vide |

---

## 8. Voir aussi

- Persistance : [04_persistance_et_comptes.md](04_persistance_et_comptes.md)
- Validation : [05_selection_et_validation.md](05_selection_et_validation.md)
- Chargement 3D : [10_chargement_unites_3d.md](10_chargement_unites_3d.md)
- Données générales : [`../HDRP/04_unites_et_donnees.md`](../HDRP/04_unites_et_donnees.md)