# Echecs et faux departs - client Unity

Journal des erreurs rencontrees pendant la restauration Unity 6. Chaque entree
donne la cause retenue et le fichier corrige ; les captures et logs restent sur
`E:` et ne sont pas versionnes.

## Build et editeur

- **Build #23** : `Succeeded (2 erreurs, 7 635 600 066 octets)`. Les deux
  erreurs sont des shaders exportes factices, pas des erreurs C# ; le player
  demarre et tous les ecrans testes fonctionnent.
- **Crash Unity a la sortie** apres un build pourtant reussi : la pile se
  termine par `Application::Exit` / `EditorApplication_CUSTOM_Exit`. Non
  bloquant, mais il ne faut pas interpreter ce code de sortie comme un echec
  du build ; verifier la ligne `Build succeeded` et la taille du player.
- **710 shaders sur 728 sont des factices AssetRipper** : les materiaux
  additifs rendent souvent un quad blanc. Correctif : retirer le materiau au
  runtime (`NormalizeMaterials`) et retailler les alphas. Voir
  `ASSETRIPPER_SHADERS_FR.md`.
- **`RGame.UI.DoozyRuntime.Bindy.dll`** leve une `TypeLoadException` pendant
  `CoreUtils.LoadAllAssets`. Le plugin est exclu du player ; les animations
  Doozy ne tournent pas et les `CanvasGroup` sont forces par
  `MenuController.ForceVisible`.
- **`DebugUICanvas.prefab`** conserve 33 references `DebugUIHandler*`
  introuvables. Le canvas n'est pas instancie par l'application.
- **`HDCameraUI`** de `RGameManagers.unity` n'a pas d'equivalent runtime ; le
  HUD retail n'est pas reconstruit.

## UI retail

- **Fond du menu noir** : `MenuController.BuildMenu` desactivait
  `BackgroundContainer`, et les materiaux additifs exportes rendaient la
  grille quasi invisible. Le decor retail est reactive et retaille apres
  `NormalizeMaterials` (voir `UI_REELLE_FR.md`, « Fond du menu »).
- **Fausse piste atlas pour le fond sombre** : le probleme ne venait pas des
  decoupes d'atlas `MenuSpriteAtlas` mais de `NormalizeMaterials`, qui
  remontait les Images additives a alpha 0.9. Premiere correction trop
  sombre apres tonemap HDRP ; les valeurs finales sont
  `AppMenuWash (0.055, 0.10, 0.15)`, `Grid 0.18`, `Grid_Crosses 0.26`,
  `Glow 0.55`, `BottomFlair 0.90` teinte `(0.22, 0.52, 1)`.
- **Faux positifs ClickDebug** : l'ancien diagnostic cherchait le premier
  `Selectable` de la liste de raycast, donc un panneau modal au-dessus d'un
  bouton etait annonce `HIT`. `ClickDebug.Report` ne considere plus que
  l'objet reellement au-dessus, verifie `isActiveAndEnabled` /
  `IsInteractable`, et signale le bouton bloque sous le panneau (`BLOQUE`).
  Verifie sur le player build #24 : `HIT` (OPTIONS), `INACTIF` (VOIR AVEC
  D'AUTRES), `MISS` (fond vide), `MISS (UI non interactif au-dessus)` avec
  `bouton derriere=StatsButton` (menu Options ouvert) et `BLOQUE` (voile de la
  modale Stats). Voir `UI_REELLE_FR.md`, « Diagnostic de clic ».
- **Croix de clic decalee** : les captures plein cadre incluaient la barre de
  titre. `BattleAces_shot.ps1` capture la zone cliente et
  `BattleAces_click.ps1 -space client` convertit depuis cette origine
  (origine client a 1600 x 900 : `(1128,77)`).
- **Curseur arc-en-ciel dans les captures** : ce n'est pas un artefact de
  l'UI. `BattleAces_shot.ps1` dessine le curseur OS a sa position reelle ;
  l'icone « sablier » arc-en-ciel vient du curseur Windows, pas du jeu.
- **Cartes de mode toutes en `1v1`** : les cartes partageaient le placeholder
  `[PH] 1v1`. `LabelModeCards` / `SetCardLabel` ecrivent des libelles bruts
  (`1v1`, `2v2`, `1vAI`) que le re-patch de langue ne remplace plus.
- **Liste deroulante invisible** : `Template/Viewport` exporte en taille
  nulle. `FixDropdownTemplate` repare la geometrie a l'execution.
- **Boutons sans cadre (sauf OPTIONS / QUITTER)** : les cadres des boutons du
  menu viennent de lignes colorees par un materiau additif factice
  (`UI_AddColor_MenuButtonsBorder`). `NormalizeMaterials` les passait au bleu
  nuit `(0.04, 0.09, 0.145, 0.35)` : invisibles. `OPTIONS`/`QUITTER` avaient
  survecu parce que leur fond est un sprite (`UI-commonButton_Base`) sans
  materiau additif. Corrige par `StyleRetailFrames` (cadre `(0,0.60,1,0.24)`,
  separateurs `0.12`, accents de cartes `(0.70,0.85,1,0.30)`). Premiere
  tentative a alpha 0.66 : cadre deux fois trop lumineux, le rendu HDRP
  melange en espace lineaire. Voir `UI_REELLE_FR.md`.
- **Fond des entrees BATTLEPASS / SAISON 1 clair** : ces deux boutons portent
  leurs `Borders` en enfants directs (pas de groupe `Borders`) et leur fond
  s'appelle `Hover`. `StyleRetailFrames` ne traitait le fond que dans la
  branche `Borders` : les deux entrees gardaient le glow blanc
  `UI-mainMenuButton_Highlight` a alpha 1. Corrige en traitant aussi les
  cadres poses directement sur le bouton.
- **Boutons applicatifs sans habillage** : `REPLAY`, `RETOUR` et la barre
  d'action du navigateur de replays etaient des aplats bleu nuit. Habilles
  avec les sprites retail par `AppButtonSkin` (standard + orange
  `secondary`).
- **Badge de gain des cartes de mode** : `RatingRankContainer` et
  `LeagueRankContainer` sont inactifs dans l'export, et le sprite
  `UI-Icon-League-Iron` de l'atlas a une `textureRect` de `0x0`. Le PNG brut
  `Assets/UI-Icon-League-Iron.png` est donc copie dans
  `Assets/App/Resources/` et importe en Sprite par
  `BuildApp.ImportRetailBadgeIcon` ; le badge affiche banniere + insigne +
  `1500`. Sans cet import, l'insigne manque (le reste du badge s'affiche).
- **Banniere de badge translucide** : `RankBanner` a un alpha d'environ 0.8,
  l'art de la carte restait visible au travers. Deuxieme passe du meme sprite
  dans un enfant `AppRankBannerFill` place en premier sibling (sinon il
  recouvre l'insigne).

## Replays

- **Alignement carte (corrige le 2026-11-06)** : le rendu inversait le mauvais
  axe. Le bon repere est un **miroir de X** (`u = 1 - nx`, `v = nz`), pas
  l'identite ni une rotation de 180 degres. Preuves dans `REPLAY_FR.md`, section
  « Rendu » : trous du sprite retail `RGame1v1_Minimap_BG.png` (IoU 0,978 sous
  ce miroir contre 0,486 pour les deux autres), capture retail
  `ba_replay_01.png` (base du joueur en bas a gauche, ennemi en haut a droite)
  et praticabilite des 10 unites initiales de `RGame1v1_MetaData.asset`.
- **Piege : les fichiers `BattleAces_mask_*.png` (31/10) ne sont pas une
  reference d'orientation.** Dans ces quatre images la carte est dessinee avec
  Y inverse et seuls les marqueurs varient selon l'hypothese testee. Comme la
  carte est point-symetrique (art : IoU 0,989 avec sa rotation 180), la forme
  n'y distingue pas deux reperes opposes de 180 degres : seul le placement des
  marqueurs change. Le fichier `BattleAces_mask_row0top_flipx.png` porte bien
  le bon placement (`u = 1 - nx`), mais sa carte ne correspond pas au sprite
  retail. Ne pas s'en servir pour trancher l'axe.
- **Perspective par alliance** : `MapMeta._flippedPerspectiveAlliances` vaut
  `[1]` sur `RGame1v1` ; la camera et l'UI sont retournees a 180 degres pour
  l'alliance 1, sinon les deux joueurs ne verraient pas leur base du meme cote.
  `ReplayUtil.FlippedPerspective` applique la meme rotation quand
  `localTeam == 1`.
- **`list index out of range`** a l'export de
  `lego37-vs-Robot d'entrainement-build-37822_2026.10.24-04.58.14.rep` :
  evenement de replay non couvert par `export_replay.py`. Le fichier n'entre
  pas dans le manifeste ; le navigateur ne le liste pas.
- **Replays 2v2 vides** : beaucoup ne contiennent ni `create_entity` ni
  `execute_command`. L'apercu et les statistiques restent statiques ; les
  valeurs unavailable sont affichees `-`.
- **Practice Bot immobile** : ses ordres sont presque uniquement
  `train` / `build` / `rally`, sans deplacement d'armee. Le replay montre
  surtout les mouvements du joueur local.
- **Pas d'identifiants d'entite fiables** : l'ordre des `createEntity` ne
  permet pas de rattacher chaque commande a une unite precise. La lecture
  applique les commandes par type et par equipe ; c'est une reconstruction
  visuelle, pas la simulation retail.
- **`RGame.dll`** ne contient que des stubs (`Replay.LoadFromStream` fait un
  `ret`) : sante, morts, projectiles et fog of war ne sont pas rejoues.

## Localisation et polices

- **Glyphe `温` absent en `zh-CN`** : `NotoSansSC_zhCN-Medium SDF` est un
  sous-ensemble statique retail. `UiLocalization.LocaleFont` ajoute un secours
  dynamique complet construit depuis `NotoSansSC-Bold.otf`, en tete de
  chaine. Le sous-titre `重温你录制的对局` s'affiche correctement.
- **Secours dynamiques exportes inutilisables** : certains
  `-Fallback SDF` ont un atlas absent du player et levaient
  `MissingReferenceException` sur `m_AtlasTextures`, ce qui vidait tout le
  texte. `SanitizeFont` retire uniquement ces secours casses.
- **Avertissement d'ellipse** : `Tomorrow-Bold SDF` ne contient pas le glyphe
  d'ellipse. TMP passe en mode `Truncate` et journalise un avertissement par
  locale ; il est benin et n'empeche pas l'affichage.

## Outils et captures

- **Fenetre non focalisee** : les clics synthetiques echouent sans
  `SetForegroundWindow`. `BattleAces_click.ps1` le fait avant chaque clic.
- **Correspondance clic/curseur variable au premier clic** : sur ce poste, le
  premier clic apres le lancement peut atterrir decale (observe `(-75,+26)`
  puis `(0,+1)` sur le clic suivant). Ne jamais conclure qu'un bouton ne
  repond pas sans lire le journal `[ClickDebug] clic ecran=(...) ... -> HIT|
  MISS|INACTIF|BLOQUE ... ecart=(dx,dy)`. Exemple : `VOIR EN SOLO` reste un
  `HIT` avec `ecart=(74,22)` car le bouton fait 250 px de large ; un clic
  « manque » surtout quand `dessus=` designe le panneau parent
  (`ActionBar`) au lieu du bouton (`ActionBar/SoloButton`).
- **Double ecran** : les coordonnees ecran absolues dependent du moniteur.
  Utiliser `-space client` (origine haut-gauche de la zone cliente) pour des
  tests reproductibles.
- **Screenshot et curseur** : les captures peuvent etre faites sans focus
  (`-noFocus`) ; le curseur est dessine a sa position reelle, ce qui aide a
  verifier le decalage de la croix ClickDebug.
