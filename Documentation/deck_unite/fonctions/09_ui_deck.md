# 09 — Écran de deck (`EditDeckVM` et slots)

**Rôle de la fiche** : décrire le comportement de `EditDeckVM`, `DeckVM`,
`UnitDeckSlotVM` et `AbilityDeckSlotVM` : initialisation, rafraîchissement des
slots, rendu 3D, sélection, drag & drop de capacités, caméra 2D/3D.

Preuves : `0x183CDCAE0`, `0x183CDCB90`, `0x183CDCFB0`, `0x183CDD340`,
`0x183CDD350`, `0x183CDD5D0`, `0x183CDD740`, `0x183CDD820`, `0x183CDD930`,
`0x183CDDA40`, `0x183CDDBD0`, `0x183CDDBE0`, `0x183CDBEB0`, `0x183CDBFE0`,
`0x183CDC250`, `0x183CDC330`, `0x183CEF080`, `0x183CEF450`, `0x183CEF570`,
`0x183CEF860`, `0x183CEF9B0`, `0x183CD9B40`.

---

## 1. `EditDeckVM`

```csharp
public class EditDeckVM : ViewModel<Deck>,
    IInjectMenuDependencies, IInjectGameDependencies, ICreateHandler
```

### 1.1 Champs

| Offset | Champ | Rôle |
|---:|---|---|
| `0x58` | `_deckVM` | `DeckVM` (8 unités + 4 capacités) |
| `0x60` | `_dragAndDropVM` | drag & drop |
| `0x68` | `_deckSelector` | `IDeckSelector` |
| `0x70` | `_pool` | `IUIObjectPool` |
| `0x78` | `_menuFlowController` | navigation |
| `0x80` | `_signalRouter` | signaux |
| `0x88` | `_cosmetics` | couleurs d'armée |
| `0x90` | `_clientConfig` | `ClientGlobalConfigDefinition` |
| `0x98` | `_featureToggles` | UI 3D |
| `0xA0` | `_hdUICamera` | `HDCameraUI` |
| `0xA8` | `_menuSceneManager` | Hangar |
| `0xB0` | `_cameraController` | `CameraController` |
| `0xB8` | `_unit3dRenderers` | `UIUnit3DRenderer[8]` |

### 1.2 `Create()` — VA `0x183CDCAE0`

Appelle la base `Uncapped.UI.ViewModel<Deck>.Create()` (`0x183D698A0`). Aucun
effet supplémentaire.

### 1.3 `Initialize()` — VA `0x183CDCB90`

**Algorithme prouvé** :

```text
_signalRouter.Subscribe<SelectUnitDeckSlotSignal>(OnSelectUnitDeckSlot)
FeatureToggles.Is3DUIEnabled.OnChanged += On3dUIChanged
_dragAndDropVM.RegisterCallbacks(OnDragAndDropCompleted)
_deckSelector.DeckChanged += OnDeckChanged
InitializeBindings(false)                     // base
Render3DUnits()                               // 8 slots
UpdateCameraFor3DUnitsIn2DUI()
```

```csharp
public void Initialize()
{
    _signalRouter.Subscribe<SelectUnitDeckSlotSignal>(OnSelectUnitDeckSlot);
    _featureToggles.Is3DUIEnabled.OnChanged += On3dUIChanged;
    _dragAndDropVM.RegisterCallbacks(OnDragAndDropCompleted);
    _deckSelector.DeckChanged += OnDeckChanged;

    InitializeBindings(false);
    Render3DUnits();
    UpdateCameraFor3DUnitsIn2DUI();
}
```

### 1.4 `Release()` — VA `0x183CDCFB0`

Désabonne tout (signal, feature toggle, drag & drop, `DeckChanged`) puis
`ReleaseCameraFor3DUnitsIn2DUI()`.

```csharp
public override void Release()
{
    _signalRouter.Unsubscribe<SelectUnitDeckSlotSignal>(OnSelectUnitDeckSlot);
    _featureToggles.Is3DUIEnabled.OnChanged -= On3dUIChanged;
    _dragAndDropVM.UnregisterCallbacks(OnDragAndDropCompleted);
    _deckSelector.DeckChanged -= OnDeckChanged;
    ReleaseCameraFor3DUnitsIn2DUI();
    base.Release();
}
```

### 1.5 `RefreshViewModel()` — VA `0x6AF170`

Vide (retourne immédiatement). **Les slots sont rafraîchis par leurs propres
ViewModels** (`UnitDeckSlotVM.RefreshViewModel`).

### 1.6 `OnDeckChanged()` — VA `0x183CDD340`

```csharp
private void OnDeckChanged() => Render3DUnits();
```

### 1.7 `Render3DUnits()` — VA `0x183CDD350`

**Algorithme prouvé** :

```text
si _clientConfig == null ou _cosmetics == null : return
armyColors = _cosmetics.TryGetEquippedCosmetic(slotArmyColor, out item) ? item : default
pour i = 0 .. _unit3dRenderers.Length-1 :
    renderer = _unit3dRenderers[i]
    unitType = _deckSelector.SelectedDeck.Units[i]
    params = new UnitPreviewParameters {
        UnitType = unitType, ArmyColors = armyColors,
        CosmeticSkin = 0, UnitCosmeticEvents = null, ShouldPlayUnitVO = false }
    si !params.Equals(renderer._previewParams, false) :
        renderer._previewParams = params
        renderer.LoadUnitAndCosmetics()
```

```csharp
private void Render3DUnits()
{
    if (_clientConfig == null || _cosmetics == null) return;

    var armyColors = _cosmetics.TryGetEquippedCosmetic(
        _clientConfig.ArmyColorCosmeticSlot, out var item) ? item : default;

    var deck = _deckSelector.SelectedDeck;
    for (int i = 0; i < _unit3dRenderers.Length; i++)
    {
        var p = new UnitPreviewParameters
        {
            UnitType = deck.Units[i],
            ArmyColors = armyColors,
            CosmeticSkin = default,
            UnitCosmeticEvents = null,
            ShouldPlayUnitVO = false
        };

        var r = _unit3dRenderers[i];
        if (p.Equals(r.PreviewParams)) continue;
        r.PreviewParams = p;
        r.LoadUnitAndCosmetics();
    }
}
```

### 1.8 `OnSelectUnitDeckSlot(SelectUnitDeckSlotSignal)` — VA `0x183CDD740`

**Rôle** : ouvrir l'écran de sélection d'unité pour le slot cliqué.

```csharp
private void OnSelectUnitDeckSlot(SelectUnitDeckSlotSignal signal)
{
    _menuFlowController.TravelToScreen(new UILinkWithModel
    {
        PrefabKey = 7, // SelectDeckUnitScreen
        Model = new SelectDeckUnitModel(signal.DeckSlotIndex, signal.Deck)
    });
}
```

### 1.9 `OnDragAndDropCompleted(DragPreviewVM, DropTargetVM)` — VA `0x183CDD5D0`

**Rôle** : échanger deux capacités après un drag & drop.

**Contrat** (prouvé par les appels et le type `AbilityDeckSlotModel`) :

```text
source = preview.GetComponent<AbilityDeckSlotModel>()   // slot d'origine
target = dropTarget.GetComponent<AbilityDeckSlotModel>() // slot cible
si source et target valides :
    deck.SwapAbilities(source.SlotIndex, target.SlotIndex)
    deckSelector.SetDeck(deck)
```

```csharp
private void OnDragAndDropCompleted(DragPreviewVM preview, DropTargetVM target)
{
    var src = preview.GetComponent<AbilityDeckSlotModel>();
    var dst = target.GetComponent<AbilityDeckSlotModel>();
    if (src == null || dst == null) return;

    src.Deck.SwapAbilities(src.SlotIndex, dst.SlotIndex);
    _deckSelector.SetDeck(src.Deck);
}
```

### 1.10 Caméra 2D/3D

| Méthode | VA | Comportement |
|---|---:|---|
| `InitializeCameraFor3DUnitsIn2DUI()` | `0x183CDD820` | active `HDCameraUI` et `CameraController`, `_menuSceneManager` en mode 3D UI |
| `UpdateCameraFor3DUnitsIn2DUI()` | `0x183CDDA40` | lit `FeatureToggles.Is3DUIEnabled` ; si désactivé → `ReleaseCameraFor3DUnitsIn2DUI` |
| `ReleaseCameraFor3DUnitsIn2DUI()` | `0x183CDD930` | restaure la caméra / désactive la 3D UI |
| `On3dUIChanged(...)` | `0x183CDDBD0` | `jmp UpdateCameraFor3DUnitsIn2DUI` |

```csharp
private void InitializeCameraFor3DUnitsIn2DUI()
{
    _hdUICamera.enabled = true;
    _cameraController.enabled = true;
    _menuSceneManager.Set3DUIEnabled(true);
}

private void UpdateCameraFor3DUnitsIn2DUI()
{
    if (_featureToggles.Is3DUIEnabled.Value) InitializeCameraFor3DUnitsIn2DUI();
    else ReleaseCameraFor3DUnitsIn2DUI();
}

private void ReleaseCameraFor3DUnitsIn2DUI()
{
    _hdUICamera.enabled = false;
    _cameraController.enabled = false;
    _menuSceneManager.Set3DUIEnabled(false);
}
```

### 1.11 `GetDeckSlotTransform(int)` — VA `0x183CDDBE0`

```text
return _deckVM.UnitDeckSlotVMs[index].RectTransform
```

```csharp
public RectTransform GetDeckSlotTransform(int index)
    => _deckVM.UnitDeckSlotVMs[index].RectTransform;
```

`GetAbilitySlotTransform`, `FindFirstEmptyAbilitySlot`, `FindSlotForAbility` et
`MoveAbilityToEmptySlot` suivent le même principe sur `_deckVM.AbilitySlotVMs`.

---

## 2. `DeckVM`

```csharp
public class DeckVM : ViewModel<Deck>
{
    private UnitDeckSlotVM[] _unitDeckSlotVMs;        // +0x58
    private AbilityDeckSlotVM[] _abilityDeckSlotVMs;  // +0x60
}
```

### 2.1 `Create()` — VA `0x183CDBEB0`

Base `ViewModel<Deck>.Create()` (`0x183D698A0`), puis `RefreshViewModel`.

### 2.2 `RefreshViewModel()` — VA `0x183CDBFE0`

**Algorithme prouvé** :

```text
pour i = 0..7 : _unitDeckSlotVMs[i].Model = new UnitDeckSlotModel(i, Deck)
pour i = 0..3 : _abilityDeckSlotVMs[i].Model = new AbilityDeckSlotModel(i, Deck)
```

```csharp
public override void RefreshViewModel()
{
    for (int i = 0; i < UnitDeckSlotVMs.Length; i++)
        UnitDeckSlotVMs[i].Model = new UnitDeckSlotModel(i, Model);

    for (int i = 0; i < AbilitySlotVMs.Length; i++)
        AbilitySlotVMs[i].Model = new AbilityDeckSlotModel(i, Model);
}
```

### 2.3 `CopyDeck()` — VA `0x183CDC250`

Copie le code hex du deck dans le presse-papiers :

```csharp
public void CopyDeck() => GUIUtility.systemCopyBuffer = Model.ToHexString();
```

### 2.4 `UpdateUnitDeckSlotsCounterStatus(EntityConfig)` — VA `0x183CDC330`

Pour chaque slot d'unité :

```text
entity = staticData.GetEntityConfig(slot.UnitType)
result = CounterResult.ResolveUnitCounterRelationship(source, entity)  // 0x183E22A10
slot.IsCounterUnit = result.IsCounter
slot.IsCounteredByUnit = result.IsCounteredBy
```

```csharp
public void UpdateUnitDeckSlotsCounterStatus(EntityConfig sourceUnit)
{
    foreach (var slot in UnitDeckSlotVMs)
    {
        var entity = _staticData.GetEntityConfig(slot.Model.UnitType);
        var r = CounterResult.ResolveUnitCounterRelationship(sourceUnit, entity);
        slot.IsCounterUnit = r.IsCounter;
        slot.IsCounteredByUnit = r.IsCounteredBy;
    }
}
```

---

## 3. `UnitDeckSlotVM`

```csharp
public class UnitDeckSlotVM : ViewModel<UnitDeckSlotModel>, IInjectMenuDependencies
```

### 3.1 `Initialize()` — VA `0x183CEF080`

Abonne trois signaux de survol :

```csharp
_signalRouter.Subscribe<PointerStartHoverActiveAbilitySignal>(OnPointerStartHoverActiveAbility);
_signalRouter.Subscribe<PointerStopHoverActiveAbilitySignal>(OnPointerStopHoverActiveAbility);
_signalRouter.Subscribe<PointerEndHoverUnitDeckSlotSignal>(OnPointerEndHoverUnitDeckSlot);
InitializeBindings(false);
```

### 3.2 `RefreshViewModel()` — VA `0x183CEF9B0`

**Algorithme prouvé** (ordre exact) :

```text
unitType = Model.UnitType
entity   = staticData.GetEntityConfig(unitType)          // 0x183E72100
UnitModel = new UnitModel(unitType)                      // 0x183CFAF90
hotkey   = PanelSlotToInputActionIntKey(panel, slotIndex) // 0x183E1DB90
slotFlag = GlobalConfig.DeckConfiguration.Deck[slotIndex]
flagValid = staticData.IsValidInBuildReleaseForSlot(slotFlag)  // 0x183E6DE60
visuals  = UnitSlotClientConfig.GetSlotVisuals(slotFlag) // 0x183E23640
SlotSprite = visuals.Sprite
SlotName   = visuals.Name
HasUnit    = unitType != 0
SlotHasNewUnits = AnyNewUnitsInSet(GetValidUnitsForSlot(...)) // 0x183B80A60
IsUnitValidForSlot = Deck.ValidateSlot(slotIndex, ...)        // 0x183CD3BD0
AbilityModel = new AbilityModel(entity.GetActiveAbility().Key)    // 0x183CDA370
ButtonName = ...
UpdateToggle(entity)                                          // 0x183B8DA60
```

```csharp
public override void RefreshViewModel()
{
    var unitType = Model.UnitType;
    var entity = _staticData.GetEntityConfig(unitType);

    UnitModel = new UnitModel(unitType);
    Hotkey = _inputActionPanelMappingTable.PanelSlotToInputActionIntKey(
        InputActionPanelType, Model.SlotIndex);

    var flag = _staticData.StaticGameData.Global.DeckConfiguration.Deck[Model.SlotIndex];
    var visuals = _clientConfig.UnitSlotClientConfig.GetSlotVisuals(flag);

    SlotSprite = visuals.Sprite;
    SlotName = visuals.Name;
    HasUnit = unitType.Id != 0;
    SlotHasNewUnits = AnyNewUnitsInSet(
        Model.Deck.GetValidUnitsForSlot(Model.SlotIndex, _staticData.StaticGameData, _accountService));
    IsUnitValidForSlot = Model.Deck.ValidateSlot(Model.SlotIndex, _staticData.StaticGameData, _accountService);

    AbilityModel = new AbilityModel(entity.GetActiveAbility().Key);
    ButtonName = entity.DisplayName;

    foreach (var t in _toggles) t.UpdateToggle(entity);
}
```

### 3.3 `OnSelectSlot()` — VA `0x183CEF450`

Émet `SelectUnitDeckSlotSignal { Deck, DeckSlotIndex }` (traitée par
`EditDeckVM.OnSelectUnitDeckSlot`).

```csharp
public void OnSelectSlot()
    => _signalRouter.Publish(new SelectUnitDeckSlotSignal(Model.Deck, Model.SlotIndex));
```

### 3.4 `OnUnitDeckSlotClicked()` — VA `0x183CEF570`

**Contrat** : si l'unité du slot est **verrouillée** (non débloquée), ouvre le
dialogue d'achat (`PurchaseUnitModel`) ; sinon ouvre la sélection
(`OnSelectSlot`).

```csharp
public void OnUnitDeckSlotClicked()
{
    if (HasUnit && !_accountService.IsUnitUnlocked(Model.UnitType))
    {
        _menuFlowController.TravelToScreen(new UILinkWithModel
        {
            PrefabKey = 88, // PurchaseUnitVM
            Model = new PurchaseUnitModel(Model.UnitType)
        });
        return;
    }
    OnSelectSlot();
}
```

> Le prefab `PurchaseUnitVM` a l'id `88` dans `UIPrefabTable`. Le corps exact
> teste le flag de déblocage avant de créer `PurchaseUnitModel` (VA
> `0x183CEF597`).

### 3.5 `UpdateUnitCounterStatus(EntityConfig)` — VA `0x183CEF860`

```csharp
public void UpdateUnitCounterStatus(EntityConfig source)
{
    var entity = _staticData.GetEntityConfig(Model.UnitType);
    var r = CounterResult.ResolveUnitCounterRelationship(source, entity);
    IsCounterUnit = r.IsCounter;
    IsCounteredByUnit = r.IsCounteredBy;
}
```

---

## 4. `AbilityDeckSlotVM`

### 4.1 `RefreshViewModel()` — VA `0x183CD9B40`

**Algorithme prouvé** :

```text
abilityGroup = Model.Deck.ActiveAbilities[Model.SlotIndex]
HasAbility   = abilityGroup.Id != 0
hotkey       = PanelSlotToInputActionIntKey(panel, slotIndex)
si HasAbility :
    group = StaticTables.GetElement<ActiveAbilityGroup>(abilityGroup)
    AbilityModel = new AbilityModel(group.Ability)
else :
    AbilityModel = null
ButtonName = ...
```

```csharp
public override void RefreshViewModel()
{
    var group = Model.Deck.ActiveAbilities[Model.SlotIndex];
    HasAbility = group.Id != 0;

    Hotkey = _inputActionPanelMappingTable.PanelSlotToInputActionIntKey(
        InputActionPanelType, Model.SlotIndex);

    AbilityModel = HasAbility
        ? new AbilityModel(StaticTables.GetElement<ActiveAbilityGroup>(group).Ability)
        : null;

    ButtonName = HasAbility ? AbilityModel.DisplayName : default;
}
```

---

## 5. Hiérarchie du prefab (rappel)

```text
EditDeckScreen (EditDeckVM)
├─ 2DBackground
├─ FeatureToggleVM
├─ Slot 1..8 (UnitDeckSlotVM + UnitVM + AbilityVM + 3DUnit)
├─ DeckAbility1..4 (AbilityDeckSlotVM + DraggableVM + DropTargetVM)
└─ 1vAIButton (ValidateDeckVM + GameActivityVM)
```

Les `UnitDeckSlotVM` et `AbilityDeckSlotVM` sont **sérialisés dans le prefab**,
pas créés dynamiquement.

---

## 6. Pièges

| Piège | Réalité |
|---|---|
| `RefreshViewModel` d'`EditDeckVM` fait quelque chose | vide |
| les slots sont créés dynamiquement | sérialisés |
| `OnDeckChanged` recharge les bindings | il ne fait que `Render3DUnits` |
| oublier `UpdateCameraFor3DUnitsIn2DUI` | unités 3D invisibles |
| drag & drop d'unité | non implémenté (passer par l'écran de sélection) |
| `OnUnitDeckSlotClicked` = `OnSelectSlot` | il ouvre l'achat si verrouillé |

## 7. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183CDCB90 0x183CDCFB0 0x183CDD350 0x183CDD740
python -u il2cpp_disasm.py 0x183CDBEB0 0x183CDBFE0 0x183CEF080 0x183CEF9B0 0x183CD9B40
```

Voir aussi : [08](08_scene_preview.md), [07](07_rendu_3d_ui.md),
`../06_ui_edit_deck.md`.