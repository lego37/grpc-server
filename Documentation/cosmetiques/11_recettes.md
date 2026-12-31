# 11 — Recettes de reproduction

**Rôle** : recettes complètes, copiables, pour refaire les briques cosmétiques.
Chaque recette indique prérequis, code et vérification.

Les recettes sont des **reconstructions** : elles respectent les contrats
prouvés (12 slots, proto, tables, RT) sans être le code retail.

---

## Recette 1 — Lire un loadout cosmétique

### Prérequis

- le proto `CosmeticLoadout` ;
- les 12 clés de slots de `ClientGlobalConfigDefinition`.

### Code

```csharp
public static Dictionary<int, int> ReadLoadout(
    CosmeticLoadout l, ClientGlobalConfigDefinition c)
{
    var map = new Dictionary<int, int>();

    void Add(Cosmetic x, IntKey<CosmeticSlot> slot)
    {
        if (x != null && x.Id != 0) map[slot.Id] = x.Id;
    }

    Add(l.Fatality,      c.FatalityCosmeticSlot);
    Add(l.ArmyColor,     c.ArmyColorCosmeticSlot);
    Add(l.HqSkin,        c.HQSkinCosmeticSlot);
    Add(l.ExpansionSkin, c.ExpansionSkinCosmeticSlot);
    Add(l.WorkerSkin,    c.WorkerSkinCosmeticSlot);
    Add(l.Portrait,      c.PortraitCosmeticSlot);
    Add(l.Banner,        c.BannerCosmeticSlot);
    Add(l.Emote1,        c.EmoteCosmeticSlot1);
    Add(l.Emote2,        c.EmoteCosmeticSlot2);
    Add(l.Emote3,        c.EmoteCosmeticSlot3);
    Add(l.Emote4,        c.EmoteCosmeticSlot4);
    Add(l.Spray,         c.SprayCosmeticSlot);
    return map;
}
```

### Vérification

- 12 clés max ;
- un slot absent = `_id: 0` ;
- le mapping correspond aux ids 1–12 du `CosmeticSlotTable`.

---

## Recette 2 — Reconstruire le modèle

### Code

```csharp
[Serializable] public struct SlotDto { public int Id; public int Label; public int DefaultItem; }
[Serializable] public struct ItemDto { public int Id; public string DefinitionGuid; }

public sealed class CosmeticCatalog
{
    public Dictionary<int, SlotDto> Slots;
    public Dictionary<int, ItemDto> Items;

    public bool SlotAccepts(int slotId, int itemLabel)
        => Slots.TryGetValue(slotId, out var s) && s.Label == itemLabel;
}
```

### Vérification

- 17 slots, 12 labels, 107 items ;
- `SlotAccepts(6, 2)` = vrai (avatar) ;
- `SlotAccepts(6, 1)` = faux.

---

## Recette 3 — Appliquer un loadout

```csharp
public static void ApplyLoadout(Dictionary<int, int> map, Cosmetics cosmetics)
{
    foreach (var kv in map)
        cosmetics.EquipCosmeticAsset(
            new IntKey<CosmeticSlot>(kv.Key),
            new IntKey<CosmeticItem>(kv.Value));
}
```

> Cela lève `Changed` pour chaque slot ; en batch, préférer un unique
> `EquipCosmeticAsset` par slot puis `SaveCosmeticLoadout` une seule fois.

---

## Recette 4 — Écran de sélection minimal

```csharp
public sealed class CosmeticSelection : MonoBehaviour
{
    [SerializeField] RectTransform _grid;
    [SerializeField] CosmeticCard _cardPrefab;
    [SerializeField] TMP_Dropdown _filter;

    Cosmetics _cosmetics;
    IntKey<CosmeticSlot> _slot;
    IntKey<CosmeticItem> _selected;

    public void Open(IntKey<CosmeticSlot> slot)
    {
        _slot = slot;
        Rebuild();
    }

    void Rebuild()
    {
        foreach (Transform t in _grid) Destroy(t.gameObject);
        var slot = StaticTables.GetElement<CosmeticSlot>(_slot);

        foreach (var item in StaticTables.GetTable<CosmeticItemTable>().Elements)
        {
            if (!slot.FilterItem(item.Definition)) continue;
            if (!PassesOwnership(item)) continue;

            Instantiate(_cardPrefab, _grid).Bind(item, Select);
        }
    }

    bool PassesOwnership(CosmeticItem item) => _filter.value switch
    {
        1 => SteamInventory.IsOwned(item.Definition.EntitlementKey),
        2 => !SteamInventory.IsOwned(item.Definition.EntitlementKey),
        _ => true
    };

    void Select(CosmeticItem item) => _selected = item.Key;

    public void Equip()
    {
        if (_selected.Id == 0) return;
        _cosmetics.EquipCosmeticAsset(_slot, _selected);
    }
}
```

---

## Recette 5 — Aperçu 3D via le Hangar

```csharp
public sealed class CosmeticArmyPreview : MonoBehaviour
{
    public void Show(IntKey<UnitType> unit, IntKey<CosmeticItem> armyColor,
                     IntKey<CosmeticItem> skin,
                     IntKey<EventCollection>[] skinEvents)
    {
        var p = new UnitPreviewParameters
        {
            UnitType = unit,
            ArmyColors = armyColor,
            CosmeticSkin = skin,
            UnitCosmeticEvents = skinEvents,
            ShouldPlayUnitVO = false
        };
        Services.Get<IMenuSceneManager>().ShowPreview(this, p);
    }
}
```

### Vérification

- `UnitPreviewRT` affiche l'unité ;
- changer `ArmyColors` change la teinte ;
- changer `CosmeticSkin` change le modèle/VFX.

---

## Recette 6 — Aperçu vidéo

```csharp
public sealed class CosmeticVideo : MonoBehaviour
{
    [SerializeField] VideoPlayer _player;
    [SerializeField] RawImage _image;

    public void Show(CosmeticItemAssetReferenceVideo reference, RenderTexture rt)
    {
        _image.texture = rt;
        _player.targetTexture = rt;
        reference.AssetReferenceVideo.LoadAssetAsync().Completed += h =>
        {
            if (h.Status != AsyncOperationStatus.Succeeded) return;
            _player.clip = h.Result;
            _player.Play();
        };
    }
}
```

### Vérification

- la RT est `CosmeticPreviewRenderTexture` (1440²) ;
- `VideoPlayer.m_RenderMode` = RenderTexture ;
- `Play()` après chargement.

---

## Recette 7 — Couleur d'armée

```csharp
public static void ApplyArmyColor(GameObject root, CosmeticItem color)
{
    var def = StaticTables.GetElement<CosmeticItem>(color).Definition;
    foreach (var h in root.GetComponentsInChildren<IArmyColorsHandler>(true))
        h.SetCosmeticArmyColors(color.Key);

    foreach (var map in root.GetComponentsInChildren<MapArmyColors>(true))
        map.UpdateArmyColors(def.ArmyColors);
}
```

---

## Recette 8 — Emote / spray

```csharp
public void Emote(uint index)
{
    var player = Services.Get<Simulation>().LocalPlayer;
    Services.Get<EmoteSystem>().TriggerEmote(
        new EmoteSignal(player.ArmyId, index));
}

public void Spray(Vector3 position)
{
    Services.Get<SpraySystem>().OnSpray(new SpraySignal(position));
}
```

---

## Recette 9 — Diagnostic d'un aperçu vide

```text
1. Le loadout est-il chargé ?          Cosmetics.SavedItems non vide
2. Le slot est-il le bon ?             ClientGlobalConfig.*CosmeticSlot
3. L'item est-il valide ?              StaticTables.GetElement<CosmeticItem>
4. L'aperçu 2D a-t-il un matériau ?    CosmeticDefinition.TryGetMaterialAssetReference
5. L'aperçu 3D a-t-il un prefab ?      AssetMemoryExtension.LoadUnitAsset
6. La RT est-elle la bonne ?           86f2a700 (unité) / 176aff3f (vidéo)
7. La caméra du Hangar voit-elle ?     Render Camera mask 1024, layer 10
8. La vidéo est-elle chargée ?         CosmeticVideoPreviewVM.IsVideoLoaded
9. Le RawImage a-t-il la RT ?          Cosmetic3DPreview / VideoPreview
10. L'écran a-t-il été ouvert ?        ShowPreview après le RawImage
```

---

## Recette 10 — Ajouter un cosmétique

1. créer `CosmeticDefinition_<Nom>.asset` avec `Label`, `_devName`, `Metadata` ;
2. ajouter l'item dans `CosmeticItemTable` ;
3. vérifier le slot dans `CosmeticSlotTable` ;
4. brancher l'entitlement ;
5. tester : carte visible, aperçu, équipement, sauvegarde, retour de partie.

### Vérification

- l'item apparaît dans le bon conteneur (0/1/2/3) ;
- `Category->ItemContainersIndex` mappe la catégorie ;
- le proto contient le nouvel id après équipement.

---

## 11. Voir aussi

- Modèle : [03](03_modele_de_donnees.md)
- Persistance : [04](04_persistance_et_compte.md)
- UI : [05](05_ui_selection_cosmetic.md)
- Aperçu : [06](06_apercu_et_rendu.md)
- Pièges : [12](12_pieges_et_limites.md)