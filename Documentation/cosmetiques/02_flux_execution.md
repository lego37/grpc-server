# 02 — Flux d'exécution

**Rôle** : décrire l'ordre réel dans lequel les composants cosmétiques sont
créés, chargés et utilisés, et à quoi sert chaque étape.

Adresses = VA (`0x18…`). Voir [00](00_sources_et_preuves.md) §2.1.

---

## 1. Vue d'ensemble

```text
C0  Boot / tables
C1  AccountService.Init (abonnements login)
C2  Login → LoadProfileData → CosmeticsUtils.LoadFromProto
C3  Ouverture collection / catégories
C4  Ouverture SelectCosmeticScreen
C5  RefreshViewModel : filtre → tri → pager
C6  Sélection d'un item → CosmeticItemPreviewVM
C7  Équipement → Cosmetics.EquipCosmeticAsset → SaveCosmetic
C8  Aperçu 3D (armée/skin) → Hangar → UnitPreviewRT
C9  En jeu : emotes / sprays / couleurs d'armée
C10 Release
```

---

## 2. C0 — Boot et tables

`RGameInit` charge les tables `StaticTables`, dont :

- `CosmeticSlotLabelTable`, `CosmeticSlotTable`, `CosmeticItemTable`,
  `CosmeticDefinition` (assets), `AllArmyColors`.

`StaticTables.GetElement<CosmeticSlot>(id)` et
`GetElement<CosmeticItem>(id)` sont les accès de base.

> Les tables sont des `ScriptableObject` Addressables ; elles sont chargées au
> boot, avant tout écran cosmétique. Voir
> [`../ui_menus/services/02_tables_de_donnees.md`](../ui_menus/services/02_tables_de_donnees.md).

---

## 3. C1 — `AccountService.Init` (`0x183E29900`)

`Init(IMenuDependenciesProvider)` s'abonne aux événements du front :

```text
FrontServer.LoginResponse              += OnLoginResponseSuccess
FrontServer.ReconcileProgressionResponse += OnReconcileProgression
FrontServer.ServiceEventNotification   += OnServiceEvent
FrontServer.FreeUnitRotationChanged    += OnFreeUnitRotationChanged
...
```

`_cosmetics` est l'instance partagée (`RGameSingleton.Cosmetics`).

---

## 4. C2 — `AccountService.LoadProfileData` (`0x183E2CE60`)

**Séquence prouvée** :

```text
Debug.Log("[Account] Loading ProfileCache with new payload.")
ProfileCache = payload
// decks
pour chaque Deck proto : Deck.FromProto(...) ; CopyFromDeck ; validation
// cosmétiques
CosmeticsUtils.LoadFromProto(payload.CosmeticLoadout, _cosmetics, _clientConfig)
si _cosmetics.TryResetInvalidCosmeticsToDefault() :
    FrontServer.SaveCosmeticLoadout(CosmeticsUtils.ToProto(_cosmetics, _clientConfig))
// abonnement
_cosmetics.Changed += FrontServer.SaveCosmetic
// couleur d'armée déterministe si tutoriel non terminé
```

```csharp
CosmeticsUtils.LoadFromProto(profile.CosmeticLoadout, _cosmetics, _clientConfig);
if (_cosmetics.TryResetInvalidCosmeticsToDefault())
{
    _frontServer.SaveCosmeticLoadout(
        CosmeticsUtils.ToProto(_cosmetics, _clientConfig));
}
_cosmetics.Changed += _frontServer.SaveCosmetic;
```

`CosmeticsUtils.LoadFromProto` (`0x183CC05B0`) mappe les 12 champs proto vers
les 12 `IntKey<CosmeticSlot>` de `ClientGlobalConfigDefinition` et appelle
`Cosmetics.EquipCosmeticAsset` pour chacun.

> Le profil est **serveur** : aucun cosmétique n'est écrit dans
> `gameconfig-localuser.toml`. Voir [04](04_persistance_et_compte.md).

---

## 5. C3 — Collection et catégories

`CollectionScreen` (id `54`) et `CollectionUnitInfoScreen` (id `53`) exposent la
collection. Chaque catégorie est un `CosmeticsSlotItemVM` :

```text
CosmeticsSlotItemVM.Initialize()
CosmeticsSlotItemVM.RefreshViewModel()
    Category = Model.Category
    si _cosmetics.TryGetEquippedCosmetic(Category, out item) :
        _equippedItemVM.Model = new CosmeticItemModel(item)
```

`GoToSelectCosmeticScreen()` (`0x183B69300`) navigue via
`SelectCosmeticScreenLink` (id `12`).

---

## 6. C4 — `SelectCosmeticScreen` / `SelectCosmeticVM`

**Identité** : `UIPrefabTable` id `12`, script `-1984774029`, canvas `Popup`.

`SelectCosmeticVM.Initialize` (`0x183CA3E70`) :

```text
_signalRouter.Subscribe<CosmeticChangedEvent>(OnCosmeticsChanged)
_signalRouter.Subscribe<SelectCosmeticItemSignal>(OnSelectItem)
_signalRouter.Subscribe<CosmeticSlotSelectedSignal>(OnCosmeticSlotSelected)
_signalRouter.Subscribe<ConfirmSelectCosmeticItemSignal>(OnSelectAndConfirm)
_dragAndDrop.RegisterCallbacks(OnDragAndDrop)
InitializeBindings(false)
```

### 6.1 `Model`

`SelectCosmeticModel { IntKey<CosmeticSlot> Slot; FilterCosmetics Filter; }`.

`FilterCosmetics` : `All = 0`, `Owned = 1`, `Unowned = 2`.

---

## 7. C5 — `SelectCosmeticVM.RefreshViewModel` (`0x183CA4AD0`)

**Séquence prouvée** :

```text
Slot = Model.Slot
SlotLabel = StaticTables.GetElement<CosmeticSlot>(Slot).Label
Filter = Model.Filter
_selectCosmeticItems.Clear()
pour chaque CosmeticItem de CosmeticItemTable :
    definition = item.Definition
    si !slot.FilterItem(definition) : continuer
    si !PassesOwnershipFilter(definition.EntitlementKey) : continuer
    model = new SelectCosmeticItemModel(item)
    model.CacheEntitlementData()
    _selectCosmeticItems.Add(model)
_selectCosmeticItems.Sort(SelectCosmeticItemComparer.GetInstance())
container = _itemContainers[_itemContainersIndex]
_selectCosmeticPagerVM.Model = new SelectCosmeticPagerModel(container, _selectCosmeticItems)
si _cosmetics.TryGetEquippedCosmetic(Slot, out item) :
    _equippedCosmeticItemVM.Model = new CosmeticItemModel(item)
UpdateEquippedItem()
UpdateDraggableItems()
```

`PassesOwnershipFilter(entitlementKey)` (`0x183CA5D00`) combine `Filter`
(`Owned`/`Unowned`) et `SteamInventory.IsOwned`.

### 7.1 Choix du conteneur

Le champ `_itemContainersIndex` est dérivé de la **catégorie** par le
transformeur `Category->ItemContainersIndex` :

| Slot (`CosmeticSlot`) | Index | Prefab de carte |
|---|---:|---|
| `7` (ProfileBanner) | 1 | `28` `SelectCosmeticBannerItem` |
| `6` (ProfileAvatar) | 2 | `86` `SelectCosmeticAvatarItem` |
| `9`,`10`,`11`,`12` (Emotes) | 3 | `116` `SelectCosmeticEmoteItem` |
| tout le reste | 0 | `30` `SelectCosmeticItem` |

`_itemContainers` (prefab `SelectCosmeticScreen`) :

```text
[0] PrefabType 30   (generic)
[1] PrefabType 28   (banner)
[2] PrefabType 86   (avatar)
[3] PrefabType 116  (emote)
```

---

## 8. C6 — Sélection d'un item

```text
SelectCosmeticItemVM.OnSelect()            -> SelectCosmeticItemSignal(item)
SelectCosmeticVM.OnSelectItem(signal)      -> _selectedCosmeticItem = item
                                             UpdateSelectedItem()
SelectCosmeticItemVM.OnSelectAndConfirm()  -> ConfirmSelectCosmeticItemSignal(item)
SelectCosmeticVM.OnSelectAndConfirm(sig)   -> si SteamInventory.IsOwned : EquipCosmetic(...)
```

`UpdateSelectedItem` (`0x183CA6170`) marque `IsSelected`, met à jour
`HasSelectedItem` et `CurrentEquipState`.

`UpdateEquippedItem` (`0x183CA5690`) marque `IsEquipped` sur la carte équipée.

---

## 9. C7 — Équipement

`SelectCosmeticVM.OnEquipSelectedItem` (`0x183CA4840`) :

```text
si SteamInventory.IsOwned(_selectedCosmeticItem.Definition.EntitlementKey) :
    EquipCosmetic(_selectedCosmeticItem, Slot)
```

`EquipCosmetic(item, slot)` (`0x183CA65E0`) :

```text
si TryGetEquippedCosmetic(slot, out current) et current == item : (déjà équipé)
// gérer les slots partageant le même label (ex. emotes 9..12)
si un autre slot du même label équipe item :
    Cosmetics.EquipCosmeticAsset(autreSlot, default)
Cosmetics.EquipCosmeticAsset(slot, item)
Trigger(_onEquipCosmetic, UIEventContextData)
```

`Cosmetics.EquipCosmeticAsset` (`0x183CBFCB0`) :

```text
previous = GetEquippedCosmetic(slot)
remplacer / ajouter SavedCosmetic(slot, item)
Changed?.Invoke(new CosmeticChangedEvent(slot, previous, item))
```

`CosmeticChangedEvent` déclenche :

1. `SelectCosmeticVM.OnCosmeticsChanged` → `UpdateEquippedItem` ;
2. `FrontServerIntegration.SaveCosmetic` (`0x183E40D00`) →
   `CosmeticLoadout` → `SaveCosmeticLoadoutRequest` ;
3. `SendBIClientCosmeticsModifiedTelemetry`.

---

## 10. C8 — Aperçu

`CosmeticItemPreviewVM.PreviewCosmeticItem(item)` (`0x183C9FE00`) route selon
les métadonnées :

```text
SetupPortraitAndBannerPreviewVM   // sprite + matériau
SetupArmyColorPreviewVM           // SelectArmyColorPreviewUnitVM (Hangar)
SetupSprayPreviewVM               // matériau + sprite
UpdateUnitCosmeticPreviewVM       // skin d'unité (Hangar)
UpdateEmoteCosmeticPreviewVM      // EmoteDisplayVM
UpdateVideoPreviewVM              // VideoPlayer -> CosmeticPreviewRT
```

`SelectArmyColorPreviewUnitVM.UpdateUnitPreview` (`0x183C9F0D0`) et
`SelectUnitCosmeticPreviewVM.UpdateUnitPreview` (`0x183CA79A0`) appellent
`IMenuSceneManager.ShowPreview(this, UnitPreviewParameters)` : la scène
**Hangar** (`RGameMenuScene`) rend l'unité dans `UnitPreviewRT`.

`CosmeticVideoPreviewVM` charge un `VideoClip` (Addressables), l'assigne au
`VideoPlayer`, et `Play()` → `CosmeticPreviewRenderTexture`.

Voir [06](06_apercu_et_rendu.md).

---

## 11. C9 — En jeu

```text
UICosmeticAbilities (sélecteur)
  -> UIPerformEmoteButton.PerformEmote()
       -> EmoteSignal
       -> EmoteSystem.TriggerEmote(signal)
            -> GetArmyEmote(armyId, index)
            -> EmoteDisplayVM.Show()

SpraySystem.OnSpray(SpraySignal)
  -> GetSprayTemplate(player)
  -> SprayGroundCaster / SprayFadeController
  -> GroundDecalController
```

`ArmyColorsManager` applique la couleur d'armée aux `MapArmyColors` au
`GameCreatedEvent` et sur `LocalArmyChangedSignal`.

Voir [07](07_couleurs_d_armee.md) et [08](08_emotes_et_sprays.md).

---

## 12. C10 — Release

`SelectCosmeticVM.Release` (`0x183CA4340`) désabonne les signaux, le drag & drop
et `Cosmetics.Changed`, puis `base.Release()`.

`CosmeticItemPreviewVM.Release` (`0x183C9FD30`) libère l'aperçu d'armée
(`ReleaseArmyColorPreviewVM`) et les VMs enfants.

---

## 13. Ordre résumé (checklist)

1. tables chargées avant tout écran ;
2. `AccountService.Init` avant le login ;
3. `LoadProfileData` avant d'ouvrir un écran cosmétique ;
4. `SelectCosmeticVM.Initialize` avant `RefreshViewModel` ;
5. `Slot`/`SlotLabel` avant le filtrage ;
6. `_itemContainersIndex` avant `SelectCosmeticPagerModel` ;
7. `TryGetEquippedCosmetic` avant de marquer `IsEquipped` ;
8. `SteamInventory.IsOwned` avant `EquipCosmetic` ;
9. `ShowPreview` après l'ouverture de l'écran contenant le `RawImage` ;
10. `VideoPlayer` après chargement du `VideoClip`.

---

## 14. Voir aussi

- Modèle : [03_modele_de_donnees.md](03_modele_de_donnees.md)
- Persistance : [04_persistance_et_compte.md](04_persistance_et_compte.md)
- UI : [05_ui_selection_cosmetic.md](05_ui_selection_cosmetic.md)
- Aperçu : [06_apercu_et_rendu.md](06_apercu_et_rendu.md)