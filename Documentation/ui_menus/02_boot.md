# 02 — Démarrage et apparition du menu principal

Dernière mise à jour : 30/10/2026.

Statut : **complet** pour la chaîne principale. Les conditions de la branche
`UpdateVisibility` sont **prouvées** (`UIMenuController.UpdateVisibility`
`0x183D509C0` : `IsCockpitLoaded` puis `FeatureToggles.Is3dUIEnabled` — voir
[`services/08_uimenucontroller_et_navigation.md`](services/08_uimenucontroller_et_navigation.md) §1.3).

## 1. Résumé en une phrase

`RGameInit.Start` initialise les tables, la localisation et les Addressables,
charge la scène `RGameManagers`, puis `RGameMainMenuState.TransitionIn` appelle
`UIMenuController.Initialize`, qui affiche `MainMenu` dans `UIMenuCanvas` via
`ShowUIObject.Show`.

## 2. La scène de départ : `RGameInit` (fichier `level0`)

`level0` est le nom du fichier de niveau sérialisé par Unity pour l'index 0.
`EditorBuildSettings` le résout vers
`Assets/RGame/Scenes/System/RGameInit.unity` (GUID
`83caa49437a98c444ad6f237e7e71c10`). C'est la scène de splash/intro. Elle
contient :

- `MainCanvas` (racine des visuels d'intro) ;
- `IntroCinematicContainer` ;
- `FlowController` (Doozy) ;
- `RGameInit` sur le `GameObject` `Init` ;
- `EventSystem` et les listeners de transition.

`RGameInit` ne contient **aucun** des canvas de menu. Ceux-ci arrivent avec
`RGameManagers`.

Preuve : dump de `level0` (220 objets : 91 `MonoBehaviour`, 42 `GameObject`,
34 `RectTransform`, 6 `Canvas`, 1 `Camera`).

## 3. `RGameInit.Start`

`RGameInit.Start` est une méthode `async void` (state machine
`<Start>d__20`). Les étapes relevées dans le IL et le désassemblage sont :

| Ordre | Appel | Rôle |
|---:|---|---|
| 1 | `StartInitializationRecording("Start")` | marque le début de la mesure |
| 2 | `_introFlowController.SetFlowGraph(Flow)` | branche le flow graph d'intro |
| 3 | `UncappedSteamRemoteStorageSync.InitializeAll()` | synchronisation Steam Cloud |
| 4 | destruction de `Timing.Instance` si présent ; `AnimancerState.AutomaticallyClearEvents = false` | remise à zéro des systèmes de temps/animations |
| 5 | `Tables.LoadAllPreMenuTable()` puis `Tables.LoadAll()` | tables de données pré-menu puis complètes |
| 6 | chargement de `LargeGroupAudioTable` | audio |
| 7 | `LocalizationSettings.GetInitializationOperation()` | initialisation de la localisation |
| 8 | `UIPrefabTable.DebugLoadAllUI()` | préchargement/diagnostic des prefabs UI |
| 9 | `_managersSceneSO.LoadAssetAsync()` | charge `PersistentManagersSO` |
| 10 | `AssetMemoryManager.LoadSceneAsset(sceneSO.SceneAddress, ...)` | charge la scène `RGameManagers` |
| 11 | préchargement des `UnitDefinition.PrefabAsset` | unités |
| 12 | `_loadingFinish = true` | fin de l'initialisation |

Le nom `DebugLoadAllUI` suggère un chemin de diagnostic ; l'appel est présent
dans le IL du build retail. Il ne faut pas en déduire que tous les prefabs sont
instanciés au démarrage : `UIPrefabTable` sert de catalogue, et les pools
prennent les prefabs à la demande.

Preuve : `il_rgameinit_start_dump.txt`, `rgameinit_movenext7_utf8.txt`,
`disasm_rgameinit.txt`.

### 3.1 Durée observée

Le 28/10/2026, `RGameInit:Start` se termine **13,119 s** après le début du
moteur. Le menu est visible vers `19:46:31–19:46:39`, après la synchronisation
Steam Cloud, les tables, la localisation et l'UI. Voir
`demarrage/02_chronologie_FR.md`.

## 4. `PersistentManagersSO` → `RGameManagers`

`RGameInit` ne connaît pas directement `RGameManagers`. Il charge un
`GameSceneSO` :

```text
RGameInit._managersSceneSO
  → asset Addressables « PersistentManagersSO »
     GUID 137e33a20c86ed44cb80a33848184075
     → champ SceneAddress
        → scène « RGameManagers »
           GUID 660134981613e254783513c3e46025bc
```

`PersistentManagersSO` n'a pas été retrouvé comme fichier `.asset` dans
l'export 2026 ; il est dans les bundles Addressables. Le GUID et l'adresse
sont dans `catalog.json`. Le GUID de la scène `RGameManagers` est également
dans le catalogue.

`RGameManagers` est chargée en **additive** : `level0` reste la scène de
base, et les managers/UI vivent dans la scène additive. C'est pour cela que
les canvas de menu ne sont pas visibles dans `level0`.

## 5. `RGameManagers` : la scène des canvas

La scène contient un `MainCanvas` (racine, `GameObject` 9, `Transform` 47) et
les canvas UI suivants :

| `GameObject` | Canvas | Rôle |
|---|---|---|
| `UIMenuCanvas` | world-space | écran de menu et repli des canvas `World*` |
| `UIPopupCanvas` | screen-space camera | dialogues simples et spinner |
| `UIDialogCanvasLayer` | screen-space camera | dialogues |
| `UINotificationCanvas` | screen-space camera | notifications |
| `UIGameCanvas` | screen-space camera | HUD en jeu |
| `UIOverlayCanvas` | screen-space camera | overlay |
| `UIPostGameCanvas` | screen-space camera | post-game |
| `UIGameScreenInputCanvas` | screen-space camera | entrées écran |
| `UIVideoPlayerCanvas` | screen-space overlay | vidéo |
| `UIDebugCanvas` | screen-space camera | debug |

Les contrôleurs sont posés sur les `GameObject` des canvas :

- `UIMenuController` sur `UIMenuCanvas` (`m_Script.fileID` `1068371913`) ;
- `UIPopupController` sur `UIPopupCanvas` (`-249147439`) ;
- `UILoginFlowController` sur `UIMenuCanvas` (`-1820458009`) ;
- `UIDialogController` sur `UIDialogCanvasLayer` (`1670307997`) ;
- les contrôleurs de notifications, post-game et vidéo sur leurs canvas
  respectifs.

## 6. `RGameMainMenuState.TransitionIn`

Le state machine `RGameSingleton` passe par `RGameInitialState`, puis
`RGameMainMenuState`. Le désassemblage de `TransitionIn` montre :

```text
RGameMainMenuState.TransitionIn
  call UIMenuController.Initialize()            ; 0x183D502F0
  call SignalRouter.AddSignalReceiver<UIObjectRequestSignal<object>> × 3
```

Les trois abonnements correspondent à des demandes d'objets UI génériques
(ouverture/fermeture de prefabs par signal). Ils complètent le flow graph :
certains écrans peuvent être demandés par signal, sans passer par un nœud
Doozy.

Preuve : `state_calls.txt` ; `names_index.tsv` pour l'adresse de
`TransitionIn`.

## 7. `UIMenuController.Initialize`

Adresse : `0x183D502F0`.

Séquence relevée :

1. `UIMenuTutorialController.Init(gameDeps, menuDeps, gameObject)` à
   `0x183B86760` — et **non** `UIPoolManager.Init`.
2. `UpdateVisibility(true)` à `0x183D50455`.
3. Abonnements :
   - chargement du cockpit (`OnCockpitLoaded`) ;
   - changement d'état `FeatureToggles` / UI 3D (`On3dUIEnabledChanged`) ;
   - fin de navigation (`UIFlowGraphNavigationCompleteSignal` →
     `HandleNavigationCompleteSignal`) ;
   - changement de statut de matchmaking (`MatchmakingStatusSignal`).
4. `_tutorialController.CheckTutorialTrigger(true)`.

`UIMenuTutorialController.Init` reçoit le `GameObject` du contrôleur, ce qui
lui permet de trouver les tutoriels et leurs ancres dans le menu.

## 8. `UIMenuController.UpdateVisibility(true)`

Adresse : `0x183D509C0`.

La méthode a deux branches :

### Branche `false`

- dépile la navigation (`NavigationStack`) ;
- appelle `ReturnToRootNode()` sur `IMenuFlowController` ;
- libère `_mainMenu` (`+0x70`) via le pool.

### Branche `true`

- teste `IMenuSceneManager` (`+0x30`, slot d'interface 2) ;
- si le test est faux, teste `FeatureToggles` (`+0x40`) et un booléen
  `[+0x30][+0x10]` ;
- si l'affichage est autorisé, appelle `_showMainMenu.Show(_pool)` à
  `0x183D50D29` et stocke le `UIObject` retourné dans `_mainMenu`.

Le booléen `[+0x30][+0x10]` correspond au **handle de scène cockpit** :
`MenuSceneManager.IsCockpitLoaded` (`0x3B6F910`) lit `[manager+0x40]` puis
teste `[+0x10] != null`. C'est donc l'état « cockpit chargé » (résolu ;
voir [`services/08`](services/08_uimenucontroller_et_navigation.md)).

`OnCockpitLoaded` appelle `UpdateVisibility(true)`. `On3dUIEnabledChanged`
réagit au changement de `FeatureToggles` et passe par la même méthode.

## 9. `ShowUIObject.Show`

Adresse : `0x183D628C0`.

Structure de `ShowUIObject` :

| Offset | Champ | Rôle |
|---:|---|---|
| `+0x10` | `_prefabKey` (`IntKey<UIPrefabType>`) | id dans `UIPrefabTable` |
| `+0x18` | `_model` (`ISerializableModel`) | modèle injecté dans le prefab |
| `+0x20` | `_overrideCanvasLayer` | utiliser `_parent` au lieu d'un `CanvasType` |
| `+0x24` | `_canvasLayer` (`CanvasType`) | canvas cible |
| `+0x28` | `_parent` (`Transform`) | parent explicite |

Logique :

```csharp
if (_overrideCanvasLayer)
    obj = pool.TakeByKey(_prefabKey, _parent);
else
    obj = pool.TakeByKey(_prefabKey, _canvasLayer);

if (_model != null)
    obj.Owner.UpdateSerializableModel(_model);

return obj;
```

Le modèle est injecté dans `UILifecycleOwner._serializableModelReceivers`
(`+0x40`), qui contient les `ISerializableModelReceiver` du prefab (les
ViewModels). C'est le lien entre le `ShowUIObject` d'un nœud Doozy et les
données affichées par l'écran.

## 10. `UIPoolManager.TakeByKey`

Pour un `CanvasType`, `UIPoolManager` :

1. demande à `IMenuDependenciesProvider` le `IUIRoot` du canvas
   (`GetCanvasRoot(canvas)`) ;
2. prend `IUIRoot.Root` (le `Transform` racine) ;
3. appelle `TakeByKey(key, parent)`.

Pour `CanvasType.Menu` (`1`), `GetCanvasRoot` retourne `UIMenuCanvas`.
Pour `CanvasType.WorldCenter` (`4`), `WorldLeft` (`5`) et `WorldRight` (`6`),
`MenuSceneManager.GetWorldUIRoot` cherche le cockpit et ses
`_uiConfigurations`. Si le cockpit n'est pas chargé, il retombe sur
`GetCanvasRoot(CanvasType.Menu)`, donc `UIMenuCanvas`.

C'est le cas dans ce build : `CockpitScene.asset` référence une scène absente
(`b0e7222a4cba37e4db5597f48c5ec133`) et le cockpit n'est pas chargé. Le
`MainMenu`, déclaré en canvas `4` (`WorldCenter`), atterrit donc dans
`UIMenuCanvas`. Voir [04_canvas_et_prefabs.md](04_canvas_et_prefabs.md).

## 11. `UIMenuCanvas`

Valeurs lues dans `RGameManagers.unity` (export 2026) :

| Propriété | Valeur |
|---|---|
| `RectTransform` | `2086,9565 × 1173,913` |
| `m_LocalScale` | `0,07319689` sur les trois axes |
| `m_LocalPosition` | `(0, 0, 100)` |
| `m_AnchoredPosition` | `(-0,14639378, -0,5123776)` |
| `m_AnchorMin` / `m_AnchorMax` | `(0,0)` / `(0,0)` |
| `m_Pivot` | `(0,5, 0,5)` |
| parent | `MainCanvas` (`Transform` fileID `47`) |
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

La combinaison « world-space + CanvasScaler 1920×1080 + match 0,5 » explique
que les prefabs puissent être dessinés en unités locales tout en restant
lisibles à la résolution écran. Les valeurs de `RectTransform` des prefabs ne
sont donc pas des pixels écran.

## 12. Chronologie de l'apparition

```text
19:46:18        Battle Aces.exe lancé
19:46:21.538    relais Steam démarré
19:46:21.686    SteamAPI_Init -> true
19:46:22–31     RGameInit.Start : tables, localisation, UI, scène managers
~19:46:31–39    RGameManagers chargée, menu principal affiché
```

Le menu n'apparaît donc **pas** au chargement de `level0` : il apparaît après
le chargement de la scène additive et l'appel de
`UIMenuController.Initialize`.

## 13. Ce qu'il faut retenir pour recréer le menu

- Le menu principal est affiché par le **contrôleur**, pas par le flow graph.
- Le flow graph démarre ensuite, pour la navigation.
- Le canvas cible est `UIMenuCanvas` (world-space), pas un canvas plein écran
  classique.
- Les prefabs sont pris dans `UIPoolManager` par `id` de `UIPrefabTable`.
- Le modèle éventuel est injecté après l'instanciation, via
  `UILifecycleOwner.UpdateSerializableModel`.
- Le repli `World* → Menu` est indispensable dans ce build, car le cockpit est
  absent.

Voir [05_runtime.md](05_runtime.md) pour le détail du pooling et
[08_recette_menu.md](08_recette_menu.md) pour la reconstruction pas à pas.
