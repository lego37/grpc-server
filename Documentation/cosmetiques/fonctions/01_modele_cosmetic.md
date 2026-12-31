# 01 — Modèle `Cosmetics` et `CosmeticDefinition`

**Rôle** : décrire le comportement de la classe `Cosmetics` (stockage en
mémoire), de `CosmeticDefinition` (accès aux métadonnées) et des tables.

---

## 1. `Cosmetics`

```csharp
public class Cosmetics
{
    private List<SavedCosmetic> _savedItems;         // +0x10
    private Action<CosmeticChangedEvent> _changed;   // +0x18

    public Action<CosmeticChangedEvent> Changed { get; set; }
    public List<SavedCosmetic> SavedItems { get; }

    public void EquipCosmeticAsset(IntKey<CosmeticSlot> slot, IntKey<CosmeticItem> itemKey);
    public bool TryGetEquippedCosmetic(IntKey<CosmeticSlot> slot, out IntKey<CosmeticItem> itemKey);
    public bool TryResetInvalidCosmeticsToDefault();
}
```

`SavedCosmetic` : `{ IntKey<CosmeticSlot> Slot; IntKey<CosmeticItem> Item; }`.

`CosmeticChangedEvent` : `{ Slot, PreviousItem, NewItem }`.

**Code propre** :

```csharp
public sealed class Cosmetics
{
    private readonly List<SavedCosmetic> _saved = new();
    public event Action<CosmeticChangedEvent> Changed;

    public IReadOnlyList<SavedCosmetic> SavedItems => _saved;

    public bool TryGetEquippedCosmetic(IntKey<CosmeticSlot> slot, out IntKey<CosmeticItem> item)
    {
        item = default;
        foreach (var s in _saved)
            if (s.Slot.Id == slot.Id) { item = s.Item; break; }
        return item.Id != 0;
    }

    public void EquipCosmeticAsset(IntKey<CosmeticSlot> slot, IntKey<CosmeticItem> itemKey)
    {
        TryGetEquippedCosmetic(slot, out var previous);

        int i = _saved.FindIndex(s => s.Slot.Id == slot.Id);
        if (i >= 0) _saved[i] = new SavedCosmetic(slot, itemKey);
        else _saved.Add(new SavedCosmetic(slot, itemKey));

        Changed?.Invoke(new CosmeticChangedEvent(slot, previous, itemKey));
    }
}
```

**Piège** : `EquipCosmeticAsset` avec `_id: 0` écrit une entrée à 0, il ne
supprime pas la ligne. Utiliser `slot.DefaultItem` pour revenir au défaut.

---

## 2. `CosmeticDefinition`

```csharp
public class CosmeticDefinition : ScriptableObject
{
    public Emotion emotion;                       // +0x10
    private LocalizedString _localizedName;       // +0x18
    private LocalizedString _localizedDesc;       // +0x20
    private RarityType ExplicitRarity;            // +0x28
    public IntKey<CosmeticSlotLabel> Label;       // +0x2C
    private string _devName;                      // +0x30
    public IntKey<FactionType> Faction;           // +0x38
    public ICosmeticItemMetadata[] Metadata;      // +0x40
    private CosmeticArmyColors _cachedArmyColors; // +0x48
    public float InGamePreviewFOVOffset;          // +0x50
    public IntKey<Entitlement> EntitlementKey;    // +0x54
}
```

### 2.1 Accès aux assets

| Méthode | Retour |
|---|---|
| `TryGetSpriteAssetReference(out AssetReferenceSprite)` | icône |
| `TryGetMaterialAssetReference(out AssetReferenceT<Material>)` | matériau |
| `TryGetAnimationAssetReference(out AssetReferenceT<AnimationClip>)` | animation |
| `TryGetVideoAssetReference(out CosmeticItemAssetReferenceVideo)` | vidéo |
| `TryGetEmoteAssetReference(out CosmeticEmoteAssetReference)` | emote |
| `TryGetAnnoucerAssetReference(out CosmeticAnnouncerAssetReference)` | annonceur |
| `TryGetPortraitEmotionMaterialAssetReference(Emotion, out AssetReferenceT<Material>)` | portrait par émotion |
| `ArmyColors` | `CosmeticArmyColors` |

Chacune parcourt `Metadata` et retourne le premier bloc du type correspondant :

```csharp
public bool TryGetMaterialAssetReference(out AssetReferenceT<Material> r)
{
    foreach (var m in Metadata)
        if (m is CosmeticItemMaterialAssetReference mat) { r = mat.AssetReferenceMaterial; return true; }
    r = null; return false;
}
```

**Code propre** :

```csharp
private T Find<T>() where T : class, ICosmeticItemMetadata
{
    foreach (var m in Metadata) if (m is T t) return t;
    return null;
}

public bool TryGetSpriteAssetReference(out AssetReferenceSprite r)
{
    r = Find<CosmeticItemAssetReferenceSprite>()?.AssetReferenceSprite;
    return r != null;
}
```

### 2.2 Localisation

`GenerateLocalizationKey()` produit une clé à partir de `_devName` (ex.
`IronSonsSkin` → `IronSonsSkin_Desc`). `EnsureName()` / `EnsureDescription()`
résolvent la `LocalizedString`.

**Piège** : renommer `_devName` casse les clés de localisation existantes.

### 2.3 Rareté

`ExplicitRarity` peut être fixée ; `IsRarityInferredFromEntitlement` la déduit
du `EntitlementKey`.

---

## 3. `CosmeticSlot.FilterItem`

```csharp
public bool FilterItem(CosmeticDefinition definition)
    => LabelFilter.Passes(definition.Label);
```

C'est le test utilisé par `SelectCosmeticVM.RefreshViewModel` et
`Cosmetics.TryResetInvalidCosmeticsToDefault`.

**Code propre** :

```csharp
public sealed class CosmeticSlot
{
    public IntKey<CosmeticSlotLabel> Label;
    public IntKey<CosmeticItem> DefaultItem;
    public CosmeticSlotLabelFilter LabelFilter;

    public bool FilterItem(CosmeticDefinition def)
        => LabelFilter == null || LabelFilter.Passes(def.Label);
}
```

---

## 4. Accès aux tables

```csharp
var slot  = StaticTables.GetElement<CosmeticSlot>(slotKey);
var item  = StaticTables.GetElement<CosmeticItem>(itemKey);
var def   = item.Definition;
var label = StaticTables.GetElement<CosmeticSlotLabel>(def.Label);
var items = StaticTables.GetTable<CosmeticItemTable>().Elements;
```

`StaticTables` est le registre global des tables chargées au boot.

---

## 5. Pièges

| Piège | Réalité |
|---|---|
| `CosmeticSlot` enum | table |
| `Metadata` simple | tableau `SerializeReference` |
| `Definition` dans l'item | GUID vers un asset |
| `ArmyColors` sur l'item | sur la définition |
| `_id: 0` = retrait | écrit 0 |
| nom dans l'asset | généré depuis `_devName` |

## 6. Voir aussi

- [02_persistance_loadout.md](02_persistance_loadout.md)
- `../03_modele_de_donnees.md`