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

Le package HDRP n'est pas installe et les assets de pipeline exportes sont
invalides. Deux consequences corrigees pour le player :

1. `QualitySettings` reference des pipeline assets HDRP -> toutes les entrees
   `customRenderPipeline` ont ete passees a `{fileID: 0}` ;
2. `GraphicsSettings` contenait une `m_RenderPipelineGlobalSettingsMap` HDRP ->
   carte videe.

Sans ces corrections le player Windows plantait au demarrage.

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
