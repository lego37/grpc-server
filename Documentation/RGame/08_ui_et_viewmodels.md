# 08 — UI et ViewModels

**Rôle** : documenter l'architecture UI portée par `RGame` : objets de vue,
ViewModels, modèles, accesseurs, contrôleurs d'écran, pools, navigation,
signaux et bindings.

**Preuves principales** : `RGame/Uncapped/UI` (511 fichiers),
`UIMenuController.cs`, `UIGameController.cs`, `UIPostGameController.cs`,
`UIPoolManager.cs`, `UIPrefabType.cs`, `ShowUIObject.cs`, `UIObject.cs`,
`ViewModel.cs`, `UILifecycleOwner.cs`, `SignalRouter.cs`.

**Renvois** : les écrans, prefabs, canvas et recettes de reconstruction sont
dans [`../ui_menus/README.md`](../ui_menus/README.md). Cette fiche décrit la
**mécanique** côté `RGame`, pas le catalogue visuel.

---

## 1. Volumétrie

| Mesure | Valeur |
|---|---:|
| Fichiers dans `Uncapped/UI` | 511 |
| `*VM` | 154 |
| `*Model` | 116 |
| `*Controller` | 12 |
| `*Accessor` | 18 |
| ViewModels (`: ViewModel`) dans tout `RGame` | 163 |
| Fichiers `Uncapped.UI.Signals` | 10 |

Le dossier `UI` contient aussi les prefabs logiques, les pools, les
transformers Bindy, les converters et les composants de layout.

---

## 2. Les couches

```text
Contrôleur d'écran        UIMenuController / UIGameController / UIPostGameController
  └─ ShowUIObject          référence un prefab + un modèle
       └─ IUIObjectPool    UIPoolManager
            └─ UIObject    MonoBehaviour racine
                 └─ UILifecycleOwner
                      ├─ ISerializableModelReceiver[]
                      ├─ ICreateHandler[]
                      ├─ IInitializeHandler[]
                      ├─ IReleaseHandler[]
                      └─ IDestroyHandler[]

ViewModel : UIObject, IBindingCollectionSource, ICreateHandler
  ├─ BindingCollection _bindings
  ├─ object _model
  └─ Dictionary<string, (LocalizedString, ChangeHandler)> _changeHandlers
```

### 2.1 `UIObject`

`UIObject` est la racine de tout élément d'UI :

| Champ | Rôle |
|---|---|
| `_isInitialized` | état |
| `Owner` (`UILifecycleOwner`) | propriétaire du cycle de vie |
| `RectTransform` | racine de layout |
| `IsInitialized` | lecture |

Il implémente `IInitializeHandler`, `IReleaseHandler`, `IDestroyHandler` et
`IInjectUILifecycleOwner`.

### 2.2 `UILifecycleOwner`

`UILifecycleOwner` détient les tableaux de handlers et les appelle dans
l'ordre :

| Tableau | Interface |
|---|---|
| `_serializableModelReceivers` | `ISerializableModelReceiver` |
| `_createHandlers` | `ICreateHandler` |
| `_initializeHandlers` | `IInitializeHandler` |
| `_resetHandlers` | `IReleaseHandler` |
| `_destroyHandlers` | `IDestroyHandler` |

Il porte aussi `PrefabType`, `Root`, `ReleaseEvent`, `IsTransitioningIn` et
`ContainerDeactivatesGameObject`.

### 2.3 `ViewModel` et `ViewModel<T>`

`ViewModel` est abstrait :

- `Create()` : initialise les bindings ;
- `Initialize()` : applique le modèle ;
- `Release()` : nettoie ;
- `Set<T>(ref T, T, string, string[])` : met à jour une propriété et notifie
  les bindings ;
- `ForceSet<T>` : variante forcée ;
- `UpdateBindings` / `UpdateAllBindings` ;
- `Model` : le modèle associé.

`ViewModel<T>` ajoute le typage fort du modèle. Les 154 `*VM` du dossier `UI`
sont les ViewModels concrets.

### 2.4 Modèles

Les modèles ne sont pas des `MonoBehaviour`. Ils implémentent :

- `ISerializableModel` (marqueur) pour être sérialisés dans `ShowUIObject` ;
- `IObservableModel` (`Observe` / `Unobserve`) pour notifier les changements.

`ShowUIObject` porte un `ISerializableModel _model`, ce qui permet de
configurer un écran dans l'éditeur sans code.

### 2.5 Accesseurs

Les `*Accessor` (18 fichiers) sont des composants qui exposent une instance
d'UI à un autre objet :

- `CommandPanelAccessor` : accès au `CommandPanel` ;
- `ControlGroupPanelAccessor` : accès au panneau de groupes ;
- `DeckRecommendationButtonAccessor` : accès à un bouton ;
- `UIObjectInstanceAccessorComponent<T>` : base générique, s'abonne à
  `UIObjectRequestSignal<T>` et expose `_instance`.

> **Correction (31/10/2026)** : le dossier contient 18 fichiers dont le nom
> contient `Accessor`, pas 16.

---

## 3. Les contrôleurs

| Contrôleur | Rôle |
|---|---|
| `UIMenuController` | menu principal, navigation, pool, scène de menu |
| `UIGameController` | HUD de partie, timeline d'intro, contenu in-game |
| `UIPostGameController` | débrief, résultats, récompenses, battle pass |
| `UIPopupController` | popups simples et spinner |
| `UIDialogController` | dialogues modaux |
| `UINotificationController` | notifications |
| `UILoginFlowController` | flux de login |
| `UIInGameReplayController` | overlay de replay |
| `UIObjectiveController` | objectifs FTUE |
| `UIDebugController` | debug UI |
| `UIPingController` | ping |
| `UIDynamicTutorialController` | tutoriels dynamiques |
| `UIMenuTutorialController` | tutoriels de menu |

### 3.1 `UIMenuController`

Champs :

| Champ | Rôle |
|---|---|
| `_navigationStack` | pile de navigation |
| `_pool` | pool d'UI |
| `_menuSceneManager` | scène de menu |
| `_menuFlowGraph` (`IMenuFlowController`) | graphe de flux |
| `_featureToggles` | feature flags |
| `_frontServerIntegration` | front |
| `_signalRouter` | signaux |
| `_showMainMenu` | prefab du menu principal |
| `_showComplianceDialog` | dialogue de conformité coréen |
| `_tutorialController` | tutoriels |
| `_mainMenu` | instance du menu |
| `_menuDependencies` / `_gameDependencies` | providers |

Méthodes : `Initialize`, `Release`, `Create`, `UpdateVisibility`,
`On3dUIEnabledChanged`, `OnCockpitLoaded`, `OnJudgeLogin`,
`OnMatchmakingStatusChanged`, `HandleNavigationCompleteSignal`.

`Initialize` est à `0x3D502F0` dans `GameAssembly.dll`.

### 3.2 `UIGameController`

Champs :

| Champ | Rôle |
|---|---|
| `inGameUITimeline` | timeline d'intro |
| `_simulation` | simulation |
| `_serviceManager` | services |
| `_signalRouter` | signaux |
| `_uiPool` | pool |
| `_gameSettingController` | réglages |
| `_clientConfig` | config client |
| `_tutorialConfig` | tutoriels |
| `_activeLoadedIntroAnimation` | intro chargée |
| `_showInGameContent` | prefab du HUD |
| `_inGameContent` | instance |
| `_isInGameContentVisible` | visibilité |
| `_gameModeConfig` | mode |

`SetContentVisibility` est à `0x3B60C00`.

### 3.3 `UIPostGameController`

`UIPostGameController` est une FSM à **6 états concrets**, tous dérivés d'une
base abstraite `BasePostGameFSMState` (elle-même `FSMState<UIPostGameController>`) :

| État | Rôle |
|---|---|
| `MatchResultState` | résultat du match |
| `ProvingGroundsState` | résultats proving grounds |
| `QuestProgressState` | progression des quêtes |
| `BattlepassState` | progression du battle pass |
| `RankPromotionState` | promotion de rang |
| `AdditionalRewardsState` | récompenses supplémentaires |

`BasePostGameFSMState` n'est pas un septième état : elle porte
`_nextScreen`, l'abonnement à `UIPostGameFlowSignal` et les transitions
communes.

> **Correction (31/10/2026)** : la fiche annonçait 7 états et comptait la base
> abstraite comme un état. Il y a 6 états concrets.

Champs : `_showMatchResultContent`, `_showProvingGroundsResultContent`,
`_showQuestProgressContent`, `_showBattlepassContent`,
`_showLeaguePromotion`, `_showAdditionalRewardsGranted`,
`_rewardGrantedDialogVM`, `_rewardCurrencyType`.

---

## 4. Canvas et profondeur

`CanvasType` définit 7 couches :

| Valeur | Nom |
|---:|---|
| 0 | `Popup` |
| 1 | `Menu` |
| 2 | `Dialog` |
| 3 | `Notification` |
| 4 | `WorldCenter` |
| 5 | `WorldLeft` |
| 6 | `WorldRight` |

`ShowUIObject` choisit la couche (`_canvasLayer`) ou un parent explicite
(`_overrideCanvasLayer`, `_parent`). `UIPoolManager.Take(CanvasType)` crée ou
réutilise l'instance dans la bonne couche.

---

## 5. Pools

### 5.1 `UIPoolManager`

`UIPoolManager` est un `ScriptableObject` qui implémente `IUIObjectPool`.

| Champ | Rôle |
|---|---|
| `_uiPrefabTypeCache` | type → `IntKey<UIPrefabType>` |
| `_pools` | clé → `UIObjectPool` |
| `_gameDeps` / `_menuDeps` | providers |

Méthodes : `Init`, `Take`, `TakeByKey`, `Release`, `CleanUp`,
`CleanUpByKey`, `GetPrefabKeyForType`.

### 5.2 `UIPrefabType`

`UIPrefabType` décrit un prefab d'UI :

| Champ | Rôle |
|---|---|
| `UIPrefabAsset` | `AssetReferenceGameObject` |
| `UIObjectType` | type managé |
| `TakeByType` | prendre par type |
| `PoolInformation` | `IsModal`, `DefaultCapacity`, `MaxSize`, `PrewarmAmount` |

### 5.3 Pools spécialisés

| Pool | Rôle |
|---|---|
| `UIObjectPool` | pool simple |
| `UIObjectModalPool` | pool modal |
| `UIObjectCollectionPool` | pool de collections |
| `InGamePoolManagerList` | pools de jeu |
| `MinimapElementPool` | éléments de minimap |
| `UnitPoolManager` | unités |
| `GameObjectPoolManager` | GameObjects |

---

## 6. Navigation et flux

### 6.1 `NavigationStack`

`NavigationStack` gère une pile de `INavigationStackable` :

- `Add`, `OnRelease`, `Clear`, `Init(SignalRouter)` ;
- `IsStackEmpty` ;
- `NavigationStackCountChanged` ;
- `OnCancel(Signal)` : retour arrière.

Il s'abonne au signal d'annulation et dépile l'écran courant.

### 6.2 `IMenuFlowController` / `MenuFlowController`

`MenuFlowController` implémente le graphe de navigation :

- `TravelToScreen` ;
- `ShowUIObject` ;
- `UIFlowGraphNavigationCompleteSignal`.

Il est adossé à Doozy (`DoozyRuntime`) pour les transitions et à
`UIPoolManager` pour les instances.

### 6.3 `IMenuSceneManager` / `MenuSceneManager`

`MenuSceneManager` gère la scène de menu (cockpit 3D, canvas, chargement).
`UIMenuController.OnCockpitLoaded` réagit à son chargement.

---

## 7. Signaux

| Namespace | Fichiers | Rôle |
|---|---:|---|
| `Uncapped.Signals` | 84 | signaux de jeu (connexion, simulation, unités, audio, tutoriels) |
| `Uncapped.UI.Signals` | 10 | signaux UI (navigation, hover, drag & drop, popup) |

Exemples : `JoiningGameSignal`, `LoadedGameUISignal`, `GameConnectionLost`,
`GameConnectionRestablished`, `HideInGameUISignal`, `InGameUICreatedSignal`,
`ShowLoadingScreenSignal`, `UIObjectRequestSignal<T>`,
`UIFlowGraphNavigationCompleteSignal`.

`SignalRouter` est le bus : `AddSignalReceiver`, `PostSignal`,
`RemoveSignalReceiver`.

---

## 8. Bindings Bindy

`RGame.UI.DoozyRuntime.Bindy` (40 fichiers) fournit :

- `BindableAttribute`, `BindSourceAttribute`, `Binding`,
  `BindingCollection` ;
- `BooleanToFloatTransformer`, `BooleanToSpriteTransformer`,
  `BooleanToMaterialTransformer`, `BooleanToLocalizedStringTransformer` ;
- `EnumToBoolTransformer`, `EnumToSpriteTransformer`,
  `EnumToLocalizedStringTransformer`, `EnumToValueTransformer<T>` ;
- `LocalizedStringToStringConverter`,
  `LocalizedStringArrayToStringArrayConverter` ;
- `TimeSpanToDurationDHMSTransformer`, `UintToStringConverter`,
  `UlongToStringConverter` ;
- `IsNotNullValueTransformer`, `IsNotNullOrEmptyValueTransformer`,
  `IsEmptyLocalizedStringTransformer`.

Le principe : une propriété de ViewModel est liée à un composant UI par un
`Binding` ; un `Transformer` convertit la valeur. `ViewModel.Set` déclenche la
mise à jour.

---

## 9. Feature toggles

`FeatureToggles` (dans `Uncapped.UI`) :

| Élément | Rôle |
|---|---|
| `BuildRelease` | version de build |
| `ServerFlags` | flags serveur |
| `Is3dUIEnabled` (`ObservableValue<bool>`) | UI 3D |
| `AreCustomGamesEnabled` | custom games |
| `Is2v2Enabled` | 2v2 |
| `IsSpectatingEnabled` | spectating |
| `UI3DBuildRelease = 5` | release minimale pour l'UI 3D |
| `HandleApplicationQuit` | nettoyage |

Il est mis à jour par `AccountService` (flags serveur) et par
`BuildReleaseChanged`.

---

## 10. Ce que l'UI ne fait pas

- Elle ne crée pas la simulation : elle s'y abonne.
- Elle ne possède pas les données de jeu : elle lit `StaticGameData` et les
  services.
- Elle ne gère pas le boot : c'est `RGameInit` et `RGameSingleton`.
- Elle ne décide pas seule de la navigation : les signaux et les états FSM
  déclenchent les transitions.

---

## 11. Limites

- Les 154 `*VM` ne sont pas tous documentés individuellement ; le catalogue
  des écrans est dans [`../ui_menus/`](../ui_menus/README.md).
- Les transitions Doozy (`UIContainer`) ne sont pas détaillées : elles sont
  propres au package.
- L'ordre des handlers dans `UILifecycleOwner` est **prouvé** : `Initialize`
  (`0x3C8E8A0`) parcourt `_initializeHandlers` (`+0x50`) et appelle
  `IInitializeHandler.Initialize()` dans l'ordre du tableau (idem `_createHandlers`
  `+0x48`, `_resetHandlers` `+0x58`, `_destroyHandlers` `+0x60`).
- Les bindings sont déclarés dans les prefabs ; le dump ne permet pas de
  reconstituer tous les liens propriété ↔ composant.
- `UIMenuController.Initialize` et `UIGameController.SetContentVisibility` sont
  prouvés par adresse, mais leur corps n'est pas lisible dans `RGame.dll`.

Voir [`12_echecs_limites_et_questions.md`](12_echecs_limites_et_questions.md).
