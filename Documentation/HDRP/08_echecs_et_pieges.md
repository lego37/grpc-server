# 08 — Échecs, faux diagnostics et pièges

**Rôle** : lister les chemins déjà cassés, les fausses pistes et les symptômes
trompeurs rencontrés pendant l'analyse de la partie, des scènes, des menus et
du rendu.

**Preuves** : journaux et essais cités dans
[`../ui_menus/09_echecs_et_pieges.md`](../ui_menus/09_echecs_et_pieges.md),
[`../../demarrage/04_pannes_et_pieges_FR.md`](../../demarrage/04_pannes_et_pieges_FR.md),
[`../../unity/MIGRATION_FR.md`](../../unity/MIGRATION_FR.md),
[`../../unity/3D_HDRP_FR.md`](../../unity/3D_HDRP_FR.md),
[`../../serveur/frontemu/README_FR.md`](../../serveur/frontemu/README_FR.md).

Cette fiche ne répète pas les pannes réseau/FrontEmu : elle se limite à la
**pile de partie, aux assets et au rendu**.

---

## 1. Tableau de diagnostic rapide

| Symptôme | Cause probable | Où vérifier |
|---|---|---|
| Le menu s'affiche, la partie ne démarre pas | `Simulation.dll` absente ou `GameData` invalide | `Player.log`, `ExceptionHandler`, exports PE |
| `Simulation is blocked (RGame.dll stubs)` | ancien message de reconstruction, pas un état retail | `prompt_en_cours.txt` seulement |
| Le HUD s'instancie mais reste vide | `StaticGameData` absent | `_entityConfigs`, `GameConfig` |
| La carte se charge mais les unités manquent | `MapMeta.InitialState` vide | asset `*_MetaData` |
| Les unités sont des aplats | shader factice | `//DummyShaderTextExporter` |
| Rendu noir au lancement | `RGame.dll` retail chargé avec HDRP 17.6 | `Player.log`, `TypeLoadException` |
| Rendu magenta | shader manquant ou non remappé | matériaux, `render_remap.py` |
| Un écran est vide | fond `SplashBGTemp` ou canvas mal ordonné | `PrepareScreen` |
| Les clics ne répondent plus après un dropdown | `Blocker` TMP non fermé | `CloseDropdowns` |
| Un texte est invisible | glyphe absent / police fallback dynamique | `UiLocalization.SanitizeFonts` |
| L'IA crash la partie | `aiprogram.dll` `GetAIInputAction` | `+0xE383` |
| `aiprogram.dll` introuvable | chemin `?aiprogramDllPathIdxStandAlone` | `AIProgram`, plugins |
| Un replay ne se lance pas avec `-replayfiles` | l'argument est **sensible à la casse** et exige deux tirets ; la forme correcte est `--ReplayFiles <chemin>` | [10_replays.md](10_replays.md) |

---

## 2. Simulation et démarrage

### 2.1 `RGame.dll` exporté = stubs

**Constat** : `RGame.dll` est une assembly managée .NET (PE32 + en-tête CLR),
pas un plugin natif. Ses méthodes ont des corps vides (`ret`).

**Faux diagnostic** : « la simulation est bloquée par les stubs de
`RGame.dll` ». Le message `Simulation is blocked (RGame.dll stubs)` n'existe
que dans `prompt_en_cours.txt`, pas dans le code retail.

**Réalité** : le comportement est dans `GameAssembly.dll` (IL2CPP). Pour
prouver une exécution, désassembler `GameAssembly.dll`, pas lire l'IL de
`RGame.dll`.

### 2.2 DLL natives absentes du player reconstruit

**Constat** : `E:\BattleAcesPlayer\BattleAces_Data\Managed` et `Plugins` ne
contiennent ni `RGame.dll` ni `Simulation.dll`.

**Ne pas conclure** : « le build retail ne les charge pas ». Le player
reconstruit n'est pas le player retail ; les DLL retail sont dans
`Battle Aces_Data\Plugins\x86_64`.

**Conséquence** : le chemin de résolution (`?SimulationDllPathIdxStandAlone`)
n'est pas prouvé. En reconstruction, charger explicitement depuis
`Assets/Plugins/x86_64` (éditeur) et `BattleAces_Data/Plugins/x86_64` (player).

### 2.3 `ExceptionHandler._failedSimDllLoadConfiguration`

**Prouvé** : le retail prévoit un écran dédié à l'échec de chargement de la
DLL de simulation. Si `Simulation.dll` manque, le client doit afficher une
erreur explicite, pas un menu vide.

**Piège** : une reconstruction qui ignore ce cas transforme un problème de
plugin en « menu qui ne répond pas ».

### 2.4 `aiprogram.dll` crashe au didacticiel 2

**Prouvé** : crash à `+0xE383`, dans `GetAIInputAction`. Voir
[`../../serveur/frontemu/README_FR.md`](../../serveur/frontemu/README_FR.md).

**Conséquence** : ne pas réactiver l'IA DLL sans isolation. Un crash natif ne
se rattrape pas en C# : tester dans un processus séparé ou avec un mode « IA
désactivée ».

### 2.5 Frida sur l'UI retail

**Constat** : les helpers IL2CPP classiques (`il2cpp_method_is_static`,
`il2cpp_method_get_pointer`) ne sont pas exportés par ce `GameAssembly.dll`.
Les appels `Find*` déréférencent des adresses invalides, et un hook `SetActive`
ne produit aucun événement.

**Décision** : ne plus sonder l'UI retail par Frida. Les preuves UI viennent
des assets et du désassemblage statique.

### 2.6 `MapManager.Load` sans appelant

**Constat** : aucun appelant direct dans le dump.

**Faux diagnostic** : « `MapManager.Load` est mort ».

**Réalité** : IL2CPP l'inline dans `Simulation.CreateGame`. Utiliser
`disasm_range.py` sur `CreateGame` pour voir l'inline, pas
`scan_callers_fast.py`.

---

## 3. Scènes et cartes

### 3.1 `_sceneType` sérialisé faux

**Prouvé** : `NewMenu.asset` et `PersistentManagers.asset` ont
`_sceneType: 0` (Map) alors que ce sont un menu et des managers.

**Règle** : se fier au nom, au script et à l'enum source
(`Map=0, Menu=1, Initialisation=2, PersistentManagers=3`), pas à la valeur YAML.

### 3.2 `StartingEntities` vide

**Prouvé** : la racine `StartingEntities` de `RGame1v1` est vide.

**Faux diagnostic** : « les unités de départ n'ont pas été exportées ».

**Réalité** : elles viennent de `MapMeta.InitialState.InitialUnits`. La scène
ne les contient pas.

### 3.3 Pas de `MapMeta` ou pas de collider

| Manque | Effet |
|---|---|
| `MapMeta` | `Map.Init` échoue ou `CurrentMap` reste nul |
| `MeshCollider` sur `MapFoundation` | pas de pathfinding ni de clic sol |
| textures de minimap | minimap vide, pas de crash |
| `PathfindTexture` | pathfinding dégradé |

**Piège** : une scène sans `RMapShared` se charge mais le HUD n'a pas de
volumes ni de lighting rig.

### 3.4 Les positions 2v2 ne sont pas une rotation des 1v1

**Prouvé** : `RGame2v2_MetaData` a ses propres coordonnées pour les quatre
HQ. Ne pas générer une carte 2v2 en tournant la carte 1v1.

### 3.5 GUID `AssetReference` non résolus

**Constat** : `UnitDefinition_Crab.PrefabAsset` = GUID
`a58393920d03b224b9a4ca0685632875`, alors que `Crab_Prefab.prefab` a pour GUID
`018cb33a0c21be74b96856cc7418863f`.

**Résolution (prouvée)** : `a5839392...` **est** dans le catalogue
Addressables, où il résout vers l'adresse `Crab`
(`serveur/analysis/_catalog_guid_addr.tsv`). Ce n'est pas une référence morte :
c'est une entrée Addressables **non extraite** dans le projet AssetRipper. Les
64 unités sont résolues de la même façon (63 adresses + 1 chemin) dans
[`13_unites_addressables.md`](13_unites_addressables.md).

**Règle** : un GUID qui ne résout pas dans l'export ne prouve pas qu'un asset
manque. Croiser **`_catalog_guid_addr.tsv`** et **`_catalog_guid_path.tsv`**
avant de conclure.

### 3.6 Assets de configuration en stubs 404 octets

**Prouvé** (export 2022) : `Show UI Object*.asset`, `UIPoolManager.asset`,
`Play Sound*.asset` font 404 octets et n'ont aucun champ.

**Correctif** : utiliser l'export 2026 pour ces assets. Ne pas conclure
« le champ n'existe pas » à partir d'un fichier vide.

---

## 4. Menus et UI

### 4.1 `MainMenu` n'est pas dans le flow graph

**Prouvé** : le nœud `MainMenu` du `GlobalMenuFlowGraph` a
`ShowUIObject: []`. Le menu est instancié par
`UIMenuController.UpdateVisibility(true) → _showMainMenu.Show(_pool)`.

**Conséquence** : une reconstruction qui ne branche que le flow graph
n'affichera jamais le menu principal.

### 4.2 `PlayMainScreen` n'est pas le menu principal

**Prouvé** : `PlayMainScreen.prefab` (id 15) contient `UIPlayMainScreen`
(classe vide) et un `PlayScreenVM` dont `_playButton` est nul. Il n'est
référencé par aucun `ShowUIObject`.

C'est un écran hérité/alternatif. Le menu réel est `MainMenu` (id 1).

### 4.3 Pool modal à un seul objet

`UIObjectModalPool` ne garde qu'un `_modalObject`. Une deuxième modale
remplace la première. Ce n'est pas un bug : ne pas empiler plusieurs modales.

### 4.4 `TMP_Dropdown` : `Viewport` de taille nulle

**Prouvé** : dans `OptionsMenu.prefab`, `Template/Viewport` a
`anchorMin = anchorMax = (0,0)` et `sizeDelta = (0,0)`. Le `Content` fait `-4`
de large, les items `-6`. La liste s'ouvre mais rien n'est dessiné.

**Correctif** : `FixDropdownTemplate` répare les rects avant la première
ouverture.

### 4.5 `Blocker` TMP qui avale les clics

`TMP_Dropdown.Show()` crée un voile plein écran sous le canvas racine.
Détruire l'écran sans `Hide()` laisse le voile actif.

**Correctif** : `CloseDropdowns` dans `ShowScreen` et `BackToMenu`.

### 4.6 Noms de nœuds dupliqués

`FindDeep` renvoie la première occurrence. Exemple réel :
`ShopMainScreen/SeasonEndText` existe sous `FeaturedContainer` et sous
`LootBoxContainer` ; seul le second est visible.

**Correctif** : `SetTextAll` pour les libellés dupliqués.

### 4.7 Glyphe absent = texte invisible

Un caractère absent de la police (`\u25b8`) provoque une
`NullReferenceException` dans `TMP_FontAsset.TryAddCharacterInternal` et annule
le rebuild de **tout** le texte.

**Correctif** : rester en ASCII pour les libellés neufs ; `SanitizeFonts`
retire les polices fallback dynamiques (`NotoSans*-Fallback SDF`) dont l'atlas
n'est pas chargé dans le player.

### 4.8 Catalogue de polices non inclus

Les polices de `Assets/MonoBehaviour` ne sont pas dans `Resources`. Sans
`LocalizedFonts.asset`, elles ne sont pas incluses et le texte CJK reste
invisible. `BuildApp.Prepare` appelle `FontCatalogBuilder.Build`.

### 4.9 Clics synthétiques

| Piège | Correctif |
|---|---|
| la console reprend le focus | `SetForegroundWindow` avant chaque clic |
| bord du bouton hors zone | viser le centre visuel |
| position estimée à l'œil | mesurer la bbox des pixels du fond |
| `AppClickTarget` déplacé par un layout | `LayoutElement.ignoreLayout = true` |

### 4.10 Raycast EventSystem en batchmode

La caméra rend dans une RenderTexture 1920×1080 alors que `Screen` vaut
640×480 : `WorldToScreenPoint` ne correspond pas au `GraphicRaycaster` et le
diagnostic renvoie « aucun hit ».

**Décision** : valider les clics dans le player avec une grille de coordonnées
et les logs `[MenuController]`, pas en batchmode.

### 4.11 Le cockpit n'est pas nécessaire

`CockpitScene.asset` référence un GUID absent du catalogue, de l'export et des
bundles. `MenuSceneManager.GetWorldUIRoot` retombe sur `UIMenuCanvas`.

**Ne pas chercher cette scène** : elle n'est pas chargée dans ce build.

### 4.12 La reconstruction Unity 6 n'est pas une preuve

Un écran qui s'affiche dans `ripped_2026_2_0_0_level2_u6` ne prouve pas le
comportement retail : `MenuController` est un routeur applicatif, pas une
réplique de `UIMenuController`. Toute affirmation retail doit citer un asset
ou un désassemblage.

---

## 5. HDRP et rendu

### 5.1 `HDRenderPipelineGlobalSettings.Ensure` casse

**Prouvé** : `Ensure` appelle `CoreUtils.LoadAllAssets`, qui parcourt tous les
types chargés. `RGame.UI.DoozyRuntime.Bindy.dll` lève une `TypeLoadException`
(`EnumToValueTransformer<T>`).

**Correctif** : créer l'asset via
`RenderPipelineGlobalSettingsUtils.Create(Type, path)`, puis l'enregistrer par
réflexion. Voir [06_hdrp_et_rendu.md](06_hdrp_et_rendu.md).

### 5.2 `RGame.dll` retail + HDRP 17.6 = rendu noir

`RGame.dll` est compilé contre HDRP 14 : `IPostProcessComponent` a déménagé,
`HDCameraUI` a disparu. Son chargement pendant l'init HDRP lève une
`TypeLoadException` dans `HDRenderPipeline..ctor`.

**Correctif** : DLL déplacée hors du projet. Les builds player excluaient déjà
les `RGame*.dll`.

### 5.3 `VolumeParameter` nuls

Les scripts de post-process retail (`IE.RichFX`, 40 composants) ont été
décompilés sans initialiseurs de champs. `VolumeComponent.FindParameters`
appelle `VolumeDebugData.AddVolumeParameterDebugId` **avant** de vérifier la
nullité. Un seul champ nul fait échouer le constructeur HDRP.

**Correctif** : ne pas charger ces composants dans le pipeline. Utiliser
`fix_volume_params.py` pour inspecter, pas pour restaurer tel quel.

### 5.4 Shaders factices

**729/729** shaders exportés sont des dumps AssetRipper : le corps est
**synthétisé** (souvent un simple `_MainTex.Sample`), pas l’algorithme retail.
Un dump peut donc « avoir l’air » d’un shader complet ([`../shaders_globaux/08`](../shaders_globaux/08_pieges_et_limites.md) §2).

**Faux diagnostics** :

- « le pipeline est mal configuré » → non, le shader n'a pas de corps ;
- « le matériau est cassé » → souvent, il pointe vers une copie `HDRP_Lit_N`
  exportée ;
- « repasser en niveau 3 va corriger » → non, le niveau 3 concerne les
  scripts, pas les shaders.

### 5.5 Plusieurs ciels dans un même volume

`1v1 Volume` contient `HDRISky`, `PhysicallyBasedSky` et `ProceduralSky`.
HDRP n'en rend qu'un, mais le résultat dépend de l'ordre et du mode.

**Règle** : un seul type de ciel par volume de carte.

### 5.6 Le HUD n'est pas dans la scène de carte

`UIInGameContent` est un prefab séparé, instancié après `MapManager.InitMap`.
Une scène de carte sans HUD est normale : le HUD vient du signal
`UIObjectRequestSignal`.

---

## 6. Outils et données

| Piège | Conséquence | Correctif |
|---|---|---|
| UnityPy sur un bundle de 1,1 Go | `access violation` | filtrer par container/type, exporter par lots |
| dump UTF-16LE lu en UTF-8 | caractères nuls, faux négatifs | `[Text.Encoding]::Unicode` |
| adresse RVA vs VA | désassemblage vide | VA = RVA + `0x180000000` |
| scanner seulement `.text` | « aucun appelant » | scanner aussi `il2cpp` |
| `il2cpp.json` minifié | `find_group.py` ne trouve rien | garder prettifié |
| chemin codé en dur dans `scan_callers_fast.py` | mauvais binaire | utiliser `paths.py` |
| export PE sans `parse_data_directories` | table d'exports vide | parser `IMAGE_DIRECTORY_ENTRY_EXPORT` |
| sept exports à la même adresse | faux « sept fonctions » | c'est un stub commun |

---

## 7. Build Unity 6

| Erreur | Effet | Règle |
|---|---|---|
| réinstaller les DLL UGUI/TMP dans `Assets/Plugins` | UI noire (stubs) | ne pas le faire |
| activer les `RGame*.dll` dans le player | crash `Resources.Load` | les exclure |
| restaurer les pipeline assets HDRP dans `ProjectSettings` | crash au démarrage | laisser `SetupHdrp` les créer |
| relancer la migration 2022.3 | licence 198, IL Level3 invalide | ne pas le faire |
| convertir un prefab qui s'importe déjà | régression visuelle | vérifier la sonde d'abord |

---

## 8. Faux diagnostics bénins

| Message | Statut |
|---|---|
| `The referenced script (Unknown) ... missing` | bénin (scripts retail stubs) |
| `MissingReferenceException` TMP sur `m_AtlasTextures` après `MENUPROBE ok` | bénin, code de sortie 0 |
| `CS0649` sur les classes de désérialisation JSON | bénin |
| `FinalizeLoginResponse delayed` | bénin |
| `simulation is blocked` | **n'existe pas** hors `prompt_en_cours.txt` |

---

## 9. Règles pour la suite

1. Une affirmation retail doit citer un asset, un dump ou un désassemblage.
2. Un GUID non résolu ne prouve pas un asset manquant.
3. Un écran Unity 6 qui marche ne prouve pas le retail.
4. Ne pas sonder l'UI retail par Frida.
5. Ne pas réactiver l'IA DLL sans isolation.
6. Ne pas confondre « shader factice » et « pipeline cassé ».
7. Ne pas supprimer un outil : l'archiver.
8. Toujours vérifier l'encodage des dumps avant de conclure.

Suite : [09_etat_et_limites.md](09_etat_et_limites.md).
