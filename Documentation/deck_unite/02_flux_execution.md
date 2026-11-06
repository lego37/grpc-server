# 02 — Flux d'exécution

**Rôle** : décrire l'ordre réel dans lequel les composants du deck sont créés, initialisés et utilisés, et à quoi sert chaque étape. C'est la fiche qui répond à « pourquoi mon écran est vide » ou « pourquoi mon unité 3D n'apparaît pas ».

Les adresses sont des VA `0x18…` (voir [00](00_sources_et_preuves.md) §2.1).

---

## 1. Vue d'ensemble

```text
S0  Démarrage (RGameInit → RGameManagers)
S1  Construction du deck courant      ClientDeckSelector
S2  Ouverture de l'écran              flow graph → ShowUIObjectNode → EditDeckScreen
S3  Cycle de vie UI                   UIObject.Create → Initialize → TransitionIn
S4  Initialisation du deck            EditDeckVM.Initialize
S5  Slots                             DeckVM.Create / RefreshViewModel
S6  Détail d'un slot                  UnitDeckSlotVM.Initialize / RefreshViewModel
S7  Rendu 3D des slots                EditDeckVM.Render3DUnits
S8  Chargement d'une unité            UIUnit3DRenderer.LoadUnitAndCosmetics
S9  Affichage 3D                      UIUnit3DRenderer.ShowUnit → Unit3DRenderer.RenderUnit
S10 Sélection d'unité                 SelectDeckUnitVM
S11 Sauvegarde                        DeckSelector.SetDeck → LocalDeckStorage.Save
S12 Aperçu plein écran                UnitPreviewVM → MenuSceneManager.ShowPreview
```

---

## 2. S1 — Construction du deck courant

`ClientDeckSelector` est construit avec `IMenuDependenciesProvider` (constructeur `ClientDeckSelector(IMenuDependenciesProvider)`).

```text
ClientDeckSelector..ctor
  ├─ _localDeckStorage = LocalDeckStorage.Load()
  ├─ _accountService = deps.AccountService
  ├─ _staticGameDataProvider = deps.StaticGameDataProvider
  └─ SelectedDeck = GetSelectedDeck(clientConfig, localDeckStorage)
```

`LocalDeckStorage.Load()` (`0x183DAC3B0`) :

```text
VariableRegister.Instance
  → Variable.Get<object>(...)
  → JsonUtility.FromJson<object>(json)
```

`GetSelectedDeck(clientConfig, storage)` (`0x183CD0190`) :

```text
si storage.SelectedDeck != null et storage.SelectedDeck.IsEmpty == false :
    retourner storage.SelectedDeck
sinon :
    deck = new Deck { Name = "SelectedDeck" }
    si clientConfig.PremadeDecks.Length > 0 : deck.CopyFromDeck(clientConfig.PremadeDecks[0])
    sinon si storage.Decks.Count > 0          : deck.CopyFromDeck(storage.Decks[0])
    storage.SelectedDeck = deck
    LocalDeckStorage.Save()
    retourner storage.SelectedDeck
```

> Séquence prouvée par IL (`asm_tool dump uint32_test\RGame.dll ClientDeckSelector GetSelectedDeck`) : priorité `PremadeDecks[0]` puis `Decks[0]`, repli sur un deck vide nommé `"SelectedDeck"`, écriture + sauvegarde immédiates.

`ClientDeckSelector.OnDeckContentsChanged()` :

```text
LocalDeckStorage.Save()
DeckChanged?.Invoke()
```

`ClientDeckSelector.SetDeck(deck)` (`0x183CD03A0`) :

```text
SelectedDeck.CopyFromDeck(deck)   // copie dans l'instance existante
DeckChanged?.Invoke()
```

**Conséquence** : les ViewModels ne remplacent jamais `SelectedDeck` ; ils modifient l'instance et écoutent `DeckChanged`.

---

## 3. S2 — Ouverture de l'écran

`EditDeckScreen` est ouvert par le flow graph (`LoadoutScreen`, id `3`, canvas `5`), via `ShowUIObjectNode.OnEnter` → `ShowUIObject.Show(pool)`. Voir [`../ui_menus/03_flow_graph.md`](../ui_menus/03_flow_graph.md) et [`../ui_menus/services/09_flow_graph_service.md`](../ui_menus/services/09_flow_graph_service.md).

```text
bouton "Deck" du MainMenu
  → ButtonId (ex. MainMenu/Deck)
  → MenuFlowController.TravelToScreen(...)
  → ShowUIObjectNode (ShowUIObject vers id 3, canvas 5)
  → UIPoolManager.TakeByKey(3, WorldLeft)
  → EditDeckScreen.prefab
```

Sans cockpit, `WorldLeft` retombe sur `UIMenuCanvas` ([`../ui_menus/services/12_canvas_et_rendu.md`](../ui_menus/services/12_canvas_et_rendu.md)).

---

## 4. S3 — Cycle de vie UI

Pour `UIObject` et `UILifecycleOwner` (voir [`../ui_menus/services/07_uilifecycleowner_et_viewmodels.md`](../ui_menus/services/07_uilifecycleowner_et_viewmodels.md)) :

```text
pool.TakeByKey(3, canvas)
  → UIObject.Inject(owner) + UILifecycleOwner.Create(...)
  → [ShowUIObject] UpdateSerializableModel(model)
  → UIObject.Initialize()
       → ICreateHandler.Create()      // une seule fois
       → IInitializeHandler.Initialize()
       → TransitionIn()               // UIContainer.InstantHide(false) + Show()
```

**Important** : `EditDeckVM.Initialize` n'est pas appelé par le pool ; il est appelé par le cycle de vie du prefab, une fois l'écran instancié.

---

## 5. S4 — `EditDeckVM.Initialize` (`0x183CDCB90`)

```text
EditDeckVM.Initialize()
  ├─ abonnement SelectUnitDeckSlotSignal   → OnSelectUnitDeckSlot
  ├─ abonnement ValueChangedArgs<bool>     → On3dUIChanged
  ├─ RegisterDragDropCallbacks(OnDragAndDropCompleted)
  ├─ abonnement IDeckSelector.DeckChanged  → OnDeckChanged
  ├─ InitializeBindings(false)             // base ViewModel
  ├─ Render3DUnits()                       // 8 slots
  └─ UpdateCameraFor3DUnitsIn2DUI()
```

Champs utilisés :

| Offset | Champ | Rôle dans l'init |
|---:|---|---|
| `0x60` | `_dragAndDropVM` | callbacks drag & drop |
| `0x68` | `_deckSelector` | `DeckChanged`, `SelectedDeck` |
| `0x70` | `_pool` | prefabs UI |
| `0x78` | `_menuFlowController` | navigation |
| `0x80` | `_signalRouter` | signaux |
| `0x88` | `_cosmetics` | couleurs d'armée |
| `0x90` | `_clientConfig` | config client |
| `0x98` | `_featureToggles` | UI 3D |
| `0xA0` | `_hdUICamera` | caméra HDRP UI |
| `0xA8` | `_menuSceneManager` | Hangar |
| `0xB0` | `_cameraController` | caméra |
| `0xB8` | `_unit3dRenderers` | 8 `UIUnit3DRenderer` |

`OnDeckChanged()` (`0x183CDD340`) fait **uniquement** `Render3DUnits()`. Les bindings se rafraîchissent par les ViewModels de slot.

---

## 6. S5 — `DeckVM` (`0x183CDBEB0`, `0x183CDBFE0`)

```text
DeckVM.Create()
  → base.Create()                      // ViewModel
DeckVM.RefreshViewModel()
  → new UnitDeckSlotModel(i, Deck)  ×8
  → new AbilityDeckSlotModel(i, Deck) ×4
  → (les VM enfants sont sérialisés dans le prefab)
```

`DeckVM` expose `UnitDeckSlotVMs` et `AbilitySlotVMs`. `EditDeckVM._deckVM` les pilote.

`DeckVM.CopyDeck()` / `CopyFromDeck` sert à dupliquer un deck (rotation, recommandation).

---

## 7. S6 — `UnitDeckSlotVM` (`0x183CEF080`, `0x183CEF9B0`)

`Initialize` :

```text
abonnements :
  PointerStartHoverActiveAbilitySignal → OnPointerStartHoverActiveAbility
  PointerStopHoverActiveAbilitySignal  → OnPointerStopHoverActiveAbility
  PointerEndHoverUnitDeckSlotSignal    → OnPointerEndHoverUnitDeckSlot
InitializeBindings(false)
```

`RefreshViewModel` (`0x183CEF9B0`) :

```text
unitType = Model.UnitType
entityConfig = StaticGameDataProvider.GetEntityConfig(unitType)
hotkey = PanelSlotToInputActionIntKey(InputActionPanelType, slotIndex) → HotkeyBindingItemModel
slotVisuals = UnitSlotClientConfig.GetSlotVisuals(DeckSlotFlags)
HasUnit = ...
SlotSprite = slotVisuals.Sprite
SlotName = slotVisuals.Name
SlotHasNewUnits = AnyNewUnitsInSet(Deck.GetValidUnitsForSlot(slotIndex, ...))
IsUnitValidForSlot = Deck.ValidateSlot(slotIndex, ...)
AbilityModel = new AbilityModel(activeAbilityKey)
ButtonName = ...
UpdateToggle(entityConfig)
```

Ce que ça implique pour une reconstruction : **le slot dépend de trois sources** — `Deck` (contenu), `GlobalConfig.DeckConfiguration`/`UnitDefinition._deckSlotFlags` (validité), `UnitSlotClientConfigDefinition` (visuel). Si l'une manque, le slot est vide ou faux.

---

## 8. S7 — `EditDeckVM.Render3DUnits` (`0x183CDD350`)

```text
Render3DUnits()
  si _clientConfig == null ou _cosmetics == null : return
  armyColor = _cosmetics.TryGetEquippedCosmetic(slotKey, out item) ? item : default
  pour i = 0 .. _unit3dRenderers.Length-1 :
      renderer = _unit3dRenderers[i]
      unitType = _deckSelector.SelectedDeck.Units[i]
      params = new UnitPreviewParameters {
          UnitType = unitType,
          ArmyColors = armyColor,
          CosmeticSkin = 0,
          UnitCosmeticEvents = null,
          ShouldPlayUnitVO = false
      }
      si !params.Equals(renderer._previewParams, false) :
          renderer._previewParams = params
          renderer.LoadUnitAndCosmetics()
```

**Prouvé par désassemblage** : le chemin du deck ne passe ni skin, ni events, ni VO ; seulement le type et la couleur d'armée équipée.

---

## 9. S8 — `UIUnit3DRenderer.LoadUnitAndCosmetics` (`0x183D3BD60`)

```text
LoadUnitAndCosmetics()
  unitType = _previewParams.UnitType
  AssetMemoryExtension.LoadUnitAsset(unitType, staticGameData, bucket,
                                     cosmeticEvents, armyColor, cache,
                                     onUnitFinishLoading)
  CheckDone(bucket, callback)
  callback → ShowUnit()      // voir S9
  si erreur → HideUnit()
```

`LoadUnitAsset` est détaillé en [10](10_chargement_unites_3d.md).

---

## 10. S9 — `UIUnit3DRenderer.ShowUnit` (`0x183D3C000`)

```text
ShowUnit()
  _unit3DRenderer.RenderUnit(_previewParams)
  appliquer rotation/position/échelle (UnitDefinition + Render3DUnitConfig)
  _unit3DRenderer.UpdateRenderUnitArmyColor(_previewParams)
  Timing.RunCoroutineLate(ShowUnitAtEndOfFrame())
```

`ShowUnitAtEndOfFrame` attend la fin de frame : la géométrie 3D doit être enregistrée avant que la caméra UI ne rende le canvas.

`Unit3DRenderer.RenderUnit` (`0x183D3D010`) :

```text
CleanupUnit()
unit = UnitPoolManager.UIPresentationTake(unitType, cosmeticEvents)
unit.EntityConfig = StaticGameData.GetEntityConfig(unitType)
unit.Initialize(entityConfig)
unit.TriggerAnimationsForState(EntityState...)
si Render3DUnitConfig.PresentationLabel != 0 :
    TriggerTimelineSingleLabelEventWithContextData(CachedLabel, contextData)
appliquer Layer / RenderingLayerMask / HologramMaterialSwaps / HideLabels
positionner dans _unitRoot
```

`CleanupUnit` (`0x183D3E090`) : `ResetShaderParams`, restaure les matériaux, `UnitPoolManager.Release(unit)`.

---

## 11. S10 — Sélection d'unité

```text
UnitDeckSlotVM.OnSelectSlot() / OnUnitDeckSlotClicked()
  → SelectUnitDeckSlotSignal
  → EditDeckVM.OnSelectUnitDeckSlot
  → MenuFlowController.TravelToScreen(SelectDeckUnitModel { DeckSlotIndex, Deck })
  → SelectDeckUnitScreen (id 7, Popup)
```

`SelectDeckUnitVM.Initialize` :

```text
model = SelectDeckUnitModel(deckSlotIndex, deck)
PopulateUnitGrid()
  → ClearGrid()
  → F = GlobalConfig.DeckConfiguration.Deck[deckSlotIndex]
       si F == 128 (WildAnyFoundry)  : AddSlot(Foundry=4, 128) puis AddSlot(AdvancedFoundry=8, 128)
       si F == 256 (WildAnyStarforge): AddSlot(Starforge=16, 256) puis AddSlot(AdvancedStarforge=32, 256)
       sinon                          : AddSlot(F, parent=0)   // une seule colonne
  → LayoutRebuilder.ForceRebuildLayoutImmediate(...)
  → pour chaque unité valide : carte SelectDeckUnitItemVM
  → OnUnitSelected(premier)
```

`PerformConfirm()` (`0x183CE7FA0`) :

```text
si slot vide : EquipUnit(unitType, slotIndex)
sinon         : SwapUnit(unitType, slotIndex)
```

`EquipUnit` (`0x183CE83F0`) :

```text
Deck.ClearDuplicatesForUnitSlot(slotIndex)
Deck.UpdateUnitSlot(slotIndex, unitType)
Deck.AutoAssignAbilities(staticGameData, accountService)
DeckSelector.SetDeck(Deck)
Trigger(UIEventContextData)    // audio/événement
```

`RemoveUnit(slotIndex)` : vide le slot, réassigne les abilities, sauvegarde.

---

## 12. S11 — Sauvegarde

```text
Deck.UpdateUnitSlot / UpdateAbilitySlot
  → Deck.Changed?.Invoke()
  → ClientDeckSelector.OnDeckContentsChanged()
      → LocalDeckStorage.Save()
      → DeckChanged?.Invoke()
  → EditDeckVM.OnDeckChanged()
      → Render3DUnits()
```

`LocalDeckStorage.Save()` :

```text
json = JsonUtility.ToJson(storage, prettyPrint: false)
VariableRegister.Instance.GetVariable("decks").Set(json)
VariableRegister.Write(ConfigUser)   // TOML
```

Le fichier réel :

```toml
[account]
decks = "{\"SelectedDeck\":{\"_name\":\"SelectedDeck\",\"_units\":[{\"_id\":75},...],\"_activeAbilities\":[{\"_id\":9},{\"_id\":1},{\"_id\":0},{\"_id\":0}]},\"Decks\":[...]}"
```

Voir [04](04_persistance_et_comptes.md).

---

## 13. S12 — Aperçu plein écran (Hangar)

```text
UnitPreviewVM.PreviewUnit(unitType)
  → MenuSceneManager.ShowPreview(context, params)
      → TryGetPreviewInstanceIndex(GetInstanceID(context), out index)
      → LoadPreviewContent()
          → si scène non chargée : LoadPreviewScene()
              → Addressables.LoadSceneAsync(HangarScene.SceneAddress, Additive, true)
              → OnLoadPreviewSceneComplete
                  → GetRootComponentFromScene<UnitPreviewScene>()
                  → InjectAndCreate(scene, menuDeps, gameDeps)
                  → LoadUnitAndCosmetics()
          → sinon LoadUnitAndCosmetics()
              → AssetMemoryExtension.LoadUnitAsset(...)
              → CheckDone(bucket, TryShowContent)
  → TryShowContent()
      → UnitPreviewScene.RenderUnit(activeParams, forceUpdate: false)
```

`HidePreview(context)` retire l'entrée ; `HideAllPreviews()` vide la liste.

Voir [09](09_scene_hangar_et_preview_rt.md).

---

## 14. Ordre résumé (checklist)

1. `LocalDeckStorage.Load` avant tout affichage de deck.
2. `ClientDeckSelector.SelectedDeck` non nul avant `EditDeckScreen`.
3. `UILifecycleOwner.Create/Initialize` avant `EditDeckVM.Initialize`.
4. `InitializeBindings` avant `Render3DUnits`.
5. `AssetMemoryExtension.LoadUnitAsset` **avant** `UnitPoolManager.UIPresentationTake` (sinon prefab non chargé).
6. `Unit.Initialize(EntityConfig)` avant `TriggerAnimationsForState`.
7. `ShowUnitAtEndOfFrame` après le rendu de la géométrie.
8. `LocalDeckStorage.Save` après `Deck.Changed`, jamais avant.
9. `Addressables.LoadSceneAsync` (Hangar) avant `UnitPreviewScene.RenderUnit`.
10. `MenuSceneManager.ShowPreview` après l'ouverture de l'écran qui contient le `RawImage`.

---

## 15. Voir aussi

- Cartographie : [01_cartographie_stack.md](01_cartographie_stack.md)
- Modèle : [03_modele_de_donnees.md](03_modele_de_donnees.md)
- 3D UI : [08_apercu_3d_dans_ui.md](08_apercu_3d_dans_ui.md)
- Hangar : [09_scene_hangar_et_preview_rt.md](09_scene_hangar_et_preview_rt.md)
- Chargement : [10_chargement_unites_3d.md](10_chargement_unites_3d.md)