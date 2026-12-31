# 09 — Collection, récompenses et points d'entrée cosmétiques

**Rôle** : documenter **où** les cosmétiques apparaissent hors de l'écran de
sélection : menu principal, profil, collection, boutique, battlepass, FTUE,
post-partie, rewarded. C'est la fiche « par où entre le joueur ».

---

## 1. Entrées directes vers `SelectCosmeticScreen`

| Écran | Élément | Slot ouvert | Preuve |
|---|---|---|---|
| `MainMenu` (id `1`) | `Avatar` | `6` (`ProfileAvatar`) | `MainMenu.prefab` |
| `PlayerProfileScreen` (id `13`) | `Avatar` | `6` | `PlayerProfileScreen.prefab` |
| `SelectCosmeticScreen` (id `12`) | onglets emote `EmoteItemSlot_1..4` | `9`,`10`,`11`,`12` | `SelectCosmeticScreen.prefab` |

Chaque entrée est un `CosmeticsSlotItemVM` dont `SelectCosmeticScreenLink`
contient :

```yaml
PrefabKey: {_id: 12}
Model:
  type: {class: SelectCosmeticModel, ns: Uncapped.UI, asm: RGame}
  data:
    Slot: {_id: 6}
    Filter: 0
```

```csharp
public void GoToSelectCosmeticScreen()
    => _menuFlowController.TravelToScreen(SelectCosmeticScreenLink);
```

> `CosmeticSlotItem.prefab` et `EmoteItemSlot.prefab` sont les prefabs sources
> de `CosmeticsSlotItemVM` ; `EmoteItemSlot` sert aussi d'onglet interne à
> l'écran 12.

---

## 2. `PlayerProfileScreen` (id `13`)

`UISelfPlayerProfile` (script `-1984774029`? non : `UISelfPlayerProfile`) affiche
le profil du joueur : avatar, bannière, couleur d'armée, emotes.

Points d'entrée :

- `Avatar` → `SelectCosmeticScreen` slot 6 ;
- bannière → un `CosmeticsSlotItemVM` slot 7 (selon le prefab) ;
- emotes → les 4 slots 9–12.

Voir le prefab `PlayerProfileScreen.prefab` pour les `CosmeticsSlotItemVM`
enfants.

---

## 3. `CollectionScreen` (id `54`) et `CollectionUnitInfoScreen` (id `53`)

Ces écrans sont la **collection d'unités**, pas la collection de cosmétiques :

```csharp
public class UICollectionScreen : ViewModel, IInjectMenuDependencies
{
    [SerializeField] private UnitCollectionSlotAndTab[] _unitCollectionSlotAndTabs;
    private CollectionUnitsBySlot[] _unitCollectionSlots;
    private FilterCollectionUnits _filter;
    private IUIObjectPool _pool;
    private IStaticGameDataProvider _staticGameDataProvider;
    private SignalRouter _signalRouter;
}
```

`CollectionUnitInfoScreen` affiche le détail d'une unité et utilise
`UnitPreviewVM` + `UnitPreviewRT` (aperçu 3D du Hangar). Les cosmétiques de
l'unité (skins) y sont accessibles via les `CosmeticSlotUnitKey`.

```text
CollectionScreen
  └─ Collection_UnitItem (55)
       └─ OnUnitClicked -> CollectionUnitInfoScreen (53)
            └─ UnitPreviewVM -> MenuSceneManager -> UnitPreviewRT
```

---

## 4. Boutique, battlepass et récompenses

| Écran | Prefab | Composant cosmétique |
|---|---|---|
| `ShopMainScreen` (id `19`) | `ShopMainScreen.prefab` | `CosmeticItemPreview`, `CosmeticItemVM` |
| `BattlepassMainScreen` (id `40`) | `BattlepassMainScreen.prefab` | `CosmeticItemPreview`, `CosmeticVideoPreviewVM`, `EmoteDisplayVM` |
| `FTUERewardsScreen` | `FTUERewardsScreen.prefab` | `CosmeticItemPreview` |
| `FTUE_UnitChoiceDialog` | `FTUE_UnitChoiceDialog.prefab` | `UnitPreviewImage` (UnitPreviewRT) |
| `PostGame_BattlepassRewardsScreen` | `PostGame_BattlepassRewardsScreen.prefab` | 6 `Unit3DPreview*` + `Cosmetic3DPreview` |
| `PostGame_FTUEUnitRevealScreen` | … | `Unit3DPreview*` |
| `Menu_TwitchRewardDialog` | … | `CosmeticItemPreview` |
| `CosmeticItemPreview` | prefab | `CosmeticItemPreviewVM` |

`CosmeticItemRewardPreview` (ids `81`, `120`, `130`) est une carte de
récompense qui porte un `CosmeticItemVM`.

```text
RewardItemPreview
  └─ CosmeticItemRewardPreview (81/120/130)
       └─ CosmeticItemVM -> sprite / matériau / animation
```

---

## 5. Cosmétiques dans le deck et le lobby

| Contexte | Composant | Cosmétique |
|---|---|---|
| `EditDeckScreen` | `EditDeckVM.Render3DUnits` | couleur d'armée équipée |
| `SelectArmyColorPreviewUnitVM` | aperçu | couleur d'armée + skin d'unité |
| `ArrangedTeamFriendItem` | `CosmeticItemVM` (`PlayerBannerItem`, `Avatar`) | bannière / avatar des coéquipiers |
| `UIPlayerDeck` | HUD | couleur d'armée en partie |

Voir [`../deck_unite/08_apercu_3d_dans_ui.md`](../deck_unite/08_apercu_3d_dans_ui.md)
et [`../HDRP/05_menus_et_ui.md`](../HDRP/05_menus_et_ui.md).

---

## 6. Flux d'ouverture

```text
MainMenu
  └─ Avatar (CosmeticsSlotItemVM, slot 6)
       └─ GoToSelectCosmeticScreen()
            └─ SelectCosmeticScreen (12)
                 ├─ onglets emote (9..12)
                 ├─ grille (conteneur 2 = avatar)
                 └─ CosmeticItemPreview
                      ├─ 2D (matériau/sprite)
                      ├─ 3D (Hangar -> UnitPreviewRT)
                      └─ vidéo (VideoPlayer -> CosmeticPreviewRT)

PlayerProfileScreen
  └─ Avatar / bannière / emotes -> même écran 12
```

---

## 7. Recette : ajouter une entrée

1. créer un `CosmeticsSlotItemVM` dans l'écran (prefab `CosmeticSlotItem`) ;
2. renseigner `Category` (le slot visé) et `SelectCosmeticScreenLink` :
   `PrefabKey = 12`, `Model = new SelectCosmeticModel(slot, FilterCosmetics.All)` ;
3. vérifier que `CosmeticsSlotItemVM.RefreshViewModel` trouve l'item équipé ;
4. câbler `GoToSelectCosmeticScreen` sur le bouton.

```csharp
[SerializeField] private CosmeticsSlotItemVM _cosmeticSlot;
[SerializeField] private Button _button;

void Awake()
{
    _cosmeticSlot.Model = new CosmeticsSlotItemModel(cosmetics, slot);
    _button.onClick.AddListener(_cosmeticSlot.GoToSelectCosmeticScreen);
}
```

---

## 8. Pièges

| Piège | Réalité |
|---|---|
| `CollectionScreen` = cosmétiques | c'est la collection d'**unités** |
| chercher un écran de collection cosmétique | il n'y en a pas ; c'est `SelectCosmeticScreen` |
| oublier `SelectCosmeticScreenLink` | le bouton ne navigue pas |
| utiliser `PrefabKey = 144` (battlepass) | l'écran cosmétique est `12` |
| croire que l'avatar du menu ouvre un écran différent | c'est l'écran `12` slot 6 |
| oublier `UnitPreviewRT` dans `CollectionUnitInfoScreen` | unité invisible |

## 9. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets'
Select-String -Path 'MainMenu.prefab' -Pattern 'SelectCosmeticScreenLink' -Context 0,12
Select-String -Path 'PlayerProfileScreen.prefab' -Pattern 'SelectCosmeticScreenLink' -Context 0,12
Select-String -Path 'SelectCosmeticScreen.prefab' -Pattern 'SelectCosmeticScreenLink' -Context 0,12
```

Voir aussi : [05](05_ui_selection_cosmetic.md), [06](06_apercu_et_rendu.md),
`fonctions/07_collection_et_entrees.md`.