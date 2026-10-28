# UI retail dans Unity

## Principe

L'UI n'est pas reconstruite a la main : les prefabs retail exportes sont
instancies tels quels, puis `MenuController` corrige uniquement ce qui est
casse par l'export (references de scripts, materiaux factices, champs
serialises incomplets, textes non localises).

## Bootstrap

- Scene : `Assets/App/Scenes/BattleAcesMenu.unity`
- `MenuController` charge `Resources/ScreenCatalog.asset` et instancie le
  prefab `MainMenu`.
- Chaque ecran est un prefab separe, instancie a la demande dans
  `UIScreenCanvas`.
- `UiLocalization` applique les traductions au chargement et apres chaque
  instanciation.
- `RETOUR` et les onglets sont cables sur les boutons retail quand leurs
  champs sont valides ; sinon un `AppClickTarget` transparent est ajoute.

## Les 13 ecrans

| Id | Prefab |
| --- | --- |
| `MainMenu` | `Assets/MainMenu.prefab` |
| `PlayMainScreen` | `Assets/PlayMainScreen.prefab` |
| `OptionsMenu` | `Assets/OptionsMenu.prefab` |
| `EditDeckScreen` | `Assets/EditDeckScreen.prefab` |
| `SelectCosmeticScreen` | `Assets/SelectCosmeticScreen.prefab` |
| `FriendsListMainScreen` | `Assets/FriendsListMainScreen.prefab` |
| `ShopMainScreen` | `Assets/ShopMainScreen.prefab` |
| `BattlepassMainScreen` | `Assets/BattlepassMainScreen.prefab` |
| `UncappedTVMainScreen` | `Assets/UncappedTVMainScreen.prefab` |
| `LeaderboardScreen` | `Assets/LeaderboardScreen.prefab` |
| `CollectionScreen` | `Assets/CollectionScreen.prefab` |
| `ReplayUI` | `Assets/ReplayUI.prefab` |
| `PlayerProfileScreen` | `Assets/PlayerProfileScreen.prefab` |

## Corrections transverses

### Rendu et opacite

- Ne forcer que `CanvasGroup.alpha = 1` et `CanvasRenderer.cull = false`.
  **Ne jamais forcer `Graphic.color.a`** : cela ecrase les fonds sombres et
  les etats des boutons.
- Masquer `BackgroundContainer` pour les menus et utiliser un fond camera
  sombre a la place du hangar 3D retail (non rendu sans HDRP).
- Neutraliser les images dont le materiau est `UIHologram` ou
  `UI_Add_Color_*` : ces shaders factices produisent des aplats blancs,
  notamment au survol. Remplacer par `Default UI Material` et des couleurs
  sombres.
- `ApplySprite` doit activer l'image, vider le materiau et forcer
  `canvasRenderer.SetAlpha(1f)`.

### Elements masques

- tooltips (`*Tooltip`), `Watermarks`, `PlayerContextMenu` ;
- `Template` des dropdowns et listes ;
- `ErrorTag` ;
- cadenas de navigation (`HideMenuLocks`).

### Boutons

Les `Button` exportes ont souvent des champs serialises incomplets (transition,
couleurs, cible graphique). Plutot que de reparer chaque bouton, un enfant
transparent `AppClickTarget` (Image + Button neuf) est ajoute au-dessus :
il recoit le clic et invoque l'action.

Piege : quand la cible du hook est un conteneur avec `VerticalLayoutGroup`
(par ex. `ShopButtonContainer`), le layout repositionne l'overlay et le clic
ne passe plus. `HookTransform` ajoute donc un `LayoutElement` avec
`ignoreLayout = true` ; pour la boutique, le hook vise directement
`ShopButton`.

### Localisation

- Source : 29 tables, 1 503 cles extraites vers
  `Assets/App/Resources/Localization/localization.json`.
- Le package Unity Localization n'est pas installe ; tout passe par
  `App.UiLocalization`.
- `Patch` compare d'abord le texte exact, puis le texte `Trim()` : beaucoup de
  chaines de prefab ont un `\n` final.
- Fichiers courts : `ui_fr.json` (59 entrees), `ui_en.json` (54),
  `units_fr.json` / `units_en.json` (53 noms d'unites).
- Toutes les tables de localisation du jeu devront a terme etre importees pour
  chaque langue disponible.

## Notes par ecran

### Menu principal

- 3 cartes de mode, panneaux lateraux sombres et lisibles.
- Avatar de profil : l'`Avatar` exporte est desactive, anime et couvert par
  `BorderImage` -> remplace par une image `AppProfileAvatar` (170 px).
- Contrats : `ButtonNameA` a une hauteur nulle -> remplace par un label TMP
  `AppContractsLabel` avec `LayoutElement.ignoreLayout`.
- En-tetes de quetes quotidenne/hebdomadaire : les icones exportees
  chevauchent le texte -> masquees, label neuf `AppQuestHeader` a x=8.
- 4 quetes quotidiennes (206 px) et 3 hebdomadaires (154 px) tiennent.
- `ProgressBar` et `QuestDescTooltip` masques.
- Bouton `REPLAY` ajoute a `(240,70)`, taille `160x45`, a cote de `OPTIONS`.
- Entrees de navigation `BattlepassButton`, `ShopButtonContainer`,
  `LeagueInfoContainer` et `UncappedTVButton` desactivees par les VM retail :
  reactivees dans `FixMainMenu`. La colonne gauche est agrandie a 400 px.
- Le battlepass est l'entree `SAISON 1 / NIVEAU 4` ; `BOUTIQUE` ouvre le shop,
  `CLASSEMENT` ouvre le leaderboard.
- Badge `FriendsOnline/NumFriends` force a `3` pour correspondre aux amis de
  demonstration.

### Options

- Seul l'onglet `GENERAL` est rempli ; les onglets `JOUABILITE`,
  `GRAPHIQUES`, `AUDIO`, `RACCOURCIS` restent navigables.
- Piege du dropdown de region : `TMP_Dropdown.Start()` appelle
  `RefreshShownValue()` et remplace le label par `options[0].text`
  (`Select a map`). Correction : definir `options[0].text`, `value = 0`,
  `RefreshShownValue()`, **puis** ecrire le label final
  (`PLATEFORME 17 - TERRE`).

### EditDeck

- Splash `BackgroundContainer/2DBackground` (`UI-Main-SplashBGTemp`) masque.
- 8 noms d'emplacements remplis, icones d'erreur et cadenas masques,
  fonds d'emplacement et d'aptitude assombris.

### Boutique

- Onglets `PROMOS` / `CAISSES` / `EN VEDETTE`, onglet actif surligne.
- Seul `LootBoxContainer` est affiche ; `DealsNewTag` et `LootBoxCount`
  masques.
- Illustration de caisse : enfant `AppLootBoxIcon` 240 px au-dessus de
  `LootboxImage` assombri.
- `SeasonNumber` -> `SAISON 1`, `SeasonItemsText` -> `OBJETS DE SAISON 1 (99)`,
  `SeasonEndText` -> `Fin de saison : 42 jours`.
- Piege : `SeasonEndText` existe deux fois (`FeaturedContainer` et
  `LootBoxContainer`). `FindDeep` renvoie celui du panneau vedette, alors que
  le panneau visible est celui des caisses. Utiliser `SetTextAll` pour mettre a
  jour toutes les occurrences.

### Battlepass

- `ClosedBetaInformation` / `ClosedBetaInfoContainer` masques.
- `TempRewardsGrid` active avec 4 cartes de demonstration.
- Niveau : `LevelCompleteContainer/LevelText` non fiable -> label TMP
  `AppLevel` ajoute sous chaque carte.
- `SeasonText` force a `SAISON 1` ; `XPText` a `1 250 / 2 000 EXP`.

### UncappedTV

- Noms d'equipes et de joueurs factices, `2v2`, `2 431 personnes regardent`,
  bouton `REGARDER`.
- 3 lignes affichees (la 4e est masquee).
- Portraits : l'`Avatar` exporte est anime/invisible et couvert par
  `SteamPortrait` -> image `AppAvatar` neuve par portrait, `SteamPortrait`
  masque, `PlayerPortraitItem` assombri.
- Barre de defilement assombrie.

### Classement

- Seul `2v2Container` est affiche.
- Onglets `2v2 AT` / `1v1` / `2v2`, actif surligne.
- 8 lignes pleine largeur (1700 px), portraits remplis, page `1 / 1`.
- `SeasonText` force a `SAISON 1`.

### Collection

- Six onglets : `TOUTES`, `MATRICE`, `FONDERIE`, `FORGE STELLAIRE`,
  `FONDERIE AVANCEE`, `SUPER FORGE`.
- Filtre `TOUT`.
- 54 cartes d'unites via `Collection_UnitItem.prefab` et `UnitIconCatalog`.

### SelectCosmetic

- Neuf categories, filtre `TOUT`.
- Lignes via `SelectCosmeticItem.prefab`.
- `AVATAR` en premier par reordonnancement des siblings.
- `PreviewImage` masque, `RarityBorder` teinte en bleu,
  `CosmeticDetails/Divider` masque.
- Icone de preview 160 px, titre de detail `Par defaut`.
- Equiper un cosmetique necessite un clic sur `EQUIPER` ; un checkmark vert
  confirme la prise en compte.
- Le bouton `EquipButton` exporte est inactive : il est active, son fond
  secondaire orange est remplace par un aplat bleu nuit (vert sombre une fois
  equipe) et son label alterne `EQUIPER` / `EQUIPE`.
- La coche `AppEquipCheck` utilise `UnitIconCatalog.checkIcon`
  (`UI-icon-checkmark`) ; elle est posee en haut a droite de chaque ligne.
- L'etat equipe est statique (`_cosmeticEquipped`) et survit a la fermeture de
  l'ecran ; la selection est locale a l'ecran.
- Surlignage de selection : `ApplyCosmeticSelection` teinte `Background` en
  bleu pour la ligne selectionnee (sombre sinon), active `SelectedBorder` et
  masque `Border` sur les autres lignes. L'export laisse `SelectedBorder`
  actif partout, ce qui rendait la selection peu lisible.
- Validation player 1600x900 : le bouton `EQUIPE` occupe `x 727..888`,
  `y 802..855` dans la capture (fenetre decalee de `-7,2`) ; le centre cliquable
  est donc `(800, 827)`. Un clic a `(806, 788)` tombe au-dessus du bouton.
  Mesurer la bbox pixel par pixel : sur un fond sombre, l'estimation visuelle
  surestime la hauteur du bouton d'environ 40 px.
- Piege : le titre de detail est porte par un enfant de `CosmeticName` ; le
  lire avec `GetComponentInChildren<TMP_Text>(true)`, pas `GetComponent`.

### Amis

- 3 amis de demonstration, en-tete `3 AMIS`.
- Lignes blanches causees par `OfflineHoverBg` (`UIHologram`) -> materiau
  remplace.

### Profil joueur

- `PlayerProfileScreen` ajoute au catalogue.
- Le prefab retail est une maquette remplie de `[PH]` : historique de parties,
  onglets, badges de saison et bouton de copie de deck masques.
- Resume conserve et rempli : `LEGO37`, region, `# 17`, deck de 8 unites reelles,
  stats 1v1 / 2v2 / 2v2 AT, victoires totales, meilleur classement, niveaux de
  saison.
- Portrait : `Portriat_Generic` est un `Mask` vide anime -> masque desactive,
  image `AppProfilePortrait` (avatar) + bordure `AppProfilePortraitBorder`.

### Navigation depuis le menu

- `OptionsButton` -> OPTIONS
- `LoadoutButtonContainer` -> DECK D'UNITES (`EditDeckScreen`)
- `CosmeticsButton` -> OBJETS COSMETIQUES (`SelectCosmeticScreen`)
- `FriendsListButtonContainer` -> AMIS
- `ShopButton` -> BOUTIQUE (`ShopMainScreen`)
- `BattlepassButton` -> BATTLEPASS
- `CollectionButton` (PLANS D'UNITES) -> COLLECTION. Zone cliquable verifiee
  dans le player 1600x900 : `x 1380..1540`, `y 640..660` (toute la ligne). Un
  echec isole a `(1478, 643)` etait transitoire, pas un decalage geometrique.
- `ProfileButton` -> PROFIL
- `UncappedTVButton` / `Acenet` -> `UncappedTV`
- `LeagueInfoContainer` -> CLASSEMENT
- cartes de mode -> `PlayMainScreen` (1vAI, 2v2, 1v1)
- `REPLAY` -> `ReplayUI`

## Sonde d'ecrans (`MenuProbe`)

Variables d'environnement :

| Variable | Effet |
| --- | --- |
| `BA_PROBE_SCREEN` | id d'ecran a ouvrir (vide = menu) |
| `BA_PROBE_SCREENS` | liste `;` : rend plusieurs ecrans dans la session |
| `BA_PROBE_MODE` | mode passe a `ShowScreen` (ex. `1v1`) |
| `BA_PROBE_OUT` | PNG de sortie |
| `BA_PROBE_LOG` | journal texte |
| `BA_PROBE_DUMP` | `1` textes + images nommees, `2` toutes les images, `3` ... `8` selon la sonde |
| `BA_REPLAY_FRAME` | image du replay a rendre |

Modes de dump utiles :

- `7` : arborescence complete de `UIScreenCanvas` (rects, ancres, pivots,
  couleurs, sprites, materiaux, layouts) ;
- `8` : test automatique des controles du replay (lecture/pause, vitesse,
  redemarrage, scrubbing, reduction/restauration) ;
- `9` : test automatique de l'ecran cosmetiques (selection de ligne, clic
  `EQUIPER`, deplacement de la coche verte, titre de detail).

## Limites

- Pas de hangar 3D ni de rendu HDRP : fond sombre procedural.
- Les donnees de compte, boutique, classement et amis sont des demonstrations
  locales.
- Le mode en ligne reel passe par FrontEmu, pas par le backend officiel.
