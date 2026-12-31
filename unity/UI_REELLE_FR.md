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
  sombre a la place du hangar 3D retail. HDRP 17.6 est installe et rend le
  menu, mais la scene de hangar retail n'est pas reconstruite : le fond sombre
  reste volontaire (`HDAdditionalCameraData.clearColorMode = Color`).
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

#### Cadres retail (`StyleRetailFrames`)

- Symptome : seuls `OPTIONS` et `QUITTER` avaient l'air des boutons du jeu ;
  les entrees du menu (SAISON, DECK, OBJETS, AMIS, BOUTIQUE, CLASSEMENTS,
  CONTRATS, PLANS D'UNITE) n'etaient que du texte sans cadre.
- Cause : ces boutons tirent leur cadre de lignes nommees
  `TopBorder`/`LeftBorder`/`RightBorder`/`BottomBorder` dont la couleur
  (0, 0.66, 1) etait animee par un materiau **additif** factice
  (`UI_AddColor_MenuButtonsBorder`). Apres `NormalizeMaterials` ces lignes
  recevaient le bleu nuit `(0.04, 0.09, 0.145, 0.35)` : invisibles sur le
  fond du menu. Les boutons `OPTIONS`/`QUITTER` n'ont pas ce probleme : leur
  fond est le sprite `UI-commonButton_Base`, sans materiau additif.
- `StyleRetailFrames` (appele depuis `BuildMenu` et `PrepareScreen`) retablit :
  - cadre des boutons a cadre = `(0, 0.60, 1, 0.24)` ;
  - separateurs de section (`PlayerInfo`, `TitleSection`) et piste de
    progression = `(0, 0.60, 1, 0.12)` ;
  - crochets/coins/lignes des cartes de mode (`Brackets`, `Corners`,
    `LinesContainer`) = `(0.70, 0.85, 1, 0.30)` ;
  - fond translucide (`Background`/`Hover`/`BG` portant le sprite
    `UI-mainMenuButton_Highlight`) = `(0.03, 0.08, 0.14, 0.35)`, ce qui rend
    le fond legible sans masquer la grille ;
  - trait d'accent `HighlightBorder/LeftBorder` = alpha 0 au repos (sinon le
    bord gauche serait dessine deux fois).
- Les alphas sont volontairement faibles : le rendu HDRP melange en espace
  **lineaire**, un alpha 0.66 donnait un cadre deux fois plus lumineux que la
  reference. Valeur cible mesuree sur la capture retail : cadre `(2,72,134)`.
- Aucun bouton a sprite `UI-commonButton_*` n'est touche : `OPTIONS` et
  `QUITTER` gardent leur apparence d'origine.

#### Survol de **tous** les boutons (`AppButtonHover`)

- Les presets de survol Doozy (`UISelectableUIAnimator`) ne tournent pas :
  seuls les boutons re-habilles par l'application avaient un survol ; ceux du
  jeu (`OPTIONS`, `QUITTER`, boutons d'ecran) restaient figes au repos.
- `AttachButtonHover` (appele par `StyleRetailFrames`) pose un composant
  `AppButtonHover` sur chaque `Selectable` du menu et des ecrans :
  - fond `UI-commonButton_*` -> bascule vers la variante `Hover` puis
    `Pressed` de la meme famille (`AppButtonSkin.Variants`) ;
  - bouton a `Borders` -> cadre eclairci (`(0.30,0.78,1,0.60)`) et trait
    d'accent gauche affiche ;
  - fond translucide des entrees de menu -> couleur legerement plus claire.
- Ne sont couverts que de vrais boutons : un `Borders`/`HighlightBorder` ou un
  fond `UI-commonButton_*`. Les sliders, barres et dropdowns ont aussi un
  enfant `Background` mais aucune variante : ils sont ignores.
- L'ancien survol par `EventSystem.RaycastAll` dans `MenuController.Update` est
  supprime (il ne couvrait que les boutons a cadre et allouait a chaque frame).
- Comptage au chargement : menu `survols=22`, OPTIONS `11`, BOUTIQUE `13`.
- Le survol est traite par `AppButtonHover` (voir la section suivante).
#### Badge de gain des cartes de mode

- La capture retail montre, en haut a droite de chaque carte, une banniere
  biseautee avec un insigne et la valeur `1500`.
- Le conteneur `RatingRankContainer` (et sa banniere `LeagueRankContainer`) est
  **inactif** dans l'export : `ShowCardRatings` l'active, recale la banniere
  dans le coin (certaines cartes l'exportent a `(150,-17)`), place la valeur
  `1500` au-dessus du chevron et dessine le sprite `RankBanner` une seconde
  fois (il est translucide, alpha ~0.8) pour un fond opaque.
- L'insigne (`UI-Icon-League-Iron`) n'existe qu'en PNG brut
  (`Assets/UI-Icon-League-Iron.png`) : la copie Sprite de l'atlas a une
  `textureRect` de `0x0`. `BuildApp.ImportRetailBadgeIcon` copie le PNG dans
  `Assets/App/Resources/` et l'importe en Sprite ; `MenuController.BadgeIcon`
  le charge par `Resources.Load<Sprite>`. Sans cet import, le badge reste
  affiche sans insigne.
- Le style du chiffre est force (`UiLocalization.SetRaw`, taille 20, blanc
  bleute) pour ne pas dependre des libelles retail.

#### Boutons ajoutes par l'application (`AppButtonSkin`)

- `REPLAY`, `RETOUR`, la barre d'action du navigateur de replays et ses menus
  n'existent pas dans les prefabs : ils etaient dessines en aplats bleu nuit
  sans cadre.
- `AppButtonSkin` leur applique les vrais sprites retail :
  `UI-commonButton_Base`/`_Hover`/`_Pressed`/`_Disabled` + `_shadow` pour les
  boutons standards, `UI-commonButton_secondary_*` (orange) pour l'action
  principale (`VOIR EN SOLO`). Les transitions passent en `SpriteSwap` et une
  ombre `AppButtonShadow` est ajoutee, comme sur `OPTIONS`.
- Couleur de libelle des boutons standards : `(0.72, 0.75, 0.78)` (relevee sur
  `OPTIONS`) ; `(0.05, 0.06, 0.08)` sur le bouton orange.
- Les sprites viennent de `Resources/ReplayUiCatalog.asset`, qui pointe les
  copies racine `Assets/UI-*.asset` (voir `ECHECS_FR.md`).

### Localisation

- Source : 29 tables, 1 503 cles extraites vers
  `Assets/App/Resources/Localization/localization.json` (16 locales).
- Generateur : `serveur/analysis/loc_ui_map.py` ecrit un fichier
  `ui_<locale>.json` par langue : `fr`, `en`, `de`, `es-419`, `es-ES`, `it`,
  `ja`, `ko`, `nl`, `pl`, `pt-BR`, `pt-PT`, `ru`, `sv`, `zh-CN`, `zh-HK`.
  Les locales partielles (`it`, `nl`, `pl`, `pt-PT`, `ru`, `sv`, `zh-HK`)
  retombent sur le texte source pour les cles absentes.
- Le package Unity Localization n'est pas installe ; tout passe par
  `App.UiLocalization`.
- `Patch` compare d'abord le texte exact, puis le texte `Trim()` : beaucoup de
  chaines de prefab ont un `\n` final.
- `LocalizedLabel` memorise pour chaque libelle son texte d'origine
  (`source`), la derniere valeur appliquee (`applied`) et un drapeau
  `ignore` pour les libelles pilotes par l'application (legende du dropdown
  de langue). `Patch` est donc rejouable a chaque changement de langue sans
  reconstruire les ecrans.
- OPTIONS > LANGUE : la ligne `RegionContainer` est clonee en
  `LanguageContainer` ; son `TMP_Dropdown` recoit les 16 locales et appelle
  `MenuController.ChangeLocale`, qui change `UiLocalization.Locale`,
  reconfigure les polices puis re-patche le menu et l'ecran courant. La ligne
  CINEMATIQUE est masquee pour liberer la hauteur du `VerticalLayoutGroup`.
- Fichiers courts : `ui_<locale>.json` (environ 268 a 284 entrees par locale),
  plus `units_<locale>.json` (53 noms d'unites).
- Toutes les tables de localisation du jeu sont importees pour les 16 locales.
  Les tables partielles (`it`, `nl`, `pl`, `pt-PT`, `ru`, `sv`, `zh-HK`)
  retombent sur `en-US` pour les cles absentes ; `zh-HK` retombe d'abord sur
  `zh-CN`, puis sur `en-US`.

#### Libelles stables et cles

- `loc_ui_map.py` n'emet plus seulement des correspondances texte -> texte :
  les libelles applicatifs sont emis en cles stables `@Table/Cle` (par ex.
  `@OptionsMenu/General`, `@PlayMain/Leaderboards`, `@App/BackButton`).
  `UiLocalization.TranslateKey` resout une cle dans les tables de la locale
  courante, avec repli.
- `LocalizedLabel.source` memorise la **cle** (et non le texte traduit) :
  `Patch` peut donc rejouer chaque libelle a chaque changement de langue.
- `SetTextDeep` / `SetTextAll` signifient desormais « valeur brute pilotee par
  l'application » et marquent le libelle `ignore = true`. Les libelles
  localisables passent par `SetKeyDeep` / `SetSourceDeep`.
- `KEYED_LABELS` couvre les onglets d'OPTIONS, les titres d'ecran, la boutique,
  le battlepass, le classement, le profil, les categories et filtres de
  collection, les cosmetiques, les statuts d'amis, les libelles d'equipement,
  les ligues et les chaines composees.
- `KEYED_SEPARATORS` assemble les chaines composees (separateur du rating de
  profil) ; `KEY_PREFIXES` ajoute les prefixes litteraux
  (`@App/BackButton` -> `<  `) ; `KEY_OVERRIDES` corrige les traductions
  retail incompletes.
- `PREFIXED_TABLES` emet chaque cle `Units` en `@Units/<cle>` ;
  `SetUnitNameDeep` ne retombe sur `entry.displayName` que si la cle est
  absente.
- Les cartes de mode (`1v1`, `2v2`, `1vAI`) sont des libelles bruts
  (`SetRaw`) : le re-patch ne peut plus les remplacer par `GameMode/1v1`.
  C'est la correction de la regression « toutes les cartes affichent 1vs1 »
  du player #11.
- `LANGUE` est un libelle ajoute par l'application ; ses 16 traductions sont
  dans `APP_LABELS` de `loc_ui_map.py`.

#### Polices

- `Assets/App/Resources/LocalizedFonts.asset` est construit par
  `App.EditorTools.FontCatalogBuilder` (appele par `BuildApp.Prepare`). Il
  reference les 20 polices utilisees par les prefabs et les secours Noto
  JP / KR / SC / TC / RU de `Assets/MonoBehaviour`.
- `UiLocalization.ConfigureFonts` ajoute le secours de la langue courante a
  chaque police ; Tomorrow ne contient ni CJK ni cyrillique.
- Piege majeur : les polices `-Fallback SDF` exportees sont en mode
  `Dynamic`. Certaines ont un atlas absent du player : TMP appelle alors
  `TryAddCharacterInternal`, leve `MissingReferenceException` sur
  `m_AtlasTextures` et annule le rebuild de tout le texte (ecran vide).
  `UiLocalization.SanitizeFonts` ne retire **que** les secours dynamiques dont
  l'atlas est inutilisable ; les secours JP/SC exportes valides sont conserves
  pour ajouter les glyphes absents (par ex. `語`).
- Etat verifie : les secours dynamiques JP et SC exportes fonctionnent
  (`TryAddCharacters = True`) ; le secours TC exporte est casse
  (`readable = 0`).
- `TMP_FontAsset.CreateFontAsset(Font)` depuis les TTF/OTF complets fonctionne
  pour JP/KR/SC/TC, y compris en gras.
- Piege : un `TMP_Text` avec `Tomorrow` en police principale + secours CJK
  dynamique rend **vide**. Pour le selecteur de langue, la police dynamique
  CJK doit etre la police **principale**.
- `LocalizedFontCatalog` stocke `languageSource` (`NotoSansKR-Bold.ttf`) et
  `languageSimplifiedSource` (`NotoSansSC-Bold.otf`) ;
  `FontCatalogBuilder` les remplit. `UiLocalization.LanguageFont` cree et met
  en cache une police dynamique a partir de ces sources, avec le secours SC et
  la police russe, et reutilise un shader TMP d'un prefab.
- Le selecteur de langue (champ + items) utilise cette police ; les autres
  libelles gardent leur police retail et leurs secours par langue.
- Les assets retail JP/KR/SC/TC/RU sont des **sous-ensembles statiques**
  construits a partir des chaines du jeu. Un libelle cree par l'application
  peut donc contenir un glyphe absent : `温` manquait dans
  `NotoSansSC_zhCN-Medium SDF` pour `重温你录制的对局`.
- `LocalizedFontCatalog` stocke aussi les sources completes
  `japaneseSource`, `koreanSource`, `simplifiedChineseSource`,
  `traditionalChineseSource`, `russianSource` (TTF/OTF de
  `Assets/Fonts`), remplies par `FontCatalogBuilder`.
- `UiLocalization.LocaleFont(fallback)` retourne l'asset retail de la locale,
  le nettoie, puis `AttachDynamicFallback` construit une police dynamique
  depuis la source complete et l'insere **en tete** de
  `fallbackFontAssetTable`. Le navigateur et le lecteur de replays passent
  par cette methode ; le libelle `@App/ReplayBrowserSubtitle` affiche donc
  `重温你录制的对局` sans tofu en `zh-CN`.
- Le repli de la police dynamique est volontairement place avant les
  `-Fallback SDF` exportees : certaines ont un atlas absent du player et
  levaient `MissingReferenceException`.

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
- Les cartes de mode affichent le badge de gain retail (banniere + insigne +
  `1500`) ; le libelle « LIEU : » exporte est masque, seul le nom de carte
  reste.

#### Fond du menu

- Le prefab `MainMenu` contient un decor complet (`BackgroundContainer` :
  `Grid`, `Grid_Crosses`, `Glow`, `BottomFlair`, `Vignette`), mais
  `MenuController.BuildMenu` le desactivait : l'export n'a pas la scene 3D du
  hangar, d'ou un fond noir.
- Cause de la sous-exposition : les materiaux additifs `UI_AddColor_*` /
  `UIHologram` sont factices. `NormalizeMaterials` retire le materiau et
  remonte les Images a alpha 0.9, ce qui ecrase les alphas retail
  (`Grid` 1/255, `Grid_Crosses` 5/255, `BottomFlair` 10/255).
- `TuneMenuBackground` reactive le conteneur, masque `Watermarks` et
  `2DBackground` et ajoute un aplat bleu nuit `AppMenuWash`
  `(0.055, 0.10, 0.15)`. La `Vignette` (noir alpha 0.615 sur texture en
  degrade) est reactivee par `ForceVisible`.
- **Depuis l'import des shaders retail (06/11)**, les alphas de `Grid`,
  `Grid_Crosses`, `Glow` et `BottomFlair` sont de nouveau **ceux du prefab**
  (`Grid` 1/255, `Grid_Crosses` 5/255, `BottomFlair` 10/255) : ce sont les
  valeurs du retail, que `UI_AddColor_UIGrid` / `UI_AddColor_White`
  amplifient. La correction precedente (0,18 / 0,26 / 0,55 / 0,90 teinte
  `(0.22,0.52,1)`) ne servait qu'a compenser les materiaux neutralises ; elle
  est retiree. Voir `SHADERS_FR.md`.
- Historique (avant les shaders) : deux iterations avaient ete necessaires,
  l'aplat `(0.012, 0.025, 0.045)` et les alphas `0.10 / 0.18 / 0.45 / 0.75`
  sortaient presque noirs apres le tonemap HDRP. Mesure de l'epoque :
  haut centre `(4,14,22)` contre `(9,19,33)` pour la reference retail
  `qa_menu_deck.png`.
- Reference de comparaison :
  `serveur/analysis/_archive/2026-10-24/qa_menu_deck.png` et la capture retail
  `work/demarrage/preuves/2026-10-28/accueil_retail_20261028_1947.png`.

### Options

- Seul l'onglet `GENERAL` est rempli ; les onglets `JOUABILITE`,
  `GRAPHIQUES`, `AUDIO`, `RACCOURCIS` restent navigables.
- Piege du dropdown de region : `TMP_Dropdown.Start()` appelle
  `RefreshShownValue()` et remplace le label par `options[0].text`
  (`Select a map`). Correction : definir `options[0].text`, `value = 0`,
  `RefreshShownValue()`, **puis** ecrire le label final
  (`PLATEFORME 17 - TERRE`).
- Ligne LANGUE : `LanguageContainer` est un clone de `RegionContainer` ;
  le champ est elargi a 360 px pour `Espanol (Latinoamerica)`. Le dropdown
  contient les 16 locales et applique la police dynamique complete.

#### Gabarit de liste deroulante

- Cause racine de la liste invisible : dans `OptionsMenu.prefab`, le
  `Template/Viewport` exporte a `anchorMin = anchorMax = (0,0)` et
  `sizeDelta = (0,0)`. Le `Content` herite d'une largeur de `-4` et chaque
  `Item` d'une largeur de `-6` : rien n'est dessine.
- `MenuController.FixDropdownTemplate` repare la geometrie a l'execution :
  `Viewport` remplit le template moins 10 px (barre de deflexion), `Content`
  est ancre en haut avec `sizeDelta = (-4, 30)`, les items font 30 px de haut,
  le template 300 px. Le fond devient opaque, les lignes ont un surlignage
  bleu lisible et leurs libelles sont marques `ignore` (TMP_Dropdown les
  remplit depuis `options`).
- `TMP_Dropdown` cree un `Blocker` plein ecran sous le canvas racine.
  `MenuController.CloseDropdowns` appelle `Hide()` sur tous les dropdowns
  avant de detruire un ecran ou de revenir au menu ; sans cela le voile reste
  actif et avale tous les clics suivants.
- Geometrie de clic en 1600x900 : le champ LANGUE est centre vers
  `(593, 636)` ; la liste s'ouvre juste en dessous, la premiere ligne
  (`Francais`) est centree vers `(473, 663)`. Cliquer a `y = 636` touche le
  champ et referme la liste ; ce n'est pas un chevauchement. Les lignes
  suivantes sont espacees de 30 px. Le clavier (`DOWN`/`UP` + `ENTER`)
  fonctionne aussi et permet d'atteindre les langues hors ecran.

### PlayMain

- Le titre est le placeholder `[PH] TITLE` ; `SetModeTitle` le remplace par
  le mode brut (`1V1`, `2V2`).
- Deux cartes : `2v2Button` a gauche, `1v1Button` a droite. Dans l'export,
  les deux portent le placeholder `[PH] 1v1` ; `PrepareScreen` les etiquette
  par leur conteneur (`SetCardLabel`) en libelles bruts.
- Les cartes sont cablees sur `ShowScreen(PlayMainId, "2v2"|"1v1")` : cliquer
  une carte reconstruit l'ecran avec le bon titre. Validation player #14 :
  `1V1` -> clic gauche -> `2V2` -> clic droit -> `1V1`.
- Coordonnees 1600x900 : carte 2v2 `(615, 513)`, carte 1v1 `(984, 513)`,
  `RETOUR` retail `(1497, 872)`.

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
| `BA_PROBE_LOCALE` | langue de rendu (`fr`, `ja`, `zh-CN`, `de`, `ru`...) |
| `BA_PROBE_OUT` | PNG de sortie |
| `BA_PROBE_LOG` | journal texte |
| `BA_PROBE_DUMP` | `1` textes + images nommees, `2` toutes les images, `3` ... `8` selon la sonde |
| `BA_REPLAY_FRAME` | image du replay a rendre |

Modes de dump utiles :

- `6` : diagnostic du selecteur LANGUE (etat du `TMP_Dropdown`, ouverture
  simulee, rects du template, du viewport, du content et des items) ;
- `7` : arborescence complete de `UIScreenCanvas` (rects, ancres, pivots,
  couleurs, sprites, materiaux, layouts) ;
- `8` : test automatique des controles du replay (lecture/pause, vitesse,
  redemarrage, scrubbing, reduction/restauration) ;
- `9` : test automatique de l'ecran cosmetiques (selection de ligne, clic
  `EQUIPER`, deplacement de la coche verte, titre de detail) ;
- `11` : centres des boutons de `PlayMainScreen` en pixels de reference
  1920x1080 (`BackButton`, `1v1Button`, `2v2Button`).

Le probe rend une seconde fois apres `Dump()` : les PNG montrent donc l'etat
modifie par le diagnostic (liste ouverte, onglet selectionne).

### Diagnostic de clic (ClickDebug)

`ClickDebug` s'auto-installe avant le chargement de la premiere scene
(`RuntimeInitializeOnLoadMethod(BeforeSceneLoad)`) et passe en
`DontDestroyOnLoad`. Il fonctionne donc dans le menu, en partie et en replay,
sans dependre de `MenuController.BuildEnvironment` (qui peut aussi l'attacher,
sans doublon). Il repond a la question « le clic etait-il a cote du bouton ? » :

- a chaque clic gauche, un marqueur s'affiche 3 s a la position exacte, avec
  les coordonnees ecran et reference 1920x1080 ;
- le journal ecrit une ligne `[ClickDebug] clic ecran=(x,y) ref=(x,y)` suivie
  de `dessus=<objet reellement au-dessus>`, du `selectable=` eventuel et de son
  etat `interactif=oui|non` ;
- verdicts : `HIT` (bouton actif atteint), `INACTIF` (bouton present mais
  desactive), `MISS (UI non interactif au-dessus)` (panneau au-dessus d'un
  bouton), `BLOQUE` (voile modal couvrant au moins 80 % du canvas) et
  `aucun hit UI` (fond vide). Le premier bouton sous l'objet du dessus est
  journalise (`bouton derriere=`) avec son centre et l'ecart du clic ;
- sans hit UI, il donne le bouton le plus proche a moins de 160 px et l'ecart,
  ce qui permet de corriger une coordonnee de test ;
- `F9` affiche/masque les marqueurs, `F10` liste tous les boutons actifs avec
  leur centre ecran et reference.

Le marqueur est dessine dans un Canvas `ScreenSpaceOverlay` de sortingOrder
32000, avec `raycastTarget = false` : il ne bloque aucun clic.

Cas valides dans le navigateur de replays, player build #24, 1600x900
(coordonnees client haut-gauche ; le journal Unity utilise l'origine basse) :

| Cas | Clic client | Verdict journalise |
| --- | --- | --- |
| `HIT` | `PLUS D'OPTIONS` `(1151,710)` | `dessus=.../OptionsButton interactif=oui -> HIT centre=(1151,190) ecart=(0,-1)` |
| `INACTIF` | `VOIR AVEC D'AUTRES` `(917,710)` | `dessus=.../OthersButton interactif=non -> INACTIF` |
| `MISS` | fond vide `(800,870)` | `aucun hit UI` |
| panneau sur bouton | menu Options ouvert, `(1300,733)` | `dessus=.../OptionsMenu -> MISS (UI non interactif au-dessus) ; bouton derriere=.../StatsButton interactif=oui centre=(1343,190) ecart=(-43,-24)` |
| `BLOQUE` | modale Stats ouverte, `(1343,710)` | `dessus=.../StatsOverlay -> BLOQUE ; bouton derriere=.../StatsButton` |

Captures : `E:\BattleAces_cd_hit.png`, `_cd_panel.png`, `_cd_inactif.png`,
`_cd_miss.png`, `_cd_bloque.png`. Le curseur arc-en-ciel visible dessus est
celui de Windows, redessine par `BattleAces_shot.ps1`, pas un artefact du jeu.

## Limites

- HDRP 17.6 est installe et le menu est rendu par HDRP. Il n'y a pas encore de
  hangar 3D jouable : les apercus d'unites sont des images exportees.
- Les donnees de compte, boutique, classement et amis sont des demonstrations
  locales.
- Le mode en ligne reel passe par FrontEmu, pas par le backend officiel.
