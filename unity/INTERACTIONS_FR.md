# Interactions des menus — état

Les ViewModels retail (`Bindy`) ne sont pas dans le player : chaque bouton est
recablé par `MenuController` sur une action de l'application. Ce fichier suit ce
qui est câblé, écran par écran. Les dialogues retail sont instanciés au-dessus
de l'écran courant (`MenuController.ShowDialog`) avec les **libellés des tables
du jeu** (`@GlobalUI/...`, `@Shop/...`).

## Dialogues disponibles

Ajoutés au catalogue (`Assets/App/Editor/BuildApp.cs`, liste `Screens`) et
ouverts par `ShowDialog(id, titre, corps, actionOk)` :

| Id | Prefab | Usage |
|---|---|---|
| `Common_SimpleDialog` | `Assets/Common_SimpleDialog.prefab` | dialogue générique (titre, description, OK / ANNULER) |
| `Shop_OpenLootBoxDialog` | idem emplacement | ouverture de caisse |
| `Shop_RewardSummaryDialog` | — | récapitulatif de récompenses |
| `Shop_LootBoxInfoDialog` | — | informations de caisse |
| `Battlepass_PurchaseLevelsDialog` | — | achat de niveaux |

`Common_SimpleDialog` fournit `Title_Loc`, `DescriptionText`, `OkButton`,
`CancelButton`, `QuitGameButton` (masqué : sans objet). `Echap` ferme le
dialogue. La sonde sait l'ouvrir : `BA_PROBE_DIALOG=<id>` (+
`BA_PROBE_DIALOG_TITLE`, `BA_PROBE_DIALOG_BODY`).

## Par écran

| Écran | Élément | Action | État |
|---|---|---|---|
| Menu | 11 entrées + 5 cartes de mode | `ShowScreen` | **Fait** |
| Options | 5 onglets | bascule de panneau | **Fait** |
| Options | listes déroulantes (région, langue) | `TMP_Dropdown` réparé, locale appliquée | **Fait** |
| PlayMain | 2 cartes, `RETOUR` | change de mode, retour | **Fait** |
| EditDeck | `SaveIconButton`, `LoadIconButton`, `ImportIconButton`, `CopyIconButton`, `DeckRecommendationIconButton` | dialogue `@GlobalUI/Save` / `Load` | **Fait** |
| EditDeck | `Slot 1..8` | dialogue `@EditDeck/Loadout` | **Fait** |
| EditDeck | `1vAIButton` | `PlayMainScreen` | **Fait** |
| SelectCosmetic | onglets, lignes, `EQUIPER` | sélection, coche, équipement | **Fait** |
| FriendsList | 3 lignes d'ami | dialogue `@FriendsList/ViewProfile` | **Fait** |
| Boutique | onglets `PROMOS`/`CAISSES`/`EN VEDETTE` | bascule de panneau | **Fait** |
| Boutique | `OpenButton`, `InfoButton` | dialogues retail de caisse | **Fait** |
| Boutique | `Purchase1Button`, `Purchase10Button`, `ClaimButton`, `HCButton` | dialogue de confirmation | **Fait** |
| Boutique | `ViewAllButton`, `BattlepassButton`, `SeasonInfoButton` | `CollectionScreen` / `BattlepassMainScreen` | **Fait** |
| Battlepass | `PurchaseButton`, `PurchaseLevelsButton`, `PurchaseHCButton`, `HCButton`, `LootBoxInfoButton` | dialogues retail | **Fait** |
| Battlepass | `ShowPlayPreviewButton`, `ToggleDetailedStatsButton`, `UnitTraitsAndButton` | dialogue | **Fait** |
| Battlepass | 4 cartes de palier | dialogue du palier | **Fait** |
| Battlepass | `NextPageButton`, `PrevPageButton` | **masqués** (une seule page de démonstration) | **Fait** |
| UncappedTV | 3 cartes de match, `REGARDER` | dialogue `@UncappedTV/ViewMatch` | **Fait** |
| Classement | 3 onglets | bascule de tableau | **Fait** |
| Classement | 8 lignes | dialogue `@PlayerProfile/Summary` | **Fait** |
| Collection | 6 onglets | bascule de grille | **Fait** |
| Collection | 54 cartes d'unité | dialogue du nom d'unité | **Fait** |
| Profil | écran de synthèse | statique (pas d'action retail) | **Fait** |
| ReplayUI / navigateur | barre, liste, actions | pilotés par l'application | **Fait** |

## Ce qui reste (dialogues spécialisés)

Les interactions ouvrent aujourd'hui `Common_SimpleDialog` (et les dialogues de
caisse quand le prefab suffit). Les dialogues **spécifiques** ci-dessous ont
leur contenu piloté par un ViewModel absent ; il faudra les remplir à la main
(inventaire et déclencheurs dans
`Documentation/ui_menus/15_dialogues_secondaires.md`) :

- `Shop_PurchaseItemDialog` / `Shop_HCPurchaseDialog` / `Shop_PurchaseBattlepassDialog` :
  prix, solde HC/SC et confirmation d'achat réels ;
- `Shop_RewardUnlockDialog` / `Shop_RewardSummaryDialog` : contenu de la caisse ;
- `BattlePass_ItemConfirmationDialog`, `Battlepass_SeasonWelcomeDialog`,
  `Battlepass_SeasonEndDialog`, `Battlepass_SkipUnitTutorialDialog` ;
- `PostGame_*` (fin de partie), `Menu_DailyRewards_Dialog`,
  `Menu_ReturningPlayerDialog`, `Play_LeagueInfoDialog`,
  `Quests_DailyWeeklyDialog` ;
- `LoadSaveDeckPopup` / `DeckRecommendationDialog` / `DeckRotationDialog`.

## Réglages

- Un dialogue est instancié dans `UIScreenCanvas` et habillé par
  `PrepareScreen` (localisation + habillage retail + shaders SSU).
- Les clés des dialogues ont été ajoutées à la génération des tables
  (`serveur/analysis/loc_ui_map.py`, `KEYED_LABELS`) puis les `ui_<locale>.json`
  ont été régénérés : `@GlobalUI/Confirm`, `Cancel`, `Close`, `Save`, `Load`,
  `AreYouSure`, `Btn/Ok`, `Btn/Yes`, `Btn/No`, `@Shop/BtnOpen`, `Claim`,
  `EncryptedPackage`, `Bundles`, `BestDeal`, `BonusHCTitle`,
  `@Battlepass/PurchaseLevels`, `@Battlepass/LevelValue:1..4`,
  `@FriendsList/ViewProfile`. Toutes sont présentes dans les 16 locales
  (`ui_fr.json` : 328 entrées).
- Les libellés viennent de ces tables ; les clés utilisées existent dans les 16
  locales (`@GlobalUI/Btn/Ok`, `Confirm`, `Cancel`, `Save`, `Load`,
  `AreYouSure`, `@Shop/BtnOpen`, `Claim`, `@Battlepass/PurchaseLevels`,
  `@FriendsList/ViewProfile`, `@UncappedTV/ViewMatch`,
  `@PlayerProfile/Summary`, `@Units/<nom>`).

Dernière mise à jour : 2026-11-06.
