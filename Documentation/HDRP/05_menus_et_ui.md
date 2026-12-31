# 05 — Menus et HUD

**Rôle** : relier l'architecture retail des menus (déjà prouvée dans
[`../ui_menus`](../ui_menus/README.md)) à la reconstruction Unity 6, décrire le
HUD in-game et donner des recettes pour ajouter un écran ou un élément de HUD.

**Preuves** : `Assets/App/Runtime/MenuController.cs`,
`Assets/App/Resources/ScreenCatalog.asset`,
`Assets/App/Runtime/UiLocalization.cs`, `Assets/App/Editor/MenuProbe.cs`
(projet Unity 6) ; `UIInGameContent.prefab` (3 463 GameObjects),
`RGameManagers.unity`, `RGameMenuScene.unity` (export retail) ; fiches
`ui_menus` 01–15.

---

## 1. Ne pas confondre les deux couches

| Couche | Où | Rôle | Documentation |
|---|---|---|---|
| Menus retail | `ui_menus/` | `UIMenuController`, `ShowUIObject.Show`, `UIPrefabTable`, canvas par `CanvasType`, ViewModels/Bindy, flow Doozy | [`../ui_menus/README.md`](../ui_menus/README.md) |
| Reconstruction Unity 6 | `Assets/App/Runtime/MenuController.cs` | caméra + canvas + EventSystem par code, prefabs retail instanciés depuis `ScreenCatalog` | cette fiche |

La règle : **toute question sur le comportement retail** (qui instancie quoi,
quel canvas, quel ViewModel, quel signal) se traite dans `ui_menus`. Cette
fiche documente ce que le projet Unity 6 fait réellement et comment l'étendre.

---

## 2. Menus retail — rappel minimal

Chaîne prouvée (détail dans [`../ui_menus/02_boot.md`](../ui_menus/02_boot.md)) :

```
RGameInit
  -> PersistentManagersSO (GameSceneSO)
  -> RGameManagers (scène additive)
  -> RGameSingleton -> RGameMainMenuState
  -> UIMenuController.Initialize
  -> MainMenu (prefab UI)
```

Points structurants à retenir pour la reconstruction :

- un écran retail est un **prefab** avec un `UIObject`/`UIView` et un
  ViewModel ; il n'est pas construit par du code de scène ;
- les canvas sont **rangés par `CanvasType`** (menu, popup, overlay, HUD) et
  empilés par sorting order ;
- les transitions passent par des **signaux** (`UIObjectRequestSignal`) et par
  le flow Doozy, pas par `SceneManager.LoadScene` ;
- les données affichées viennent de `StaticGameData` et des services de menu
  (`IMenuDependenciesProvider`), pas de `FindObjectOfType`.

Conséquence : dans Unity 6, on peut remplacer le *routeur* (Doozy,
`UIMenuController`) par `MenuController`, mais on garde les **prefabs** et
leurs composants de présentation.

---

## 3. Reconstruction Unity 6 : `MenuController`

### 3.1 Bootstrap

`MenuController` est un `MonoBehaviour` unique, sans dépendance de scène :

```csharp
[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
private static void AutoBootstrap()
{
    if (FindFirstObjectByType<MenuController>() != null) return;
    var host = new GameObject("BattleAcesApp");
    DontDestroyOnLoad(host);
    host.AddComponent<MenuController>();
}
```

La scène `BattleAcesMenu.unity` ne contient donc qu'un GameObject racine
`BattleAcesApp` avec `App.MenuController`. Caméra, canvas, EventSystem et fond
sont créés par `Initialize()`.

### 3.2 `Initialize()` — ordre réel

```
1. Resources.Load<ScreenCatalog>("ScreenCatalog")     // obligatoire
2. Resources.Load<UnitIconCatalog>("UnitIconCatalog") // optionnel (warning)
3. BA_START_LOCALE -> UiLocalization.Locale
4. BuildEnvironment()
5. BuildMenu()
6. BA_START_SCREEN (+ BA_START_MODE) -> ShowScreen()
```

Variables d'environnement utiles pour les tests automatisés :

| Variable | Effet |
|---|---|
| `BA_START_LOCALE` | force la langue au démarrage (`fr`, `en`, …) |
| `BA_START_SCREEN` | ouvre directement un écran du `ScreenCatalog` |
| `BA_START_MODE` | passe le libellé de mode (`1v1`, `2v2`) à `ShowScreen` |

`Start()` force aussi la résolution `1600x900` fenêtrée hors éditeur.

### 3.3 `BuildEnvironment()` — caméra et canvas

| Élément | Valeur prouvée |
|---|---|
| Caméra | orthographique, `orthographicSize = 540` |
| Fond caméra | `new Color(0.016, 0.035, 0.065, 1)` (bleu nuit) |
| `HDAdditionalCameraData` | ajouté par réflexion, `clearColorMode = Color` |
| Canvas menu | `sortingOrder = 0`, `CanvasScaler` `ScaleWithScreenSize` `1920x1080`, match `0.5` |
| Canvas écran | `sortingOrder = 100`, même scaler |
| EventSystem | créé avec `InputSystemUIInputModule` si l'Input System est présent |

Le choix d'une caméra orthographique de taille 540 explique pourquoi les
prefabs retail (pensés pour un canvas world-space/écran 1080p) restent
lisibles sans rescale manuel.

**Piège HDRP** : la caméra doit recevoir `HDAdditionalCameraData`, sinon HDRP
ignore son `backgroundColor` et applique le ciel du volume global. Le projet le
fait par réflexion pour ne pas dépendre de la compile HDRP dans les assemblies
d'éditeur.

### 3.4 `BuildMenu()`

1. instancie le prefab `MainMenu` du `ScreenCatalog` dans le canvas menu ;
2. applique `UiLocalization.Patch` ;
3. recâble les boutons connus (Play, Options, Collection, Shop, Battlepass,
   Friends, Replay, Quit) vers `ShowScreen(id, mode)` ;
4. ajoute un bouton Replay vers l'overlay `ReplayUI` si le catalogue le
   permet ; ce n'est pas un navigateur de replays (voir
   [10_replays.md](10_replays.md)).

Le menu retail reste la **coquille** ; les écrans sont des prefabs séparés
instanciés par-dessus.

### 3.5 `ShowScreen(id, mode)`

```
ShowScreen
 1. détruit l'écran courant (CloseDropdowns avant Destroy)
 2. cherche l'entrée `id` dans ScreenCatalog
 3. instancie le prefab dans le canvas écran (sortingOrder 100)
 4. PrepareScreen(screen)
 5. SetScreenTitle(screen, id) + SetModeTitle(screen, mode)
 6. masque le menu, affiche le bouton RETOUR applicatif
 7. log `[MenuController] ecran=<id>`
```

`PrepareScreen` est la partie la plus utile à connaître : elle répare les
prefabs exportés.

| Traitement | Raison prouvée |
|---|---|
| teinte des `Image` nommées `2DBackground`/`Background` en bleu nuit | le fond gris/blanc de l'export remplace la scène 3D du hangar |
| `HideDecor`, `NormalizeMaterials`, `RestyleHighlights` | matériaux et shaders factices de l'export |
| `StyleDropdowns`, `StyleScrollbars` | TMP/UGUI recréés avec les couleurs du projet |
| masque `BackgroundContainer/2DBackground` si sprite `SplashBGTemp` | sprite blanc plein écran |
| désactive `ErrorTag` | plaque d'erreur 56×40 toujours active, rendue blanche |
| `LocationText` → clé `@PlayMain/1v1Location` | texte de lieu du menu |
| `Fix*Screen` par nom | corrections spécifiques à chaque écran |
| `BackButton` | recâblé vers `BackToMenu` |

`Fix*Screen` existe pour : `OptionsMenu`, `EditDeckScreen`,
`SelectCosmeticScreen`, `FriendsListMainScreen`, `ShopMainScreen`,
`BattlepassMainScreen`, `UncappedTVMainScreen`, `LeaderboardScreen`,
`CollectionScreen`, `PlayerProfileScreen`, `PlayMainScreen`.

**Piège TMP** : `TMP_Dropdown` crée un `Blocker` plein écran sous le canvas
racine. Détruire un écran sans `Hide()` laisse ce voile actif et tous les clics
suivants sont avalés. `CloseDropdowns` existe uniquement pour ça.

### 3.6 `BackToMenu()` et le cas replay

- détruit l'écran courant, réaffiche le menu et masque le bouton RETOUR ;
- **aucun navigateur de replays** n'a été trouvé dans le client : il n'existe
  pas de `ReplayBrowser`, et `Replay.LoadReplayFromFile` n'a aucun appelant
  direct ;
- `ReplayUI` est un **overlay in-game** (lecteur, scrubber, vitesses), pas un
  sélecteur de fichiers. Le retour depuis cet overlay ne rouvre donc aucun
  écran de liste.

Voir [10_replays.md](10_replays.md) pour le système de replay retail.

### 3.7 `Update()`

`F8` est le raccourci de diagnostic (bascule d'affichage / sonde). Il ne fait
pas partie du comportement retail.

---

## 4. `ScreenCatalog` — les 13 écrans

`Assets/App/Resources/ScreenCatalog.asset` est un `ScriptableObject` avec une
liste `(id, prefab)`. Tous les prefabs référencés ont `fileID
1709254077376921` (racine de prefab UI).

| id | Prefab retail | Écran |
|---|---|---|
| `MainMenu` | `MainMenu.prefab` | coquille du menu principal |
| `PlayMainScreen` | `PlayMainScreen.prefab` | choix 1v1 / 2v2 |
| `OptionsMenu` | `OptionsMenu.prefab` | options |
| `EditDeckScreen` | `EditDeckScreen.prefab` | édition de deck |
| `SelectCosmeticScreen` | `SelectCosmeticScreen.prefab` | cosmétiques |
| `FriendsListMainScreen` | `FriendsListMainScreen.prefab` | amis |
| `ShopMainScreen` | `ShopMainScreen.prefab` | boutique |
| `BattlepassMainScreen` | `BattlepassMainScreen.prefab` | battlepass |
| `UncappedTVMainScreen` | `UncappedTVMainScreen.prefab` | Uncapped TV |
| `LeaderboardScreen` | `LeaderboardScreen.prefab` | classements |
| `CollectionScreen` | `CollectionScreen.prefab` | collection |
| `ReplayUI` | `ReplayUI.prefab` | lecteur de replay |
| `PlayerProfileScreen` | `PlayerProfileScreen.prefab` | profil joueur |

Le `ScreenCatalog` ne contient **pas** les écrans de didacticiel, de
matchmaking ni les popups secondaires. Ceux-ci sont documentés dans
[`../ui_menus/14_ecrans_deck_shop_battlepass.md`](../ui_menus/14_ecrans_deck_shop_battlepass.md)
et [`../ui_menus/15_dialogues_secondaires.md`](../ui_menus/15_dialogues_secondaires.md).

---

## 5. `UiLocalization`

`UiLocalization` est le pont entre les `LocalizedString` retail et les textes
du projet Unity 6.

| Fonction | Rôle |
|---|---|
| `Locale` | code courant (`fr`, `en`, …), surchargé par `BA_START_LOCALE` |
| `Patch(root, code)` | mémorise le texte d'origine de chaque `TMP_Text` puis applique la table |
| `SetKey(text, key)` | affecte une clé `@Dossier/Clé` |
| `SetSource(text, value)` | affecte un texte littéral |
| `SanitizeFont(font)` | remplace les glyphes manquants |
| `ConfigureFonts()` | configure les polices de secours CJK/russe |

**Important** : `Patch` mémorise l'original, donc il est **rejouable** pour
changer de langue sans reconstruire l'écran. C'est ce que fait
`MenuController.ChangeLocale`.

Les clés utilisées dans `MenuController` : `@OptionsMenu/Options`,
`@EditDeck/Loadout`, `@Cosmetics/Cosmetics`, `@FriendsList/FriendsList`,
`@Shop/Shop`, `@Battlepass/Battlepass`, `@PlayMain/Leaderboards`,
`@Shop/Collection`, `@PlayMain/1v1Location`, `@App/BackButton`.

---

## 6. HUD in-game : `UIInGameContent`

### 6.1 Nature du prefab

`UIInGameContent.prefab` est le HUD complet : **3 463 GameObjects**,
3 379 `RectTransform`, 6202 `MonoBehaviour`, 2 894 `CanvasRenderer`,
598 `Mask`, 197 `Canvas`. Ce n'est pas un canvas unique : c'est une hiérarchie
de canvas imbriqués.

Il est chargé par `MapManager.InitMap` via `UIObjectRequestSignal<object>`,
après le chargement de la carte et avant `RGameInGameState`.

### 6.2 Racines (14 blocs)

```
UIInGameContent
├─ Watermarks                 (7 enfants : colorbar_right, GameObject, id2..id6)
├─ BottomFlair_Left
├─ Compass                    (Top, Bottom, Left, Right, WarningIcon)
├─ GameCompletePopup          (Continue Button)
├─ CommandPanel
│   └─ TimelineControlledCommandPanel  (9 enfants)
├─ Minimap
│   ├─ BottomFlair_Right
│   ├─ BottomFlair_Right_vertical
│   └─ MinimapRenderer        (8 enfants)
├─ BalanceOfPower
│   ├─ UIStandardGameplayElements  (5)
│   ├─ UISharedElements            (2)
│   └─ UIBalanceOfPowerElements    (9)
├─ RightExpandableMenus
│   ├─ HideSelectorClickLayer
│   ├─ OptionsConcedeContent
│   ├─ CosmeticsContent
│   └─ PingContent
├─ Observers                  (Icon, NumObservers)
├─ InGameEmoteDisplay         (Team1, Team2)
├─ ReplaySpectatorContainer
├─ IntelligenceBarContainer
├─ CountdownTimer             (12 enfants : TimerText, portraits)
└─ IntroDirector
```

### 6.3 Rôle de chaque bloc

| Bloc | Fonction | Données |
|---|---|---|
| `Watermarks` | barres décoratives de coin | cosmétique |
| `BottomFlair_Left` | cadre bas-gauche | cosmétique |
| `Compass` | boussole et avertissement hors-carte | caméra |
| `GameCompletePopup` | fin de partie, bouton continuer | état de partie |
| `CommandPanel` | panneau d'ordres contextuel, piloté par timeline | sélection |
| `Minimap` | mini-carte + renderer | `MapMeta.Minimap*` |
| `BalanceOfPower` | équilibre des forces, éléments partagés | `StaticGameData` |
| `RightExpandableMenus` | options/concede, cosmétiques, ping | input |
| `Observers` | nombre de spectateurs | réseau |
| `InGameEmoteDisplay` | emotes par équipe | réseau |
| `ReplaySpectatorContainer` | contrôles de replay | replay |
| `IntelligenceBarContainer` | barres d'intelligence par joueur | `PlayerIntelligenceBar` |
| `CountdownTimer` | compte à rebours + portraits | `GlobalConfigDefinition` |
| `IntroDirector` | directeur de l'intro de partie | timeline |

`CountdownTimer` est un prefab séparé (`CountdownTimer.prefab`), de même que
`CommandPanel.prefab`, `Minimap*`, `PlayerIntelligenceBar.prefab`,
`GameCompletePopup.prefab`. `UIInGameContent` les assemble.

### 6.4 Canvas et ordre

- `Canvas` imbriqués : 197. Chaque sous-panneau peut avoir son propre canvas
  pour éviter un rebuild global.
- `UIInGameContent` est instancié **après** la carte : il est donc au-dessus
  du rendu 3D.
- Le HUD retail n'utilise pas un unique `sortingOrder` : l'ordre relatif est
  porté par la hiérarchie des canvas.

### 6.5 Ce que le HUD attend du jeu

| Source | Consommateur |
|---|---|
| `MapMeta` (minimap, dimensions, FOW) | `Minimap/MinimapRenderer` |
| `StaticGameData` (armées, entités) | `BalanceOfPower`, `IntelligenceBar` |
| `GlobalConfigDefinition` (durée, countdown) | `CountdownTimer` |
| sélection locale | `CommandPanel` |
| `Simulation` frames | `MinimapRenderer`, barres |
| `SignalRouter` | `GameCompletePopup`, emotes, observers |

Sans `StaticGameData`, le HUD s'instancie mais reste vide : ce n'est pas une
preuve de prefab cassé.

---

## 7. `RGameManagers` — les managers qui portent l'UI

`RGameManagers.unity` (30 GameObjects, 3 racines) contient la racine `RGame`
avec une vingtaine de scripts. Ceux qui concernent l'UI et les menus :

| Script (fileID) | Rôle |
|---|---|
| `525167181` | audio UI (`_uiAudioTemplate`, `MasterMixer`) |
| `-39874062` | input joueur (`_playerActionMap`, signaux, control groups 1–4) |
| `-1207112632` | contrôleur de caméra (`_cameraController`, double-clic, drag select) |
| `MapManager` | chargement de carte, `CurrentMap` |
| `FOW` | brouillard de guerre |
| `Console` | console de debug |
| `PlaylistManager` | playlists audio |
| `DeployPreview` | aperçu de placement |
| `GlobalSettings` | réglages globaux |

Deux caméras HDRP :

| Caméra | Composants |
|---|---|
| `UI Camera` | `HDAdditionalCameraData` + custom pass `Highlight` |
| `Player/Main Camera` | `HDAdditionalCameraData` + custom passes |

Le HUD est rendu par la `UI Camera`, la carte par la caméra joueur.

---

## 8. `RGameMenuScene` — le hangar 3D

`RGameMenuScene.unity` : 82 GameObjects, **une seule racine** `Hangar Scene`.
C'est la scène 3D derrière les menus retail (vaisseau, éclairage, caméra). Le
projet Unity 6 ne la charge pas : `MenuController` la remplace par un fond
bleu nuit uni.

**Conséquence** : si un écran retail paraît « plat » ou mal composé dans Unity
6, c'est souvent parce qu'il comptait sur le hangar 3D visible à travers un
fond translucide. `PrepareScreen` compense en teintant les fonds, mais ne
reproduit pas le hangar.

---

## 9. Recette : nouvel écran de menu

### Étape 1 — Prefab

1. Partir d'un écran existant du même type (`OptionsMenu` pour un écran de
   réglages, `ShopMainScreen` pour une grille d'items).
2. Dupliquer le prefab dans `Assets/RGame/.../UI/...` (garder la racine
   `fileID 1709254077376921`).
3. Remplacer les textes placeholder `[PH] ...` par des `LocalizedLabel` ou des
   `TMP_Text` que `UiLocalization.Patch` saura traiter.
4. Laisser un `BackButton` nommé exactement `BackButton` : `PrepareScreen` le
   recâble automatiquement.

### Étape 2 — Catalogue

1. Ouvrir `Assets/App/Resources/ScreenCatalog.asset`.
2. Ajouter une entrée `id` + référence de prefab.
3. L'`id` doit être unique et stable : il sert de log et de clé de test.

### Étape 3 — Entrée depuis le menu

Dans `MenuController.BuildMenu` (ou un `Fix*Screen`), recâbler le bouton
d'entrée :

```csharp
HookTransform(buttonTransform, () => ShowScreen("MonEcran", null));
```

Pour un écran avec titre, ajouter une entrée dans `ScreenTitles` :

```csharp
{ "MonEcran", "@MonDossier/Titre" }
```

### Étape 4 — Spécificités

Si l'écran a besoin de retouches (fond, listes, dropdowns), ajouter une
méthode `FixMonEcran(GameObject)` et l'appeler dans la chaîne `if/else` de
`PrepareScreen`.

### Étape 5 — Validation

| Point | Comment |
|---|---|
| Instanciation | log `[MenuController] ecran=MonEcran` |
| Titre | `SetScreenTitle` remplace `[PH] TITLE` |
| Retour | bouton `BackButton` ramène au menu |
| Dropdowns | ouvrir/fermer puis revenir : aucun voile bloquant |
| Localisation | `ChangeLocale("en")` puis retour : textes patchés |
| Sonde éditeur | `MenuProbe` ou `BA_START_SCREEN=MonEcran` |

---

## 10. Recette : élément de HUD

### Étape 1 — Choisir le bloc parent

| Besoin | Parent |
|---|---|
| information globale (timer, score) | racine `UIInGameContent` |
| info contextuelle de sélection | `CommandPanel` |
| info carte | `Minimap` |
| menu latéral | `RightExpandableMenus` |
| feedback réseau | `Observers` / `InGameEmoteDisplay` |

### Étape 2 — Prefab

1. Créer un prefab avec un `RectTransform` ancré (pas de position absolue).
2. Ajouter un `Canvas` seulement si l'élément doit être isolé des rebuilds.
3. Éviter les `Mask` inutiles : le HUD en compte déjà 598.

### Étape 3 — Données

Un élément de HUD ne doit pas appeler `FindObjectOfType`. Il reçoit ses données
par le même chemin que le retail :

- `StaticGameData` pour les entités et armées ;
- `MapMeta`/`Map` pour la carte ;
- `SignalRouter` pour les événements de partie ;
- frames de `Simulation` pour le temps réel.

### Étape 4 — Intégration

1. Ajouter l'instance dans `UIInGameContent.prefab` au bon parent.
2. Si l'élément est dynamique (une instance par joueur), le faire instancier
   par le contrôleur du bloc, pas par le prefab racine.
3. Vérifier l'ordre : un canvas enfant sans `overrideSorting` hérite de l'ordre
   du parent.

### Étape 5 — Validation

| Point | Comment |
|---|---|
| Ancrage | redimensionner la fenêtre : l'élément reste au bord |
| Données | lancer une partie : valeur non nulle |
| Replay | `ReplaySpectatorContainer` actif, élément masqué ou adapté |
| Fin de partie | `GameCompletePopup` passe au-dessus |
| Performance | pas de rebuild de tout le HUD à chaque frame |

---

## 11. Limites

- Les prefabs retail sont exportés **sans leurs scripts d'origine** : les
  composants `MonoBehaviour` pointent vers des assemblies stubs. La
  reconstruction doit recréer le comportement, pas l'hériter.
- `ScreenCatalog` ne couvre que 13 écrans ; les popups et le didacticiel sont
  hors catalogue.
- `MenuController` est un routeur applicatif, pas une réplique de
  `UIMenuController` : pas de navigation stack, pas de flow Doozy, pas de
  signaux retail.
- Le hangar 3D n'est pas rendu.
- Les shaders UI de l'export sont en partie factices ; les couleurs sont
  souvent réappliquées par code.

Voir [08_echecs_et_pieges.md](08_echecs_et_pieges.md) pour la liste des
symptômes visuels déjà rencontrés.

Suite : [06_hdrp_et_rendu.md](06_hdrp_et_rendu.md).
