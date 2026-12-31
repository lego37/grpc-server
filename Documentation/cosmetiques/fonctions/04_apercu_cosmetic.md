# 04 — Aperçu cosmétique (3D, 2D, vidéo, emote)

**Rôle** : comportement des ViewModels d'aperçu et de leur chargement.

Vue d'ensemble : [`../06_apercu_et_rendu.md`](../06_apercu_et_rendu.md).

---

## 1. `CosmeticItemPreviewVM.RefreshViewModel` — VA `0x183C9FF00`

**Algorithme prouvé** :

```text
CosmeticItemName = def.Name
CosmeticItemDesc = def.Description
SlotLabel = def.Label
Category = CosmeticsUtils.GetCosmeticSlot(def)
_entitlementVM.Model = new EntitlementModel(def.EntitlementKey)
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

### 1.1 `PreviewCosmeticItem(CosmeticItem)` — VA `0x183C9FE00`

Stocke `Model = item` puis appelle `RefreshViewModel`.

### 1.2 `PlayPreview` — VA `0x183C9FE90`

```csharp
public void PlayPreview()
{
    _selectedEmoteVM?.Show();
    if (_videoPreviewVM.IsVideoLoaded) _videoPreviewVM.PlayVideo();
}
```

---

## 2. `SetupPortraitAndBannerPreviewVM` — VA `0x183CA0540`

```csharp
private void SetupPortraitAndBannerPreviewVM()
{
    if (_cosmetics.TryGetEquippedCosmetic(_clientConfig.PortraitCosmeticSlot, out var p))
        _equippedPortraitVM.Model = new CosmeticItemModel(p);
    _selectedPortraitVM.Model = new CosmeticItemModel(_selectedCosmeticItem);

    if (_cosmetics.TryGetEquippedCosmetic(_clientConfig.BannerCosmeticSlot, out var b))
        _equippedBannerVM.Model = new CosmeticItemModel(b);
    _selectedBannerVM.Model = new CosmeticItemModel(_selectedCosmeticItem);
}
```

`CosmeticItemVM` charge alors le `Sprite` et/ou le `Material`.

---

## 3. `SetupArmyColorPreviewVM` — VA `0x183CA0960`

```csharp
private void SetupArmyColorPreviewVM()
{
    ReleaseArmyColorPreviewVM();

    if (Category.Id != _clientConfig.ArmyColorCosmeticSlot.Id)
        return;

    _armyColorPreviewVM = _showSelectArmyColorPreviewUnit.Show(_pool);
    _armyColorPreviewVM.Model = _deckSelector.SelectedDeck;
    _armyColorPreviewVM.UpdateSelectedArmyColor(_selectedCosmeticItem);
}
```

`ReleaseArmyColorPreviewVM` (`0x183CA0B50`) libère le VM précédent.

---

## 4. `UpdateUnitCosmeticPreviewVM` — VA `0x183CA0CB0`

```csharp
private void UpdateUnitCosmeticPreviewVM()
{
    var slot = StaticTables.GetElement<CosmeticSlot>(Category);
    if (!HasUnitKey(slot)) return;   // pas un skin d'unité

    _selectedUnitCosmeticPreviewVM.Model =
        new SelectUnitCosmeticPreviewModel(unitType, ...);
    _selectedUnitCosmeticPreviewVM.UpdateSelectedUnitCosmetic(_selectedCosmeticItem);
}
```

`HasUnitKey(slot)` teste la métadonnée `CosmeticSlotUnitKey`.

---

## 5. `UpdateEmoteCosmeticPreviewVM` — VA `0x183CA0EB0`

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

## 6. `UpdateVideoPreviewVM` — VA `0x183CA10B0`

```csharp
private void UpdateVideoPreviewVM()
{
    if (!_selectedCosmeticItem.Definition.TryGetVideoAssetReference(out var video))
    {
        HasVideo = false;
        _videoPreviewVM.Cleanup();
        return;
    }

    HasVideo = true;
    _videoPreviewVM.Model = new CosmeticVideoPreviewModel(video);
    if (_videoPreviewVM.IsVideoLoaded) _videoPreviewVM.PlayVideo();
}
```

---

## 7. `SelectArmyColorPreviewUnitVM.UpdateUnitPreview` — VA `0x183C9F0D0`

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

### 7.1 `UpdateSelectedUnitEquippedCosmeticEvents` — VA `0x183C9EA20`

```csharp
private void UpdateSelectedUnitEquippedCosmeticEvents(IntKey<UnitType> unit)
{
    _equippedUnitCosmeticEvents = CosmeticAssetExtensions
        .FindSkinCosmeticEvents(unit, _deckSelector.SelectedDeck.Units)
        .ToArray();
}
```

---

## 8. `SelectUnitCosmeticPreviewVM.UpdateUnitPreview` — VA `0x183CA79A0`

```csharp
private void UpdateUnitPreview()
{
    // UnitType est la propriété du VM (renseignée par le parent à partir du
    // CosmeticSlotUnitKey du slot).
    _previewParameters.UnitType = UnitType;
    _previewParameters.CosmeticSkin = _selectedCosmeticItem;
    _previewParameters.UnitCosmeticEvents = GetSelectedUnitCosmeticEvents();
    _previewParameters.ShouldPlayUnitVO = false;
    _menuSceneManager.ShowPreview(this, _previewParameters);
}
```

> `SelectUnitCosmeticPreviewModel` ne porte que `Slot` ; l'unité est résolue via
> `CosmeticSlotUnitKey` et exposée par la propriété `UnitType` du VM.

### 8.1 `GetSelectedUnitCosmeticEvents` — VA `0x183CA7B10`

```csharp
private IntKey<EventCollection>[] GetSelectedUnitCosmeticEvents()
{
    var list = new List<IntKey<EventCollection>>();
    var def = _selectedCosmeticItem.Definition;
    foreach (var m in def.Metadata)
        if (m is CosmeticItemEventCollectionKey key) list.Add(key.Key);
    return list.ToArray();
}
```

---

## 9. `CosmeticVideoPreviewVM`

### 9.1 `RefreshViewModel` — VA `0x183B6B720`

```csharp
protected override void RefreshViewModel()
{
    var reference = Model.AssetReference.AssetReferenceVideo;
    reference.LoadAssetAsync<VideoClip>().Completed += h =>
    {
        if (h.Status == AsyncOperationStatus.Succeeded) VideoClip = h.Result;
    };
}
```

### 9.2 `PlayVideo` — VA `0x183B6B9C0`

```csharp
private void PlayVideo()
{
    StopPlayingVideo();
    if (!IsVideoLoaded || _videoPlayer == null) return;
    _videoPlayer.clip = _videoClip;
    _videoPlayer.Play();
}
```

### 9.3 `OnEnable` / `OnDisable`

`OnEnable` relance si `AutoPlay` ; `OnDisable` mémorise le clip et arrête.

---

## 10. `EmoteDisplayVM.Show` — VA `0x183CA1C60`

```csharp
public void Show()
{
    _uiContainer.Show();
    PlayAnimation();
    if (_vfx != null) _vfxPlayer.Play();
    if (_isTypeWriter) _textAnimator.Play();
}
```

`Hide(instant)` (`0x183CA1B80`) coupe tout et masque le conteneur.

---

## 11. Pièges

| Piège | Réalité |
|---|---|
| `CosmeticItemPreviewVM` affiche tout | chaque setup route selon les métadonnées |
| `UnitPreviewRT` pour la vidéo | `CosmeticPreviewRenderTexture` |
| `PlayVideo` sans chargement | vérifier `IsVideoLoaded` |
| `FindSkinCosmeticEvents` absent | skin sans VFX |
| `EmoteDisplayVM` sans portrait | `Emotion.Default` |
| `ReleaseArmyColorPreviewVM` oublié | fuite de VM |

## 12. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183C9FF00 0x183CA0540 0x183CA0960 0x183CA0CB0
python -u il2cpp_disasm.py 0x183CA0EB0 0x183CA10B0 0x183B6B720 0x183B6B9C0
```

Voir aussi : `../06_apercu_et_rendu.md`.