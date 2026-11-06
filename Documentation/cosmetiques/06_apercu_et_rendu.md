# 06 — Aperçu et rendu (ce qui est chargé, quelles scènes)

**Rôle** : documenter **tout ce qui se charge** quand on prévisualise un
cosmétique : assets Addressables, RenderTextures, caméras et scènes. C'est la
fiche qui répond à « pourquoi mon aperçu est vide / noir / 2D ».

Preuves : `0x183C9FE00`, `0x183C9FF00`, `0x183CA0540`, `0x183CA07D0`,
`0x183CA0960`, `0x183CA0CB0`, `0x183CA0EB0`, `0x183CA10B0`, `0x183C9F0D0`,
`0x183C9EA20`, `0x183CA79A0`, `0x183CA7B10`, `0x183B6B720`, `0x183B6B9C0`,
`0x183DA4360`, `0x183B68300`.

---

## 1. Les deux RenderTextures

| RT | Taille | Format | AA | Mips | sRGB | Bundle | Rôle |
|---|---:|---:|---:|---|---|---|---|
| `UnitPreviewRT` | 1024² | 52 | 4 | non | non | `8779b549…bundle` | unité 3D rendue par le **Hangar** |
| `CosmeticPreviewRenderTexture` | 1440² | 8 | 1 | non | non | `2fa2b6e7…bundle` | **vidéo** cosmétique |

GUID :

| RT | GUID export | GUID catalogue |
|---|---|---|
| `UnitPreviewRT` | `86f2a700d9e401f4eb97e43f5e04deb8` | `39e9649be8fcbcf47976ba46191872d4` |
| `CosmeticPreviewRenderTexture` | `176aff3f8aa67e64ebfb2dcbb9209e11` | `962a4f0ab41dc0843829e5f20b6fdc53` |

Dans `CosmeticItemPreview.prefab` :

| GameObject | Composant | RT |
|---|---|---|
| `Cosmetic3DPreview` | `RawImage` | `UnitPreviewRT` |
| `VideoPreview` | `RawImage` | `CosmeticPreviewRenderTexture` |
| `VideoPreview` | `VideoPlayer` (`m_TargetTexture`) | `CosmeticPreviewRenderTexture` |

`VideoPlayer` : `m_RenderMode: 2` (RenderTexture), `AutoPlay = 1`,
`m_DataSource: 0` (clip), `m_VideoClip: {fileID: 0}` (chargé au runtime).

---

## 2. Scènes liées

| Besoin | Scène | Comment |
|---|---|---|
| Aperçu 3D d'unité (armée, skin, fatality) | **Hangar** `RGameMenuScene` | `MenuSceneManager.ShowPreview` → `UnitPreviewScene` → `Render Camera` (layer 10) → `UnitPreviewRT` |
| Aperçu vidéo | aucune scène | `VideoPlayer` → `CosmeticPreviewRenderTexture` |
| Aperçu portrait / bannière / spray | aucune scène | matériau + sprite sur le canvas |
| Aperçu emote | aucune scène | `EmoteDisplayVM` (texte + animation + VFX sur le canvas) |
| Emote / spray en jeu | scène de carte (`RGame1v1`/`RGame2v2`) | `EmoteSystem` / `SpraySystem` |

> **Il n'existe pas de scène cosmétique dédiée.** L'aperçu 3D réutilise le
> Hangar du deck. Voir
> [`../deck_unite/09_scene_hangar_et_preview_rt.md`](../deck_unite/09_scene_hangar_et_preview_rt.md).

---

## 3. `CosmeticItemPreviewVM`

```csharp
public class CosmeticItemPreviewVM : ViewModel<CosmeticItem>, IInjectMenuDependencies
{
    private ClientGlobalConfigDefinition _clientConfig;      // +0x58
    private IUIObjectPool _pool;                             // +0x60
    private Cosmetics _cosmetics;                            // +0x68
    private IntKey<CosmeticItem> _selectedCosmeticItem;      // +0x70
    private SelectArmyColorPreviewUnitVM _armyColorPreviewVM; // +0x78
    [SerializeField] private ShowUIObject<SelectArmyColorPreviewUnitVM> _showSelectArmyColorPreviewUnit; // +0x80
    [SerializeField] private SelectUnitCosmeticPreviewVM _selectedUnitCosmeticPreviewVM; // +0x88
    [SerializeField] private CosmeticItemVM _equippedBannerVM;   // +0x90
    [SerializeField] private CosmeticItemVM _selectedBannerVM;   // +0x98
    [SerializeField] private CosmeticItemVM _equippedPortraitVM; // +0xA0
    [SerializeField] private CosmeticItemVM _selectedPortraitVM; // +0xA8
    [SerializeField] private CosmeticItemVM _selectedSprayVM;    // +0xB0
    [SerializeField] private EmoteDisplayVM _selectedEmoteVM;    // +0xB8
    [SerializeField] private CosmeticVideoPreviewVM _videoPreviewVM; // +0xC0
    [SerializeField] private EntitlementVM _entitlementVM;       // +0xC8
}
```

### 3.1 `PreviewCosmeticItem(CosmeticItem)` — VA `0x183C9FE00`

Stocke l'item et déclenche `RefreshViewModel`.

### 3.2 `RefreshViewModel` — VA `0x183C9FF00`

**Séquence prouvée** :

```text
CosmeticItemName = definition.Name
CosmeticItemDesc = definition.Description
SlotLabel = definition.Label
Category = CosmeticsUtils.GetCosmeticSlot(definition)
_entitlementVM.Model = new EntitlementModel(definition.EntitlementKey)
SetupPortraitAndBannerPreviewVM()
SetupArmyColorPreviewVM()
UpdateUnitCosmeticPreviewVM()
UpdateEmoteCosmeticPreviewVM()
UpdateVideoPreviewVM()
```

```csharp
protected override void RefreshViewModel()
{
    var def = Model.Definition;
    CosmeticItemName = def.Name;
    CosmeticItemDesc = def.Description;
    SlotLabel = def.Label;
    Category = CosmeticsUtils.GetCosmeticSlot(def);
    _entitlementVM.Model = new EntitlementModel(def.EntitlementKey);

    SetupPortraitAndBannerPreviewVM();
    SetupArmyColorPreviewVM();
    UpdateUnitCosmeticPreviewVM();
    UpdateEmoteCosmeticPreviewVM();
    UpdateVideoPreviewVM();
}
```

---

## 4. Aperçu 3D d'unité (armée / skin)

### 4.1 `SelectArmyColorPreviewUnitVM`

```csharp
public class SelectArmyColorPreviewUnitVM : ViewModel<Deck>, IInjectMenuDependencies
{
    private SelectArmyColorPreviewUnitItemVM[] _selectUnitItemVMs; // +0x58
    private int _selectedUnitIndex;                                // +0x60
    private IntKey<CosmeticItem> _selectedArmyColor;               // +0x64
    private IntKey<CosmeticItem> _equippedCosmeticSkin;            // +0x68
    private IntKey<EventCollection>[] _equippedUnitCosmeticEvents; // +0x70
    private IDeckSelector _deckSelector;                           // +0x78
    private IStaticGameDataProvider _staticGameDataProvider;       // +0x80
    private SignalRouter _signalRouter;                            // +0x88
    private IMenuSceneManager _menuSceneManager;                   // +0x90
    private Cosmetics _cosmetics;                                  // +0x98
    private ClientGlobalConfigDefinition _clientConfig;            // +0xA0
}
```

`UpdateUnitPreview` (`0x183C9F0D0`) :

```text
params = new UnitPreviewParameters {
    UnitType = selectedUnit,
    ArmyColors = _selectedArmyColor,
    CosmeticSkin = _equippedCosmeticSkin,
    UnitCosmeticEvents = _equippedUnitCosmeticEvents,
    ShouldPlayUnitVO = false
}
_menuSceneManager.ShowPreview(this, params)
```

```csharp
private void UpdateUnitPreview()
{
    var p = new UnitPreviewParameters
    {
        UnitType = _deckSelector.SelectedDeck.Units[_selectedUnitIndex],
        ArmyColors = _selectedArmyColor,
        CosmeticSkin = _equippedCosmeticSkin,
        UnitCosmeticEvents = _equippedUnitCosmeticEvents,
        ShouldPlayUnitVO = false
    };
    _menuSceneManager.ShowPreview(this, p);
}
```

`UpdateSelectedUnitEquippedCosmeticEvents(unit)` (`0x183C9EA20`) calcule
`_equippedUnitCosmeticEvents` à partir des `CosmeticItemEventCollectionKey`
filtrés par `CosmeticSlotUnitKey` (voir §6).

`OnUpArrow` / `OnDownArrow` (`0x183C9E4F0` / `0x183C9E500`) changent
`_selectedUnitIndex` et rappellent `UpdateUnitPreview`.

### 4.2 `SelectUnitCosmeticPreviewVM`

```csharp
public class SelectUnitCosmeticPreviewVM : ViewModel<SelectUnitCosmeticPreviewModel>, IInjectMenuDependencies
{
    private IStaticGameDataProvider _staticGameDataProvider; // +0x58
    private SignalRouter _signalRouter;                      // +0x60
    private IMenuSceneManager _menuSceneManager;             // +0x68
    private Cosmetics _cosmetics;                            // +0x70
    private ClientGlobalConfigDefinition _clientConfig;      // +0x78
    private UnitPreviewParameters _previewParameters;        // +0x80
}
```

`UpdateSelectedUnitCosmetic(item)` (`0x183CA7660`) met
`_previewParameters.CosmeticSkin = item`, puis `UpdateUnitPreview` (`0x183CA79A0`)
appelle `ShowPreview`.

`GetSelectedUnitCosmeticEvents()` (`0x183CA7B10`) retourne les
`IntKey<EventCollection>[]` de l'item (métadonnées `CosmeticItemEventCollectionKey`).

---

## 5. Aperçu 2D (portrait / bannière / spray)

`SetupPortraitAndBannerPreviewVM` (`0x183CA0540`) et
`SetupSprayPreviewVM` (`0x183CA07D0`) :

```text
si _cosmetics.TryGetEquippedCosmetic(PortraitSlot, out equipped) :
    _equippedPortraitVM.Model = new CosmeticItemModel(equipped)
_selectedPortraitVM.Model = new CosmeticItemModel(_selectedCosmeticItem)
// idem bannière
// spray :
si TryGetEquippedCosmetic(SpraySlot, out equipped) :
    _equippedSprayVM.Model = ...
_selectedSprayVM.Model = ...
```

`CosmeticItemVM` charge alors le `Sprite` et/ou le `Material` via les
`AssetReference` de la définition (Addressables) et l'applique au
`GraphicMaterialOverride` du prefab.

---

## 6. Événements de skin

`CosmeticAssetExtensions.FindSkinCosmeticEvents(unitType, cosmetics)`
(`0x183DA4360`) :

```text
résultat = []
pour chaque CosmeticItem de cosmetics dont le label correspond au slot de skin :
    pour chaque métadonnée CosmeticItemEventCollectionKey :
        si le CosmeticSlotUnitKey du slot == unitType :
            résultat.Add(key)
retourner résultat
```

```csharp
public static IntKey<EventCollection>[] FindSkinCosmeticEvents(
    IntKey<UnitType> unitType, IntKey<CosmeticItem>[] cosmetics)
{
    var list = new List<IntKey<EventCollection>>();
    foreach (var item in FindCosmeticItems(skinLabelFilter, cosmetics))
    foreach (var meta in item.Definition.Metadata.OfType<CosmeticItemEventCollectionKey>())
        list.Add(meta.Key);
    return list.ToArray();
}
```

Ces collections sont chargées par `AssetMemoryExtension.LoadUnitAsset` (voir
[`../deck_unite/10_chargement_unites_3d.md`](../deck_unite/10_chargement_unites_3d.md)).

---

## 7. Aperçu vidéo

`CosmeticVideoPreviewVM` :

```csharp
public class CosmeticVideoPreviewVM : ViewModel<CosmeticVideoPreviewModel>, IInjectMenuDependencies
{
    [SerializeField] private VideoPlayer _videoPlayer; // +0x60
    [SerializeField] private bool AutoPlay;            // +0x68
    private VideoClip _videoClip;                      // +0x70
    private ClientGlobalConfigDefinition _clientConfig; // +0x78
    private Cosmetics _cosmetics;                      // +0x80
    private VideoClip _clipPlayingOnDisable;           // +0x88
}
```

`RefreshViewModel` (`0x183B6B720`) charge le `VideoClip` par
`AssetReferenceT<VideoClip>` (Addressables, `AsyncOperationHandle<VideoClip>`),
puis `set_VideoClip`.

`PlayVideo` (`0x183B6B9C0`) → `StopPlayingVideo` puis lecture sur la RT.

```csharp
protected override void RefreshViewModel()
{
    var reference = Model.AssetReference.AssetReferenceVideo;
    reference.LoadAssetAsync().Completed += handle =>
    {
        if (handle.Status == AsyncOperationStatus.Succeeded)
            VideoClip = handle.Result;
    };
}

public void PlayVideo()
{
    if (!IsVideoLoaded) return;
    _videoPlayer.clip = _videoClip;
    _videoPlayer.Play();
}
```

`UpdateVideoPreviewVM` (`0x183CA10B0`) : `HasVideo = true`, `Cleanup()`,
`_videoPreviewVM.Model = new CosmeticVideoPreviewModel(videoRef)`, puis
`PlayVideo()` si `IsVideoLoaded`.

---

## 8. Aperçu emote

`EmoteDisplayVM` (`+0x58`…) charge :
- `Dialog` (LocalizedString) ;
- `Animation` (`AssetReferenceT<AnimationClip>`) ;
- `Vfx` (`AssetReferenceT<VisualEffectAsset>`) ;
- `Material` (`AssetReferenceT<Material>`) ;
- `IsTypeWriter`.

`Show()` (`0x183CA1C60`) active le conteneur, joue l'animation et le VFX.

```csharp
private void UpdateEmoteCosmeticPreviewVM()
{
    var def = _selectedCosmeticItem.Definition;
    HasEmote = def.TryGetEmoteAssetReference(out var emote);
    if (!HasEmote) return;

    var portrait = _cosmetics.TryGetEquippedCosmetic(
        _clientConfig.PortraitCosmeticSlot, out var p) ? p : default;

    _selectedEmoteVM.Model = new EmoteDisplayModel(_selectedCosmeticItem, portrait);
    _selectedEmoteVM.Show();
}
```

---

## 9. Récapitulatif des chargements

| Élément prévisualisé | Asset chargé | Mécanisme | Sortie |
|---|---|---|---|
| unité + armée | prefab d'unité + sous-meshes + matériaux | `AssetMemoryExtension.LoadUnitAsset` | `UnitPreviewRT` |
| unité + skin | idem + `EventCollection` du skin | `LoadUnitAsset` | `UnitPreviewRT` |
| portrait | `Sprite` + `Material` (émotions) | Addressables | canvas |
| bannière | `Sprite` + `Material` | Addressables | canvas |
| spray | `Sprite` + `Material` + prefab de spray | Addressables | canvas |
| emote | `AnimationClip` + `VisualEffectAsset` + `Material` + texte | Addressables | canvas |
| annonceur | `AudioContainer` | `AssetLoading` | audio |
| vidéo | `VideoClip` | Addressables | `CosmeticPreviewRenderTexture` |

---

## 10. Recette : aperçu complet

```csharp
public sealed class CosmeticPreview
{
    readonly CosmeticItemPreviewVM _vm;

    public void Show(CosmeticItem item)
    {
        _vm.PreviewCosmeticItem(item);   // route selon les métadonnées
    }

    // Pour forcer un aperçu 3D d'armée :
    public void ShowArmyColor(IntKey<CosmeticItem> color, IntKey<UnitType> unit)
    {
        var p = new UnitPreviewParameters
        {
            UnitType = unit,
            ArmyColors = color,
            CosmeticSkin = default,
            UnitCosmeticEvents = null,
            ShouldPlayUnitVO = false
        };
        Services.Get<IMenuSceneManager>().ShowPreview(this, p);
    }
}
```

---

## 11. Pièges

| Piège | Réalité |
|---|---|
| chercher une scène cosmétique | il n'y en a pas ; c'est le Hangar |
| assigner la RT au runtime | `VideoPlayer` et `RawImage` la référencent déjà |
| oublier `VideoPlayer.targetTexture` | la vidéo s'affiche à l'écran, pas dans l'UI |
| confondre `UnitPreviewRT` et `CosmeticPreviewRT` | 1024 (unité) vs 1440 (vidéo) |
| oublier `CheckDone` | aperçu avant chargement |
| oublier `FindSkinCosmeticEvents` | skin sans VFX/sous-mesh |
| afficher une vidéo sans `PlayVideo` | première frame ou noir |
| `EmoteDisplayVM` sans portrait | émotion par défaut |

## 12. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183C9FE00 0x183C9FF00 0x183C9F0D0 0x183CA79A0
python -u il2cpp_disasm.py 0x183CA10B0 0x183B6B720 0x183B6B9C0 0x183DA4360
python -u _ui_rendertextures.py --filter Cosmetic --refs
```

Voir aussi : [05](05_ui_selection_cosmetic.md), [07](07_couleurs_d_armee.md),
`fonctions/04_apercu_cosmetic.md`.