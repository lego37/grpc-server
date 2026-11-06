# 03 — Modèle de données cosmétique

**Rôle** : décrire la représentation exacte des cosmétiques : labels, slots,
items, définitions, métadonnées, rareté, droits. C'est la base pour lire/écrire
un loadout, filtrer une catégorie ou charger un asset.

---

## 1. `CosmeticSlotLabel` — les catégories

`CosmeticSlotLabel` est un `IntegerElement` (table), **pas un enum**.

`CosmeticSlotLabelTable.asset` (12 entrées) :

| `_id` | `Name` |
|---:|---|
| 1 | `ArmyColor` |
| 2 | `ProfileAvatar` |
| 3 | `ProfileBanner` |
| 4 | `Spray` |
| 5 | `Emote` |
| 6 | `GameAnnouncer` |
| 7 | `CoreSkin` |
| 8 | `ExpansionSkin` |
| 9 | `WorkerSkin` |
| 10 | `FatalitySkin` |
| 11 | `Sticker` |
| 12 | `MenuAnnouncer` |

```csharp
public class CosmeticSlotLabel : IntegerElement<CosmeticSlotLabel, CosmeticSlotLabelTable>
{
    public string Name;
}
```

---

## 2. `CosmeticSlot` — les slots concrets

`CosmeticSlot` est aussi un `IntegerElement`.

```csharp
public class CosmeticSlot : IntegerElement<CosmeticSlot, CosmeticSlotTable>
{
    private CosmeticSlotLabelFilter _labelFilter;
    public IntKey<CosmeticSlotLabel> Label;       // +0x20
    public ICosmeticSlotMetadata[] Metadata;      // +0x28
    public IntKey<CosmeticItem> DefaultItem;      // +0x30
    public CosmeticSlotLabelFilter LabelFilter { get; }
    public bool FilterItem(CosmeticDefinition cosmeticDefinition);
}
```

`CosmeticSlotTable.asset` contient **17 slots** :

| Slot | Label | Item par défaut | Persisté |
|---:|---|---:|:---:|
| 1 | `CoreSkin` (7) | 1 | oui |
| 2 | `ExpansionSkin` (8) | 55 | oui |
| 3 | `WorkerSkin` (9) | 58 | oui |
| 4 | `FatalitySkin` (10) | 11 | oui |
| 5 | `ArmyColor` (1) | 38 | oui |
| 6 | `ProfileAvatar` (2) | 66 | oui |
| 7 | `ProfileBanner` (3) | 63 | oui |
| 8 | `Spray` (4) | 54 | oui |
| 9 | `Emote` (5) | 6 | oui |
| 10 | `Emote` (5) | 7 | oui |
| 11 | `Emote` (5) | 8 | oui |
| 12 | `Emote` (5) | 9 | oui |
| 13 | `GameAnnouncer` (6) | 76 | **non** |
| 14–16 | `Sticker` (11) | 0 | **non** |
| 17 | `MenuAnnouncer` (12) | 77 | **non** |

> **12 slots persistés** (ids 1–12) = exactement les 12 champs du proto
> `CosmeticLoadout`. Les slots 13–17 existent en donnée mais ne sont pas dans le
> loadout du joueur.

Les slots de skin (1, 2, 3) portent un `CosmeticSlotUnitKey` dans `Metadata`
pour indiquer l'unité concernée :

```csharp
public class CosmeticSlotUnitKey : ICosmeticSlotMetadata
{
    public IntKey<UnitType> Key;
}
```

---

## 3. `CosmeticItem` — les items

```csharp
public class CosmeticItem : IntegerElement<CosmeticItem, CosmeticItemTable>,
    IEntitlementEnforced
{
    [SerializeField] private CosmeticDefinition _definition;  // +0x18
    public CosmeticDefinition Definition { get; }
    public IntKey<Entitlement> GetEntitlement();  // explicite
}
```

`CosmeticItemTable.asset` contient **107 items** ; chaque entrée pointe un
`CosmeticDefinition` par GUID :

```yaml
- _id: 38
  _definition: {fileID: 11400000, guid: a3b92f27642cd6f4284e029c26b83d6f, type: 2}
```

Exemples réels :

| Item | Définition | Label | Dev name |
|---:|---|---|---|
| 1 | `Cosmetic_HQ_001` | `CoreSkin` | `HQ_001` |
| 2 | `Cosmetic_HQ_002` | `CoreSkin` | `HQ_002` |
| 6 | `Cosmetic_Emote_001` | `Emote` | `Emote_001` |
| 11 | `Cosmetic_Fatality_001` | `FatalitySkin` | `Fatality_001` |
| 38 | `Cosmetic_Army_001_Default` | `ArmyColor` | `ArmyColor_001_Default` |
| 54 | `Cosmetic_Spray_001` | `Spray` | `Spray_001` |
| 55 | `Cosmetic_ResBase_001` | `ExpansionSkin` | `ResBase_001` |
| 58 | `Cosmetic_Worker_001` | `WorkerSkin` | `Worker_001` |
| 63 | `Cosmetic_Banner_001` | `ProfileBanner` | `Banner_001` |
| 66 | `Cosmetic_Portrait_001` | `ProfileAvatar` | `Portrait_001` |
| 76 | `Cosmetic_Announcer_InGame_Default` | `GameAnnouncer` | `Announcer-InGame_Joe` |
| 77 | `Cosmetic_Announcer_Menu_Joe` | `MenuAnnouncer` | `Announcer-Menu_Joe` |

---

## 4. `CosmeticDefinition` — la fiche

```csharp
[CreateAssetMenu(fileName = "CosmeticDefinition", menuName = "Scriptable Objects/Cosmetic Definition")]
public class CosmeticDefinition : ScriptableObject
{
    public Emotion emotion;                            // +0x10
    private LocalizedString _localizedName;            // +0x18
    private LocalizedString _localizedDesc;            // +0x20
    private RarityType ExplicitRarity;                 // +0x28
    public IntKey<CosmeticSlotLabel> Label;            // +0x2C
    private string _devName;                           // +0x30
    public IntKey<FactionType> Faction;                // +0x38
    public ICosmeticItemMetadata[] Metadata;           // +0x40
    private CosmeticArmyColors _cachedArmyColors;      // +0x48
    public float InGamePreviewFOVOffset;               // +0x50
    public IntKey<Entitlement> EntitlementKey;         // +0x54

    public CosmeticArmyColors ArmyColors { get; }
    public LocalizedString Name { get; }
    public LocalizedString Description { get; }
    public RarityType ExplicitRarity { get; }
    public bool IsRarityInferredFromEntitlement { get; }
    public string GetDevName();
    public bool TryGetSpriteAssetReference(out AssetReferenceSprite r);
    public bool TryGetMaterialAssetReference(out AssetReferenceT<Material> r);
    public bool TryGetAnimationAssetReference(out AssetReferenceT<AnimationClip> r);
    public bool TryGetVideoAssetReference(out CosmeticItemAssetReferenceVideo r);
    public bool TryGetEmoteAssetReference(out CosmeticEmoteAssetReference r);
    public bool TryGetAnnoucerAssetReference(out CosmeticAnnouncerAssetReference r);
    public bool TryGetPortraitEmotionMaterialAssetReference(Emotion e, out AssetReferenceT<Material> r);
}
```

### 4.1 Localisation

Le nom et la description sont **générés depuis `_devName`** :
`GenerateLocalizationKey()` construit une clé (ex. `IronSonsSkin_Desc`), et
`EnsureName()` / `EnsureDescription()` la résolvent. `GetLocalizedDevName()`
existe pour les outils.

### 4.2 Rareté

`ExplicitRarity` peut être fixée ; sinon `IsRarityInferredFromEntitlement` la
déduit du `EntitlementKey`.

### 4.3 Métadonnées

Chaque définition porte un tableau de `ICosmeticItemMetadata`, sérialisé en
`SerializeReference` (voir [00](00_sources_et_preuves.md) §2.2).

| Type | Usage |
|---|---|
| `CosmeticItemAssetReferenceSprite` | icône de carte / portrait 2D |
| `CosmeticItemMaterialAssetReference` | portrait/bannière/spray (matériau) |
| `CosmeticItemAssetReferenceAnimation` | animation d'aperçu |
| `CosmeticItemAssetReferenceVideo` | vidéo d'aperçu |
| `CosmeticItemArmyColorsReference` | palette d'armée |
| `CosmeticItemEventCollectionKey` | événements VFX/sous-mesh d'unité |
| `CosmeticItemPortraitEmotions` | matériaux par émotion |
| `CosmeticEmoteAssetReference` | texte, animation, VFX d'emote |
| `CosmeticAnnouncerAssetReference` | audio annonceur |
| `CosmeticItemAssetReference` | asset générique (spray) |

### 4.4 Exemple réel : `Cosmetic_Portrait_001`

```yaml
Label: {_id: 2}
_devName: Portrait_001
Faction: {_id: 1}
EntitlementKey: {_id: 0}
Metadata:
- rid: 1348067446969860152     # CosmeticItemAssetReferenceSprite
- rid: 5444351756474777608     # CosmeticItemAssetReferenceAnimation
- rid: 4443058472473067541     # CosmeticItemPortraitEmotions
references:
  RefIds:
  - rid: 1348067446969860152
    type: {class: CosmeticItemAssetReferenceSprite, ns: Uncapped, asm: RGame}
    data:
      AssetReferenceSprite:
        m_AssetGUID: aaf951e89e150d44397a2212af701309
        m_SubObjectName: Portrait_GenericMale04_Default
  - rid: 4443058472473067541
    type: {class: CosmeticItemPortraitEmotions, ns: Uncapped, asm: RGame}
    data:
      PortraitEmotions:
      - Emotion: 0
        AssetReferenceMaterial: {m_AssetGUID: 4b4543ca...}
      - Emotion: 1
        AssetReferenceMaterial: {m_AssetGUID: 75af4e2b...}
```

### 4.5 Exemple réel : `Cosmetic_Army_001_Default`

```yaml
Label: {_id: 1}                 # ArmyColor
Metadata:
- CosmeticItemArmyColorsReference -> ArmyColors guid 2df00d4467d529a44ad59af455df1e03
- CosmeticItemAssetReferenceSprite -> sprite dc0bd8c0...
```

### 4.6 Exemple réel : `Cosmetic_Emote_001`

```yaml
Label: {_id: 5}                 # Emote
Metadata:
- CosmeticEmoteAssetReference
    Emotion: 1
    Text: (LocalizedString, table GUID:04a299df...)
    LifeTime: 3
    IsTypeWriter: 0
    TextEffects: [SlamIn]
    Animation: df185310a53a0ac4e961e45dc4a2f9ce
    Vfx: (vide)
```

---

## 5. `CosmeticSlot.FilterItem`

**Rôle** : décider si un `CosmeticDefinition` appartient au slot.

`CosmeticSlot.LabelFilter` est un `GenericLabelFilter<CosmeticSlotLabel>` ;
`FilterItem(definition)` teste `definition.Label` contre le filtre du slot.

```csharp
public bool FilterItem(CosmeticDefinition definition)
    => LabelFilter.Passes(definition.Label);
```

> C'est ce filtre qui remplit la grille de `SelectCosmeticVM`, pas une
> comparaison d'id de slot.

---

## 6. Couleurs d'armée

`CosmeticArmyColors` :

```csharp
public class CosmeticArmyColors : ScriptableObject
{
    public Color UIColor;                 // +0x18
    public ShaderParam[] ShaderParams;    // +0x28
}
```

`AllArmyColors` (`UIPerspectiveArmyColors.asset`) :

```csharp
public class AllArmyColors : ScriptableObject
{
    public PerspectiveArmyColors SelfPerspectiveColors;
    public PerspectiveArmyColors[] AllyPerspectiveColors;
    public EnemyAlliancePerspectiveColors[] EnemyPerspectiveColors;
    public Color TechProgressColorAllPerspective;
    public PerspectiveArmyColors GetPerspectiveArmyColors(...);
}
```

`PerspectiveArmyColors` : `MinimapColors`, `HealthbarColor`, `PlayerNameColor`.

Voir [07](07_couleurs_d_armee.md).

---

## 7. Modèle propre (reconstruction)

```csharp
[Serializable]
public struct SavedCosmetic
{
    public int Slot;
    public int Item;
}

public sealed class CosmeticLoadoutState
{
    private readonly List<SavedCosmetic> _saved = new();
    public event Action<CosmeticSlot, int, int> Changed; // slot, previous, new

    public bool TryGet(int slot, out int item)
    {
        foreach (var s in _saved)
            if (s.Slot == slot) { item = s.Item; return item != 0; }
        item = 0; return false;
    }

    public void Equip(int slot, int item)
    {
        int previous = TryGet(slot, out var p) ? p : 0;
        _saved.RemoveAll(s => s.Slot == slot);
        if (item != 0) _saved.Add(new SavedCosmetic { Slot = slot, Item = item });
        Changed?.Invoke(slot, previous, item);
    }
}
```

---

## 8. Pièges

| Piège | Réalité |
|---|---|
| `CosmeticSlot` est un enum | c'est une table (`IntKey<CosmeticSlot>`) |
| 12 labels = 12 slots | 17 slots, 12 persistés |
| `CosmeticItem` contient le visuel | le visuel est dans `CosmeticDefinition` |
| `_id: 0` est un item | absence |
| le nom est dans l'asset | il est généré depuis `_devName` + localisation |
| `Label` d'une définition = slot | c'est un `CosmeticSlotLabel` (catégorie) |
| `Metadata` est un champ simple | c'est un tableau `SerializeReference` |
| `CosmeticSlotUnitKey` est sur l'item | il est sur le **slot** |

## 9. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets'
Get-Content 'CosmeticSlotLabelTable.asset' | Select-String '_id|Name'
Get-Content 'CosmeticSlotTable.asset' | Select-String '_id|Label|DefaultItem'
Get-Content 'RGame\ScriptableObject\CosmeticDefinitions\Portrait\Cosmetic_Portrait_001.asset'
```

Voir aussi : [04](04_persistance_et_compte.md), [05](05_ui_selection_cosmetic.md),
`fonctions/01_modele_cosmetic.md`.