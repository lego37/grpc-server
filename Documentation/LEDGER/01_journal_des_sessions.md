# Journal des sessions

Format : `date — objectif — décisions/artefacts — erreurs`. Les erreurs
détaillées vont dans [`02_erreurs_a_ne_pas_repeter.md`](02_erreurs_a_ne_pas_repeter.md).

---

## 2026-10-28 — UI retail / sondes Frida
- Tentatives de sondes Frida sur l'UI retail ; abandonnées (input synthétique).
- Archive : `serveur/analysis/_archive/2026-10-28/`.
- Décision : piloter le retail **à la souris**, pas au clavier synthétique.

## 2026-10-29 — Validation gRPC
- Preuves de validation du 29/10 : `demarrage/preuves/2026-10-29/`.
- Analyse `grpc_csharp_ext.dll`, saturation du pool gRPC.
- Décision : ne pas remplacer la DLL retail ; corriger le pool côté serveur.

## 2026-10-30 — HDRP / RGame / ui_menus
- Création des dossiers `HDRP/`, `RGame/`, `ui_menus/`.
- FSM principale (14 états) prouvée par désassemblage `GameAssembly.dll`.
- Replay : options lues par le code retail (plus « inertes »).
- Erreurs : `RGame.dll` exporté = stubs ; shaders exportés factices.

## 2026-10-31 — Réseau / Steam / backend
- Création de `reseau_et_steam/` (10 fiches) + `rgame_generated/` (annexes
  protobuf exhaustives) + `services/` (11 contrats).
- Décision : FrontEmu monolithe = mode de référence qui fonctionne.
- Erreurs : ne pas attendre `check_client_version` ; ne pas gzipper les inputs ;
  `GameData` doit être gzippé.

## 2026-11-01 — Services UI + shaders
- Création de `ui_menus/services/` (13 fiches) et `ui_menus/shaders/` (12 fiches).
- Recettes HLSL/ShaderGraph, matériaux, transitions.
- Erreurs : GUID Addressables non résolus ; polices/TMP.

## 2026-11-03 → 2026-11-05 — IA / navigation / collisions
- Création de `IA_Navigation_Collisions/` (10 fiches + outils).
- Preuves runtime Frida : graphe de coins, collisions, composants, `dt`.
- Résolutions : formule floue (trapèze, IL2CPP), `FootprintComponent`,
  `CollidedComponent`, `dt`/tick, `EdgeAirSpace`, `0x87D08F8F`.

## 2026-11-05 — Hub + LEDGER (cette session)
- Audit des 5 domaines ; création de [`../README.md`](../README.md) (hub) et du
  `LEDGER/`.
- Décision : un seul endroit pour les points ouverts (`04_points_ouverts.md`),
  un seul endroit pour les pièges (`02_erreurs_a_ne_pas_repeter.md`).
- Décision : template obligatoire (`00_contrat_de_documentation.md`).
- Vérification d'intégrité : **183 fichiers `.md`**, 0 lien cassé, 0 tableau
  irrégulier, 0 fence impaire (hors archives).
- Sections « ouvert / prochaines étapes » converties en « limites » et
  rattachées au registre.
- Sections « dépendances / points d'entrée / contraintes » ajoutées aux
  catalogues backend et UI ; checklist « reproduire n'importe quel shader ».

---

## 2026-11-05 — Fonctions natives : comportement complet (session 2)
- Audit de tous les domaines ; constat : les systèmes natifs étaient **listés
  mais non décrits** (le reproche portait sur les fonctions « juste appelées »).
- Création de `IA_Navigation_Collisions/fonctions/` : `00_math_fixed` +
  `01`–`13` (14 systèmes, IA native, primitives Q32.32, noyaux).
- Décodage des noyaux : `0x18018D100` (position), `0x18017A6C0` (vitesse),
  `0x180181780` / `0x180182F50` (steering), `0x180168E30` (obstacles),
  `0x1800F1290` (validation), `0x180161E60` (orbite).
- Création de [`../HDRP/12_exports_simulation.md`](../HDRP/12_exports_simulation.md) :
  corps réel des exports `Sim*` (wrapper → lambda → `0x18000EF80`,
  `0x1800105F0`, …).
- Résolution des **arguments CLI** : `--ReplayFiles` etc. (littéraux
  `global-metadata.dat` 13952/13954/13955/13951 + `ParseAliases`
  case-sensitive).
- Résolution de la **formule `PlayMode.Spring`** : désassemblage de
  `SpringEasing.Calculate` (`0x180934510`), `powf` + `sinf`, constantes
  2.5 / 0.2 / π / 2.2 / 1.2.
- Nouveau registre [`08_inventaire_fonctions.md`](08_inventaire_fonctions.md).
- Erreur consignée : Ghidra **fusionne** les petites fonctions (vérifier la
  vtable + Capstone).
- Vérification : 202 fichiers `.md`, 0 lien cassé, 0 tableau irrégulier.

---

## 2026-11-05 — Couche fonctions managées `RGame` (session 3)
- Création de `RGame/fonctions/` (9 fiches) par **désassemblage annoté**
  (`il2cpp_disasm.py` + `il2cpp.json` + `names_index.tsv`) :
  boot/init (ordre exact de `RGameSingleton.Init`, 46 étapes),
  FSM (14 états), pont `Simulation` (thread, `CreateGame`, frames),
  carte (`MapManager`/`Map`), réseau client (`ProcessJoinedGame`, gzip),
  gameplay (30 systèmes, `UnitManager`, FOW, sélection, IA),
  replay (DEFLATE/protobuf, smoke test, `CreateGame(recordFrames=true)`),
  données (`StaticGameData`, MD5 `GameConfigHash`), plateforme (Steam/audio).
- Résolutions : `MenuSceneManager.IsCockpitLoaded` (`0x3B6F910`) ;
  `SoundEventType.MenuTransition = 19` ; script HDRP `1629627135` (MonoBehaviour
  `RGame.dll` sans champ) ; `UIFadeEffect.UpdateUIVisibility` (pas linéaire) ;
  ordre exact de `ServiceManager.Init` ; dispatch de `ProcessEndOfGameResponse`.
- Vérifié : `default` et `Battle Aces (Beta) - free` partagent **les mêmes
  hashes** (`GameAssembly`, `Simulation`, `aiprogram`).
- Vérification : 212 fichiers, 0 lien cassé, 0 tableau irrégulier.

---

## 2026-11-05 — Fonctions UI runtime et serveur de référence (session 4)
- Création de `ui_menus/fonctions/` (3 fiches) : pools/prefabs
  (`UIPoolManager`, `UIObjectPool`, `UIPrefabTable`), lifecycle/navigation
  (`UILifecycleOwner`, `UIMenuController`, `NavigationStack`, `ShowUIObject`),
  popups/login (`UIPopupController`, `UILoginFlowController`) — désassemblage
  annoté.
- Création de `reseau_et_steam/services/12_serveur_de_reference.md` :
  architecture FrontEmu (3 services), `FrontConnection`, `GameConnection`,
  `process_game` (connect/join/ready/input/end), `GameRoom.maybe_start`,
  boucle lockstep 20 fps (protobuf brut, `debug_game_speed=1.0`), IA désignée,
  `EndOfGameResponse`. Handler par handler + code Python/C#.
- Vérification : 217 fichiers, 0 lien cassé, 0 tableau irrégulier.

---

## 2026-11-05 — Assets/GUID et format carte (session 5)
- `MapMeta.LoadMapData` (`0x3DBF660`) décodé : `.cells.bytes` est **généré**
  depuis `PathfindTexture` (header `SimCellDataHeader` + octets de flag),
  `CellSize` en **Q32.32** (`float * 2^32`). `.height.bytes` **non lu** par le
  client.
- Scan brut de **tous** les bundles (build `default` + build de travail) :
  `_Hologram_Noise` et la scène cockpit `b0e7222a…` **absents partout**.
  > **Correction (2026-11-06)** : le scan cherchait le nom de propriété `_Hologram_Noise` ; l'asset est `scanline_distorted.png` (bundle `c072…`, GUID catalogue `60dca22f…`). La scène cockpit reste absente du catalogue, mais le repli `UIMenuCanvas` est le chemin livré.
- Les 3 GUID UI non résolus sont des **RenderTextures runtime** / matériau VFX
  (`m_TargetTexture`, `Confetti_VFG`), + 1 référence built-in nulle.
- `process_front` : table des **30 branches** (entrée → réponses) documentée.
- Vérification : 217 fichiers, 0 lien cassé, 0 tableau irrégulier.

---

## 2026-11-05 — Revalidation build #25 et renvois de documentation (session 6)
- Revalidation du client Unity : `E:\BattleAcesPlayer` est bien le build #25
  (`BattleAces_Data/globalgamemanagers` du 31/10/2026 22:04, `7 635 600 574`
  octets). Menu, navigateur (99 replays, `VOIR AVEC D'AUTRES` grisé) et
  `VOIR EN SOLO` rejoués à 1600x900 `fr` : aucune régression
  (`E:\BattleAces_verify5_menu.png`, `_verify5_browser.png`,
  `_verify5b_solo.png`). Carte alignée en Y uniquement : QG lan bleu en bas à
  droite, QG rouge en haut à gauche.
- Correction : trois commentaires de code renvoyaient vers
  `work/unity/replay/ECHECS_FR.md` et `work/unity/replay/ALIGNEMENT_CARTE_FR.md`,
  dossier inexistant. Renvois recâblés vers `work/unity/REPLAY_FR.md` et
  `work/unity/ECHECS_FR.md`.
- Outil : le premier clic après lancement peut être décalé ; lire
  `[ClickDebug] clic ecran=(...) -> HIT|MISS ... ecart=(dx,dy)` avant de
  conclure qu'un bouton ne répond pas (`work/unity/ECHECS_FR.md`).

---

## 2026-11-06 — Replay : levée des inférences (session 6)
- Désassemblage des méthodes replay restantes : `Init`, `OnSimulationShutdown`,
  `AddReplayInputActions`, `Play()`, `BeginSpectate`, `ChangeState`,
  `LockStepAdvanceFrame`, `LoadReplayFromFile`, `GenerateCrashMetadata`, et les
  états `PlayReplayState` / `SeekReplayState` / `SeekingLiveReplayState`.
- Prouvé : `Play(speed)` → `ChangeState(PlayReplayState)` ; `Play`/`Seek.Update`
  → `StepTo` + `LockStepAdvanceFrame` → `PushSimMessage` ; `SeekingLive.Update`
  → `StepTo` seul ; `ReadyReplayState.Update` → `CreateGame(recordFrames:true)`.
- Prouvé : autosave appelé par `ProcessJoinedGame`, `CleanupGameState`,
  `HandleApplicationQuit` ; `AddReplayInputActions` rejette les frames
  hors-séquence/différentes ; `GenerateCrashMetadata` = base64 du `.rep`.
- Prouvé : barre de progression = `CurrentFrame / FrameCount`, libellé
  `"{0} x"`, et `ReplayFrameAllocator` (pages 32 Ko, bornes, exceptions).
- `HDRP/10` et `RGame/09` ne contiennent plus d'inférence replay (hors légende).
- Vérification : 217 fichiers, 0 lien cassé, 0 tableau irrégulier.


---

## 2026-11-06 - Boutons retail du menu (session 7)
- Retour utilisateur : « les boutons ne sont pas les memes que dans la version
  retail », seuls `OPTIONS` et `QUITTER` etaient corrects.
- Diagnostic (`MenuProbe BA_PROBE_DUMP=7` sur le menu, plus la capture retail
  `demarrage/preuves/2026-10-28/accueil_retail_20261028_1947.png`) : les cadres
  des boutons du menu sont des lignes `TopBorder`/`LeftBorder`/`RightBorder`/
  `BottomBorder` colorees par un materiau additif factice
  (`UI_AddColor_MenuButtonsBorder`). Une fois le materiau neutralise
  (`NormalizeMaterials`), ces lignes recevaient `(0.04, 0.09, 0.145, 0.35)` :
  invisibles sur le fond du menu. `OPTIONS`/`QUITTER` avaient survecu car leur
  fond est le sprite `UI-commonButton_Base`, sans materiau additif.
- Correction : `MenuController.StyleRetailFrames` (appele au menu et sur chaque
  ecran) remet cadre cyan `(0, 0.60, 1, 0.24)`, separateurs `0.12`, accents de
  cartes `(0.70, 0.85, 1, 0.30)`, fonds translucides `(0.03, 0.08, 0.14, 0.35)`
  et accent de survol eteint au repos. Deux pieges corriges : les entrees
  BATTLEPASS / SAISON 1 portent leurs cadres en enfants directs (pas de groupe
  `Borders`) et leur fond s'appelle `Hover` ; et `FindDeep` renvoyait la racine,
  si bien que le `LeftBorder` du `HighlightBorder` etait double sur le bord
  gauche (utiliser `Transform.Find`).
- Mesure : le rendu HDRP melange en espace lineaire. Un alpha 0.66 donnait un
  cadre `(25,157,216)` pour une reference retail `(2,72,134)` ; l'alpha 0.24
  donne `(0,72,141)`.
- Boutons applicatifs : `REPLAY`, `RETOUR` et la barre d'action du navigateur
  de replays etaient des aplats bleu nuit. Nouveau `AppButtonSkin`
  (sprites `UI-commonButton_Base`/`Hover`/`Pressed`/`Disabled`/`shadow` et
  `secondary` orange pour `VOIR EN SOLO`), avec ombre portee et transitions.
- Reste ouvert : badge de gain des cartes de mode **retabli** (banniere,
  insigne importe depuis le PNG brut, valeur `1500`). L'insigne depend de
  `BuildApp.ImportRetailBadgeIcon` : sans cet import, le badge s'affiche sans
  icone.
- Fichiers : `Assets/App/Runtime/MenuController.cs`,
  `Assets/App/Runtime/AppButtonSkin.cs`,
  `Assets/App/Runtime/ReplayBrowser.cs`, `Assets/App/Runtime/ReplayPlayer.cs` ;
  docs `work/unity/UI_REELLE_FR.md`, `ECHECS_FR.md`, `README_FR.md`.

---

## 2026-11-06 - Carte (miroir X), survol de tous les boutons (session 8)
- Retour utilisateur : la carte du replay est retournee et le survol ne marche
  que sur les boutons re-habilles.
- **Carte** : le bon repere est un **miroir de X**, pas l'identite ni une
  rotation de 180 degres. Preuves : (1) les six trous du sprite retail
  `Assets/Texture2D/RGame1v1_Minimap_BG.png` (`MapMeta.MinimapBGImage`)
  coincident avec la grille `PathfindTexture` sous un seul miroir d'axe
  (IoU 0,978 contre 0,486 pour les deux autres hypotheses) ; (2) la capture
  retail `concept_&_correction/ba_replay_01.png` montre le joueur a sa base
  avec le rectangle de camera en bas a gauche du minimap ; (3)
  `RGame1v1_MetaData.asset` place les 10 unites initiales sur des cellules
  praticables avec ce miroir, et 8 dans le vide avec les deux autres.
  `WorldToMap` passe a `u = 1 - nx`, `v = nz` ; `BuildMapTexture` inverse les
  colonnes. La perspective 180 degres de l'alliance 1
  (`_flippedPerspectiveAlliances = [1]`) est appliquee par
  `ReplayUtil.FlippedPerspective` quand `localTeam == 1`.
- **Piege documente** : les quatre `BattleAces_mask_*.png` du 31/10 ne sont pas
  une reference d'orientation (carte dessinee avec Y inverse, seuls les
  marqueurs variaient). La carte etant point-symetrique (art : IoU 0,989 avec
  sa rotation 180), la forme ne distingue pas deux reperes opposes de 180
  degres : seul le placement des marqueurs change, et c'est ce qui a induit la
  conclusion erronee de la session 6.
- **Survol** : `AppButtonHover` (nouveau) pose sur chaque `Selectable` :
  variante `Hover`/`Pressed` des fonds `UI-commonButton_*`, cadre eclairci et
  trait d'accent pour les `Borders`, teinte du fond translucide des entrees de
  menu. Comptage : menu 22, OPTIONS 11, BOUTIQUE 13. L'ancien raycast par
  frame dans `MenuController.Update` est supprime.
- Build #27 (7 635 873 298 octets) verifie : menu, navigateur (carte miroir),
  lecture solo, `HIT` sur `VOIR EN SOLO`. Captures `_verify7_*`.
- FrontEmu (a suivre) : le badge de rang vient du serveur
  (`MatchmakingRating.league` / `AccountData.ratings`) ; FrontEmu sert une
  ligue fixe (`--league`, defaut IRON) sans la deduire de la note, d'ou le
  badge par defaut du client retail. Voir la session suivante.

## 2026-11-06 - Shaders retail importes et fond de menu anime (session 9)
- **Shaders** : les corps HLSL de `Sprite Shaders Ultimate/GUI SSU`,
  `Additive SSU` et `UI/Glow` sont reconstruits **dans les `.shader` exportes**
  (le bloc `Properties` d'AssetRipper est conserve : les 26 materiaux
  `UI_AddColor_*` gardent valeurs et mots-cles, aucune renumeration de GUID).
  Modules : AddColor (+ contraste, + masque), InnerOutline, PingPongGlow,
  Shine (+ Brightness, + masque), Hologram (distorsion bruit + scanlines),
  Glitch, Pixelate, Saturation ; SineScale en vertex pour `Additive`.
- Effet : 128 images du menu passent des aplats neutralises au rendu retail
  (cadre cyan, contour interieur cyan des contrats, grille, bordures de
  cartes) ; `NormalizeMaterials` ne touche plus que les 54 images encore
  factices. Les alphas `Grid` / `Grid_Crosses` / `Glow` / `BottomFlair`
  redeviennent ceux du prefab : la correction de la session 6 ne compensait
  que les materiaux neutralises.
- Fond de menu anime (`AppMenuBackgroundAnim`) d'apres
  `11_animations_et_transitions.md` § 8.1 : `Grid` / `Grid_Crosses` pulsent en
  echelle 1 -> 1,3 (PingPong 0,85 s OutExpo, delais 0,8/0,9 s) et apparaissent
  en fondu 2 s ; `Glow` en fondu 2 s (delai 1 s) ; filigranes Steam derives de
  x = 250 a -250 en 10 s. Les filigranes sont de nouveau affiches.
- Pieges consignes (shaders Canvas) : `TransformObjectToWorld` /
  `UNITY_MATRIX_M` absents hors SRP (declarer `unity_ObjectToWorld` /
  `unity_MatrixVP`), `line` est un mot reserve HLSL, `_Time` doit etre declare
  avec `Common.hlsl` seul. Voir `work/unity/SHADERS_FR.md` et
  `Documentation/ui_menus/shaders/12_pieges_et_limites.md`.
- FrontEmu : la ligue servie n'est plus une constante mais est deduite de la
  note (`served_league`, `LEAGUE_RATING_MIN`, `--league -1` = auto) ; l'insigne
  de rang du client vient de `MatchmakingRating.league`, pas de `mmr`, donc une
  ligue fixe face a une note qui evolue affichait un badge faux. Bornes
  documentees comme reconstruction (le ladder retail n'est pas dans les
  assets).
- Build #28 (7 635 893 810 octets) verifie : menu, navigateur, lecture solo,
  `HIT` sur `VOIR EN SOLO`. Captures `_verify8_*`.
- **Interactions** : les ViewModels retail ne tournent pas, donc chaque bouton
  d'ecran est recable. Nouveau `MenuController.ShowDialog` : un prefab de
  dialogue retail est instancie **au-dessus** de l'ecran courant (il ne le
  remplace pas), habille par `PrepareScreen`, avec les libelles des tables du
  jeu ; `Echap` ferme. Cinq dialogues au catalogue (`Common_SimpleDialog`,
  `Shop_OpenLootBoxDialog`, `Shop_RewardSummaryDialog`, `Shop_LootBoxInfoDialog`,
  `Battlepass_PurchaseLevelsDialog`) et cablage de : boutique (9 boutons),
  sentier de la guerre (8 + 4 paliers), deck (5 + 8 emplacements), amis,
  uncapped TV, classement (8 lignes), collection (54 cartes). Etat detaille :
  `work/unity/INTERACTIONS_FR.md`.
- **Localisation** : 20 cles ajoutees a `serveur/analysis/loc_ui_map.py`
  (`KEYED_LABELS`) et tables regenerees pour les 16 locales : boutons de
  dialogue (`@GlobalUI/Confirm`, `Cancel`, `Save`, `Load`, `AreYouSure`,
  `Btn/Ok`, `Btn/Yes`, `Btn/No`, `Close`) et libelles d'ecrans
  (`@Shop/BtnOpen`, `Claim`, `EncryptedPackage`, `Bundles`, `BestDeal`,
  `BonusHCTitle`, `@Battlepass/PurchaseLevels`, `@Battlepass/LevelValue:1..4`,
  `@FriendsList/ViewProfile`). `ui_fr.json` : 308 -> 328 entrees ; les 16
  locales contiennent les nouvelles cles.
- **Fond anime** (`AppMenuBackgroundAnim`) et `MenuProbe` : nouvelle variable
  `BA_PROBE_DIALOG` (+ `_TITLE`, `_BODY`) pour rendre un dialogue dans la sonde.
- Build #30 (dialogue + interactions + fond anime) : voir `MIGRATION_FR.md`.

---

## 2026-11-06 — Deck d'unité : pile complète (session 10)
- Création de `Documentation/deck_unite/` (README + 14 fiches) : modèle `Deck`,
  `DeckConfiguration`/`DeckSlotFlags`, persistance `gameconfig-localuser.toml`,
  `ClientDeckSelector`, `EditDeckVM`/`DeckVM`/`UnitDeckSlotVM`,
  `SelectDeckUnitVM`, aperçu 3D dans l'UI (`3DUnit` layer 5, caméra UI mask 32),
  scène Hangar (`RGameMenuScene`) + `UnitPreviewRT`, `AssetMemoryExtension.LoadUnitAsset`
  + `UnitPoolManager`, recettes et pièges.
- Preuves : `DiffableCs`, export `ripped_2026_2_0_0`, désassemblage natif
  (`_dis_deck*.txt`, `_dis_u3d*.txt`, `_dis_loadunit.txt`, `_dis_unitpool.txt`…),
  UnityPy (`UnitPreviewRT` dans `8779b5...bundle`), TOML réel du joueur.
- Prouvé : deck = 8 unités + 4 capacités ; `[account] decks = "<json>"` ;
  `SetDeck` = `CopyFromDeck` + `DeckChanged` (jamais de remplacement) ;
  8 `3DUnit` layer 5 à `z=-100` rendus par la `UI Camera` (`m_CullingMask=32`) ;
  `UIRender3DUnitConfig` (layer 5) vs `PreviewRender3DUnitConfig` (layer 10).
- `_check_ui_links.py` généralisé (`--root`, défaut `ui_menus` + `deck_unite`) ;
  un lien préexistant corrigé (`shaders/README.md` → `../../../unity/SHADERS_FR.md`).
  Vérification : 513 liens, 0 cassé.
- Résolutions supplémentaires (désassemblage) : **repli du deck vide** décodé
  par IL (`ClientDeckSelector.GetSelectedDeck` : `PremadeDecks[0]` →
  `Decks[0]` → deck vide nommé `"SelectedDeck"`, puis `Save`) ; **formule FOV**
  de `UnitPreviewScene.CalculateViewParams` (`2·asin(|extents|/|cameraPos−lookAt|)·180/π`,
  constante `57,29578` lue dans `.rdata`, offsets `_3dUIFOVOffset` +
  `InGamePreviewFOVOffset` unité + cosmétique).
- Layout des slots extrait : `GlobalConfigDefinition.asset._deckConfiguration._deck`
  (hex little-endian, identique 2022/2026) = 2 `Core`, `Foundry`, `Starforge`,
  `AdvancedFoundry`, `AdvancedStarforge`, `WildAnyFoundry`, `WildAnyStarforge`.
- Reste ouvert (PARTIAL) : format hex de partage ; sémantique complète de
  `UnitPreviewInstance.RenderContextId` ; assignation runtime de `UnitPreviewRT`
  aux `RawImage`.

---

## 2026-11-06 — Deck : comportement par méthode et fermeture des points (session 11)
- Création de `Documentation/deck_unite/fonctions/` (README + 11 fiches) :
  modèle `Deck`, capacités/validation, sérialisation/hex, persistance/compte,
  chargement des assets, pools/`Unit`, rendu 3D UI, scène Hangar/RT, UI deck,
  UI sélection, UI gestion. Chaque méthode a **rôle + algorithme prouvé +
  code propre** (réponse directe à « une fonction juste appelée »).
- **Format hexadécimal** décodé : `ToHexString` (`0x183CD51A0`) et
  `LoadFromHexString` (`0x183CD4D70`) → `u0-u1_..._a0-a1`, `"{0:X}"`, `-` et
  `_`, slots de fin vides coupés. Exemple réel : `4B-19-14-49-25-C-8-B_9-1`.
- **`RenderContextId`** = `context.GetInstanceID()` (`TryGetPreviewInstanceIndex`,
  `0x183B70A00`) ; clé d'identité du demandeur, pas un index de scène.
- **`UnitPreviewRT`** : aucune assignation runtime — la caméra et les `RawImage`
  la référencent dans les assets (scan des prefabs + `RGameMenuScene`).
- **Correction importante** : la grille de sélection n'a **pas** 3 colonnes
  fixes ; `PopulateUnitGrid` (`0x183CE8E80`) crée **1** colonne pour un slot
  normal et **2** pour un wildcard (`128` → Foundry+AdvancedFoundry ; `256` →
  Starforge+AdvancedStarforge). Fiches `02`, `05`, `07`, `12`, `14` corrigées.
- `_solve` : nouveaux désassemblages `_dis_deckhex.txt`,
  `_dis_previewinst.txt`, `_dis_fn_*.txt` (assets, pools, ui deck/select/manage).
- **GUID des prefabs d'unités** : 63/64 résolus dans `_catalog_guid_addr.tsv`
  (seul `UnitDefinition_Hunter` manque) ; le BLOCKER « GUID non-UI » est donc
  ramené aux VFX/textures spéciales et au cockpit.
- Vérification : 12 fichiers `fonctions/`, 0 lien cassé.

---

## 2026-11-06 — Cosmétiques : pile complète (session 12)
- Création de `Documentation/cosmetiques/` (README + 14 fiches) et
  `cosmetiques/fonctions/` (README + 8 fiches) : données, persistance, UI,
  aperçus 2D/3D/vidéo, couleurs d'armée, emotes/sprays, entrées.
- Prouvé : **12 labels** (`CosmeticSlotLabelTable`), **17 slots**
  (`CosmeticSlotTable`, 1–12 persistés), **107 items** (`CosmeticItemTable`).
- Prouvé : loadout = proto `CosmeticLoadout` **12 champs** (Fatality, ArmyColor,
  HqSkin, ExpansionSkin, WorkerSkin, Portrait, Banner, Emote1..4, Spray), mappés
  aux 12 clés de `ClientGlobalConfigDefinition` ; `AccountService.LoadProfileData`
  → `LoadFromProto` → `TryResetInvalidCosmeticsToDefault` → resauvegarde →
  `Changed += FrontServer.SaveCosmetic`.
- Prouvé : `SelectCosmeticScreen` id `12`, 4 conteneurs (prefabs 30/28/86/116),
  transformeur `Category->ItemContainersIndex` (7→1, 6→2, 9–12→3, défaut 0).
- Prouvé : `Cosmetic3DPreview` → `UnitPreviewRT` (1024, Hangar) ; `VideoPreview`
  + `VideoPlayer` → `CosmeticPreviewRenderTexture` (1440). Pas de scène
  cosmétique dédiée.
- Prouvé : entrées `MainMenu`/`PlayerProfileScreen` `Avatar` → slot 6 ;
  `SelectCosmeticScreen` onglets emotes 9–12. `CollectionScreen` = collection
  d'**unités**, pas de cosmétiques.
- Correction : `CosmeticSlot` et `CosmeticSlotLabel` sont des **tables** (pas
  des enums) ; `GenericLabelFilter.Passes` (pas `Matches`) ;
  `CollectionScreen` ≠ cosmétiques.
- Vérification : 15 fiches + 9 fonctions, **998 liens, 0 cassé**, 0 fence
  impaire.

---

## 2026-11-06 — Steam + Warpath + émulateur (session 13)
- Création de `Documentation/steam/` (README + 16 fiches 00–15 +
  `fonctions/` README + 5 fiches) : init/callbacks, auth, inventaire,
  générateurs, craft/doublons, achat/micro-txn, remote storage, amis/rich
  presence/join, locale/identité/watermark, scènes/chargement, points d'entrée,
  recettes, pièges, vérifications.
- Création de `Documentation/warpath/` (README + 12 fiches 00–11 +
  `fonctions/` README + 5 fiches) : modèle, flux, niveaux, récompenses/claim,
  premium/achat de niveaux, UI/scènes, acquisition cosmétiques, recettes,
  pièges, vérifications.
- Prouvé : **Warpath = battle pass** (localisations `Battlepass`,
  `BattlepassFeature`, `PurchaseBPText`).
- Prouvé : `BattlePassRuntime : ProgressionRuntime` ; `IsSubscribed` =
  `SteamInventory.IsOwned` (`0x183E259C0`) ; `SubscriptionPrice` =
  `EntitlementExchangeCost.CostAmount` (`0x183E25A20`) ; `RequiredLevel =
  index+1` (`0x183D317C0`) ; `RequiresSubscription = !isFree`
  (`0x183D2D470`) ; `RewardState` None/Pending/Granted.
- Prouvé : `UncappedSteamRemoteStorageSync.InitializeAll` est appelé à l'étape
  3 de `RGameInit.Start` (Cloud avant tables) ; quotas 10 fichiers /
  1 000 000 octets / marge 500.
- Prouvé : watermark = `WatermarkColorTable[(steamId32 >> (pos & 31)) & 0xF]`
  (`0x183E91100`), lecture inverse `0x183E914D0`.
- Implémentation de référence : `serveur/steam_emu/` (package Python sans
  dépendance, serveur HTTP, 30 tests). Couvre inventaire, générateurs, craft,
  doublons, achat, Cloud, amis, locale, watermark, battle pass, premium, achat
  de niveaux, cosmétiques.
- Correction : `CommonPb.RewardType` = Entitlement 0 / FeatureUnlock 1 / Stat 2 ;
  les valeurs 5/6/7 sont les **numéros de champ** du oneof, pas l'enum.
- Correction : `StateUpdateSource` = Login 0 / EndofGame 1 / Reconcile 2 /
  GrantQuest 3 ; la copie `Previous*` ne se fait que pour `EndofGame`.
- Vérification : 30 tests OK, liens à revérifier.

---

## 2026-11-06 — Résolution `BattlePassRuntime.Init` et `UpgradeBattlePassLevel` (session 14)
- `BattlePassRuntime.Init` : **résolu**. VA `0x180845F80` (RVA `0x845F80`),
  corps IL `this._accountService = accountService` (`+0x78`), confirmé par le
  natif (`lea r8,[rcx+0x78]` + write barrier). L'adresse est partagée par
  *identical code folding* avec des dizaines de setters ; `il2cpp_disasm.py`
  affiche `DecalSystem.set_Handle`, mais `il2cpp.json` mappe bien
  `BattlePassRuntime.Init`. `SeasonRuntime.Init` inline la même écriture.
- `UpgradeBattlePassLevel` : **résolu (négatif)**. IL + natif (`0x183C9A850`) :
  calcule `CurrentLevel + _purchaseLevelCount`, valide les index dans
  `_rewardItems`, puis `ret`. **Aucun** `SteamInventory`, **aucun** store de
  niveau, **aucune** transaction. `FinalizePurchase` (`0x183C9A500`) enchaîne
  `UpgradeBattlePassLevel` puis `TravelToPurchaseSuccessPrompt`
  (`0x183C9A520`, dialogue de confirmation). Le bouton `PurchaseButton` du
  prefab appelle bien `FinalizePurchase` (`m_MethodName`).
- Conclusion : l'achat de niveaux est **UI-only / inachevé** dans le build
  37822. Prix (`count × PricePerLevel`) et solde
  (`EntitlementExchangeCost.EntitlementKey`) prouvés ; le maillon de
  consommation est à implémenter (reconstruction §3.6 de `warpath/06`).
- Mise à jour : `warpath/00`, `02`, `06`, `07`, `09`, `10`, `11`,
  `fonctions/04`, `fonctions/05`, `serveur/steam_emu` (`level_purchase_currency`,
  `purchase_levels`, test).
- Vérification : **31 tests OK** ; **1 896 liens, 0 cassé** ; 165 fichiers,
  0 fence impaire.

---

## 2026-11-06 — Deck : résolution des 3 contraintes (session 15)
- `_Hologram_Noise` **résolu** : ce n'est pas un asset absent, c'est
  `scanline_distorted.png` (GUID export `31a687e3…`, catalogue `60dca22f…`,
  `Assets/RGame/Content/Basic/Textures/scanline_distorted.png`, bundle
  `c072a1a956f8f9f33c43dc30422eafb5`). L'ancien scan cherchait le **nom de
  propriété** `_Hologram_Noise` au lieu du **nom d'asset**. Importeur : 2D,
  mips, sRGB, Repeat, bilinéaire, 2048.
- Scène cockpit **résolue (négatif + recette)** : le GUID `b0e7222a…` n'est
  pas dans le catalogue Addressables (seul `RGameMenuScene.unity` y est). Le
  chargement échoue, `IsCockpitLoaded` est faux et `GetWorldUIRoot` retombe sur
  `UIMenuCanvas` — c'est le chemin livré. Contrat `CockpitScene` /
  `CockpitUIConfiguration` + `CanvasType` et recette de reconstruction dans
  `deck_unite/09` §5.9.
- Ordre backend **résolu côté client** : séquence `steam_login_request` →
  `save_selected_deck_request` → `save_cosmetic_loadout_request` →
  `bi_client_telemetry_notification` → `get_game_versions` → … extraite des
  journaux réels, ajoutée à `reseau_et_steam/04` §9.4. L'ordre front→backend
  reste une reconstruction (backend non livré).
- Debug/A-B **résolu (mécanisme)** : champs, requêtes et consommation client
  documentés ; seules les valeurs viennent du backend.
- Fiches corrigées : `deck_unite/00`, `01`, `09`, `13`, `README`,
  `ui_menus/shaders/03`, `09`, `10`, `12`, `HDRP/09`, `reseau_et_steam/04`,
  LEDGER.

---

## 2026-11-06 — VFX : pile complète (session 16)
- Création de `Documentation/vfx/` (README + 16 fiches 00–15) et
  `vfx/fonctions/` (README + 5 fiches) : pipeline d'événements,
  `VisualEffectManager`/pool, `InstancedVFXSystem`/binders GPU, tracers,
  décalques/sprays/emotes, matériaux, VFX UI, assets, scènes, recettes.
- Prouvé : **1 098** entrées VFX (123 `.vfx`, 266 prefabs, 412 textures,
  89 meshes) ; **173** `VisualEffect` en scène (RGame1v1 73, RGame2v2 43,
  RGameTemplate 32, RGamePlaneLarge 17, RGamePlane 8) ;
  `EventCollectionTable` = **34** `EventConfigAsset`.
- Prouvé : `VisualEffectManager.Init` `0x183C0DCC0`,
  `PlayGlobalVisualEffect` `0x183C0E4B0`, `PlayVisualEffectInstance`
  `0x183C0E800`, `PlayLocalVisualEffect` `0x183C0FBA0`,
  `ReclaimVisualEffects` `0x183C0E090` ; `InstancedVFXSystem..ctor`
  `0x183C28130`, `LateUpdate` `0x183C2AA70` ; `TracerSystem..ctor`
  `0x183C5E090`, `OnTracerEvent` `0x183C635B0`, `LateUpdate` `0x183C62990` ;
  `SpraySystem.OnSpray` `0x183C4DDC0`, `EmoteSystem.TriggerEmote` `0x183C22D20`.
- Prouvé (négatif) : `TracerEffectEventConfig.CreateEventHandle` lève
  `NotImplementedException` (tracers non looping).
- Vérification : **2 064 liens, 0 cassé** ; 188 fichiers, 0 fence impaire.

## 2026-11-06 — Audit de couverture et feuille de route (session 17)
- Audit de `DiffableCs` : **15 240** `.cs`, 15 assemblies de jeu, **3 764**
  types, **58** namespaces ; **2 142** types mentionnés (**57 %**), **1 622**
  jamais mentionnés.
- Création de [`09_roadmap_documentation.md`](09_roadmap_documentation.md)
  (22 lots P0–P3) et de `09_roadmap_annexes/` :
  - annexe A : inventaire exhaustif des types par namespace, ordre des 31
    systèmes enregistrés, assets d'objectifs, 797 types `Uncapped` groupés ;
  - annexe B : scripts d'audit, matrice des 58 namespaces, méthode `fileID`.
- Prouvé : `RGameInstance.InitSystems` (`0x183DE1510`) enregistre **31**
  systèmes ; `DebugDrawSystem` et `ProfilingSystem` ne le sont pas ;
  `ResetMode { SoftReset = 0, HardReset = 1 }`.
- Prouvé : les missions de l'`ObjectiveFramework` sont des **graphes Unity
  Visual Scripting** sérialisés dans les `.asset` (unités
  `Uncapped.ObjectiveFramework.*`).
- Prouvé : asset → classe par **`fileID` de `m_Script`** (GUID factice
  `dd44eea…`) : 136 `ObjectiveDefinition`, 26 `DynamicTutorialTipDefinition`,
  22 `MenuObjectiveStepDefinition`, 16 `DynamicTutorialTipGroupDefinition`,
  3 `OpponentObjectiveDefinition`, 2 `ProvingGroundsDefinition`, 1
  `ObjectiveController`, 1 `MissionDefinition` = **207 assets**.
- Prouvé (négatif) : `MagicaCloth2`, `Flexalon`, `Sirenix`, `VolumetricWarFog`,
  `ALINE` n'ont aucune référence dans les assemblies de jeu ; l'export ne permet
  pas de trancher pour les prefabs → lot LOT-22.
- Scripts versionnés : `_audit_doc_coverage.py`, `_audit_roadmap_types.py`,
  `_audit_asset_signatures.py` (excluent `09_roadmap*` du corpus de mesure).
- Décision en attente : ordre d'exécution des lots (proposition §10).

## 2026-11-07 — LOT-01 : systèmes de gameplay (session 18)
- Création de `Documentation/systems/` : 9 fiches transverses + 31 fiches
  système + 2 systèmes non enregistrés + `settings/` + `fonctions/` (5 fiches).
- Prouvé : `RGameInstance.InitSystems` (`0x183DE1510`) construit **31**
  systèmes dans un ordre exact, avec 11 champs dédiés (`+0x28`…`+0x78`),
  `_maxJobSteps = Max(x => x.MaxSteps)` et les tableaux `OfType`.
- Prouvé : `ProcessUpdate` (`0x183DE3A20`) = temps → `GameServer`/`FrontServer`
  → `PresentAvailableSimFrame` → jobs (pas **externe**, systèmes **interne**,
  `ScheduleBatchedJobs` après chaque pas) → `Update`.
- Prouvé : `ProcessLateUpdate` (`0x183DE3CC0`) appelle d'abord
  `SelectionCircleSystem.UpdateSelectionAndPreviewCircleVisuals`, puis les 7
  `ILateUpdateGameSystem`.
- Prouvé : `ResetSystems` (`0x183DE2810`) = 31 `Reset` puis
  `UnitManager.Reset()`.
- Prouvé : **no-ops** par adresse partagée `0x186AF170` —
  `DirectionalSector.LateUpdate`, `Representative.LateUpdate`,
  `LargeGroupAudio.LateUpdate`, `BalanceOfPower.Reset`,
  `DynamicResolution.Reset`, `Profiling.Reset`.
- Prouvé : `RGameInstance.SetTimeScale` (`0x183DE3A00`) écrit seulement
  `PresentationTime.TimeScale` (aucune propagation).
- Couverture : `Uncapped.Systems` **96/99** + `Systems.Settings` **6/6** ;
  `_audit_roadmap_types.py` → **105 types, 0 absent**.
- Outils : `_method_index.py`, `_sys_extract.py` (désassemblage par classe +
  squelette annoté) ; preuves dans `serveur/analysis/_extract/`.
- Vérification : **2 293 liens, 0 cassé** ; 242 fichiers, 0 fence impaire.

## 2026-11-07 — LOT-01 : preuve de tous les points inférés (session 18b)
- **Slot vtable** : `ba_vtable.js` (Frida) résout `il2cpp_class_from_name` et
  lit le bloc `Il2CppClass` à l'exécution. Résultat : `ProcessUpdate` est à
  **`klass+0x228`** pour `FrontServerIntegration` (`base+0x3E38240`) et
  `GameServerIntegration` (`base+0x3E4E020`). Journal :
  `serveur/frontemu/frida_vtable3.log`. Les candidats concurrents sont à
  `0x1E8`/`0x238`/`0x218`.
- **Ratio des gisements** : `FundSystem` lit `__offset(0xC)` (champ 4,
  `MaxWorkersTotalMiningTimeLeft`) puis `__offset(0xA)` (champ 3,
  `MaxWorkersTotalMiningTime`) et divise → `left/total` ; `Ore.SetRemainingResources`
  teste `> 0` (`comiss`/`seta`) → fraction restante.
- **`ExpansionBuiltSignal`** : émis quand `ResourceBuildingData.ActiveWorkerCount != 0`
  (champ 0, `__offset(4)`, `GetUint` + `test`).
- **`StreakData`** : `DoStreak` (`0x183BE41C0`) incrémente si
  `_lastTrigger + cooldown > now`, sinon remet à 1 ; `_lastTrigger = Time.time`.
- **`PriorityQueue<,>`** : 4-aire, aucun champ d'ordre d'insertion → priorité
  égale non garantie (FIFO exclu par construction).
- **`ProfilingSystem` / `DebugDrawSystem`** : aucun site de construction
  (`_il2cpp_type_refs.py --all`).
- Résultat : **plus aucune affirmation marquée « inférée »** dans
  `Documentation/systems/` (hors définitions du glossaire).
- Vérification : 2 269 liens, 0 cassé ; 242 fichiers, 0 fence impaire ;
  `_audit_roadmap_types` → 105 types, 0 absent.

---

## 2026-11-07 — LOT-02 : collections et component buffers (session 19)
- Création de `Documentation/collections/` : 9 fiches transverses
  (`README`, `00`–`08`) + `services/` (14 fiches) + `fonctions/` (5 fiches) —
  **77 types** de `Uncapped.Collections` (56) + `Uncapped.Collections.ComponentBuffers`
  (21), **0 absent**.
- Aucune affirmation « inférée » : les offsets des **génériques** (non indexés
  dans `names_index.tsv`) sont prouvés par les **instanciations concrètes**.
- Prouvé : `Lookup` → `LookupResult` 0/1/2/3 (`0x1837884C0` managé,
  `0x183787770` natif) ; `Add(item,out index)` (`0x183781CE0`) avec messages
  exacts (`"{0} exceeds the maximum allowable value '{1}'"`,
  `"Cannot add {0} to SparseSet as it has already reached its capacity ({1})"`).
- Prouvé : `AbstractSparseSet` (`Count@0x10`,`Capacity@0x14`,`MaxValue@0x18`,
  `ValueMask@0x1C`,`_version@0x20`) ; `SparseSet._dense@0x28`,`_sparse@0x30` ;
  `NativeSparseSet._dense@0x28` (NativeArray),`_sparse@0x38` (ctors
  `0x183781C30`,`0x183787BB0`,`0x183787550`).
- Prouvé : `EntityIdSet.CreateVersionedId` = `(version<<20)|localId` (`0x1837863E0`) ;
  `GetMaskedId`=`&0xFFFFF`, `GetVersionNum`=`>>20` ; constantes
  2048/2560/`0xFFFFF`.
- Prouvé : `UnitSet` `_units@0x10`,`_entityIds@0x18`,`_version@0x20` ;
  `Add` (`0x183C6C280`), `Remove` swap-remove (`0x183C6C550`).
- Prouvé : `ComponentArrayBuffer` `_rangeBuffer@0x10`,`_allComponentValues@0x18`,
  `_version@0x20` ; `TryGetValue`/`Remove`/`Clear`/`AddValuesAndMapRange`
  (`0x182C1CA00`, `0x182C1CCD0`, `0x182C1D010`, `0x182C1C3B0`) ;
  `FixedCapacityArray` `Count@0x10`,`_data@0x18`.
- Prouvé : `NativeSparseDataSet<T>` `_valuesArray@0x10`,`_valuesSlice@0x20`,
  `_ids@0x30`,`_version@0x38` (ctors `0x1821D7F90`/`0x1821D8030`/`0x1821D7FC0`).
- Prouvé : `SimFrameComponentBuffers` 30+ buffers (offsets managés) et l'ordre
  de remplissage (`Update` `0x18378B170`) ; `FlipPerspective` (`0x18378BE90`) ;
  `PopulateVectorBuffer`/`PopulateQuaternionBuffer` (`0x18378CB90`,
  `0x18378C7D0`).
- Prouvé : `SimFrameCollection` `_frames@0x10` ; `Current =
  _buffer[_mostRecent]` (`0x183789110`), `Previous =
  _buffer[(_mostRecent-1) mod capacity]` (`0x183789090`) ; `RingBuffer` layout
  et `Pop` (`0x1804CB580`, `"Ring buffer is empty!"`).
- Prouvé : `ComponentLookup.Rebuild` (`0x183788CD0`) reconstruit
  `EntityIdSet(2048,2560,0xFFFFF)` ; `UnitSelectionSet.GetSelectionLeader`
  (`0x183C63DF0`), `PickBestLeader` (`0x183C65CD0`),
  `CalculateCentermostUnit` (`0x183C650E0`),
  `StreamSubsetByAbilityGroup` (`0x183C658A0`) et messages d'erreur.
- Vérification : `_audit_roadmap_types.py` → **77 types, 0 absent** ;
  `_check_ui_links.py` → **0 cassé** ; 31 fichiers `collections/`, 0 fence
  impaire.

---

## 2026-11-07 — LOT-02 : réimplémentation par méthode (session 19b)
- Seconde passe : **chaque** fiche de service se termine par une section
  **« Réimplémentation (code propre) »** (C# exact de chaque méthode), pour
  répondre à « je ne peux pas écrire de code sur une fonction qui est juste
  appelée ».
- Nouvelles preuves de comportement (désassemblage `GameAssembly.dll`) :
  - **opérations d'ensembles** `AbstractSparseSet` : `UnionWith`
    `0x183782FA0`, `ExceptWith` `0x183782C10`, `IntersectWith` `0x183783420`
    (boucle dense décroissante + `Remove`), `SymmetricExceptWith`
    `0x183783EA0`, `ContainsAllElements` `0x183784890`, `Overlaps`
    `0x183783C40`, `IsSubsetOfOtherSet` `0x1837844C0`,
    `SetEquals` `0x183783DA0`/`0x183783DE0`,
    `CheckUniqueAndMissingElements` `0x1837849F0`/`0x183784D60` ;
  - **`BitHelper`** : `ToIntArrayLength` `0x1837852C0` (`ceil(n/32)`),
    `MarkBit` `0x1837851F0`, `IsMarked` `0x183785250` ;
  - **`UnitSet`** : opérations `Unit`/`uint` (`0x183C6C7E0`, `0x183C6CB10`,
    `0x183C6CCE0`, `0x183C6D3C0`…`0x183C6DA50`) ;
  - **`UnitSelectionSet`** : `MarkCountAsDirty` `0x183C63DE0`
    (`_lastFrameCountRecalculated = -1`), `HasType` `0x183C63C80`,
    `HasPosition` `0x183C63D30`, `BuildLocalSpatialClusterBuff` `0x183C63E90`,
    `ValidateClusterSubsets` `0x183C641D0`, `ToString` `0x183C65F40`
    (format exact + `"None"`), `GetUnitsWithAbility` `0x183C65880`,
    `GetUnitTypes` `0x1836340D0`, opérations d'ensembles `0x183C66EC0`… ;
  - **`ComponentLookup`** : ctor `0x183788960` (`new EntityIdSet[maxValue+1]`
    puis `Rebuild`) ;
  - **`EntityComponentBuffers`** : tous les getters (`0x183C6E950`…`0x183C6F1E0`),
    replis `0x1F` (ArmyId), `(EntityState)uint.MaxValue` (State/PrevState),
    `Vector3.zero`/`Quaternion.identity`, comparaison `State == 0x0E`
    (FrameStart) ;
  - **`SimFrameComponentBuffersExtensions`** : `GetHeadQuartersId`
    `0x183C6F290`, `TryGetArmyTechInfo` `0x183C6F480`, `TryGetAbilityCharge`
    `0x183C6F5A0`, `TryGetEntityStatus` `0x183C6F800`,
    `HaveLabelsChangedThisSimFrame` `0x183C6F9D0` ;
  - **`Update*Buffer`** représentatifs : `UpdateTypeBuffer` `0x18378CE20`,
    `UpdateArmyBuffer` `0x18378D030`, `UpdatePositionBuffer` `0x18378DA40`,
    `UpdateHealthBuffers` `0x18378D560` (schéma miroir `__offset(6)`/`GetUint`).
- Fiches enrichies : `services/01`…`services/14` (§10 ; `14` §13) et
  `fonctions/README.md` (table de renvoi vers le code).
- Vérification : liens 0 cassé ; 31 fichiers `collections/`, 0 fence impaire ;
  `_audit_roadmap_types.py` → 77 types, 0 absent.

---

## 2026-11-07 — LOT-02 : levée des limites par la table d'adresses IL2CPP (session 19c)
- **Outils archivés exploités** : `serveur/Il2CppInspector_output/il2cpp.json`
  (produit par `Il2CppInspectorRedux.CLI`) contient `addressMap` avec une entrée
  `{virtualAddress, name, signature, dotNetSignature, group}` pour **chaque**
  méthode, y compris les **instanciations génériques** (`constructedGenericMethods`).
  Nouvel outil : `serveur/analysis/find_group.py <Type>` (grep linéaire du JSON
  prettifié, sans charger 298 Mo). `UnityPy` est installé (module `UnityPy`)
  mais n'a pas été nécessaire ici.
- **Corps des génériques prouvés** (désassemblés, `_dis_coll_generics.u8.txt`) :
  `RingBuffer<System.Object>` (ctor `0x182505110`, `Push` `0x1825053C0`,
  `Pop` `0x182505320`, `Peek` `0x182505280`, `TryGet` `0x1825051C0`,
  `Clear` `0x182505610`, `Contains` `0x182505550`) ; `Pool<System.Object>`
  (`Init` `0x1822BB580`, `GetRaw` `0x1822BB710`, `Get` `0x1822BBC50`,
  `Release` `0x1822BB790`, `Reserve` `0x1822BB820`) ;
  `PriorityQueue<Int32,Single>` (`Enqueue` `0x1822DD260`, `Dequeue`
  `0x1822DD4E0`, `Heapify` `0x1822DE4C0`) ; `FixedCapacityArray<Object>`
  (`Add` `0x181713870`, `RemoveAt` `0x1817138B0`, `CopyFrom` `0x181713C10`) ;
  `SparseDataSet<Int32>` (`Add` `0x1825E4270`, `Remove` `0x1825E5020`) ;
  `NativeSparseDataSet<Single>` (`Add` `0x1821D96B0`, `MarshallForJob`
  `0x1821D81C0`) ; `OrderedDictionary<,>` ; `ImmutableList<>` ;
  `FastParallelArrayEnumerator<,>`.
- **Limites levées** :
  - `EntityComponentBuffers.SimFrameUpdate` `0x183110D50` = **2 stores**
    (`_lastFrameBuffers = last ; _currentFrameBuffers = current`) : l'ancienne
    conclusion « alias/fusionné » était une **erreur de lecture** (dump ayant
    concaténé la fonction voisine) ;
  - `EntityConfig+0x20` = **`LeaderPriority`** (dump managé `EntityConfig.cs`) ;
  - `FlipPerspective` : vecteurs → **`(-x, y, -z)`** (masque `-0.0f`
    `0x1864E5E00`).
- Fiches corrigées : `collections/00`, `05`, `07`, `README`,
  `services/05`, `06`, `10`, `13`, `14` ; `LEDGER/02`, `04`.
- Vérification : `_audit_roadmap_types.py` → 77 types, 0 absent ; liens 0 cassé ;
  fences paires.

---

## 2026-11-07 — LOT-02 : clôture (session 19d)
- **Reprise sur brief périmé** (compaction du 15:08) : l'état réel (commits
  `463b89e`→`be44c15`) montrait LOT-02 déjà rédigé et commité ; la session
  s'est donc limitée à la **clôture** (vérifier, corriger le dernier marqueur
  « non vérifié », relier, commiter).
- **Dernier point « non vérifié » levé** : `FixedCapacityArray<T>.Add`
  (`0x181713870`) est **prouvé** — `_count@0x10` lu/incrémenté, `_data@0x18`
  testé non nul (`je` → `NullReferenceException` `0x1805E46F0`), écriture via
  `stelem` générique `0x180010110` (borne `cmp edx,[rcx+0x18]`/`jae`, barrière
  GC). Fiche `collections/services/14` corrigée (plus aucun « non vérifié »).
- **Outil rendu durable** : `serveur/analysis/_check_fences.py`
  (parité des fences Markdown, racine `Documentation/`) — 372 fichiers,
  `odd_fences 0`. Référencé dans `collections/08` §12 et `LEDGER/03` §4.
- **Lien manquant ajouté** : `README.md` racine → `Documentation/collections/`.
- **Vérifications de clôture** : `_audit_roadmap_types.py
  Uncapped.Collections Uncapped.Collections.ComponentBuffers` → **77 types,
  0 absent** ; `_check_ui_links.py --root Documentation` → **broken 0**
  (2 417 liens) ; `_check_fences.py` → **odd_fences 0** (372 fichiers).

---

## 2026-11-07 — LOT-03 : signaux et bus `SignalRouter` (session 20)
- **Livrable** : `Documentation/signals/` — `README` + 9 fiches transverses
  (`00`–`08`) + `services/` (**12 fiches**) + `fonctions/` (**5 fiches**) =
  29 fichiers. Couverture : `Uncapped.Signals` = **86 types, 0 absent**.
- **Mécanisme prouvé** (désassemblage `GameAssembly.dll`) :
  `SignalRouter` (`_typeLookup@0x10` `Dictionary<Type,int>`,
  `_handlerCollections@0x18` `List<IHandlerCollection>`) ;
  `AddSignalReceiver<T>` **une** VA `0x1811F2090` (120 instantiations),
  `RemoveSignalReceiver<T>` **une** VA `0x1811F4D00` (75),
  `PostSignal<T>` **11** variantes ABI (117), `PostSignal(object)`
  `0x183E57C80`.
- **Ordre de distribution — ex-« inféré » de `RGame/03` §8 — désormais
  prouvé** : `HandlerCollection<MapLoadedSignal>.Handle` `0x1817E67A0` itère
  `_handlers` dans l'ordre d'abonnement ; Add/Remove survenant pendant
  `Handle` sont mis dans `_pendingCollectionChanges@0x18` et appliqués par
  `0x1817E6BC0` (bloc `finally`). `IHandlerCollection.Handle(object)`
  `0x1817E6980` déballe avec vérification (`InvalidCastException`
  `0x1805E4D90`).
- **Nouveaux outils** : `_signals_map.py` (scan des `MethodInfo*` des
  instantiations génériques ; **326 cibles, 51 153 méthodes, 68,8 s**),
  `_signals_report.py`, `_signals_table.py`. `_check_fences.py` étendu à
  `signals/`.
- **Découvertes** :
  - 2 signaux **absents du binaire** (0 occurrence `il2cpp.json`) :
    `UIPostGamePGRewardDismissSignal`, `UIPostGamePGUnitChoicePopupSignal` ;
  - 4 signaux **postés sans abonné** : `UIPostGamePopUpDismissSignal`,
    `UIPostGamePGUnitChoiceSelectedSignal`, `UIShopRewardUnlockContinueSignal`,
    `UIShopRewardUnlockEquipSignal` ;
  - 3 signaux **écoutés sans producteur** : `CycleLoadingScreenTipSignal`,
    `ToggleDynamicResolutionTuningSignal`, `DebugDrawPopupTextSignal` ;
  - `UIObjectRequestSignal<T>` générique (contexte `rgctx`, pas de
    `MethodInfo` par `T`) utilisé par `UIObjectAccessorComponent<T>`.
- **Vérifications** : `_audit_roadmap_types.py Uncapped.Signals` → **86, 0
  absent** ; `_check_ui_links.py --root Documentation` → **broken 0**
  (2 582 liens) ; `_check_fences.py` → **odd_fences 0** (29 fichiers signals).
- **Correction croisée** : `RGame/03` §8 ne dit plus « inféré » (renvoie à
  `signals/02` + `fonctions/02`), et « 84 fichiers » → « 86 types ».

---

## 2026-11-07 — LOT-04 : capacités, ciblage, coûts et statuts (session 21)
- **Livrable** : `Documentation/abilities/` — `README` + 15 fiches transverses
  (`00`–`14`) + `services/` (**12 fiches**) + `fonctions/` (**6 fiches**) +
  `annexes/` (protos, flatbuffers) = 38 fichiers. Couverture : **118 types**
  `Uncapped` + **57 messages** `GamePb`, **0 absent**
  (`_audit_roadmap_types.py --types-file _abilities_types.txt`).
- **Mécanisme prouvé** (désassemblage) :
  - `AbilityCasterFactory.InstantiateCasterForAbility` `0x18379DF10` : switch
    `CastType - 2` (2..10) → 9 classes concrètes ; `Passive` (9) → `null` ;
    hors plage → `NotImplementedException("No Implementation for '{0}' Ability
    Caster")` ; `TargetUnitOrGround` = `CompositeAbilityCaster(2)` + sol + unité ;
  - `CompositeAbilityCaster` parcourt une `Stack` en **LIFO** (`0x18379F050`) :
    l'unité est testée avant le sol ;
  - `AbilityConfig.MetCost(..., out AbilityCostResult)` `0x183E6BB90` retourne
    **primary && secondary** ; la supply est calculée mais exclue du booléen ;
  - `SimAbilityChargeExtensions.CanCast` `0x183E5AE80` : seuil
    `CurrentCharges >= 1.0f`, sinon `MaxCharges > 0` → false, sinon cooldown ;
  - `TargetAbilityConstraintConfig.FromProto` `0x1837B5C70` : `Range = long × 2^-32` ;
  - `StatusEffect.ToProto` `0x183DC18D0` → `StatusEffectConfig`.
- **Nouveaux outils** : `_abilities_types.py` (118 types figés),
  `_abilities_extract.py`, `_abilities_table.py`, `_abilities_protos.py`,
  `_abilities_assets.py`, `_abilities_assets2.py` ;
  `_audit_roadmap_types.py` étendu (`--types-file`).
- **Vérifications** : audit **118, 0 absent** ; `_check_ui_links.py --root
  Documentation` → **broken 0** (2 808 liens) ; `_check_fences.py --root
  abilities` → **odd_fences 0** (38 fichiers).
- **Couverture globale** : 2 475 / 3 764 types (66 %) ; `Uncapped` 963/1 607 (60 %).

---

## 2026-11-07 — LOT-05 : objectifs, FTUE et Proving Grounds (session 22)
- **Livrable** : `Documentation/objectives/` — `README` + 14 fiches transverses
  (`00`–`13`) + `services/` (**11 fiches**) + `fonctions/` (**7 fiches**) +
  `annexes/graphes.md` = 36 fichiers. Couverture : **119 types, 0 absent** ;
  **207 assets**.
- **Découverte structurante** : la logique des missions est dans des
  **StateGraph Visual Scripting** sérialisés en JSON (`_json`) :
  - `FTUEtutorial` : 3 états, 3 transitions (`Tutorial1`, `Tutorial2`) ;
  - `MainMenuTutorial` : 6 états, 10 transitions ;
  - macros `AttackMissionCommon` (40 éléments) et `ObjectiveStage` (52).
  `ObjectiveController.StartMission(eventName)` (`0x183D73AD0`) ne fait que
  déclencher la `StateMachine` (`+0x88`) après `_loadingFinished` (`+0x90`).
- **Correction d'asset** : les 2 assets `fileID -1457404357` sont des
  **StateGraphAsset** (GUID `6eb707c…`), **pas** des
  `OpponentObjectiveDefinition` ; le comptage par fileID seul était faux.
  `_objectives_assets.py` distingue désormais **(fileID, GUID)**.
- **Cycle prouvé** : `EnterObjective` journalise `"Enter Objective: "`,
  `StartFocus` `0x183AEE2E0`, `DisplayKeyboardOnDefaultBinding` `0x183D80840` ;
  `ExitObjective` journalise `"Exit Objective: {0} reason {1}"`,
  `ObjectiveCleanUp` `0x183D786A0`, Release Addressables, `UpdateActiveTask`.
- **Nouveaux outils** : `_objectives_types.py`, `_objectives_extract.py`,
  `_objectives_table.py`, `_objectives_graph.py`, `_objectives_assets.py`,
  `_objectives_units.py`.
- **Vérifications** : audit **119, 0 absent** ; `_check_ui_links.py` →
  **broken 0** (3 006 liens) ; `_check_fences.py --root objectives` →
  **odd_fences 0** (36 fichiers).
- **Couverture globale** : 2 589 / 3 764 types (69 %) ;
  `Uncapped.ObjectiveFramework` 119/119 (100 %).

---

## 2026-11-07 — LOT-06 : animation, Animancer et événements (session 23)
- **Livrable** : `Documentation/animation/` — `README` + 13 fiches transverses
  (`00`–`12`) + `services/` (**8 fiches**) + `fonctions/` (**5 fiches**) +
  `annexes/animancer.md` = 30 fichiers. Couverture : **51 types, 0 absent**.
- **Mécanisme prouvé** (désassemblage) :
  - `AnimationEventConfig.Trigger` (`0x183BA20A0`) ne joue **pas** : il passe
    par `TriggerUpdatableAndMonitorRequirement` (`0x183BB8410`) ;
  - `AnimationEventConfig.Play` (`0x183BA2110`) itère les
    `IEventOwnerAnimationComponent` de l'owner ;
  - `AnimationEventConfig.CreateEventHandle` (`0x183BA22C0`) : handle **poolé**
    (`UnsafeGenericPool<AnimationEventHandle>`) ;
  - `CommonAnimationComponent.Play` (`0x183B9C0F0`) choisit
    `AnimationEventSingleRunTime` ou `AnimationEventRandomRunTime` et applique
    `AnimationSimSyncMode` (`None`/`SetupTime`/`Activation`/`TechTimer`, sinon
    log `"No logic specified for sync mechanism: {0}"`) ;
  - `PlayInternal` (`0x183BA48B0`) joue via **Animancer**
    (`AnimancerState Play(ITransition)` `0x180700C80`, `set_NormalizedTime`
    `0x18070D750`, `CopyFrom(AnimancerEvent.Sequence)` `0x1806FDE30`,
    `AnimationEventLabelDelegate` `0x1822F6900`) ;
  - `AnimationEventPostUpdater`/`AnimationSyncPostUpdater` lisent
    `NormalizedTimeD` (`0x18070D7A0`) et déclenchent/poussent.
- **Nouveaux outils** : `_anim_discover.py`, `_anim_types.py`,
  `_anim_extract.py`, `_anim_table.py`.
- **Vérifications** : audit **51, 0 absent** ; `_check_ui_links.py` →
  **broken 0** (3 178 liens) ; `_check_fences.py --root animation` →
  **odd_fences 0** (30 fichiers).
- **Couverture globale** : 2 647 / 3 764 types (70 %) ; `Uncapped` 1 031/1 607 (64 %).

---

---

## 2026-11-08 — LOT-07 : audio, mixage, announcer, musique (session 24)
- **Livrable** : `Documentation/audio/` — `README` + 14 fiches transverses
  (`00`–`13`) + `services/` (**10 fiches**) + `fonctions/` (**6 fiches**) =
  33 fichiers. Couverture : **79 types, 0 absent**.
- **Mécanisme prouvé** (désassemblage) :
  - `AudioManager.PlayAudio` (`0x183B3A090`) = `CanPlaySoundEvent`
    (`0x183B38A20`) + `TryGetPlaybackContext` (`0x183B3A7C0`, contexte poolé) ;
  - `AudioManager.LateUpdate` (`0x183B392C0`) défensif : « AUDIO CRASHED » +
    `set_enabled(false)` ;
  - 6 états de conteneur : `Loop` `0x183B2DCE0`, `Parallel` `0x183B30530`,
    `Random` `0x183B31F00`, `Sequence` `0x183B32500`, `Mixer` `0x183B2EEF0`,
    `Null` `0x183B2FA20` ;
  - `SoundCollectionState.GetNextSoundClip` (`0x183CBD0C0`) =
    `ResetState` + `RandomCollection.GetNextItem(RandomStyle)` ;
  - `AudioSourceManager.MaxAudioObjectCount = 512` ;
  - `AudioEventConfig.Play` (`0x183BAB180`) applique les `IAudioProperty` puis
    `PlayAudio` ; `Trigger` (`0x183BAB0D0`) délègue au pipeline d'événements ;
  - `AudioManager.PlayMixerEvent` (`0x183B38E60`) = `AudioMixer.SetFloat` par
    `MixerSetting`.
- **Nouveaux outils** : `_audio_discover.py`, `_audio_types.py`,
  `_audio_extract.py`, `_audio_table.py` (+ preuves `_dis_audio_*`).
- **Vérifications** : audit **79, 0 absent** ; `_check_ui_links.py` →
  **broken 0** (3 364 liens) ; `_check_fences.py --root audio` →
  **odd_fences 0** (33 fichiers).
- **Couverture globale** : 2 694 / 3 764 types (72 %) ; `Uncapped` 1 078/1 607 (67 %).

---

## 2026-11-08 — LOT-08 : EntityConfig, valeurs, prédicats et conversion (session 25)
- **Livrable** : `Documentation/entity_config/` — `README` + 15 fiches
  transverses (`00`–`14`) + `services/` (**8 fiches**) + `fonctions/`
  (**6 fiches**) = 32 fichiers. Couverture : **89 types, 0 absent**.
- **Mécanisme prouvé** (désassemblage) :
  - `EntityConfig.FromProto` (`0x183E6CB70`) : labels → `SparseSet`, abilities
    via `StaticTables.GetAbilityConfig` (`0x183E722D0`), `AttackConfig.FromProto`
    (`0x1837AFAD0`), warning si `UnitType` introuvable ;
  - `GetAttributeValue`/`TryGetAttributeValue` (`0x183E6DD90`/`0x183E6DDF0`)
    renvoient `0`/`false` si absent ;
  - `IntegerElement` : `_edit`@`0x10`, `_id`@`0x14` (`0x180856A20`,
    `0x180856A30`, `0x18080CCA0`) ; `IntKey` : `0` invalide, `0xFFFFFFFF`
    custom (`0x1818FCB40`) ; `IntTable.RebuildFastLookup` (`0x1818FDFA0`) ;
  - prédicats : `AlwaysFails` = `xor al,al; ret` (`0x1806D5BA0`),
    `DoesSplashDamage` = `AttrSplashDamageRadius > 0` (`0x183B8C6D0`),
    `HasLabel` = `PassCriteria` (`0x183B8C740`), `CanTargetLabel`
    (`0x183B8C500`), `DoesBonusDamageToLabel` (`0x183B8C620`) ;
  - modificateurs : `ConditionalValueMultiplier` (`0x183B8D1A0`), `PerCost`
    (`0x183B8D220`), `PerSupply` (`0x183B8D3B0`), `OverrideUnitRange`
    (`0x183B8D9A0`) ;
  - `GlobalConfigToProto.ToProto` (`0x183DB25E0`) : temps float →
    `GameTimeConversion.FloatTimeToFixed64Time` (`0x183AFE3F0`) ;
    `GlobalConfig.FromProto` (`0x183E6F820`) copie les `long` en `int` et
    convertit 3 `LabelFilter`.
- **Nouveaux outils** : `_entityconfig_types.py`, `_entityconfig_extract.py`,
  `_entityconfig_table.py`, `_entityconfig_u8.py`, `_dis_fixed.py`.
- **Vérifications** : audit **89, 0 absent** ; `_check_ui_links.py` →
  **broken 0** (3 552 liens) ; `_check_fences.py --root entity_config` →
  **odd_fences 0** (32 fichiers).
- **Couverture globale** : 2 765 / 3 764 types (73 %) ; `Uncapped` 1 147/1 607 (71 %).

---

## 2026-11-08 — LOT-09 : Fog of War, minimap et volumétrique (session 26)
- **Livrable** : `Documentation/fog_of_war/` — `README` + 15 fiches
  transverses (`00`–`14`) + `services/` (**6 fiches**) + `fonctions/`
  (**5 fiches**) = 29 fichiers. Couverture : **33 types, 0 absent**.
- **Mécanisme prouvé** (désassemblage) :
  - `FogOfWarManager.Init` (`0x183D9E680`) crée `VisibilityRendererCompute` +
    `Blur`, s'abonne aux événements/signaux ; compute shader requis
    (`"Visibility compute shader missing on FogOfWarManager"`) ;
  - `VisibilityRendererCompute.Init/FireGpuCompute` (`0x183DA37B0`/`0x183DA3D10`)
    : `RenderTexture` + `ComputeBuffer`, `SetData`, `Dispatch` ;
  - `Blur.Apply` (`0x183D9E150`) : `GAUSSIAN3/GAUSSIAN5/ANTIALIAS`,
    `_BlurAmount`, `Graphics.Blit` ;
  - `FogOfWarOverlayPass.Render` (`0x183DA2050`) : `HDUtils.DrawFullScreen` ;
  - `ShouldUseOverlay` (`0x183D9FE60`) = `quality == 0` ; `ShouldUseVolumetric`
    (`0x18371D710`) = `quality != 0` ;
  - `MinimapManager.Initialize` (`0x183B4CB80`) + `RegisterNewUnits`
    (`0x183B52080`) + `MinimapComputeLayer` ;
  - `VolumetricFogOfWar.OnEnable` (`0x1854A0430`) +
    `VolumetricWarFogSimulation.DoSimulation` (`0x18549BD40`, LBM D3Q19/D3Q27).
- **Nouveaux outils** : `_fog_types.py`, `_fog_extract.py`, `_fog_table.py`,
  `_fog_u8.py`, `_fog_shaders.py`, `_fog_shader_cbuffers.py`.
- **Annexe shaders** : `annexes/shaders_et_kernels.md` — interface des **5
  compute shaders** extraite des bundles (`FogOfWarVisibility`, `MinimapCompute`,
  `VolumetricWarFogSim` 13 kernels, `VolumetricFogOfWarRayMarching` 6 kernels,
  `FogOfWarUpSample` 5 kernels) + constant buffers. Corps HLSL non
  récupérable (bytecode DXBC compilé).
- **Vérifications** : audit **33, 0 absent** ; `_check_ui_links.py` →
  **broken 0** (3 717 liens) ; `_check_fences.py --root fog_of_war` →
  **odd_fences 0** (29 fichiers).
- **Couverture globale** : 2 785 / 3 764 types (74 %) ; `Uncapped` 1 161/1 607 (72 %).

---

## 2026-11-08 — LOT-10 : IA managée, règles et lien natif (session 27)
- **Livrable** : `Documentation/ai_managed/` — `README` + 13 fiches
  transverses (`00`–`12`) + `services/` (**6 fiches**) + `fonctions/`
  (**5 fiches**) = 27 fichiers. Couverture : **57 types, 0 absent**.
- **Mécanisme prouvé** (désassemblage) :
  - `AIFuzzyTuning.GetAllRules` (`0x1837B7340`) énumère Unit → HQ →
    UnitAbility → Tactical (`MoveNext` `0x1837B7B90`) ;
  - `HQRule.get_Rules` (`0x183DA6D00`) concatène `RuleInputs` +
    `SharedRuleInputs` ;
  - `AIManager.UpdateAIRuleData` (`0x183B96720`) : `FlatBufferBuilder`
    (`0x180AF6870`) → `BuildFlatBuffer` (`0x183B94650`) → `ToSizedArray`
    (`0x180AF4B60`) → `GCHandle` → `AIProgram.AIUpdateRule` ;
  - `BuildFlatBuffer` sérialise `FuzzySet`, `CrispWeightValue`,
    `AIUnitDataFloat/Tag` (`0x1839F5BA0`, `0x1839F5FE0`, `0x1839F6180`,
    `0x1839F72A0`) ;
  - `AIProfile.ToProto` (`0x183E1C5B0`) → `AIConfigDefinition.ToProto`
    (`0x183DFFB30`) ; `AIManagementConfigDefinition.ToProto` (`0x183E0C640`) ;
  - `AIProgram` : 15 delegates P/Invoke (`AIInit`, `AIStep`, `AIUpdateRule`,
    `GetAIInputAction`, `AICreateWorld`, ...), `SetFuzzyLogicDll`
    (`0x183DAEC90`).
- **Nouveaux outils** : `_ai_types.py`, `_ai_extract.py`, `_ai_table.py`,
  `_ai_u8.py`.
- **Vérifications** : audit **57, 0 absent** ; `_check_ui_links.py` →
  **broken 0** (3 892 liens) ; `_check_fences.py --root ai_managed` →
  **odd_fences 0** (27 fichiers).
- **Couverture globale** : 2 804 / 3 764 types (74 %) ; `Uncapped` 1 178/1 607 (73 %).

---

## 2026-11-08 — LOT-11 : conditions, exigences et labels (session 28)
- **Livrable** : `Documentation/conditions/` — `README` + 13 fiches
  transverses (`00`–`12`) + `services/` (**6 fiches**) + `fonctions/`
  (**5 fiches**) = 27 fichiers. Couverture : **135 types, 0 absent**.
- **Mécanismes prouvés** (désassemblage) :
  - combineur AND/OR `EvaluateRequirement` (`0x183BD1650`) utilisé par
    `GroupCondition.Evaluate` (`0x183BC31F0`) et `NotCondition.Evaluate`
    (`0x183BC4140`) ;
  - pipeline labels `CheckCurrentSimFrameLabelRequirement` (`0x183BD0D30`) →
    `PassesSimFrameLabels` (`0x183BD12B0`) ;
  - `PresentationLabelCache.SyncSimFedLabels` (`0x18377FCD0`) ;
  - `EventRequirementElement.MeetRequirement` (`0x183E1CFB0`) ;
    `EventRequirementConditional.ResolveEventRequirement` (`0x183BDA680`) ;
  - exigences d'état `FromToStateRequirement` (`0x183BD9BA0`),
    `ToStateRequirement` (`0x183BE4A60`), `StateLabelRequirement`
    (`0x183BE3F20`) ;
  - lien IA `AIManager.UpdateLabelBufferFromSim` (`0x183B972B0`) →
    `Simulation.TryUpdateSimLabelsBuffer` (`0x183E626D0`) → `AIProgram`.
- **Nouveaux outils** : `_cond_types.py`, `_cond_extract.py`, `_cond_table.py`,
  `_cond_u8.py`, `_cond_services_check.py`.
- **Vérifications** : audit **135, 0 absent** ; `_cond_services_check.py` →
  0 manquant ; `_check_ui_links.py` → **broken 0** (4 051 liens) ;
  `_check_fences.py` → **odd_fences 0** (587 fichiers).
- **Tableau de bord rafraîchi** : 2 889 / 3 764 types (77 %) ; `Uncapped`
  1 262/1 607 (79 %). Corrige aussi des lignes périmées (LOT-02/LOT-09/LOT-10
  désormais à 100 %).

---

## 2026-11-08 — LOT-12 : ViewModels et écrans restants (session 29)
- **Livrable** : `Documentation/ui_vm/` — `README` + 13 fiches transverses
  (`00`–`12`) + `services/` (**6 fiches**) + `fonctions/` (**5 fiches**) =
  27 fichiers. Couverture : **202 types, 0 absent** (`Uncapped.UI` = **100 %**).
- **Mécanismes prouvés** (désassemblage) :
  - `BindableIntSumOperator.PerformOperation` (`0x183C7AAA0`) = `a + b` ;
  - `BindableIntDifferenceOperator` (`0x183C7AA50`) = `a - b` ;
  - `TagTextWithColorOperator` (`0x183C7AAF0`) = `"<color=#HEX>text</color>"` ;
  - `FullScreenModeSettingModel.UncappedToUnityScreenMode` (`0x183D0F570`) ;
  - `LogInterpolationUtil.ConvertToLogScale` (`0x183D17830`),
    `LinearInterpolationUtil.NormalizeValue` (`0x183D177A0`) ;
  - cycle `OptionSettingModel` : `LoadSetting` (`0x1806AF170`),
    `RevertSetting` (`0x183D19B10`).
- **Nouveaux outils** : `_uivm_types.py`, `_uivm_common.py`, `_uivm_extract.py`,
  `_uivm_table.py`, `_uivm_u8.py`, `_uivm_services_check.py`.
- **Vérifications** : audit **202, 0 absent** ; `_uivm_services_check.py` →
  0 manquant ; `_check_ui_links.py` → **broken 0** (4 197 liens) ;
  `_check_fences.py` → **odd_fences 0** (614 fichiers).
- **Couverture globale** : 3 092 / 3 764 types (**82 %**).


---

## 2026-11-08 — LOT-13 : carte, caméra et entrées (session 30)
- **Livrable** : `Documentation/world_input/` — `README` + 8 fiches
  transverses (`00`–`07`) + `services/` (**3 fiches**) + `fonctions/`
  (**2 fiches**) = 16 fichiers. Couverture : **13 types, 0 absent**.
- **Mécanismes prouvés** (désassemblage) :
  - `MapMarkerDefExtension.FindMarker` (`0x183B174D0`) : `Predicate<Marker>` +
    `UnitHitTestUtility` ; message `"map require MapMarkerList..."` ;
  - `MapEventOwner.Init`/`TriggerEvent` (`0x183DBAA80` / `0x183DBAF00`) ;
  - `CameraShakeEventData.Trigger` (`0x183BBC350`) ;
  - `SignalInputAction.Subscribe`/`Unsubscribe` (`0x183B7EF50` / `0x183B7F020`) ;
  - `BindButtonToInputAction.PerformButtonDown/Up` (`0x183E9AC00` / `0x183E9AC30`) ;
  - `ColliderFilter.Flags` (`Click|Drag|MeleeVfx|RangedVfx`, `AllFlags = 15`).
- **Nouveaux outils** : `_world_types.py`, `_world_services_check.py`.
- **Vérifications** : audit **13, 0 absent** ; couverture services 0 manquant ;
  `_check_ui_links.py` → **broken 0** (4 290 liens) ; `_check_fences.py` →
  **odd_fences 0** (630 fichiers).
- **Couverture globale** : 3 108 / 3 764 types (**83 %**) ; `Uncapped` 1 286/1 607 (80 %).


---

## 2026-11-08 — LOT-14 : quêtes, alertes et social (session 31)
- **Livrable** : `Documentation/quests_social/` — `README` + 8 fiches
  transverses (`00`–`07`) + `services/` (**3 fiches**) + `fonctions/`
  (**2 fiches**) = 16 fichiers. Couverture : **20 types, 0 absent**.
- **Mécanismes prouvés** (désassemblage) :
  - `QuestUtil.GetResultCount` (`0x183DD6750`) filtre via `IQuestFilter` ;
  - `QuestItem.ToProto` (`0x183DD9D80`) -> `QuestConfig` ;
  - `AlertContext.Create` (`0x183B24450`) -> `GenericPool<AlertContext>` ;
  - `AlertEventCreator.Initialize` (`0x183B220F0`) -> `GameCreatedEvent` /
    `SimulationShutdownEvent` ;
  - `AlertManagerEventConfig.Trigger` (`0x183B25330`) ;
  - `FTUEArmyToProto.ToProto` (`0x183DB0A70`) / `UpdateDynamicConfig`
    (`0x183DAFE50`) ; `UIPlayerFunds.UpdateFunds` (`0x183EAE890`).
- **Correction LOT-12** : le matching par sous-chaîne avait manqué 10 types
  `Uncapped.UI` (`DailyLoginRewardTrackRuntime`, `QuestProgressModel`,
  `PlayerProfileVM`, `PageGrid`...) ; corrigé par matching **mot entier**
  (LOT-12 = **202 types**).
- **Nouveaux outils** : `_quest_types.py`, `_quest_extract.py`,
  `_quest_services_check.py`.
- **Vérifications** : audit **20, 0 absent** ; couverture services 0 manquant ;
  `_check_ui_links.py` -> **broken 0** (4 377 liens) ; `_check_fences.py` ->
  **odd_fences 0** (646 fichiers).
- **Couverture globale** : 3 119 / 3 764 types (**83 %**) ; `Uncapped` 1 297/1 607 (81 %).


---

## 2026-11-08 — LOT-15 : protos secondaires (session 32)
- **Livrable** : annexes `Documentation/reseau_et_steam/rgame_generated/annexes/`
  régénérées par `rgame_generated_inventory.py` étendu. Couverture :
  **248 types, 0 absent** sur les 9 namespaces secondaires (`GameManagerPb`,
  `MatchmakingPb`, `DiscoveryPb`, `PartyPb`, `RewardPb`, `ExternalPb`,
  `AccountPb`, `DataPb`, `BusinessIntelligencePb`) — tous à **100 %**.
- **Générateur étendu** : rend désormais par namespace
  - les **messages** (champs + numéro + `oneof` + **usage client**) ;
  - les **énumérations** et les **énumérations `oneof`** (`*OneofCase`) ;
  - les **services** (`*Service` + RPC duplex) ;
  - l'**infrastructure gRPC** (`*ServiceBase`, `*ServiceClient`,
    `*PbReflection`, `__Helper_MessageCache`) ;
  - un **inventaire exhaustif des types**.
- **Usage client** : déduit de la présence du type dans `*ClientConsumer`
  (reçu) / `*ServerConsumer` (envoyé) / les deux (échange).
- **Preuves brutes** : `Documentation/reseau_et_steam/preuves/2026-11-08/rgame_generated/`.
- **Vérifications** : audit **248, 0 absent** ; `_check_ui_links.py` ->
  **broken 0** (4 404 liens) ; `_check_fences.py` -> **odd_fences 0** (646 fichiers).
- **Couverture globale** : 3 217 / 3 764 types (**85 %**).


---

## 2026-11-08 — LOT-15 : protos secondaires (session 32)
- **Livrable** : annexes `Documentation/reseau_et_steam/rgame_generated/annexes/`
  régénérées par `rgame_generated_inventory.py` étendu. Couverture :
  **248 types, 0 absent** sur les 9 namespaces secondaires (`GameManagerPb`,
  `MatchmakingPb`, `DiscoveryPb`, `PartyPb`, `RewardPb`, `ExternalPb`,
  `AccountPb`, `DataPb`, `BusinessIntelligencePb`) — tous à **100 %**.
- **Générateur étendu** : rend désormais par namespace
  - les **messages** (champs + numéro + `oneof` + **usage client**) ;
  - les **énumérations** et les **énumérations `oneof`** (`*OneofCase`) ;
  - les **services** (`*Service` + RPC duplex) ;
  - l'**infrastructure gRPC** (`*ServiceBase`, `*ServiceClient`,
    `*PbReflection`, `__Helper_MessageCache`) ;
  - un **inventaire exhaustif des types**.
- **Usage client** : déduit de la présence du type dans `*ClientConsumer`
  (reçu) / `*ServerConsumer` (envoyé) / les deux (échange).
- **Preuves brutes** : `Documentation/reseau_et_steam/preuves/2026-11-08/rgame_generated/`.
- **Vérifications** : audit **248, 0 absent** ; `_check_ui_links.py` ->
  **broken 0** (4 404 liens) ; `_check_fences.py` -> **odd_fences 0** (646 fichiers).
- **Couverture globale** : 3 217 / 3 764 types (**85 %**).


---

## 2026-11-08 — LOT-16 : replay et spectateur (session 33)
- **Livrable** : `Documentation/replay/` — `README` + 7 fiches transverses
  (`00`–`06`) + `services/` (**2 fiches**) + `fonctions/` (**2 fiches**) =
  14 fichiers. Couverture : **3 types, 0 absent**.
- **Mécanismes prouvés** (désassemblage) :
  - `SpectatorPlaybackScalar.GetScaledValue` (`0x183DE1290`) : linéaire 1:1 en
    slo-mo si `UseTruePlaybackScalingInSloMo`, sinon log borné par `LogScalar` ;
  - `UIObserverContent.UpdateSpectatorCount` (`0x183B76E60`) : `"{0}"` +
    `TMP_Text.SetText` ;
  - `SpectatedPlayerOption` = record imbriqué de `UIInGameReplayController` ;
  - `LockedSpectatorCamera` (`0x183DDA830` / `0x183DDB200`).
- **Renvois** : format `.rep` = `HDRP/10` ; `Replay` managé = `RGame/09`.
- **Nouveaux outils** : `_replay_types.py`, `_replay_services_check.py`.
- **Vérifications** : audit **3, 0 absent** ; couverture services 0 manquant ;
  `_check_ui_links.py` -> **broken 0** (4 458 liens) ; `_check_fences.py` ->
  **odd_fences 0** (660 fichiers).
- **Couverture globale** : 3 220 / 3 764 types (**86 %**).


---

## 2026-11-08 — LOT-17 : Assembly-CSharp global (session 34)
- **Livrable** : `Documentation/assembly_csharp/` — `README` + 8 fiches
  transverses (`00`–`08`) + `services/` (**2 fiches**) + `fonctions/`
  (**2 fiches**) = 16 fichiers. Couverture : **92 types, 0 absent**
  (`(global)` = **100 %**), via **13 noms uniques**.
- **Mécanismes prouvés** (désassemblage) :
  - `Colorblindness.Setup` (`0x1807CE4A0`) : `Shader.Find("HDRPSamples/ColorblindFilter")`
    + message d'erreur exact ;
  - `Colorblindness.Render` (`0x1807CE680`) : `SetFloat("_Intensity")` +
    `EnableKeyword("_TYPE_*")` + blit ;
  - `FullscreenSamplesEffectSelection.InstantiateNewEffect` (`0x1807CFA50`) ;
  - `CustomizeHighlightColor.SetColor` (`0x1807CEEC0`).
- **Infrastructure générée** documentée une fois : `MonoScriptData`,
  `__StaticArrayInitTypeSize` (15 + 51 occurrences), `__JobReflectionRegistrationOutput`.
- **Nouveaux outils** : `_asm_types.py`, `_asm_services_check.py`.
- **Vérifications** : audit **13, 0 absent** ; `(global)` **92, 0 absent** ;
  couverture services 0 manquant ; `_check_ui_links.py` -> **broken 0**
  (4 525 liens) ; `_check_fences.py` -> **odd_fences 0** (676 fichiers).
- **Couverture globale** : 3 303 / 3 764 types (**88 %**).


---

## 2026-11-08 — LOT-18 : IE.RichFX (session 35)
- **Livrable** : `Documentation/richfx/` — `README` + 11 fiches transverses
  (`00`–`10`) + `services/` (**5 fiches**) + `fonctions/` (**2 fiches**) =
  21 fichiers. Couverture : **63 occurrences, 0 absent** (60 noms uniques).
- **Mécanismes prouvés** (désassemblage) :
  - `BloomStreak.Setup` (`0x1807EA150`) :
    `CoreUtils.CreateEngineMaterial("Hidden/InanEvin/RichFX/BloomStreak")` ;
  - `GrayScale.Setup` (`0x1807F3450`) :
    `Shader.Find("Hidden/InanEvin/RichFX/GrayScale")` + `new Material` ;
  - motif de shader `Hidden/InanEvin/RichFX/<Effet>`.
- **Familles** : bloom/streaks (3), couleur (17), blur/déformation (18),
  glitch/cadrage/overlay (19), gradient/utilitaires (3).
- **Outil notable** : `_richfx_extract.py` **sensible à l'indentation** (les
  fichiers déclarent les types imbriqués avant les champs de l'effet).
- **Vérifications** : audit **60, 0 absent** ; `IE.RichFX` **63, 0 absent** ;
  couverture services 0 manquant ; `_check_ui_links.py` -> **broken 0**
  (4 605 liens) ; `_check_fences.py` -> **odd_fences 0** (697 fichiers).
- **Couverture globale** : 3 344 / 3 764 types (**89 %**).


---

## 2026-11-08 — LOT-19 : fixed-point et maths (session 36)
- **Livrable** : `Documentation/fixed_point/` — `README` + 11 fiches
  transverses (`00`–`10`) + `services/` (**2 fiches**) + `fonctions/`
  (**2 fiches**) = 18 fichiers. Couverture : **17 types, 0 absent**.
- **Faits prouvés** :
  - **Q16.16** (`F32`/`Fixed32`, `Shift=16`, `One=65536`) et **Q32.32**
    (`F64`/`Fixed64`, `Shift=32`, `One=4294967296`) ;
  - `F32.Raw` int, `F64.Raw` long ; vecteurs `RawX/...` ; `F64Quat` 4 long ;
  - `FixedUtil` : approximations polynomiales/LUT (`*Poly*Lut*`, `Qmul29/30`) ;
  - **temps de simulation** = `long` fixed64 via
    `GameTimeConversion.FloatTimeToFixed64Time` (`0x183AFE3F0`) ;
  - les `F32`/`F64` ne sont référencés **que** dans `RGame.FMath` (scan) :
    bibliothèque autonome, pas le chemin actuel de la simulation ;
  - `FTS` : chargeur de DLL (`LoadLibrary`/`GetProcAddress`),
    `LoadByPluginClassType` (`0x3B79CA70`).
- **Nouveaux outils** : `_fixed_types.py`, `_fixed_extract.py`,
  `_fixed_services_check.py`.
- **Vérifications** : audit **17, 0 absent** ; `FixMath/FixPointCS/FTS`
  **17, 0 absent** ; couverture services 0 manquant ; `_check_ui_links.py` ->
  **broken 0** (4 693 liens) ; `_check_fences.py` -> **odd_fences 0** (715 fichiers).
- **Couverture globale** : 3 354 / 3 764 types (**89 %**).


## 2026-11-08 — LOT-20 : utilitaires et extensions (session 37)
- **Livrable** : `Documentation/utils/` — `README` + 11 fiches transverses
  (`00`–`10`) + `services/` (**12 fiches**) + `fonctions/` (**5 fiches**) =
  31 fichiers. Couverture : **48 types, 0 absent**.
- **Périmètre** : `Uncapped.Extensions` 19, `Uncapped.Utils` 4,
  `Uncapped.Instrumentation` 6, `Uncapped.FuzzyLogicAI.Debug` 14,
  `Folder` 4, `FolderInternal` 1.
- **Faits prouvés** :
  - `HashCombine` = `seed = (v + (seed>>2) + (seed<<6) + 0x9E3779B9) ^ seed` ;
  - `MathfExtensions.Normalize` (alias `Remap`) = remise à l'échelle linéaire ;
  - `CRC32.Crc32` = CRC-32 réfléchi, `~` entrée/sortie, table 256 (cctor) ;
  - `ClassifySpherePlaneIntersection` : `d>=r`→2, `-r>=d`→3, `d<=0`→1, sinon 0 ;
  - `ToBoundingSphere` : rayon = `max(extents)` ;
  - `JsonArrayHelper` : `Wrapper<T>` + `JsonUtility.ToJson/FromJson` ;
  - `DeepClone` : `BinaryFormatter` + `MemoryStream` ;
  - `FuzzyRuleFilter.Contains` : cache → `_rules` (GetInstanceID==FilterId) →
    `_outputFilters` → `_setIdFilters` → cache (adresses 0x1817B62FE…0x1817B649A) ;
  - `RGameMainListenerStack` : inversion de pile, 4 abonnements, `CheckEqual`
    1:1 sur les délégués ;
  - `ProfilerTimings` : `Init` (dict 20), `ProcessUpdate` (vtable +0x228),
    `AddMarker`→`TrackStat` ;
  - `Folder` : `folder_changes.txt` = `"guid path\n"`, séparateur **espace**,
    `LoadFolder<T>` valide `Resources/` + tri naturel ;
  - assets fuzzy décodés : 25/21/30/7 noms, `_rules` = 81/89/6.
- **Nouveaux outils** : `_utils_summarize.py`, `_utils_callers.py`,
  `_utils_dump_fuzzy.py`, `_utils_dump_fuzzy_raw.py`, `_utils_dump_fuzzy_refs.py`,
  `_utils_decode_fuzzy.py` ; preuves `_utils_dis1…16.u8.txt`.
- **Vérifications** : audit **43 + 5, 0 absent** ; `_check_ui_links.py` →
  **broken 0** (4 781 liens) ; `_check_fences.py` → **odd_fences 0** (304 fichiers,
  racine `utils` ajoutée) ; CJK 0 ; marqueurs 0.
- **Couverture globale** : 3 381 / 3 764 types (**90 %**).
- **Non-blocking** : 3 points délimités (Cosmetic `FindFatalityAssets`,
  `LoadFolder` tri, détail `UpdateMetric`/getters `FuzzyDebug`) → `04_points_ouverts`.


## 2026-11-08 — LOT-21 : intégrations tierces (session 38)
- **Livrable** : `Documentation/integrations/` — `README` + 10 fiches
  transverses (`00`–`09`) + `services/` (**13 fiches**) + `fonctions/`
  (**6 fiches**) = 32 fichiers. Couverture : **96 types, 0 absent**.
- **Périmètre** : DOTween/UI tween 24, Bindy base 8, Bindy transformeurs 42,
  convertisseurs Bindy 9, runtime Doozy 2, WebView 2, TextAnimator 1,
  Odin 8.
- **Faits prouvés** :
  - `UITweenRunner.RequestTween` : priorité (`<=` ⇒ refus), `Kill(false)`,
    handle générationnel, `OnComplete` ;
  - `IUITween.CanInterrupt = !HoldAtEnd` (0x183B87B00) ;
  - `UITween*.DoTween` = `DOTween.To(...).SetTarget(this).SetEase(...).SetLoops(...)` ;
  - `UITweenSequence` = `Sequence` + `DoInsert(...,0)` par groupe de tweens
    concurrents ;
  - `Binding.Create/Initialize/Release` + messages d'erreur exacts ;
  - `CanSendTo` : ordre types → transformeur → convertisseur implicite ;
  - 42 transformeurs : bases `Boolean/Enum/IntKey/Int` et 14 overrides
    (`Substring`, `ExtractNumericalDigits`, `FloatCondition`, `EnumHasFlag`, …) ;
  - 9 convertisseurs : `CanConvert` strict, `LocalizedString.GetLocalizedString`,
    fallback `[LOC]Empty` ;
  - WebView : `MessageEmitted` → `JsonUtility` → `"closeWebView"` →
    `ValidateJudgeLogin` ;
  - `EmoteDisplayVM` : `TAnimCore` @0x68 + `SoloAnimation` (`Time=0` puis `Play`) ;
  - Odin : 8 attributs `[Conditional("UNITY_EDITOR")]`.
- **Nouveaux outils** : `_integ_inventory.py`, `_integ_methods.py`,
  `_integ_vadump.py`, `_integ_tf_sem.py`, `_integ_conv_report.py`,
  `_integ_coverage_check.py` ; preuves `_integ_dis_*.u8.txt`.
- **Vérifications** : audit **58 + 38, 0 absent** ; `_check_ui_links.py` →
  **broken 0** (4 878 liens) ; `_check_fences.py` → **odd_fences 0** (336 fichiers,
  racine `integrations` ajoutée) ; CJK 0 ; marqueurs 0.
- **Couverture globale** : 3 441 / 3 764 types (**91 %**).
- **Non-blocking** : 3 points délimités (prédicat `IntKeyToEntityConfigPredicate`,
  cas multi-arguments `LocalizedStringFormatter`, drawers Odin) → `04_points_ouverts`.




## 2026-11-08 — LOT-22 : packages tiers, usage réel (session 39)
- **Livrable** : `Documentation/packages/` — `README` + 10 fiches
  transverses (`00`–`09`) + `services/` (**11 fiches**) + `fonctions/`
  (**4 fiches**) = 28 fichiers.
- **Méthode nouvelle** : scan de **tous** les assets (`Battle Aces_Data` +
  **133 bundles**, 6,7 Go) ; résolution `m_Script` (PPtr, externe
  inter-bundle compris) → `MonoScript` → classe + assembly.
- **Mesure** : 114 880 `MonoBehaviour`, **114 857 résolus (99,98 %)**, 886
  classes, 887 couples `assembly|classe`, **35** assemblies posés sur 82.
  Les **23** non résolus = 21 `m_Script={0,0}` + 2 ressources *builtin*.
- **Faits prouvés** :
  - `MagicaClothV2` **utilisé** : 5 classes / **21** composants sur
    `Kraken_Prefab.prefab` et `RecallShocker_Prefab.prefab` (config
    `serializeData` extraite : clothType=1, damping=0.05, radius=0.02, …) ;
  - `Flexalon` **utilisé** : 3 classes / **1 253** composants
    (`FlexalonObject`/`FlexalonResult`/`Flexalon`), **aucun** layout attaché ;
  - `VolumetricWarFogRuntime` **utilisé** : 12 composants sur les scènes de
    carte + `VolumetricFogOfWar` cité par `Map.cs`/`FogOfWarManager.cs` ;
  - `ALINE` **utilisé (code)** : `Drawing.CommandBuilder` dans `AIManager` et
    `DebugDrawingJob` (job Burst compilé) ;
  - `MEC` (49 fichiers `CoroutineHandle`), `Tommy` (TOML),
    `Facepunch.Steamworks` **utilisés (code)** ;
  - `Tayx.Graphy`, `SimpleFileBrowser`, `CommandTerminal`, `UI.Compass`,
    `UnityUIExtensions` **posés** sur des assets ;
  - `Sirenix` **éditeur seulement** (0 composant, 1
    `GlobalSerializationConfig`) ;
  - `UltEvents`, `HonkPerf.*`, `GoogleApiFree`, `CsvUtil`, `Hextant`,
    `UniversalRenameTool`, `AutoTranslateUI`, `SimpleInterfaceTranslateApi`
    **non utilisés** (0 composant **et** 0 type).
- **Piège résolu** : 40 collisions de `m_ClassName` entre assemblies ; la clé
  d'attribution est `assembly|classe` (ex. `NonDrawingGraphic` : 123
  `UnityUIExtensions` vs 2 `SimpleFileBrowser` ; `Bloom`/`Vignette` : HDRP vs
  PostProcessing, qui est **inutilisé**).
- **Nouveaux outils** : `_audit_prefab_scripts.py`, `_lot22_report.py`,
  `_lot22_locations.py`, `_lot22_bundle_info.py`, `_lot22_asm_refs.py`,
  `_lot22_inventory.py`, `_lot22_whois_type.py`, `_lot22_magica_dump.py`,
  `_prefab_probe.py`, `_il2cpp_keys.py`.
- **Vérifications** : `_check_ui_links.py` → **broken 0** (4 992 liens) ;
  `_check_fences.py` → **odd_fences 0** (364 fichiers, racine `packages`
  ajoutée) ; CJK 0 ; marqueurs 0.
- **Couverture globale** : 3 444 / 3 764 types (**91 %**).
- **Bonus (inférences levées dans un lot antérieur)** :
  - `RGame/11` §1.3 : l'enregistrement des commandes du terminal **n'est
    plus inféré** — `CommandShell.RegisterCommands` (`0x180853DB0`),
    `InferCommandName` (`0x180855D80`, retire `COMMAND`),
    `InferFrontCommandName` (`0x180855E00`, retire `FRONT`), clé
    `ToUpper()` ; les 32 handlers `(CommandArg[])` sont listés ;
  - `RGame/11` §6.1 : les arguments CLI de replay sont **prouvés** par les
    littéraux de `global-metadata.dat` : `-replaystartframe <n>` et
    `-replayendframe <n>` ; aucun `-replayfiles`/`-replaysmoketest`
    (0 occurrence) — ces variables viennent du ReaderWriter de config.
- **Non-blocking** : 3 limites de **données** (algorithmes internes des
  bibliothèques, versions DLL non exposées, instanciation runtime non
  observable sur disque) → `04_points_ouverts` §5d ; les libellés
  `inféré` résiduels de `IA_Navigation_Collisions/` (natif sans symboles)
  et `ui_menus/shaders/` (DXBC) sont désormais **tracés** en `04` §3
  points 12–13.



## 2026-11-08 — LOT-23 : types `Uncapped` restants (session 40)
- **Déclencheur** : `_audit_doc_coverage.py` a révélé **276 types** du
  namespace catch-all `Uncapped` (7 assemblies) rattachés à aucun lot.
- **Livrable** : `Documentation/uncapped_reste/` — `README` + `00`–`04` +
  `services/` (**8 fiches**, 276 types) = 15 fichiers.
- **Méthode** : `_lot23_inventory.py` (déclaration, champs+offset, membres,
  usage) puis `_lot23_generate.py` (fiches). Chaque type : déclaration exacte,
  champs, valeurs d'énumération, signatures, fichiers citants + `group`.
- **Comportements prouvés** (désassemblage + constantes `.rdata`) :
  - `AudioUtil.ConvertDecibelToGainMultiplier(dB)` = `dB <= -96 ? 0 : 10^(dB/20)` ;
  - `ConvertSemitoneToPlayspeedMultiplier(s)` = `2^(s/12)` ;
  - `ConvertPlayspeedMultipliterToSemitone(m)` = `12·log2(m)` ;
  - `BitOperations.TrailingZeroCount` = De Bruijn `0x077CB531`, `>> 27`.
- **Couverture globale** : **3 720 / 3 764 (99 %)** ; les **35** restants sont
  hors périmètre prouvé (26 `SpriteShadersUltimate*`, 6
  `System.Runtime.CompilerServices`, 3 `Doozy.Sandbox.Bindy`, 9 autres) →
  `09_roadmap_documentation.md` §13.
- **Vérifications** : `_check_ui_links.py` → **broken 0** ;
  `_check_fences.py` → **odd_fences 0** ; CJK 0 ; marqueurs 0.



## 2026-11-08 — vérification Steam réelle et spéc. du pont d'inventaire (session 41)
- **Contexte** : vérifier si le backend peut être complété avec la doc
  (LOT-01..23) et Steam réel (AppID 480) pour "tout tester".
- **Vérifié (client retail lancé)** :
  - `frontconfig-client.toml` : `bypass_steam_auth = false` (sauvegarde
    `frontconfig-client.toml.bak_*`) ;
  - `Player.log` : `Steam Initialized!` puis identité réelle
    `76561198090297144` (`ilego37`) ;
  - `front_emu.log` : `login STEAM ... ticket=234 octets` et
    `[Front] FinalizeLoginResponse Login successful!`.
  ⇒ le **ticket Valve réel** est obtenu et transmis ; blocage levé.
- **Spécifié (prouvé par désassemblage)** :
  - `EntitlementConfig.get_Key` (`0x183E76280`) : `IntKey<Entitlement>` ==
    `SteamItemDef_t` (`_inventoryDef.Id`) ;
  - `EntitlementConfig(InventoryDef)` (`0x183E74AF0`) lit les propriétés
    `type`, `rarity`, `tags`, `price_category` ;
  - 12 exports `ISteamInventory_*` présents dans les imports de
    `GameAssembly.dll` ;
  - **74 clés de cosmétiques** extraites (`EntitlementKey`) ; 2 revérifiées
    dans les bundles retail (`39` et `50`).
- **Livrable** : `Documentation/steam/16_pont_inventaire_steam.md`
  (spécification complète) ; outils `_entitlements_cosmetics.py`,
  `_retail_cosmetic_ent.py`.
- **Tentative d'implémentation (2026-11-08, même session)** :
  - 17 overrides `SteamAPI_ISteamInventory_*` + `steam_inventory.txt` (74 items) ;
  - build OK (1 065 exports, probe OK), proxy chargé : `inventory loaded: 74 item(s)` ;
  - **échec mesuré** : le client boucle (CPU) et `FinalizeLoginResponse` reste
    bloqué, car Facepunch appelle `_GetResultStatus` par la **vtable** Valve
    (`0x180A18D30`) et non l'export plat ;
  - proxy précédent réinstallé (hash `BC255288…`), login de nouveau OK ;
  - correctif documenté : surcharger `SteamAPI_SteamInventory_vXXX` et copier
    la vtable (indices SDK) — voir `steam/16` §8.
- **Deuxième tentative (2026-11-09) — RÉUSSIE** :
  - instrumentation Frida (`ba_inventory.js`, `ba_inventory2.js`,
    `ba_inventory3.js`, `ba_owned.js`) ;
  - cause prouvée : le client utilise le **dispatch manuel** des callbacks
    (`SteamAPI_ManualDispatch_*`), et `GetResultItems(NULL)` doit renvoyer
    `true` (sinon `ItemCount = 0`) ;
  - correctif : 17 exports plats + 2 overrides `SteamAPI_ManualDispatch_*`
    (`SteamInventoryFullUpdate_t`) + `GetResultItems(NULL) -> true` ;
  - **mesure** : `ItemCount = 74`, `OnSteamInventoryUpdated` déclenché,
    `firstUpdate` 0→1, `Login successful!`, `IsOwned` **22/91** vrai ;
  - livrables : `_shim_inventory_patch.py`, `_steam_inventory_gen.py`,
    `ba_inventory3.js`, `ba_owned.js` ; recette dans `steam/16` §8.3.
- **Reste (limites)** : valeurs `type`/`tags` des itemdefs retail non connues ;
  contournement de test toujours disponible (`frida_hooks.js` `BA_UNLOCK=1`).
  Registre : `04` §5b.

## 2026-11-09 — unités, monnaie et `k_iCallback` du pont d'inventaire (session 43)

- **Contexte** : terminer le pont d'inventaire (unités/monnaie) et lever les
  deux derniers points ouverts.
- **Prouvé par désassemblage** :
  - `k_iCallback` de `SteamInventoryFullUpdate_t` par les getters Facepunch
    `get_CallbackType` : `SteamInventoryResultReady_t` = `4700` (`0x180AC2E20`),
    `SteamInventoryFullUpdate_t` = **`4701`** (`0x180AC2F90`, `mov eax,0x125d`),
    `SteamInventoryDefinitionUpdate_t` = `4702` (`0x180AC3100`) ; la valeur
    `4702` du correctif précédent était donc fausse (`DefinitionUpdate`) ;
  - entité d'une unité : `UnitType.IEntitlementEnforced.GetEntitlement`
    (`0x183E93ED0`) lit `UnitDefinition + 0x140` ;
    `AccountService.GetUnitUnlockedFlags` (`0x183E2E320`) appelle
    `SteamInventory.IsOwned` et pose le bit `Owned` (`or esi,4`) ;
    `OnSteamDefinitionsUpdated` (`0x183E812B0`) →
    `PostLoadEntitlementAssignAsUnit` (`0x183E75B90`) si un itemdef de même id
    existe ;
  - `SteamInventory.IsOwned` (`0x183E86920`) = présence dans `InventoryCache`
    (`0x30`) ou `PendingInventoryCache` (`0x38`) ; clé invalide (`0`) → `true` ;
  - monnaie : `SteamDigitalCurrencyTypeExtensions.ToEntitlement` (`0x183E7AC60`)
    est l'identité (`Hard=2`, `Soft=3`).
- **Extraction** : `_entitlements_units.py` → **46 / 64** `UnitDefinition` avec
  `EntitlementKey != 0` (espace disjoint des cosmétiques) ;
  `_steam_inventory_gen.py` génère désormais **122 itemdefs** (74 + 46 + 2
  monnaies).
- **Correctif proxy** : callback unique `4701`, charge utile 4 octets
  (`SteamInventoryResult_t`) — remplace la sonde `4700..4703` (`proxy.c` +
  `_shim_inventory_patch.py`).
- **Mesure (jeu réel)** : `inventory loaded: 122 item(s)`,
  `GetResultItems -> 122`, `[Front] FinalizeLoginResponse Login successful!`,
  et Frida `ba_unlock.js` : `firstUpdate 0→1`, `GetUnitUnlockedFlags`
  **90/90 `Owned`** (dont 22 unités sans entitlement, clé `0`).
- **Pièges consignés** (`02_erreurs`) : redirection PowerShell `>` = UTF-16
  → le proxy charge **0 item** ; `SteamInventory.IsOwned` lit `args[0]` (pas
  `args[1]`) ; `FullUpdate_t` = `4701`.
- **Livrables** : `steam/16` §8 réécrit (résolution + recette) ;
  `_steam_inventory_gen.py` (`--out` UTF-8), `_entitlements_units.py`,
  `ba_unlock.js`.

## 2026-11-09 — boutique mock, `EntitlementCache` et callbacks de définitions (session 44)

- **Contexte** : rendre la boutique testable (catalogue `MockShopData`) après
  la preuve qu'il n'existe ni bundle ni générateur retail (`steam/16` §8.7).
- **Découverte 1 — `EntitlementCache` vide** : le dump runtime de
  `SteamInventory.EntitlementCache` (statique `+0x40`) donne **0 clé**.
  Cause prouvée : `GetItemDefinitionIDs(NULL)` (requête de taille) renvoyait
  `false` ; `Facepunch GetDefinitions()` (`0x180A5DC90`) prend alors le chemin
  d'échec (`test al, al; je …`) et renvoie un tableau **vide**.
- **Découverte 2 — callback manquant** : `LoadDefinitions` est déclenchée par
  `SteamInventoryDefinitionUpdate_t` (`b__3_1` `0x180A5EFE0` = `jmp
  0x180A5D370`). Il faut donc émettre **4701 et 4702** (et non 4701 seul) ;
  l'`EntitlementCache` est rempli par `OnSteamDefinitionsUpdated`
  (`0x183E812B0`), lui-même déclenché par l'événement `OnDefinitionsUpdated`.
- **Correctifs** (`proxy.c` + `_shim_inventory_patch.py`) :
  - `GetItemDefinitionIDs(NULL) -> true` ;
  - callbacks synthétiques en deux étapes : 4701 (4 o) puis 4702 (0 o).
- **Boutique mock** : `MockShopData.asset` référence `12`, `13`, `14`, `25`,
  absents de tout asset. Ajoutés à `steam_inventory.txt` en **reconstruction
  marquée** (`type=item`, `tags=mock_shop`, sans `item`).
  `_shop_entitlements_check.py` : **10/10** entrées résolvables (avant 2/10).
- **Mesures** : `inventory loaded: 122 item(s), 126 itemdef(s)` ;
  `GetItemDefinitionIDs count-query -> 126` ; `EntitlementCache` = **126 clés**
  (`ba_entcache.js` : `2,3,12,13,14,25,32,…,256`) ; `Login successful`.
- **Outils** : `ba_entcfg.js`, `ba_entcache.js`, `_shop_entitlements_check.py`.

## 2026-11-09 — Hunter, GUID hologramme et proprietes d'itemdef (session 45)

- **Correction de methode** : `_catalog_guid_addr.tsv` (regex sur
  `m_KeyDataString`) **decalait** les paires adresse/guid. Nouveau parseur
  exact `_catalog_parse.py` (buckets + `m_EntryDataString`) et regeneration
  `_catalog_guid_path.tsv` (`_catalog_dump.py`).
- **`UnitDefinition_Hunter` resolu** : `1983287fdd762f344b802cfae44cbeed` ->
  `Assets/RGame/Content/Units/Combat Units/Hunter/Hunter_Prefab.prefab`
  (bundle `b482ef54...`, GameObject `Hunter_Prefab` verifie par UnityPy,
  `_bundle_prefabs.py`). Les **64/64** prefabs d'unités resolvent.
- **2 GUID de swaps hologramme resolus** : `39af84c3...` -> `Unit_Hologram_Mat.mat`
  (x2), `84234e9d...` -> `Unit_Glass_Hologram_Mat.mat` (x1) ; tous deux dans le
  bundle `22afcd27e427dc74c718d35a50f695e4.bundle` (2 `Material` Hologram,
  UnityPy). Non-addressables, d'ou leur absence du catalogue.
- **Proprietes d'itemdef (`InventoryDef`)** : spec complete prouvee
  (`steam/17_proprietes_itemdefs.md`) - `type` = `EntitlementType` (Enum.Parse
  ignoreCase), **`tags` porte la rarete** (`RarityType` cherche par
  `IndexOfOrdinal`), **`rarity` est ignore**, `price_category` = 1er token
  (`;`) d'un `SteamPrice`, `bundle` / `generator_content` = `defid x qty`
  separes par `;`. `steam/16` §3 corrige, `_steam_inventory_gen.py` corrige
  (rarete dans `tags`), `_catalog_parse.py` / `_catalog_dump.py` /
  `_bundle_prefabs.py` ajoutes.
- **Docs corrigees** : `deck_unite/08`, `deck_unite/00`, `deck_unite/10`,
  `deck_unite/13`, `vfx/14`, `HDRP/09`, `LEDGER/02`, `04`, `07`.

## 2026-11-09 — documentation de la stack Steam (session 46)

- **Livrable** : `Documentation/steam_stack/` — 9 transverses + 10 services
  + 4 fonctions, chacun avec cartographie, flux, dépendances, points
  d'entrée, contraintes, exemples techniques et recette.
- **Contenu** : proxy (17 exports + 2 callbacks), Facepunch, caches
  (`InventoryCache` / `EntitlementCache`), entitlements, monnaie, bundles et
  générateurs, microtransactions, Cloud, amis/présence, locale.
- **Fonctions** : `EntitlementConfig(InventoryDef)`, dispatch manuel 4701/4702,
  `IsOwned`, parsing `bundle`/`generator_content`/`exchange`.
- **Preuves** : désassemblage (VAs), mesures Frida, journal proxy.
- **Renvois** : `steam/01..17` (fiches historiques) et les outils
  `serveur/analysis/`.

## 2026-11-09 — rareté : défaut mesuré et correctif (session 47)

- **Défaut** : `EntitlementConfig._rarity` = 0 (None) pour les 126 configs,
  même avec `tags=Common` (mesures `ba_entcfg_fields.js`, `ba_getprop.js`,
  `ba_rarity.js` : la recherche sur `tags` renvoie toujours -1).
  `CosmeticDefinition.IsRarityInferredFromEntitlement` (0x183E0EB50) étant
  vrai dès qu'un entitlement existe, `ExplicitRarity` est court-circuité.
- **Correctif** : `serveur/analysis/ba_rarity_fix.js` écrit `_rarity` et se
  réattache à `OnSteamDefinitionsUpdated` (0x183E812B0).
  Mesure : `FIX total=126 fixed=126 sample=[[47,1],[48,1],[50,1]]`.
- **Doc** : `steam_stack/services/11_rarete.md`, `steam/17` §3,
  `steam_stack/04` §5, `LEDGER/02`.

## 2026-11-09 — stack du jeu : boot, transport, 4 services (session 48)

- **Nouveau dossier** `Documentation/stack/` : index + avancement par service.
- **Transverses** : `00_sources_et_preuves`, `01_boot_et_chargement`
  (ordre observé + VAs), `02_transport_et_services` (gRPC, configs TOML,
  enveloppes duplex).
- **Services** : `00_loader` (Unity/Addressables/tables), `01_front`,
  `02_game` (gzip vs protobuf brut), `03_discovery`.
- **Reste** : services 04–14 (account, data, external, game manager,
  matchmaking, party, reward, BI, données statiques, simulation,
  présentation) — index et statut dans `stack/services/README.md`.

## 2026-11-09 — stack du jeu : services 04–14 (session 49)

- **Fiches ajoutées** : `04_account` (profil, droits, decks, VAs
  `AccountService.*`), `05_data`, `06_external`, `07_game_manager`
  (contrats backend : seuls `BindService`/`Descriptor`, le client passe par
  Front), `08_matchmaking`, `09_party`, `10_reward` (pièges `Reward`/`Items[0]`),
  `11_bi_telemetry` (10 `SendBIClient*`), `12_donnees_statiques`
  (GameData gzip / GameConfig), `13_simulation` (VAs `Simulation.*` + exports
  natifs), `14_presentation` (scènes, HDRP, UI).
- **Découverte structurante** : `DataService`, `ExternalService`,
  `GameManagerService`, `MatchmakingService`, `PartyService`, `RewardService`
  n'exposent que l'infrastructure gRPC **serveur** ; le client n'ouvre que
  **front / game / discovery**.
- **Stack** : `stack/README.md` et `stack/services/README.md` à jour
  (15/15 services complets).
- **Vérifs** : liens 5 195 / 0 cassé ; fences 0 impaire.

## 2026-11-09 — audit « inféré » : 0 claim (session 50)

- **Tracker** : `stack/05_audit_inference.md` régénéré ; **claim 48 → 0**.
- **Vague 1 (48)** : chaque claim converti en `prouvé` (désassemblage/offset/
  asset), `mesuré` (Frida) ou `limite` (backend non livré / natif / méthode).
  Découvertes : `RGameLoadingGameUIState.Update` = `Simulation.IsCatchingUp`
  (`+0x1B0`) ; `UIMenuController.UpdateVisibility` = `FeatureToggles.Is3dUIEnabled`
  (`+0x30`/`+0x10`) ; `UIPoolManager.Init` = `UIPrefabType.PoolInfo.IsModal`
  (`+0x2C`) ; `UILifecycleOwner` = `Inject → Create` dans le ctor.
- **Vague 2 (30)** : le classifieur utilisait la ligne **précédente** (masquage) ;
  réécrit pour ne juger que la ligne courante. Affirmations révélées traitées
  (ex. `ui_menus/services/04` localisation = prouvé négatif ; `RGame/02` état
  legacy = prouvé négatif ; `RGame/10` `GetDisplayConfiguration` = prouvé).
- **Vague 3** : `probablement` 22 → 0 ; `à vérifier` 10 → 2 (faux positifs).
  `hypothèse`/`TODO`/`partiel` restants = faux positifs documentés
  (`LEDGER/10`).
- **Vérifs** : liens 5 216 / 0 cassé ; fences 718 fichiers / 0 impaire.
- **Outils** : `_audit_inference_doc.py` (classifieur ligne-courante),
  `_claims_context.py` (contexte des claims).

## 2026-11-09 — LOT-28 : audit de complétude des domaines (session 51)

- **Objectif** : vérifier les **34 dossiers de domaine** contre les 10 thèmes
  du contrat (`LEDGER/00`), pas seulement les 23 lots.
- **Outil** : `_audit_lot28.py` (matrice domaine × thème, `_lot28_audit.tsv`).
- **Gaps réels trouvés et comblés** (10 fiches transverses) :
  `assembly_csharp/09`, `fixed_point/11`, `quests_social/08`, `replay/07`,
  `world_input/08`, `richfx/11`, `uncapped_reste/05`, `cosmetiques/14`,
  `deck_unite/15`, `warpath/12` — sections 1.3/1.4/1.6/1.7 (cartographie,
  flux, points d'entrée, contraintes).
- **Structure** : `uncapped_reste/fonctions/README.md` explique pourquoi les
  276 types passifs n'ont pas de fiche « méthode par type ».
- **Résultat** : `_audit_lot28.py` → **34/34 domaines OK** ; 23 lots ont
  `services/`, et `fonctions/` quand il y a un comportement métier.
- **Preuves** : `stack/05_audit_inference.md` → **0 claim** ; liens 0 cassé ;
  fences 0 impaire.
- **Roadmap** : `09` §18 LOT-28 → **terminé** ; `07` §2ag ajouté.

## 2026-11-09 — LOT-24/25/26 : backend, achat, rareté (session 52)

- **LOT-26 (rareté)** — mécanisme **prouvé** (`EntitlementConfig(InventoryDef)`
  `0x183E74AF0` : `tags` doit contenir `rarity` + un nom de `RarityType`).
  **Régression d'ordre** : forcer `Common` partout réordonnait le menu
  (`SelectCosmeticItemComparer` trie par `Owned`, `Rarity`, id). Correctif :
  défaut **sans** token (`_rarity = 0 = None`, ordre préservé, 126/126) ;
  rareté **opt-in** via `RARITY_OVERRIDE` ; `--rarity-all` pour la démo
  (126/126 `_rarity=1`).
- **LOT-25 (achat/consommation)** — `relay/shim/src/proxy.c` :
  `inventory_grant` (fusion/ajout), `inventory_consume_instance_locked`,
  `inventory_arm_refresh` ; `StartPurchase`, `GenerateItems`, `ConsumeItem`,
  `AddPromoItem`, `TriggerItemDrop` mutent l'inventaire et réarment 4701+4702.
  Vérifs : `smoke_steam_inventory.py` (122→123→122) et `ba_purchase_test.js`
  (`present:true`, `updates:1` après achat de la def 12).
- **LOT-24 (backend)** — `serveur/frontemu/backend_services.py` : 8 servicers
  gRPC (account/data/external/game manager/internal/matchmaking/party/reward)
  sur `BackendState` ; `front_emu.build_server` les ajoute. Conformité :
  `smoke_backend_services.py` → **9/9**.
- **Pièges** : `\0` mal échappé dans le script de patch (NUL dans le C) ;
  `progression_data` de `EndOfGameResponse` est **répété** (`.add()`) ;
  les réponses vides doivent être `SetInParent()`.
- **Docs** : `steam/17` §3, `steam/16` §3/8.6, `steam_stack/services/07` &
  `11` corrigés ; `stack/services/15_backend_emulation.md` créé ; roadmap
  `09` §18 (LOT-24/25/26 terminés) ; `07` §2ah.

- **LOT-27 (multijoueur)** — validé par 6 suites : `smoke_lan.py` (2 clients,
  identités 1111/1112, même `create_game_response`, 2 armées), `smoke_party.py`
  (A+B+C, dissolution, départ du chef), `smoke_lobby.py`, `smoke_lobby_actions.py`
  (slots, promotion, exclusion), `smoke_lobby_capacity.py` (1v1=2, 2v2=4),
  `smoke_backend_services.py` (9/9). `identity_for` (`front_emu.py` l. 1665)
  décale les `steam_id` identiques. Fiche `stack/services/16` ; limite
  « 2 instances Unity / 2 comptes Steam » documentée (`16` §7).

## 2026-11-10 — raretés réelles depuis le cache Steam (session 53)

- **Découverte** : les caches Steam locaux
  (`userdata/130031416/inventorymsgcache/*.cachedmsg`) contiennent les
  **itemdefs réels** de l'App **2820350** (`RGameConsts.SteamApplicationId`) :
  `name`, `type`, `tags` (`rarity:<common|rare|epic|legendary>`),
  `price_category`, `exchange`, `bundle`. Le cache **D:** (2025–2026) est bien
  plus complet que le **C:** (2024) ; la fusion des deux donne
  **168 itemdefs, 88 tags**.
- **Outil** : `_steam_itemdefs_from_cache.py` (auto-détecte et fusionne les
  installs C:/D:) → `_steam_itemdefs_real.json`.
- **Générateur** : `_steam_inventory_gen.py` sert `tags`/`name`/`price`/
  `exchange`/`bundle` réels (plus d'heuristique de rareté).
- **Mesure** : `ba_entcfg_fields.js` → **8 Legendary / 15 Epic / 8 Rare /
  6 Common** (37 cosmétiques mappés) ; menu groupé par rareté **comme en
  retail**.
- **Bundles** : les vrais bundles (`8–11` Rarity Exchange, `126–130`,
  `157–159`) corrigent la conclusion « aucun bundle » de `steam/16` §8.7
  (le build ne les contient pas, mais Steam les fournit).
- **SteamDB** : contacté, répond « pas d'API, utiliser l'API Steam officielle »
  → arrêt des requêtes ; le cache local fournit les mêmes données.

## 2026-11-10 — Warpath réel depuis les assets (session 54)

- **Besoin** : le battle pass servi était fabriqué (20 paliers FeatureUnlock).
- **Source réelle** : `SeasonOneDefinition.asset` (`free=2`, `paid=3`,
  `entitlement=0`), `ProgressionTable.asset`, `CBT2FreeBattlePassDefinition`
  (9 paliers) et `CBT2PaidBattlePassDefinition` (11 paliers). Chaque palier
  porte un entitlement et un seuil d'XP (`stat_type=2`, `>=`).
- **Outil** : `_battlepass_from_assets.py` → `_battlepass_real.json`.
- **Résultat** : `front_emu.fill_battle_pass` sert les paliers réels
  (rewards = entitlements réels, résolus par `EntitlementCache` grâce aux
  168 itemdefs) ; log `battle pass gratuit (reel, id 2) : 9 palier(s)`.
- **Premium** : l'asset donne `entitlement=0` ; `IsSubscribed` =
  `IsOwned(id)` → on sert `3` (War Credits, possédé), comme la CBT gratuite.
- **Docs** : fiche [`../warpath/12_donnees_reelles_battlepass.md`](../warpath/12_donnees_reelles_battlepass.md) ;
  roadmap `09` §18 LOT-29 ; `07` §2aj.

## 2026-11-10 — boutique utilisable, achat et persistance des cosmétiques (session 55)

- **Boutique vide** : `MockShopData.asset` (build `37822`) liste
  `Featured=[14,25]`, `DailyDeals=[39,87,12,25,13]`, `Bundles=[25,25,25]`.
  Les ids `12/13/14/25` n'existent dans aucun asset ; servis en `type=item`
  sans cosmétique/unité, ils tombaient dans la branche `Other` de
  `RewardItemVM.HandleItemType` (`0x183D41C40`) : carte/aperçu vides.
- **Correctif (LOT-30a)** : `_steam_inventory_gen.py` les sert en
  **`type=Bundle` de monnaie** (`bundle=` réel + `exchange=` SC/HC +
  `price_category`). `EntitlementType == 1` → `HandleBundleType`
  (`0x183D41EF0`) affiche le contenu ; mesure en jeu (`ba_entcfg_fields.js`) :
  `12/13/14/25 → type=1`, raretés `rare/epic/legendary/common`.
- **Achat (LOT-30b)** : `CraftItems` (`0x183E84D10`) → `CraftItemAsync`
  (`0x180A5E550`) → P/Invoke `ExchangeItems` (`0x180A5FEA0`). Le proxy
  implémente `SteamAPI_ISteamInventory_ExchangeItems` (détruit la monnaie,
  accorde l'item, **déplie les bundles**) et `inventory_grant` déplie aussi les
  bundles pour `StartPurchase`/`GenerateItems`/promo/drop.
- **Preuves** : `inventory_probe.exe` hors-ligne (`SC 10000→13000`,
  `HC 100→200`, bundle 25=1) ; en jeu `ba_exchange_test.js`
  (`ok=1, present25=true, sc_after=5001, updates=1`) ; journal proxy
  `inventory ExchangeItems : 1 def(s) ...`.
- **Persistance cosmétique (LOT-31)** : le client envoie
  `save_cosmetic_loadout_request` (front champ 37) **un slot à la fois** ;
  FrontEmu le fusionnait pas (simple log). Il stocke maintenant par identité
  dans `serveur/frontemu/cosmetic_loadout.json` et le re-sert au login
  (`LoginResponse.cosmetic_loadout` + `ProfileData.cosmetic_loadout`).
  Tests : `smoke_cosmetic_loadout.py` **3/3**, `smoke_cosmetic_live.py`
  (gRPC sur :10148) **2/2**.
- **Docs** : nouvelle fiche [`../steam_stack/services/12_boutique.md`](../steam_stack/services/12_boutique.md) ;
  `steam_stack/06`, `07`, `README` ; `cosmetiques/04` §7.3/7.4 ;
  `steam/16` §8.7 ; `steam/17` (138 defs).
- **Déploiement** : proxy SHA-256 `4E595BC1…78DA6` installé ; inventaire
  11 522 octets ; login OK.
- **Complément (même session)** : overrides `LoadItemDefinitions` (servi
  localement) et `TransferItemQuantity` (fusion ; **découpage de pile ignoré**,
  mesuré 2× au login) ; **achat d'unité pour le deck** reconstruit — 5 unités
  non possédées avec `exchange` SC/HC (dont `87` Artillery, déjà dans
  `MockShopData`). Mesures : `EntitlementConfig 87 → itemType=2 (Unit),
  sc=1500, hc=75` ; `ExchangeItems → target=87 present=true, SC 65535→64035`.
  Fiche [`../steam_stack/services/05_monnaie.md`](../steam_stack/services/05_monnaie.md) §6.
- **Rotation** : les unités vendues sont retirées de `free_unit_rotation`
  (`front_emu.PURCHASABLE_UNIT_TYPES = (1, 2, 6, 41, 49)`), sinon le flag
  `8` (free rotation) les rendrait « unlocked » et le dialogue d'achat ne
  s'ouvrirait jamais. Mesure : rotation `62 unite(s)` (avant 67).
- **Bug signalé (1v1 → écran PG + `18446744073709551615/0`)** : la piste
  Proving Grounds était **vide** par défaut (`pg_items=0`), donc
  `MaxLevelProgress=0` et `ShowProvingGroundsPostGameUI` (`0x183DD5260`)
  comparait `0 == 0` → écran PG après n'importe quelle partie. Correctif : la
  piste **réelle** des assets est servie (6 paliers, seuils 1..5), donc
  `MaxLevelProgress=5` et la comparaison devient fausse. Au passage, la piste
  **Daily Login** réelle (7 jours) est servie avec `track_id=1` (il était à 0
  alors que la config vaut 1). Tests : `smoke_proving_grounds.py` **3/3** ;
  log live `niveaux Proving Grounds REELS : 6 palier(s)` et
  `daily login : 7 jour(s) reels servis (track_id=1)`.
  Fiche [`../steam_stack/services/13_proving_grounds_et_daily_login.md`](../steam_stack/services/13_proving_grounds_et_daily_login.md).

## 2026-11-10 — RewardService : XP, quêtes, notes (session 56)

- **Constat** : le serveur ne calculait rien en fin de partie ; il renvoyait la
  progression du login. Le contrat complet existait
  (`reseau_et_steam/services/11_reward_service.md`, 844 lignes) mais n'était pas
  implémenté.
- **Assets** : `_quests_from_assets.py` → **65 quêtes réelles** (`QuestTable` +
  `QuestDefinition`) + planning journalier (21 entrées). Les quêtes récompensent
  la stat 2 (`REWARD_TYPE_STAT`, `TOTAL_XP_EARNED`) : c'est la **seule source
  d'XP prouvée** (aucun asset d'XP par partie).
- **Mesure clé** : le client n'envoie **NI** `players` **NI**
  `winning_alliance_id` **NI** `game_mode` **NI** `update_rating` (dump
  `resultats/20261110-205841_partie.json`). Le gagnant se déduit de
  `game_analytics_stats.army_conceded` (`[false,true,…]`).
- **Implémentation** : `reward_service.py` (module) + câblage `front_emu.py`
  (`apply_reward_login`, `build_end_of_game_response`, réconciliation,
  `service_event_notification`). Idempotence `(game_handle, joueur)`,
  persistance `reward_state.json`.
- **Tests** : `smoke_reward_service.py` **6/6** (login 4 quêtes + 5 hebdo, XP
  0→11 100, 10 `new_rewards`, idempotence, notes 1500→1516 persistées,
  `process_game`). Login live : `RewardService : ... 4 quete(s) du jour,
  5 hebdo (semaine 2)` + `service_event_notification : 4 quete(s), 5 hebdo`.
- **Doc** : [`../reseau_et_steam/services/12_reward_service_mise_en_oeuvre.md`](../reseau_et_steam/services/12_reward_service_mise_en_oeuvre.md).

## 2026-11-19 — Conformité par domaine, tables et unités (session 7)
- **64/64** `UnitDefinition` → prefab résolus : 63 adresses Addressables + 1
  chemin (`Hunter`), table complète dans `HDRP/13`. L'ancienne note
  « Hunter absent » de `deck_unite/10` était fausse et a été corrigée.
- **Tables Markdown** : 40 anomalies réelles réparées (code spans génériques
  `` `Type`1.cs` `` → double backtick, 2 séparateurs à 5 cellules pour un entête
  à 4, 3 lignes fusionnées dans `LEDGER/02`, `03`, `07`, `AF16` complété,
  2 génériques imbriqués dans `uncapped_reste/08`). Mesure finale : **0**
  tableau irrégulier. Piège payé : une regex trop permissive sur les code
  spans a produit 12 785 remplacements erronés ; restauration par
  `git checkout -- Documentation` puis correction bornée (fichiers listés +
  aperçu avant écriture).
- **Audit d'inférence** : `claim=0`, `limite=0`, `methode=136`. Les 3 anciennes
  « limites » étaient des faux positifs lexicaux (« inférence **floue** ») ;
  exclusion ajoutée au classificateur, tracker régénéré (`LEDGER/10` Vague 4).
- **Nouveaux fichiers** (seuls trous mesurés des 6 aspects) :
  `HDRP/14_dependances_et_points_entree.md` et
  `IA_Navigation_Collisions/11_dependances_et_points_entree.md`.
- **Matrice de conformité** : `LEDGER/11` mesure domaine par domaine les 6
  aspects (cartographie, flux, dépendances, points d'entrée, contraintes,
  exemples) → **34/34**.
- Vérification : **963** fichiers, 0 lien cassé, 0 tableau irrégulier, 0 fence
  impaire.

---


## 2026-11-19 (suite) — Domaine `shaders_globaux` (session 8)
- **Mesure corrigée** : l'export contient **729** `.shader` (pas 728) et
  **729/729** portent `//DummyShaderTextExporter` (pas 710). **304** font plus
  de 800 octets parce qu'ils conservent `Properties`/`SubShader` ; la taille ne
  prouve rien. Le dumper écrit un corps **synthétisé** (souvent
  `_MainTex.Sample`) : il compile, mais n'exécute pas l'algorithme retail.
- **Inventaire** : **540** noms distincts, **10** familles (VFX Graph 287,
  fallback 176, Shader Graph 63, HDRP 61, HLSL 59, RichFX 40, UI 29, Fog 10,
  Autodesk 2, Graphy 2). Détail nom par nom : `shaders_globaux/07`.
- **Nouveau domaine** `shaders_globaux/` (9 fiches + index) : cartographie,
  flux (matériau → bundle → blob LZ4 → table 12 octets → DXBC →
  `D3DDisassemble`), dépendances, points d'entrée, contraintes, **recette
  générique en 8 étapes** + 5 cas de famille, pièges, vérifications.
- **Corrections propagées** : hub, `HDRP/04`, `HDRP/06` (tableau), `HDRP/08`,
  `HDRP/09`, `LEDGER/02`, `03`, `04`, `07` — le chiffre « 710/728 » et
  « 18 TMP réels » étaient faux.
- **Matrice** : `LEDGER/11` passe à **35/35** domaines.
- Vérification : **973** fichiers, 0 lien cassé, 0 tableau irrégulier, 0 fence.

---

## 2026-11-19 (suite) — Primitives `Fixed` : tables polynomiales (session 9)
- Les 3 tables Q2.30 de `Simulation.dll` sont **recopiées** et l'algorithme
  Horner est **vérifié par exécution** :
  `0x180427070` (`div`/`recip`, 8×5), `0x180427110` (`sqrt`, 8×4),
  `0x180427190` (`rsqrt`, 16×4).
- Méthode : émulation exacte de `bit_length` (`0x1800152E0`, 64 bits),
  puis comparaison numérique. Résultats : `recip` 9/9 (7,0e-10),
  `div` 10/10 (7,0e-10), `sqrt` 9/9 (1,4e-9), `rsqrt` 9/9 (1,3e-9).
- Cas limites prouvés : `recip(0)=0`, `div(x,0)=0`, `sqrt(x≤0)=0`,
  saturation `INT64_MAX`, et **pas de `NaN`** (type entier).
- `IA_Navigation_Collisions/fonctions/00_math_fixed.md` : nouvelle §5
  (schéma, tables, code de référence) et §6 (bornes). L'ancienne
  « table non recopiée » de `LEDGER/08` §1.1 est résolue.
- Vérification : **973** fichiers, 0 lien cassé, 0 tableau irrégulier.

---

## 2026-11-19 (suite) — Correction d'une preuve invalide (session 10)
- **Erreur** : conclure « `_Hologram_Noise` absente de tous les bundles » depuis un
  scan brut du **nom de propriété** et d'un `path_id`. Les bundles ne stockent
  **ni GUID ni nom d'asset** : le scan ne pouvait rien trouver, même si la
  texture était présente.
- **Fait établi** : `UIHologram.mat` référence `scanline_distorted.png`
  (GUID export 2022 `31a687e3…`, copie addressable `60dca22f…`, bundle `c072a1a9…`).
  La conclusion « présente » était déjà dans `ui_menus/shaders/03` ; ce sont
  les fiches ajoutées en session 5 qui la contredisaient.
- **Corrigé** : `shaders_globaux/05` et `08`, `ui_menus/07`, `09`, `11`. La
  scène cockpit garde sa conclusion (absente) mais appuyée sur la **seule**
  preuve valide : absence du catalogue Addressables et de l'export.
- **Règle ajoutée** à `LEDGER/02` §K : un scan de bundle par GUID/nom est
  invalide ; résoudre par matériau → `.meta` → catalogue.
- Vérification : **973** fichiers, 0 lien cassé, 0 tableau irrégulier.

---

## 2026-11-19 (suite) — Audit des preuves et des compteurs (session 11)
- **Audit des VA** : contrôle automatique des lignes `| Nom | 0x... |` contre
  `names_index.tsv`. **1 erreur réelle** : `Replay+ReadyReplayState.Update`
  était cité `0x3DDF040` (milieu du corps) au lieu de **`0x3DDEF40`** ;
  `0x3DDF040` n'est même pas une frontière d'instruction. Corrigé dans 5
  fichiers ; `0x3DDF07D` reste l'adresse de l'appel `CreateGame`.
- **Ordres prouvés (plus d'inférence)** :
  - login : **capture** `front_emu.prev.log` → `check_client_version` →
    `get_filtered_environments` → `steam_login_request` ;
  - `ServiceManager.Init` (`0x183E57470`) : `FrontServerIntegration()` →
    `.Init` → `GameServerIntegration.Init` → `SeasonRuntime.Init` →
    `ProvingGroundsRuntime.Init` ;
  - correction : `CreateReplayGame`/`CreateSpectatorGame` n'ont **aucun
    appelant** ; le chemin `.rep` passe par `CreateGame`.
- **Topologie** : **11** services gRPC (et non 9) ; `front → backend` est une
  **limite externe** (backend non livré), plus jamais marquée « inférée ».
  Tracker : **0 claim, 0 limite**.
- **Compteurs** : nouveau registre [`12_audit_des_compteurs.md`](12_audit_des_compteurs.md)
  (chaque chiffre + commande). Corrections : `MonoScript` **5 302 → 5 560** ;
  `ExpansionBuilt` **2 → 4** occurrences ; `50` tables requises vs `59` assets
  explicité (9 non requis, 4 noms de champ différents du type).
- Vérification : **974** fichiers, 0 lien cassé, 0 tableau irrégulier, 0 fence.

---

## Prochaine session - checklist

**Etat** : les **34 lots** (`LOT-01`→`LOT-34`) sont terminés : 23 lots de
domaine + 11 lots d'implémentation (`09_roadmap_documentation.md` §15).
Couverture : 3 720 / 3 764 noms (99 %) ; les types restants (**44 mentions,
41 noms distincts, 12 namespaces**) sont tous tiers ou générés (§13).

1. Lire ce journal, `02_erreurs`, `03_preuves`, `04_points_ouverts`.
2. Vérifier le build/hash avant toute adresse (build `37822`).
3. Aucune fiche « partielle » ne reste : les seuls points ouverts sont des
   **contraintes externes** (`04_points_ouverts` §2) : backend retail (ordre
   front → backend) et ticket Valve réel.
4. Pour reprendre un sujet : `06_matrice_services.md` donne la fiche, la
   fiche donne les VA et les recettes.
5. Mettre à jour le journal et le point ouvert en fin de session.
