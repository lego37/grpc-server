# Migration Unity 6

## Pourquoi Unity 6

L'export AssetRipper provient d'un build Unity 2022. La migration directe vers
Unity 2022.3 a ete abandonnee :

- licence Unity 2022.3 indisponible sur cette machine (code 198) ;
- les assemblies Level2 exportees ont des methodes vides ;
- les assemblies Level3 ont un IL invalide.

Le projet a donc ete migre vers **Unity 6000.6.7f1**, avec reconstruction de
l'UI a partir des prefabs retail et des assemblies Level2 utilisables.

## UGUI et TextMeshPro

Cause racine de l'UI noire : `Assets/Plugins/UnityEngine.UI.dll` et
`UnityEngine.TextMeshPro.dll` etaient des **stubs AssetRipper**. Les composants
UI existaient mais ne dessinaient rien.

Correction :

1. suppression des stubs ;
2. installation des vrais assemblies UGUI 2.6.0 et TMP fournis par le package
   integre de Unity 6 (`Packages/com.unity.ugui`) ;
3. remappage de **59 081 references** de scripts dans **533 fichiers**
   (prefabs, scenes, assets) vers les GUID reels ;
4. conservation des champs serialises UGUI/TMP existants.

Sauvegardes et cartographie :

- `E:\BattleAces_scriptref_backup` (~275 Mo)
- `E:\BattleAces_scriptrefs.json`
- `E:\BattleAces_scriptrefs.log`
- cache GUID -> asset : `E:\BattleAces_guid_names.json`

`TextMeshProUGUI.cs` a ete patche pour utiliser
`UnityEngine.Pool.ListPool<Canvas>` : le stub HDRP Core exposait un type
`ListPool` en collision.

## Shaders

Tous les shaders exportes par AssetRipper sont des **shaders factices** : ils
compilent mais ne rendent rien.

- shaders TMP : remplaces depuis TMP Essentials (cartographie
  `E:\BattleAces_tmpshaders.json`) ;
- 527 autres shaders restent factices : tout le rendu 3D/HDRP est bloque ;
- l'UI utilise uniquement le materiau `Default UI Material`, ce qui suffit aux
  ecrans.

## HDRP

HDRP 17.6.0 est installe depuis le 29/10/2026 (voir `3D_HDRP_FR.md`).
Historique : avant l'installation, `QualitySettings` et `GraphicsSettings`
pointaient vers des assets HDRP 14 exportes, invalides, et le player plantait
au demarrage. Ces references avaient ete videes pour le build #14.

Desormais :

- `Assets/Settings/HDRP.asset` est un asset HDRP 17.6 neuf, affecte a
  `GraphicsSettings.defaultRenderPipeline` et aux 4 niveaux de qualite ;
- `Assets/HDRPDefaultResources/HDRenderPipelineGlobalSettings.asset` est cree
  et enregistre pour `HDRenderPipeline` ;
- les DLL retail `Unity.RenderPipelines.*`, `Unity.VisualEffectGraph.*`,
  `Unity.Burst`, `Unity.Collections`, `Unity.Profiling.Core` et
  `Unity.Mathematics` ont ete retirees de `Assets/Plugins` (sauvegarde
  `E:\BattleAces_retail_render_dll_backup`) : Unity 6.7 fournit les memes
  assemblies, les copies retail provoquaient des erreurs CS0433 ;
- 1 874 references de script HDRP/Core/VFX ont ete remappees dans 302
  fichiers par `render_remap.py`.

Ne pas reutiliser les assets retail `Assets/MonoBehaviour/HDRP *.asset`
(HDRP 14, Unity 2022) : format serialise incompatible.

`RGame.dll` (retail) a ete retire de `Assets/Plugins` vers
`E:\BattleAces_retail_rgame_dll_backup` : compile contre HDRP 14, il reference
des types HDRP supprimes/deplaces en 17.6 et fait echouer le constructeur de
`HDRenderPipeline` (rendu noir). Les builds player excluaient deja les
`RGame*.dll`.

## Plugins RGame

Les assemblies `RGame*.dll` exportees contiennent des stubs dont la disposition
des champs ne correspond plus aux prefabs. Dans le player, Unity lisait ces
donnees serialisees et crashait pendant `Resources.Load`
(layout 36 octets au lieu de 56).

`BuildApp.ConfigurePlayerPlugins` rend tous les `RGame*.dll` **Editor-only** :

- `Any` desactive ;
- `Editor` active ;
- `StandaloneWindows64` desactive.

L'UI reconstruite n'utilise aucun type RGame. Les sondes editeur continuent de
charger ces assemblies pour inspecter les prefabs.

Consequence dans le log player : de nombreux
`The referenced script (Unknown) on this Behaviour is missing!` et un
`A scripted object ... different serialization layout` pour OptionsMenu.
**Non fatals**, l'ecran s'affiche.

## Build

`BuildApp` :

- `BuildAll` : catalogue + icones + scene + reglages, puis quitte ;
- `BuildWindowsPlayer` : `Prepare()`, `ConfigurePlayerPlugins()`, puis
  `BuildPipeline.BuildPlayer` vers `E:\BattleAcesPlayer\BattleAces.exe` ;
- `BuildCatalog` : regenere les 13 entrees de `ScreenCatalog.asset` ;
- `FontCatalogBuilder.Build` : regenere `Assets/App/Resources/LocalizedFonts.asset` ;
- `BuildScene` : recree `Assets/App/Scenes/BattleAcesMenu.unity`.

Le rapport de build compte 16 erreurs non fatales (resolution de champs
d'assemblies HDRP) mais le resultat est `Succeeded`. Taille du player ~7,4 Go
(7 586 458 025 octets pour le build #14). Fermer le player en cours avant de
relancer la compilation : l'exe ne peut pas etre ecrase s'il est encore ouvert.
Le build #14 inclut la reparation du dropdown, la fermeture des blockers et
les cartes PlayMain `2v2` / `1v1`.

## Erreurs a ne pas repeter

- **Ne pas reinstaller les DLL UGUI/TMP dans `Assets/Plugins`** : ce sont des
  stubs qui rendent l'UI noire.
- **Ne pas relancer la migration 2022.3** : licence 198 et IL Level3 invalide.
- **Ne pas activer les `RGame*.dll` dans le player** : crash `Resources.Load`.
- **Ne pas restaurer les pipeline assets HDRP dans les ProjectSettings** :
  crash au demarrage du player.
- **Ne pas convertir un prefab qui s'importe correctement** : verifier d'abord
  le rendu de la sonde ; beaucoup de prefabs sont utilisables tels quels.
- L'`MissingReferenceException` TMP sur `m_AtlasTextures` apparait apres
  `MENUPROBE ok` / `BUILDAPP ok` : benin, code de sortie 0.
- Les warnings `CS0649` des classes de deserialisation JSON sont benins.
- **Glyphe absent = texte invisible** : un label TMP cree par l'application qui
  contient un caractere absent de la police (ex. `\u25b8`) provoque une
  `NullReferenceException` dans `TMP_FontAsset.TryAddCharacterInternal` et
  annule le rebuild de tout le texte. Rester en ASCII pour les libelles neufs.
- **Polices de secours dynamiques** : les `NotoSans*-Fallback SDF` exportees
  sont en `AtlasPopulationMode.Dynamic` avec un atlas non charge dans le
  player. Des qu'un glyphe manque, TMP appelle `TryAddCharacterInternal`, leve
  `MissingReferenceException` sur `m_AtlasTextures` et le rebuild du texte est
  annule. `UiLocalization.SanitizeFonts` retire ces polices dynamiques de la
  chaine de secours ; garder les Noto statiques (`NotoSansJP/KR/SC/TC/RU`).
  Ne pas remettre les `-Fallback` dans `LocalizedFonts.asset`.
- **Le catalogue de polices doit etre reconstruit avant le player** : les
  polices de `Assets/MonoBehaviour` ne sont pas dans `Resources` ; sans
  `LocalizedFonts.asset`, elles ne sont pas incluses et le texte CJK reste
  invisible. `BuildApp.Prepare` appelle `FontCatalogBuilder.Build`.
- Les coordonnees de clic du player se calculent depuis le centre visuel du
  bouton : un clic sur le bord superieur peut sortir de la zone de 40 px.
  Le `RETOUR` d'OPTIONS est centre vers `(940, 776)` en 1600x900.
- **Clics synthetiques** : appeler `SetForegroundWindow` sur la fenetre du
  player avant chaque clic. Si la console reprend le focus, le clic part dans
  le terminal et aucun ecran ne s'ouvre (piege rencontre en validation).
- Un `AppClickTarget` ajoute dans un conteneur avec layout group doit porter
  `LayoutElement.ignoreLayout = true`, sinon le layout le deplace et le clic
  ne passe plus.
- **Ne pas estimer la position d'un bouton a l'oeil sur une capture sombre** :
  mesurer la bbox des pixels du fond du bouton. Exemple : `EQUIPER` dans le
  player 1600x900 occupe `y 802..855`, pas `766..810` ; le clic a `(806,788)`
  tombait au-dessus et aucun log n'apparaissait.
- **Un nom de noeud peut exister plusieurs fois dans un prefab** :
  `FindDeep` renvoie la premiere occurrence, qui n'est pas forcement celle
  affichee. Cas reel : `ShopMainScreen/SeasonEndText` existe sous
  `FeaturedContainer` et sous `LootBoxContainer` ; seul le second est visible.
  Utiliser `SetTextAll` (toutes les occurrences) pour les libelles dupliques.
- **Le raycast EventSystem n'est pas fiable en batchmode** : la camera rend
  dans une RenderTexture 1920x1080 alors que `Screen` vaut 640x480 ; les
  coordonnees `WorldToScreenPoint` ne correspondent pas a celles du
  `GraphicRaycaster` et le diagnostic renvoie `aucun hit`. La sonde mode 10 a
  ete retiree ; valider les clics dans le player avec une grille de
  coordonnees et les logs `[MenuController]`.
- **`TMP_Dropdown` exporte avec un `Viewport` de taille nulle** : le
  `Template/Viewport` d'`OptionsMenu.prefab` a `anchorMin = anchorMax = (0,0)`
  et `sizeDelta = (0,0)`, donc le `Content` fait `-4` de large et les items
  `-6`. La liste s'ouvre mais rien n'est dessine. `FixDropdownTemplate` doit
  reparer les rects avant la premiere ouverture.
- **Le `Blocker` de `TMP_Dropdown` survit a la destruction de l'ecran** :
  `Show()` cree un voile plein ecran sous le canvas racine. Detruire l'ecran
  sans `Hide()` laisse le voile actif et tous les clics suivants sont avales.
  `CloseDropdowns` est appele dans `ShowScreen` et `BackToMenu`.
- **Sonde : ne pas cliquer un dropdown dans la meme frame que sa creation** :
  `TMP_Dropdown.Start()` n'a pas encore initialise `m_AlphaTweenRunner` ;
  `Show()` leve `NullReferenceException` dans `AlphaFadeList`. Le probe mode 6
  appelle `SendMessage("Start")` avant le clic simule.
- **Sonde : rendre apres `Dump()`** : le PNG etait rendu avant l'ouverture de
  la liste et montrait donc l'etat precedent. `MenuProbe` fait un second
  `camera.Render()` apres le dump.
- **Ne pas reutiliser un mode de dump existant** : le probe des centres de
  boutons PlayMain a d'abord pris le numero `7`, qui masquait l'arborescence
  complete. Il utilise maintenant `11`.
- **Coordonnees de clic du selecteur de langue** : en 1600x900, le champ
  LANGUE est centre vers `(593, 636)` et la premiere ligne vers `(473, 663)`.
  Cliquer a `y = 636` touche le champ et referme la liste ; ce n'est pas un
  chevauchement de la liste.
- **Ne pas oublier de fermer le player avant un build** : l'exe ne peut pas
  etre ecrase s'il est encore ouvert. Build #13 avait ete lance avec le player
  #12c actif ; le processus a ete tue avant la fin de la compilation.
- **IL2CPP : `Unity.Mathematics` manquant** — le build #15 a echoue a l'etape
  `ManagedStripped` :
  `Mono.Cecil.AssemblyResolutionException: Failed to resolve assembly:
  'Unity.Mathematics, Version=1.0.0.0'`. Trois plugins d'`Assets/Plugins`
  referencent cette assembly : `ALINE.dll`, `MagicaClothV2.dll`,
  `Unity.Splines.dll`. Depuis Unity 6.7 le package `com.unity.mathematics`
  est un shim 1.4.0 (assembly de forwarders vers le module moteur
  `UnityEngine.MathematicsModule`) : il doit etre declare dans
  `Packages/manifest.json`. Il ne l'etait pas. Correctif :
  `"com.unity.mathematics": "1.4.0"`. Sans lui, l'editeur compile mais le
  linker du player echoue.
- **`MissingReferenceException: m_AtlasTextures of TMP_FontAsset` pendant le
  build** : leve par `TMP_PreBuildProcessor` sur les polices de fallback
  dynamiques dont l'atlas a ete supprime par `SanitizeFonts`. **Non fatal** :
  le build continue et le player affiche le texte. Ne pas l'interpreter comme
  la cause d'un echec ; chercher `BUILDAPP player : Failed` et les erreurs
  `error CS` / `Mono.Cecil` dans le journal.

## Build #16 et player #16

- Build #16 : `BUILDAPP player : Succeeded (2 erreurs, 7 629 427 394 octets)`,
  journal `E:\BattleAces_build_player16.log`. Les 2 erreurs sont les
  avertissements TMP de prebuild (voir ci-dessus), pas des erreurs de link.
- Player #16 valide : menu HDRP (fond navy, cartes `1vAI`, `2v2`, `1V1`),
  OPTIONS puis `RETOUR`, REPLAY (lecture `00:03 / 04:12`, carte, marqueurs,
  timeline), bascule japonais puis retour francais. ClickDebug confirme les
  hits. Aucun `@...` dans l'UI.
- Le player #16 journalise encore l'exception TMP de `ReplayUI` ; elle est
  corrigee dans le player #17 (section suivante).

## Correctif TMP ReplayUI (player #17)

- **Symptome** : a l'ouverture de `ReplayUI`, `NullReferenceException` dans
  `TMP_FontAsset.TryAddCharacterInternal` via
  `SearchFallbacksForCharacter` (deux niveaux). Le texte s'affichait quand
  meme ; l'exception etait non fatale mais polluait le journal.
- **Cause** : `ReplayPlayer` cree ses libelles avec `_font`, charge depuis
  `Resources/fonts & materials/Tomorrow-Medium SDF`. Cette copie n'est
  referencee par aucun `TMP_Text` de prefab : `UiLocalization.SanitizeFonts`
  ne la visitait donc jamais. Sa chaine de secours pointe vers des doublons
  (`..._0`) des polices Noto dont l'atlas dynamique est absent
  (`m_AtlasTextures[0] == null`). Les copies valides du catalogue ont, elles,
  un atlas lisible (JP/SC Medium/Bold).
- **Correctif** : `UiLocalization.SanitizeFont(TMP_FontAsset)` public ;
  `MenuController.ShowScreen` nettoie `_font` avant de creer les libelles
  d'ecran, et `ReplayPlayer.Initialize` le nettoie aussi. Le nettoyage reste
  limite aux secours dynamiques dont l'atlas est inutilisable ; les secours
  JP/SC valides sont conserves.
- **Ne pas nettoyer tout le catalogue dans `ConfigureFonts`** : a ce moment
  les polices ne sont pas encore initialisees et les doublons valides
  paraissent sans atlas ; on supprimait alors les secours JP/SC utiles.
- **Sonde** : `Assets/App/Editor/FontProbe.cs` journalise pour chaque police
  le mode, les atlas (nom, null, `isReadable`) et la police source. Commande :
  `Unity.exe -batchmode -quit -projectPath <projet> -executeMethod App.EditorTools.FontProbe.Run -logFile E:\BattleAces_fontprobe.log`.
- **Exception editor-only a la fermeture** : apres un probe, TMP leve
  `MissingReferenceException: m_AtlasTextures` dans
  `TMP_EditorResourceManager` pendant `EditorApplication.Exit`. Elle vient de
  l'editeur, pas du player ; ne pas la confondre avec l'exception runtime.
- **Legende replay** : le glyphe `U+25CF` (cercle noir) n'existe ni dans
  Tomorrow ni dans NotoSans-Symbols ; remplacer par `U+2022` (puce), present
  dans Tomorrow.

## Build #17 et player #17

- Build #17 : `BUILDAPP player : Succeeded (2 erreurs, 7 629 427 906 octets)`,
  journal `E:\BattleAces_build_player17.log`. Les 2 erreurs sont toujours les
  avertissements TMP de prebuild, pas des erreurs de link.
- Player #17 : menu HDRP, OPTIONS puis `RETOUR`, REPLAY
  (`00:03 / 04:12`, carte, marqueurs, timeline, legende `U+2022`).
  `Select-String -Pattern 'Exception'` sur `E:\BattleAces_player17.log` :
  **0 hit**. Le player #16 en avait 8, toutes dans
  `TMP_FontAsset.TryAddCharacterInternal`.
- Les secours retires apparaissent une fois dans le journal :
  `[UiLocalization] secours retire : <police> (atlas dynamique absent)`.
  Les doublons valides JP/SC du catalogue ne sont pas retires.
- Avertissement preexistant conserve : `The character used for Ellipsis is
  not available in font asset [Tomorrow-Bold SDF] ... Switching Text Overflow
  mode to Truncate`. Present aussi dans le player #16 ; non bloquant, il
  remplace juste l'ellipse par une troncature sur un label retail.

## Build #23 et player #23

- Build #23 : `Succeeded (2 erreurs, 7 635 600 066 octets)`, journal
  `E:\BattleAces_build_player23.log`. Les 2 erreurs restent des shaders
  exportes factices ; aucune erreur C#.
- Contenu valide : navigateur de replays (99 entrees), apercu anime, decks,
  statistiques, `VOIR EN SOLO`, multi grise hors ligne, 16 locales, carte
  alignee en Y uniquement, secours dynamique complet des polices CJK/RU.
- Lecture solo verifiee en `ja`, `fr` et `zh-CN` : titre, statut, carte,
  boutons et retour localises ; QG local en bas a droite, QG ennemi en haut a
  gauche.
- Balayage 15 locales du navigateur : aucun tofu ; seul l'avertissement
  d'ellipse `Tomorrow-Bold SDF` apparait une fois par locale.
- **Sortie de l'editeur** : apres le `Build succeeded`, Unity se termine sur
  une pile `Application::Exit` / `EditorApplication_CUSTOM_Exit`. Le player
  est complet et fonctionnel ; ne pas relancer le build a cause de ce code de
  sortie.
- `LocalizedFonts.asset` contient bien les sources `japaneseSource`,
  `koreanSource`, `simplifiedChineseSource`, `traditionalChineseSource`,
  `russianSource` utilisees par `LocaleFont`. `FontCatalogBuilder.cs` a ete
  modifie apres le build #23 mais uniquement pour l'editeur : le player #23
  utilise deja l'asset construit a 20:27.
- Build #24 : meme projet, ajout du fond de menu retail retaille
  (`TuneMenuBackground`) ; voir le journal
  `E:\BattleAces_build_player24.log`. Premiere version trop sombre : l'aplat
  et les alphas sortaient presque noirs apres le tonemap HDRP et la fleche
  basse restait blanche.

## Build #25 et player #25

- Build #25 : `Succeeded (2 erreurs, 7 635 600 574 octets)`, journal
  `E:\BattleAces_build_player25.log`. Meme taille que #24 ; les 2 erreurs sont
  toujours les shaders exportes factices.
- Fond de menu final, fixe apres `NormalizeMaterials` : `AppMenuWash`
  `(0.055, 0.10, 0.15)`, `Grid` 0.18, `Grid_Crosses` 0.26, `Glow` 0.55,
  `BottomFlair` 0.90 teinte `(0.22, 0.52, 1)`. `BackgroundContainer` reactive,
  `Watermarks` et `2DBackground` masques.
- Player #25 a 1600x900, `fr` : menu capture dans
  `E:\BattleAces_p25_menu.png`. Moyenne d'image `(21.8, 24.9, 28.2)` contre
  `(25.3, 27.7, 36.0)` pour la reference retail `qa_menu_deck.png` ; grille,
  halo et fleche basse bleue visibles, plus de fond noir.
- Navigateur : `E:\BattleAces_p25_browser.png` (99 replays, apercu anime,
  decks). `VOIR EN SOLO` : `E:\BattleAces_p25_solo2.png`, titre et statut
  localises, QG local bleu en bas a droite, QG ennemi rouge en haut a gauche.
  `RETOUR` revient au navigateur (`E:\BattleAces_p25_return.png`) et `F8`
  revient au menu (`E:\BattleAces_p25_f8.png`).
- `ClickDebug` valide sur ce build : `HIT`, `INACTIF`, `MISS` avec et sans UI
  au-dessus, `BLOQUE` ; details et coordonnees dans `UI_REELLE_FR.md`.

## Revalidation 2026-11-05 (build #25, meme binaire)

- Le player installe dans `E:\BattleAcesPlayer` est bien le build #25 :
  `BattleAces_Data/globalgamemanagers` date du 31/10/2026 22:04, taille
  `7 635 600 574` octets.
- Relance a 1600x900, `fr` : menu `E:\BattleAces_verify5_menu.png` (fond
  retail, cartes `1vAI` / `2v2` / `1v1`, colonnes gauche et droite),
  navigateur `E:\BattleAces_verify5_browser.png` (99 rediffusions, apercu
  anime, decks, `VOIR AVEC D'AUTRES` grise), `VOIR EN SOLO`
  `E:\BattleAces_verify5b_solo.png` (lecture `00:12 / 00:41`, QG local bleu en
  bas a droite, QG ennemi rouge en haut a gauche, trou central non retourne).
  Aucune regression depuis la premiere validation #25.
- Script de revalidation : `work/BattleAces_verify5.ps1 -Tag verify5` (menu +
  navigateur + solo, un seul passage). Voir aussi la note de calibration du
  clic dans `ECHECS_FR.md`.

## Build #26 et player #26

- Build #26 : `Succeeded (2 erreurs, 7 635 871 090 octets)`, journal
  `E:\BattleAces_build_buttons2.log`. Les 2 erreurs sont toujours les shaders
  exportes factices. `BattleAces_Data/globalgamemanagers` date du 06/11/2026
  00:42 ; l'`.exe` et les DLL du player n'ont pas change (meme binaire Unity).
- Contenu : habillage retail des boutons (`StyleRetailFrames`,
  `AppButtonSkin`), badge de gain des cartes (banniere + insigne + `1500`),
  suppression du libelle « LIEU : » duplique sur les cartes.
- Revalidation 2026-11-06, 1600x900, `fr` :
  `E:\BattleAces_verify6_menu.png` (cadres cyan sur les 10 entrees, badges
  `1500`, `REPLAY` identique a `OPTIONS`),
  `E:\BattleAces_verify6_browser.png` (boutons retail, `VOIR EN SOLO` orange),
  `E:\BattleAces_verify6_solo.png` (lecture, `Retour` retail).
  `ClickDebug` : `HIT` sur `ActionBar/SoloButton` (`ecart=(74,22)`, bouton de
  300 px).

## Build #27 et player #27

- Build #27 : `Succeeded (2 erreurs, 7 635 873 298 octets)`, journal
  `E:\BattleAces_build_27.log`.
- Contenu :
  - **carte dans le bon sens** : `WorldToMap` passe a `u = 1 - nx`, `v = nz`
    (miroir X) et `BuildMapTexture` inverse les colonnes ; perspective 180
    degres pour l'alliance 1 (`ReplayUtil.FlippedPerspective`). Voir
    `REPLAY_FR.md` § « Rendu » pour les trois preuves ;
  - **survol de tous les boutons** : `AppButtonHover` (sprite
    `Hover`/`Pressed`, cadre eclairci, trait d'accent) pose sur chaque
    `Selectable` du menu et des ecrans ; l'ancien raycast de
    `MenuController.Update` est supprime.
- Revalidation 2026-11-06, 1600x900, `fr` :
  `E:\BattleAces_verify7_menu.png`, `_verify7_browser.png` (apercu de carte
  miroir : base locale bleue en bas a gauche, ennemie rouge en haut a droite),
  `_verify7_solo.png` (idem en lecture). `ClickDebug` : `HIT` sur
  `ActionBar/SoloButton`.

## Build #28 et player #28

- Build #28 : `Succeeded (2 erreurs, 7 635 893 810 octets)`, journal
  `E:\BattleAces_build_28.log`.
- Contenu : **import des shaders retail**. `GUI SSU`, `Additive SSU` et
  `UI/Glow` sont reconstruits en HLSL dans les `.shader` exportes (bloc
  `Properties` conserve, donc les 26 materiaux `UI_AddColor_*` gardent leurs
  valeurs et mots-cles). 128 images du menu sont rendues par les vrais
  shaders ; `NormalizeMaterials` ne neutralise plus que les materiaux encore
  factices (54). Les alphas de `Grid` / `Grid_Crosses` / `Glow` /
  `BottomFlair` redeviennent ceux du prefab. Les fonds de lueur des boutons
  de menu sont masques au repos (etat Doozy) et reveles au survol.
  Details : `SHADERS_FR.md` et `Documentation/ui_menus/shaders/`.
- Revalidation 2026-11-06, 1600x900, `fr` :
  `E:\BattleAces_verify8_menu.png` (cadres cyan, contour interieur des
  contrats, badges, filigrane LEGO37), `_verify8_browser.png`,
  `_verify8_solo.png`. `ClickDebug` : `HIT` sur `ActionBar/SoloButton`.

## Build #30 et player #30

- Contenu : fond de menu **anime** (`AppMenuBackgroundAnim`, presets § 8.1 :
  pulsation d'echelle et fondu de la grille, fondu du halo, derive des
  filigranes Steam), **interactions** de tous les ecrans (dialogues retail
  `Common_SimpleDialog` / caisse / achat de niveaux instancies au-dessus de
  l'ecran, `Echap` ferme) et 20 cles de localisation supplementaires
  (`@GlobalUI/...`, `@Shop/...`, `@Battlepass/...`, `@FriendsList/ViewProfile`)
  regenerees dans les 16 langues. Etat : `INTERACTIONS_FR.md`.
- Cinq dialogues ajoutes au catalogue (`Common_SimpleDialog`,
  `Shop_OpenLootBoxDialog`, `Shop_RewardSummaryDialog`,
  `Shop_LootBoxInfoDialog`, `Battlepass_PurchaseLevelsDialog`) ; catalogue a
  **18 entrees**.
- Sonde : `BA_PROBE_DIALOG` (+ `_TITLE`, `_BODY`) rend un dialogue dans le PNG
  (`E:\BattleAces_dialog5.png` : titre localise, OK orange retail, ANNULER).
- Revalidation 2026-11-06, 1600x900, `fr` :
  `BattleAces_verify5.ps1 -Tag verify9` (menu, navigateur, `VOIR EN SOLO`) ;
  `BattleAces_dialogs.ps1 -Tag verify32` : deux captures du fond anime
  (diff moyenne 0,09 entre les deux) et parcours reel
  **BOUTIQUE (150,585) -> HIT `ShopButton/AppClickTarget` -> ACHETER (625,731)
  -> HIT `Purchase1Button/AppClickTarget` -> dialogue `PACKS` / `Confirmer ?`
  avec OK orange et ANNULER** (`E:\BattleAces_verify32_dialog.png`).
- Point cosmetique constate : le libelle `OPTIONS` du bas deborde legerement sur
  le bouton `REPLAY` voisin (largeur de libelle du prefab).
