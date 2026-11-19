# 04 — Canvas, prefabs et catalogue

Dernière mise à jour : 30/10/2026.

Statut : **complet** pour les canvas et le catalogue. Les états `active`
sérialisés sont à recouper avec les ViewModels au runtime.

## 1. `CanvasType`

Enum `Uncapped.UI.CanvasType` (confirmé dans `RGame.dll` 2022) :

| Valeur | Nom | Racine résolue |
|---:|---|---|
| `0` | `Popup` | `UIPopupCanvas` |
| `1` | `Menu` | `UIMenuCanvas` |
| `2` | `Dialog` | `UIDialogCanvasLayer` |
| `3` | `Notification` | `UINotificationCanvas` |
| `4` | `WorldCenter` | `MenuSceneManager.GetWorldUIRoot` → repli `UIMenuCanvas` |
| `5` | `WorldLeft` | idem |
| `6` | `WorldRight` | idem |

`RGameSingleton.GetCanvasRoot` (désassemblage) :

```text
Popup        → +0xe8
Menu         → +0xc8
Dialog       → +0xd0
Notification → +0xf0
WorldCenter  → IMenuSceneManager.GetWorldUIRoot
WorldLeft    → IMenuSceneManager.GetWorldUIRoot
WorldRight   → IMenuSceneManager.GetWorldUIRoot
```

`MenuSceneManager.GetWorldUIRoot` cherche `_cockpitScene` et ses
`_uiConfigurations`. Si le cockpit n'est pas chargé, il retombe sur
`GetCanvasRoot(CanvasType.Menu)`, donc `UIMenuCanvas`.

Dans ce build, `CockpitScene.asset` (GUID
`12630cdcb4d0ab74288cf06f7e862d7f`) référence une scène absente
(`b0e7222a4cba37e4db5597f48c5ec133`) et le cockpit n'est pas chargé. **Tous
les canvas `World*` atterrissent donc dans `UIMenuCanvas`.**

## 2. Les canvas de `RGameManagers`

Tous les canvas sont enfants de `MainCanvas` (`GameObject` 9, `Transform` 47).

| `GameObject` | `Canvas` | Rendu | `PixelPerfect` | `SortingLayerID` | `SortingOrder` | Rôle |
|---|---|---|---:|---:|---:|---|
| `UIMenuCanvas` | 71 | `2` WorldSpace | 1 | `-1836496699` | 0 | menu, repli `World*` |
| `UIPopupCanvas` | 72 | `1` ScreenSpaceCamera | 1 | `-210785243` | 100 | dialogues simples, spinner |
| `UIDialogCanvasLayer` | 70 | `1` ScreenSpaceCamera | 1 | `-1592824631` | 25 | dialogues |
| `UINotificationCanvas` | 73 | `1` ScreenSpaceCamera | 1 | `1849449731` | 25 | notifications |
| `UIGameCanvas` | 69 | `1` ScreenSpaceCamera | 1 | `-975767789` | 0 | HUD en jeu |
| `UIOverlayCanvas` | 66 | `1` ScreenSpaceCamera | 1 | `1350700415` | 1000 | overlay |
| `UIPostGameCanvas` | 68 | `1` ScreenSpaceCamera | 0 | `-1836496699` | 0 | post-game |
| `UIGameScreenInputCanvas` | 65 | `1` ScreenSpaceCamera | 1 | `0` | 0 | entrées |
| `UIVideoPlayerCanvas` | 74 | `0` ScreenSpaceOverlay | 1 | `1350700415` | 999 | vidéo |
| `UIDebugCanvas` | 67 | `1` ScreenSpaceCamera | 1 | `1418010545` | 1000 | debug |

Les `RectTransform` des canvas screen-space ont une taille locale nulle dans le
YAML (ils sont pilotés par le `Canvas`). Seul `UIMenuCanvas` a une géométrie
locale explicite.

### 2.1 `UIMenuCanvas`

| Propriété | Valeur |
|---|---|
| `RectTransform` | `2086,9565 × 1173,913` |
| `m_LocalScale` | `0,07319689` |
| `m_LocalPosition` | `(0, 0, 100)` |
| `m_AnchoredPosition` | `(-0,14639378, -0,5123776)` |
| `m_AnchorMin` / `m_AnchorMax` | `(0,0)` / `(0,0)` |
| `m_Pivot` | `(0,5, 0,5)` |
| `Canvas.m_RenderMode` | `2` (World Space) |
| `Canvas.m_Camera` | `UI Camera` (fileID `50`) |
| `Canvas.m_PlaneDistance` | `100` |
| `Canvas.m_PixelPerfect` | `1` |
| `Canvas.m_SortingLayerID` | `-1836496699` |
| `Canvas.m_SortingOrder` | `0` |
| `Canvas.m_AdditionalShaderChannelsFlag` | `25` |
| `CanvasScaler.m_UiScaleMode` | `1` (`ScaleWithScreenSize`) |
| `CanvasScaler.m_ReferenceResolution` | `1920 × 1080` |
| `CanvasScaler.m_MatchWidthOrHeight` | `0,5` |
| `CanvasScaler.m_PresetInfoIsWorld` | `1` |
| `GraphicRaycaster` | présent |

## 3. `MainCanvas` et la caméra

- `MainCanvas` : `GameObject` 9, `Transform` 47, racine de scène.
- `UI Camera` : `GameObject` 12, `Camera` fileID 50, cible de
  `UIMenuCanvas`.
- Les canvas screen-space utilisent aussi cette caméra (ou la caméra de jeu,
  selon le canvas).

`MainCanvas` n'est pas un canvas UI : c'est un conteneur de transforms. Les
canvas UI sont ses enfants.

## 4. `UIPrefabTable`

### 4.1 Structure d'une entrée

Chaque entrée est un `UIPrefabType` (`IntegerElement<UIPrefabType,
UIPrefabTable>`) :

| Champ | Type | Rôle |
|---|---|---|
| `_id` | `uint` | clé entière |
| `UIPrefabAsset` | `AssetReferenceGameObject` | prefab Addressables |
| `UIObjectType` | `SerializableType` | type du `UIObject` racine |
| `TakeByType` | `bool` | autorise `Take<T>()` par type |
| `ManageLifecycleInEditor` | `bool` | cycle de vie en éditeur |
| `PoolInfo` | `PoolInformation` | `IsModal`, `DefaultCapacity`, `MaxSize`, `PrewarmAmount` |
| `DebugOnly` | `bool` | réservé au debug/cheats |

`PoolInformation` par défaut : `IsModal = true`, `DefaultCapacity = 1`,
`MaxSize = 1`, `PrewarmAmount = 0`.

`MainMenu` (id `1`) utilise `IsModal=1`, `DefaultCapacity=1`, `MaxSize=1`,
`PrewarmAmount=0`. `ModalConfirmVM` (id `121`) a `TakeByType=0` ; la plupart
des autres ont `TakeByType=1`.

### 4.2 Catalogue complet (131 entrées)

Les trous dans les ids (`5`, `20–24`, `26–27`, `32`, `46–47`, `60–66`, `68`,
`77`, `90–94`, `96`) correspondent à des entrées retirées ou non exportées.
Ils ne sont pas une erreur de décodage.

| id | Type | Prefab / adresse |
|---:|---|---|
| `1` | `Uncapped.UI.PlayScreenVM` | `Assets/RGame/Content/UI/Prefabs/Menu/MainMenu.prefab` |
| `2` | `Uncapped.UI.UIInGameContent` | `Assets/RGame/Content/UI/Prefabs/InGame/UIInGameContent.prefab` |
| `3` | `Uncapped.UI.EditDeckVM` | `Assets/RGame/Content/UI/Prefabs/Menu/EditDeck/EditDeckScreen.prefab` |
| `4` | `Uncapped.UI.UIOptionsMenu` | `Assets/RGame/Content/UI/Prefabs/OptionsMenu.prefab` |
| `6` | `Uncapped.UI.LoadSaveDeckVM` | `Assets/RGame/Content/UI/Prefabs/Menu/EditDeck/LoadSaveDeckPopup.prefab` |
| `7` | `Uncapped.UI.SelectDeckUnitVM` | `Assets/RGame/Content/UI/Prefabs/Menu/EditDeck/SelectDeckUnitScreen.prefab` |
| `8` | `Uncapped.UI.SelectDeckUnitItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/EditDeck/SelectDeckUnitItem.prefab` |
| `9` | `Uncapped.UI.ImportDeckVM` | `Assets/RGame/Content/UI/Prefabs/Menu/EditDeck/ImportDeckPopup.prefab` |
| `10` | `Uncapped.UI.SelectDeckUnitSlotGridVM` | `Assets/RGame/Content/UI/Prefabs/Menu/EditDeck/SelectDeckUnitSlotGrid.prefab` |
| `11` | `Uncapped.UI.UnitCounterItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/EditDeck/UnitCounters/UnitCounterItem.prefab` |
| `12` | `Uncapped.UI.SelectCosmeticVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Cosmetics/SelectCosmeticScreen.prefab` |
| `13` | `Uncapped.UI.UISelfPlayerProfile` | `Assets/RGame/Content/UI/Prefabs/Menu/Profile/PlayerProfileScreen.prefab` |
| `14` | `Uncapped.UI.SeasonStatsVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Profile/BadgeSeasonStatsItem.prefab` |
| `15` | `Uncapped.UIPlayMainScreen` | `Assets/RGame/Content/UI/Prefabs/Menu/Play/PlayMainScreen.prefab` |
| `16` | `Uncapped.UI.UIFriendsListMainScreen` | `Assets/RGame/Content/UI/Prefabs/Menu/FriendsList/FriendsListMainScreen.prefab` |
| `17` | `Uncapped.UI.MatchmakingStatusPanelVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Play/MatchmakingStatusPanel.prefab` |
| `18` | `Uncapped.UI.FriendVM` | `Assets/RGame/Content/UI/Prefabs/Menu/FriendsList/FriendItem.prefab` |
| `19` | `Uncapped.UI.ShopMainScreenVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/ShopMainScreen.prefab` |
| `25` | `Uncapped.UI.AbilityDeckSlotVM` | `Assets/RGame/Content/UI/Prefabs/Menu/EditDeck/AbilityDeckSlotDragPreview.prefab` |
| `28` | `Uncapped.SelectCosmeticItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Cosmetics/Banners/SelectCosmeticBannerItem.prefab` |
| `29` | `Uncapped.UI.SelectArmyColorPreviewUnitVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Cosmetics/SelectArmyColorPreviewUnitContainer.prefab` |
| `30` | `Uncapped.SelectCosmeticItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Cosmetics/SelectCosmeticItem.prefab` |
| `31` | `Uncapped.UI.HCPurchaseVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/Shop_HCPurchaseDialog.prefab` |
| `33` | `Uncapped.UI.UILootBoxInfoVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/Shop_LootBoxInfoDialog.prefab` |
| `34` | `Uncapped.UI.ShopItemPreviewScreenVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/ShopItemPreviewScreen.prefab` |
| `35` | `Uncapped.UI.UIShopOpenLootBoxVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/Shop_OpenLootBoxDialog.prefab` |
| `36` | `Uncapped.UI.ShopRewardConfirmationVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/Shop_RewardConfirmationDialog.prefab` |
| `37` | `Uncapped.UI.UIShopRewardSummaryVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/Shop_RewardSummaryDialog.prefab` |
| `38` | `Uncapped.UI.UIShopRewardUnlockVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/Shop_RewardUnlockDialog.prefab` |
| `39` | `Uncapped.UI.ShopPurchaseItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/Shop_PurchaseItemDialog.prefab` |
| `40` | `Uncapped.UI.BattlepassMainScreenVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Battlepass/BattlepassMainScreen.prefab` |
| `41` | `Uncapped.UI.UIBattlepassPurchaseLevelsVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Battlepass/Battlepass_PurchaseLevelsDialog.prefab` |
| `42` | `Uncapped.UI.DeckRotationVM` | `Assets/RGame/Content/UI/Prefabs/Menu/EditDeck/SeasonChange/DeckRotationDialog.prefab` |
| `43` | `Uncapped.UI.UIBattlepassSeasonEndVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Battlepass/Battlepass_SeasonEndDialog.prefab` |
| `44` | `Uncapped.UI.UIBattlepassSeasonWelcomeVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Battlepass/Battlepass_SeasonWelcomeDialog.prefab` |
| `45` | `Uncapped.UI.UIBattlepassSkipUnitTutorialVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Battlepass/Battlepass_SkipUnitTutorialDialog.prefab` |
| `48` | `Uncapped.UIUncappedTVMainScreen` | `Assets/RGame/Content/UI/Prefabs/Menu/UncappedTV/UncappedTVMainScreen.prefab` |
| `49` | `Uncapped.UI.RewardItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/Shop_PreviewItem.prefab` |
| `50` | `Uncapped.UI.ProvingGroundsScreenVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Play/FTUERewardsScreen.prefab` |
| `51` | `Uncapped.UILeaderboardScreen` | `Assets/RGame/Content/UI/Prefabs/Menu/Leaderboard/LeaderboardScreen.prefab` |
| `52` | `Uncapped.UI.ModalConfirmVM` | `Assets/RGame/Content/UI/Prefabs/ModalConfirmVM.prefab` |
| `53` | `Uncapped.UI.UICollectionUnitInfoScreen` | `Assets/RGame/Content/UI/Prefabs/Menu/Collection/CollectionUnitInfoScreen.prefab` |
| `54` | `Uncapped.UICollectionScreen` | `Assets/RGame/Content/UI/Prefabs/Menu/Collection/CollectionScreen.prefab` |
| `55` | `Uncapped.CollectionUnitItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Collection/Collection_UnitItem.prefab` |
| `56` | `Uncapped.UI.RewardItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/Shop_RewardItem.prefab` |
| `57` | `Uncapped.UI.UIQuestsDailyWeeklyDialog` | `Assets/RGame/Content/UI/Prefabs/Menu/Play/Quests_DailyWeeklyDialog.prefab` |
| `58` | `Uncapped.UI.ProgressionRewardItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Battlepass/Progression_TrackItem.prefab` |
| `59` | `Uncapped.UI.ProgressionPageButtonVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Battlepass/BattlePassPageButton.prefab` |
| `67` | `Uncapped.UI.ModalConfirmVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Common_ConnectionDialog.prefab` |
| `69` | `Uncapped.UI.UIDebugContent` | `Assets/RGame/Content/UI/Prefabs/Debug/UIDebugContent.prefab` |
| `70` | `Uncapped.UI.UIShopBPPurchaseVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/Shop_PurchaseBattlepassDialog.prefab` |
| `71` | `Uncapped.UI.BattlePassItemConfirmationVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Battlepass/BattlePass_ItemConfirmationDialog.prefab` |
| `72` | `Uncapped.UI.MatchResultVM` | `Assets/RGame/Content/UI/Prefabs/Menu/PostGame/PostGame_MatchResultScreen.prefab` |
| `73` | `Uncapped.UI.ShopRewardSummaryItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/Shop_RewardSummaryItem.prefab` |
| `74` | `Uncapped.UI.BattlepassPostGameVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Battlepass/PostGame_BattlepassRewardsScreen.prefab` |
| `75` | `Uncapped.UI.PostGameLevelUpNoticeVM` | `Assets/RGame/Content/UI/Prefabs/Menu/PostGame/PostGame_LootBoxEarnedDialog.prefab` |
| `76` | `Uncapped.UI.ProvingGroundsMatchResultController` | `Assets/RGame/Content/UI/Prefabs/Menu/PostGame/PostGame_FTUEUnitRevealScreen.prefab` |
| `78` | `Uncapped.UI.LeaguePromotionVM` | `Assets/RGame/Content/UI/Prefabs/Menu/PostGame/PostGame_LeaguePromotionScreen.prefab` |
| `79` | `Uncapped.UI.UILoadingScreen` | `Assets/RGame/Content/UI/Prefabs/Menu/Play/LoadingScreen.prefab` |
| `80` | `Uncapped.UI.ShopProbabilityItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/Shop_ProbabilityItem.prefab` |
| `81` | `Uncapped.CosmeticItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/RewardItemPreview/IconPreview/CosmeticItemRewardPreview.prefab` |
| `82` | `Uncapped.UI.UnitVM` | `Assets/RGame/Content/UI/Prefabs/Menu/RewardItemPreview/IconPreview/UnitRewardPreview.prefab` |
| `83` | `Uncapped.UI.LootboxPreviewVM` | `Assets/RGame/Content/UI/Prefabs/Menu/RewardItemPreview/IconPreview/LootboxRewardPreview.prefab` |
| `84` | `Uncapped.UI.BundlePreviewVM` | `Assets/RGame/Content/UI/Prefabs/Menu/RewardItemPreview/IconPreview/BundleRewardPreview.prefab` |
| `85` | `Uncapped.UI.CurrencyPreviewVM` | `Assets/RGame/Content/UI/Prefabs/Menu/RewardItemPreview/IconPreview/CurrencyRewardPreview.prefab` |
| `86` | `Uncapped.SelectCosmeticItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Cosmetics/SelectCosmeticAvatarItem.prefab` |
| `87` | `Uncapped.UI.UIFriendsListArrangedTeamDialog` | `Assets/RGame/Content/UI/Prefabs/Menu/FriendsList/FriendsList_ArrangedTeamDialog.prefab` |
| `88` | `Uncapped.UI.PurchaseUnitVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/Shop_PurchaseUnitDetailsDialog.prefab` |
| `89` | `Uncapped.UI.SimpleDialogVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Common_SimpleDialog.prefab` |
| `95` | `Uncapped.UI.CustomGameStatusPanelVM` | `Assets/RGame/Content/UI/Prefabs/Menu/CustomGame/CustomGameStatusPanel.prefab` |
| `97` | `Uncapped.UI.CustomGameMainScreenVM` | `Assets/RGame/Content/UI/Prefabs/Menu/CustomGame/CustomGameMainScreen.prefab` |
| `98` | `Uncapped.UI.LobbyMemberVM` | `Assets/RGame/Content/UI/Prefabs/Menu/CustomGame/CustomGameLobbyMember_Draggable_Player.prefab` |
| `99` | `Uncapped.UI.LobbyMemberVM` | `Assets/RGame/Content/UI/Prefabs/Menu/CustomGame/CustomGameLobbyMember_Draggable_Spectator.prefab` |
| `100` | `Uncapped.UI.LobbyMemberVM` | `Assets/RGame/Content/UI/Prefabs/Menu/CustomGame/CustomGameLobbyMember_DragPreview.prefab` |
| `101` | `Uncapped.UI.CustomGameInvitePlayerVM` | `Assets/RGame/Content/UI/Prefabs/Menu/CustomGame/CustomGame_InvitePlayerDialog.prefab` |
| `102` | `Uncapped.UI.CustomGameInvitePlayerItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/CustomGame/CustomGame_InvitePlayerItem.prefab` |
| `103` | `Uncapped.UI.IngameMusicTrackVM` | `Assets/RGame/Content/UI/Prefabs/Options/OptionsItem_MusicTrack.prefab` |
| `104` | `Uncapped.TutorialBotMatchScreenVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Play/FTUE_TutorialBotMatchDialog.prefab` |
| `105` | `Uncapped.UI.RewardGrantedDialogVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Play/Play_RewardGrantDialog.prefab` |
| `106` | `Uncapped.UI.FocusFireConfirmModalVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Play/FocusFireConfirmModal.prefab` |
| `107` | `Uncapped.UI.SpinnerDialogVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Common_SpinnerDialog.prefab` |
| `108` | `Uncapped.UI.LeagueInfoDialogVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Play/Play_LeagueInfoDialog.prefab` |
| `109` | `Uncapped.UI.PurchaseProcessingVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Shop/Shop_PurchaseProcessingConfirmDialog.prefab` |
| `110` | `Uncapped.UI.BreakingNewsDialogVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Menu_BreakingNewsDialog.prefab` |
| `111` | `Uncapped.UI.SelectArmyColorPreviewUnitVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Cosmetics/SelectArmyColorPreviewUnitContainer_BP.prefab` |
| `112` | `Uncapped.UI.QuestItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Play/Quests_DailyQuestItem.prefab` |
| `113` | `Uncapped.UI.QuestItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Play/Quests_WeeklyQuestItem.prefab` |
| `114` | `Uncapped.UI.QuestItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Play/Quests_PostGameDailyQuestItem.prefab` |
| `115` | `Uncapped.UI.QuestItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Play/Quests_PostGameWeeklyQuestItem.prefab` |
| `116` | `Uncapped.SelectCosmeticItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Cosmetics/Emotes/SelectCosmeticEmoteItem.prefab` |
| `117` | `Uncapped.UI.BundleItemPreviewVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Battlepass/ProgressionBundleListItem.prefab` |
| `118` | `Uncapped.UI.ProgressionRewardItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Battlepass/Progression_TrackItem_PostGame.prefab` |
| `119` | `Uncapped.SelectCosmeticItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Cosmetics/Emotes/SelectCosmeticEmoteItem_DragPreview.prefab` |
| `120` | `Uncapped.CosmeticItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/RewardItemPreview/IconPreview/CosmeticItemRewardPreview_PostGame.prefab` |
| `121` | `Uncapped.UI.ModalConfirmVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Common_RejoinGameDialog.prefab` |
| `122` | `Uncapped.UI.CurrencyPreviewVM` | `Assets/RGame/Content/UI/Prefabs/Menu/RewardItemPreview/IconPreview/CurrencyRewardPreviewPreview_PostGame.prefab` |
| `123` | `Uncapped.UI.UnitVM` | `Assets/RGame/Content/UI/Prefabs/Menu/RewardItemPreview/IconPreview/UnitRewardPreviewPreview_PostGame.prefab` |
| `124` | `Uncapped.UI.UIIntelligenceBar` | `Assets/RGame/Content/UI/Prefabs/Decks/PlayerAnchoredIntelligenceBar.prefab` |
| `125` | `Uncapped.UI.UIIntelligenceBar` | `Assets/RGame/Content/UI/Prefabs/Decks/WatcherIntelligenceBar.prefab` |
| `126` | `Uncapped.UI.QuestItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Play/Quests_DialogDailyQuestItem.prefab` |
| `127` | `Uncapped.UI.QuestItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Play/Quests_DialogWeeklyQuestItem.prefab` |
| `128` | `Uncapped.UI.TwitchRewardDialogVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Menu_TwitchRewardDialog.prefab` |
| `129` | `Uncapped.UI.KoreanComplianceDialogVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Menu_koKRComplianceDialog.prefab` |
| `130` | `Uncapped.CosmeticItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/RewardItemPreview/IconPreview/CosmeticItemRewardPreview_Bundle.prefab` |
| `131` | `Uncapped.UI.UnitVM` | `Assets/RGame/Content/UI/Prefabs/Menu/RewardItemPreview/IconPreview/UnitRewardPreview_Bundle.prefab` |
| `132` | `Uncapped.UI.CurrencyPreviewVM` | `Assets/RGame/Content/UI/Prefabs/Menu/RewardItemPreview/IconPreview/CurrencyRewardPreview_Bundle.prefab` |
| `133` | `Uncapped.UI.QuestProgressVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Battlepass/PostGame_QuestProgressScreen.prefab` |
| `134` | `Uncapped.UI.UnitAttackModifierVM` | `Assets/RGame/Content/UI/Prefabs/Menu/EditDeck/UnitStats/UnitAttackModifierItem.prefab` |
| `135` | `Uncapped.UI.UnitAttackModifierVM` | `Assets/RGame/Content/UI/Prefabs/Menu/EditDeck/UnitStats/UnitAttackModifierItem_SubBullet.prefab` |
| `136` | `Uncapped.UI.UIMenuTutorialText` | `Assets/RGame/Content/UI/Prefabs/Menu/Tutorial/Tutorial_DeckAbility.prefab` |
| `137` | `Uncapped.UI.UIMenuTutorialText` | `Assets/RGame/Content/UI/Prefabs/Menu/Tutorial/Tutorial_DeckMainMenuButton.prefab` |
| `138` | `Uncapped.UI.UIMenuTutorialText` | `Assets/RGame/Content/UI/Prefabs/Menu/Tutorial/Tutorial_DeckMainMenuButtonLarge.prefab` |
| `139` | `Uncapped.UI.UIMenuTutorialText` | `Assets/RGame/Content/UI/Prefabs/Menu/Tutorial/Tutorial_DeckSlots.prefab` |
| `140` | `Uncapped.UI.UIMenuTutorialText` | `Assets/RGame/Content/UI/Prefabs/Menu/Tutorial/Tutorial_DeckUnitSelectAbility.prefab` |
| `141` | `Uncapped.UI.UIMenuTutorialText` | `Assets/RGame/Content/UI/Prefabs/Menu/Tutorial/Tutorial_DeckUnitSelectUnit.prefab` |
| `142` | `Uncapped.UI.UIMenuTutorialText` | `Assets/RGame/Content/UI/Prefabs/Menu/Tutorial/Tutorial_ProvingGroundsRewards.prefab` |
| `143` | `Uncapped.UI.DailyRewardDialogVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Menu_DailyRewards_Dialog.prefab` |
| `144` | `Uncapped.UI.DailyRewardItemVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Menu_DailyRewardItem.prefab` |
| `145` | `Uncapped.UI.CBTReturningPlayerDialogVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Menu_ReturningPlayerDialog.prefab` |
| `146` | `Uncapped.UI.UIMenuTutorialText` | `Assets/RGame/Content/UI/Prefabs/Menu/Tutorial/Tutorial_DeckSlotSingle.prefab` |
| `147` | `Uncapped.UI.UIMenuTutorialText` | `Assets/RGame/Content/UI/Prefabs/Menu/Tutorial/Tutorial_ProvingGroundsBack.prefab` |
| `148` | `Uncapped.UI.UIMenuTutorialText` | `Assets/RGame/Content/UI/Prefabs/Menu/Tutorial/Tutorial_ProvingGroundsPracticeVAI.prefab` |
| `149` | `Uncapped.UI.UIMenuTutorialText` | `Assets/RGame/Content/UI/Prefabs/Menu/Tutorial/Tutorial_DeckUnitSelectEquip.prefab` |
| `150` | `Uncapped.UI.UIMenuTutorialText` | `Assets/RGame/Content/UI/Prefabs/Menu/Tutorial/Tutorial_DeckAbility_NoText.prefab` |
| `151` | `Uncapped.UIInGameReplayController` | `Assets/RGame/Content/UI/Prefabs/InGame/ReplayUI.prefab` |
| `152` | `Uncapped.UI.UIMenuTutorialText` | `Assets/RGame/Content/UI/Prefabs/Menu/Tutorial/Tutorial_DeckTryDeckVAI.prefab` |
| `153` | `Uncapped.UI.ProvingGroundsTrainingTipsVM` | `Assets/RGame/Content/UI/Prefabs/Menu/PostGame/PostGame_PGTrainingTips_Dialog.prefab` |
| `154` | `Uncapped.UI.DeckRecommendationDialogVM` | `Assets/RGame/Content/UI/Prefabs/Menu/EditDeck/DeckRecommendationDialog.prefab` |
| `155` | `Uncapped.UI.UIMenuTutorialText` | `Assets/RGame/Content/UI/Prefabs/Menu/Tutorial/Tutorial_DeckRecommendationButton.prefab` |
| `156` | `Uncapped.UI.UIMenuTutorialText` | `Assets/RGame/Content/UI/Prefabs/Menu/Tutorial/Tutorial_DeckRecommendationDecks.prefab` |
| `157` | `Uncapped.SurveyVM` | `Assets/RGame/Content/UI/Prefabs/Menu/Menu_SurveyContainer.prefab` |

## 5. Anatomie de `MainMenu` (id `1`)

`MainMenu.prefab` est un prefab racine **sans `Canvas`**. Son `RectTransform`
est ancré `(0,0)..(1,1)`, position `(0,-10)`, taille `(0,0)`, pivot `(0,5)`.
Il est instancié sous `UIMenuCanvas` (canvas `4` → repli `Menu`).

Composants du root :

- `PlayScreenVM` (`fileID` `-1445952170`) ;
- `UIMainMenuEntryPopupFlow` (`1011773157`) ;
- `WatermarkVM`, `FeatureToggleVM`, `GameActivityVM`, `PlayerProfileIdVM`,
  `GameFeatureUnlockVM` ;
- `Image` (fond noir), `RectTransform`.

### 5.1 Fond

| Objet | Rôle | État sérialisé |
|---|---|---|
| `BackgroundContainer` | conteneur plein écran | actif |
| `2DBackground` | fond 2D alternatif | **inactif** |
| `Vignette` | vignette | actif, alpha `0,615` |
| `Grid` | grille | actif |
| `Grid_Crosses` | croix de grille | actif |
| `Glow` | halo | actif |
| `BottomFlair` | éléments décoratifs bas | actif |
| `Watermarks` | filigranes Steam ID | actif |
| `FlairAnims` | animations décoratives | actif |
| `BlackFade` | fondu noir plein écran | actif |

### 5.2 Colonne gauche

`LeftMenus` : `250 × 800`, position `(50,-100)`, pivot `(0,1)`, scale `0,9`.

| Objet | Taille | Rôle |
|---|---|---|
| `ProfileButton` | `250 × 250` | avatar + ACE ID |
| `PlayerInfo` | `250 × 60` | nom du joueur |
| `LeftButtons` | `250 × 350` | boutons de navigation |
| `FTUEButtonContainer` | `250 × 90` | tutoriel |
| `BattlepassButton` | `250 × 90` | battlepass (inactif) |
| `LoadoutButtonContainer` | `250 × 45` | deck |
| `CosmeticsButton` | `250 × 45` | cosmétiques |
| `FriendsListButtonContainer` | `250 × 45` | amis |
| `ShopButtonContainer` | `250 × 55` | boutique (inactif) |
| `Divider` | `100 × 25` | séparateur (inactif) |

### 5.3 Centre

`PlayContent` : `825 × 575`, centré. `GameButtons` : `1375 × 475`.

| Objet | Taille | État sérialisé |
|---|---|---|
| `PlayButtonContainer` | `325 × 444` | actif |
| `ABTest_1vAIBigButtonContainer` | `325 × 444` | actif |
| `2vAIButtonContainer` | `325 × 444` | inactif |
| `2v2ButtonParent` | `325 × 444` | inactif |
| `1v1ButtonContainer` | `325 × 444` | inactif |
| `ErrorTag` | `665 × 40` | inactif |
| `GameTipsContainer` | `665 × 75` | inactif |

**Attention** : les états `m_IsActive` du prefab ne sont pas l'état final. Les
ViewModels `GameFeatureUnlockVM`, `FeatureToggleVM` et `GameActivityVM` pilotent
`active`/`interactable` au runtime. La capture retail du 28/10 montre trois
cartes (`2 v AI`, `2 v 2`, `1 v 1`) alors que le prefab sérialise
`2v2ButtonParent` et `1v1ButtonContainer` inactifs : c'est cohérent avec une
activation par binding, pas avec une erreur d'export.

### 5.4 Colonne droite

`RightMenus` : `250 × 730`, position `(-50,-100)`, pivot `(1,1)`, scale `0,9`.

| Objet | Taille | Rôle |
|---|---|---|
| `Acenet` | `250 × 55` | en-tête ACENET |
| `RightContainer` | `250 × 500` | conteneur |
| `LeagueInfoContainer` | `250 × 45` | rang (inactif) |
| `QuestsContainer` | `250 × 490` | contrats |
| `RegionDropdown` | `250 × 45` | région (inactif) |
| `RegionInfoTextBlock` | `250 × 110` | info région (inactif) |
| `UncappedTVButton` | `250 × 100` | TV (inactif) |
| `ButtonsList` | `250 × 95` | boutons |
| `CompetitiveMatchSetting` | `250 × 275` | compétitif (inactif) |

### 5.5 Bas et divers

| Objet | Position / taille | Rôle |
|---|---|---|
| `GameTitleContainer` | `(0,20)`, `0 × 40` | titre + version |
| `OptionsButtonParent` | `(50,70)`, `175 × 45` | options |
| `QuitButtonParent` | `(-50,70)`, `175 × 45` | quitter |
| `GameCurrencyContainer` | `(-50,-50)`, `700 × 40`, inactif | monnaies |
| `SurveyContainer` | `(50,145)`, `405 × 225` | sondage (id `157`) |

## 6. Anatomie de `OptionsMenu` (id `4`)

Racine plein écran (`(0,0)..(1,1)`, taille `0,0`, pivot `0,5`). Panneau
central de `1020 × 830`.

| Objet | Rôle |
|---|---|
| `Blur` | flou (inactif dans le prefab ; piloté par `ShowUIBlurVM`) |
| `DarkerBg` | fond assombri |
| `Corners` | coins décoratifs |
| `Background` | fond du panneau |
| `OptionsTitle_loc` | titre localisé |
| `Top Expanded` | zone des onglets et du contenu |
| `Bottom Buttons` | boutons du bas |
| `Prompt with Input Blocker` | prompt de bind clavier |

Onglets : `GraphicsTab`, `SoundTab`, `GameplayTab`, `HotkeysTab`,
`GeneralTab`. Le contenu est dans `GraphicsScrollContent`,
`SoundScrollContent`, `HotkeyScrollContent`, etc. Les hotkeys ont deux
sous-onglets : `CoreTab` et `ArmyTab`. Boutons : `ResetToDefaultButton`,
`BackButton`.

Le prefab est affiché dans `CanvasType.Dialog` (`2`) par le nœud
`OptionsMenu`. Le modèle `ShowUIBlurModel` (`ShowBlur: 0`) est injecté dans
`ShowUIBlurVM`.

## 7. Anatomie de `PlayMainScreen` (id `15`)

Racine plein écran. Écran alternatif, non référencé par le flow graph.

| Objet | Position / taille | Rôle |
|---|---|---|
| `Background` | plein écran | fond |
| `TopContent` | `(0,-50)`, `1687 × 100` | titre |
| `Title` / `Title_loc` | `0 × 50` | titre (un des deux inactif) |
| `Divider` | `(0,-105)`, `1687 × 18` | séparateur |
| `BackButton` | `(-50,50)`, `125 × 48` | retour |
| `MiddleContent` | `(0,-65)`, `825 × 635` | contenu |
| `GameButtons` | `825 × 575` | boutons |
| `2v2Button` | `400 × 575` | 2v2 |
| `1v1Button` | `400 × 575` | 1v1 |
| `ErrorTag` | `(412.5,0)`, `0 × 40` | erreur |

Le prefab porte `UIPlayMainScreen` (`fileID` `619787533`, classe vide) et un
`PlayScreenVM` dont `_playButton` est nul, `_1v1Button` vaut
`114514821051630474` et `_2v2Button` vaut `114195931274935818`. Il semble
s'agir d'un ancien écran « Play » ou d'une variante, pas du menu principal
actuel.

## 8. Modales, popups et dialogues

| Prefab | id | Canvas | Usage |
|---|---:|---|---|
| `Menu/Common_SimpleDialog.prefab` | `89` | `Popup` (`0`) | dialogue simple |
| `Menu/Common_SpinnerDialog.prefab` | `107` | `Popup` (`0`) | spinner |
| `Menu/Common_ConnectionDialog.prefab` | `67` | `Popup` (`0`) | connexion |
| `Menu/Common_RejoinGameDialog.prefab` | `121` | `Popup` (`0`) | rejoin |
| `ModalConfirmVM.prefab` | `52` | `Popup` (`0`) | confirmation |
| `Menu/Menu_koKRComplianceDialog.prefab` | `129` | `Popup` (`0`) | conformité coréenne |
| `Menu/Menu_DailyRewards_Dialog.prefab` | `143` | `Popup` (`0`) | récompenses quotidiennes |
| `Menu/Menu_ReturningPlayerDialog.prefab` | `145` | `Popup` (`0`) | retour de joueur |
| `Menu/Menu_SurveyContainer.prefab` | `157` | `Menu` (`1`) | sondage |

Les modales utilisent un pool **modal** : une seule instance à la fois
(`UIObjectModalPool._modalObject`). `UIPopupController` garde
`_simpleDialogObject` et `_spinnerDialogObject` et les libère à la fermeture.
`UILoginFlowController` garde `_activeModal` et `_activeShowUIObject`.

Les 22 dialogues secondaires (achat, loot box, battlepass, post-partie) sont
détaillés dans [15_dialogues_secondaires.md](15_dialogues_secondaires.md) :
classes racines, liaisons Bindy, canvas et parenté réels, déclencheurs
**prouvés** (modèle/type unique + désassemblage) ou explicitement **absents** du
build.

## 9. Ce qu'il faut retenir

- Le canvas réel de la plupart des écrans `World*` est `UIMenuCanvas`, à cause
  de l'absence du cockpit.
- `UIMenuCanvas` est world-space, avec un `CanvasScaler` 1920×1080 et un match
  `0,5` : les prefabs sont dessinés en unités locales.
- `UIPrefabTable` est le catalogue de référence : 131 entrées, ids stables.
- Les états `active` sérialisés ne sont pas l'état runtime : les ViewModels
  Bindy les modifient.
- `PlayMainScreen` n'est pas le menu principal de ce build.
