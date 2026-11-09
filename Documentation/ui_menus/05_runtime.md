# 05 — Runtime : contrôleurs, pooling et cycle de vie

Dernière mise à jour : 30/10/2026.

Statut : **complet** pour les types et les séquences principales. Les détails
internes de Doozy (animations `UIContainer`) ne sont pas nécessaires pour
reconstruire les écrans.

## 1. Vue d'ensemble

```text
UIMenuController
  ├─ NavigationStack              (pile des écrans)
  ├─ IUIObjectPool                (UIPoolManager)
  ├─ IMenuSceneManager            (canvas / cockpit)
  ├─ IMenuFlowController          (MenuFlowController / Doozy)
  ├─ FeatureToggles               (UI 3D, releases)
  ├─ ShowUIObject _showMainMenu   (id 1)
  └─ UIMenuTutorialController

UIPoolManager (ScriptableObject)
  ├─ Dictionary<Type, IntKey<UIPrefabType>> _uiPrefabTypeCache
  ├─ Dictionary<IntKey<UIPrefabType>, UIObjectPool> _pools
  └─ UIObjectPool / UIObjectModalPool / UIObjectCollectionPool

UIObject (MonoBehaviour racine)
  └─ UILifecycleOwner
       ├─ ISerializableModelReceiver[]
       ├─ ICreateHandler[]
       ├─ IInitializeHandler[]
       ├─ IReleaseHandler[]
       └─ IDestroyHandler[]
```

## 2. `UIMenuController`

Champs sérialisés et offsets (désassemblage 2022) :

| Offset | Champ | Rôle |
|---:|---|---|
| `+0x20` | `_navigationStack` | pile de navigation |
| `+0x28` | `_pool` | `IUIObjectPool` |
| `+0x30` | `_menuSceneManager` | canvas / cockpit |
| `+0x38` | `_menuFlowGraph` | `IMenuFlowController` |
| `+0x40` | `_featureToggles` | UI 3D, releases |
| `+0x48` | `_frontServerIntegration` | front |
| `+0x50` | `_signalRouter` | bus de signaux |
| `+0x58` | `_showMainMenu` | `ShowUIObject` id `1`, canvas `4` |
| `+0x60` | `_showComplianceDialog` | `ShowUIObject<KoreanComplianceDialogVM>` id `129` |
| `+0x68` | `_tutorialController` | tutoriels |
| `+0x70` | `_mainMenu` | `UIObject` actif |
| `+0x78` | `_complianceDialog` | VM de conformité |
| `+0x80` | `_menuDependencies` | dépendances menu |
| `+0x88` | `_gameDependencies` | dépendances jeu |

### 2.1 `Initialize`

`0x183D502F0` :

1. `UIMenuTutorialController.Init(gameDeps, menuDeps, gameObject)`
   (`0x183B86760`) ;
2. `UpdateVisibility(true)` (`0x183D50455`) ;
3. abonnements cockpit / `FeatureToggles` / navigation / matchmaking ;
4. `_tutorialController.CheckTutorialTrigger(true)`.

### 2.2 `UpdateVisibility(bool)`

`0x183D509C0` :

**`false`** :

- dépile `NavigationStack` ;
- `ReturnToRootNode()` ;
- libère `_mainMenu` (`+0x70`) dans le pool.

**`true`** :

- vérifie `IMenuSceneManager` (`+0x30`) ;
- puis `FeatureToggles` (`+0x40`) et un booléen `[+0x30][+0x10]` ;
- si autorisé : `_showMainMenu.Show(_pool)` (`0x183D50D29`) et stocke le
  résultat dans `_mainMenu`.

Le booléen `[+0x30][+0x10]` est **prouvé** : `UpdateVisibility(true)` teste
`FeatureToggles.Is3dUIEnabled` (`UIMenuController._featureToggles` à `+0x40`,
`FeatureToggles.Is3dUIEnabled` (`ObservableValue<bool>`) à `+0x30`, valeur à
`+0x10`) ; la méthode `OnCockpitLoaded` appelle `UpdateVisibility(true)`, et
`On3dUIEnabledChanged` réagit aux `FeatureToggles`.

### 2.3 Autres méthodes

| Méthode | Rôle |
|---|---|
| `OnCockpitLoaded` | `UpdateVisibility(true)` |
| `On3dUIEnabledChanged(ValueChangedArgs<bool>)` | réagit au changement d'UI 3D |
| `HandleNavigationCompleteSignal(UIFlowGraphNavigationCompleteSignal)` | compare `CheckActiveTarget()` et déclenche `CheckTutorialTrigger(false)` si changement |
| `OnJudgeLogin(JudgeLoginData)` | gère la conformité / le login |
| `OnMatchmakingStatusChanged(MatchmakingStatusSignal)` | met à jour l'état du menu |
| `Release` | libère les ressources |
| `Root` (`IUIRoot`) | retourne le `Transform` du canvas |

## 3. `ShowUIObject.Show`

`0x183D628C0`. Champs :

| Offset | Champ |
|---:|---|
| `+0x10` | `_prefabKey` |
| `+0x18` | `_model` |
| `+0x20` | `_overrideCanvasLayer` |
| `+0x24` | `_canvasLayer` |
| `+0x28` | `_parent` |

```csharp
UIObject Show(IUIObjectPool pool)
{
    UIObject obj = _overrideCanvasLayer
        ? pool.TakeByKey(_prefabKey, _parent)
        : pool.TakeByKey(_prefabKey, _canvasLayer);

    if (_model != null)
        obj.Owner.UpdateSerializableModel(_model);

    return obj;
}
```

L'injection du modèle se fait dans `UILifecycleOwner._serializableModelReceivers`
(`+0x40`). Les ViewModels du prefab implémentent
`ISerializableModelReceiver.UpdateModel`.

## 4. `UIPoolManager`

`ScriptableObject`, implémente `IUIObjectPool`.

| Offset | Champ | Rôle |
|---:|---|---|
| `+0x18` | `_uiPrefabTypeCache` | `Type → IntKey<UIPrefabType>` |
| `+0x20` | `_pools` | `IntKey → UIObjectPool` |
| `+0x28` | `_gameDeps` | dépendances jeu |
| `+0x30` | `_menuDeps` | dépendances menu |

Méthodes :

| Méthode | Rôle |
|---|---|
| `Init(gameDeps, menuDeps)` | initialise les dépendances et les pools |
| `GetPool()` | pool par type |
| `GetPool(Type)` | pool par type |
| `GetPool(IntKey<UIPrefabType>)` | pool par clé |
| `Take(CanvasType)` | prend un objet dans le canvas |
| `Take(Transform)` | prend un objet sous un parent |
| `TakeByKey(key, CanvasType)` | résout le canvas puis prend |
| `TakeByKey(key, Transform)` | prend sous un parent |
| `Release(UIObject)` | rend l'objet à son pool |
| `CleanUp()` | nettoie tous les pools |
| `CleanUpByKey(key)` | nettoie un pool |
| `GetPrefabKeyForType()` | cache type → clé |

### 4.1 Résolution du canvas

```text
TakeByKey(key, CanvasType)
  → IMenuDependenciesProvider.GetCanvasRoot(canvasType)
  → IUIRoot.Root (Transform)
  → TakeByKey(key, parent)
```

Pour `WorldCenter` / `WorldLeft` / `WorldRight`, `GetCanvasRoot` passe par
`IMenuSceneManager.GetWorldUIRoot`. Sans cockpit, repli sur
`CanvasType.Menu` (`UIMenuCanvas`).

## 5. Les pools

### 5.1 `UIObjectPool` (abstrait)

| Offset | Champ | Rôle |
|---:|---|---|
| `+0x10` | `_menuDeps` | dépendances menu |
| `+0x18` | `_gameDeps` | dépendances jeu |
| `+0x20` | `_assetReference` | prefab Addressables |
| `+0x28` | `_prefab` | prefab chargé |
| `+0x30` | `_prefabType` | clé |
| `+0x38` | `_initializeToParent` | parent initial |
| `+0x40` | `_hasJustCreatedPoolItem` | flag de création |

Méthodes : `CreatePooledItem`, `OnReturnedToPool`, `OnTakeFromPool`,
`Take(Transform)`, `Release(UIObject)`, `CleanUp`.

### 5.2 `UIObjectModalPool`

- un seul objet actif : `_modalObject` (`+0x48`) ;
- `Take()` retourne `_modalObject` s'il existe, sinon le crée ;
- `Release()` détruit ou désactive l'objet modal ;
- `CleanUp()` vide la référence.

C'est le pool des dialogues, spinners et modales de confirmation.

### 5.3 `UIObjectCollectionPool`

- pool Unity `IObjectPool<UIObject>` (`+0x48`) ;
- dictionnaire `GameObject → UILifecycleOwner` (`+0x50`) ;
- `OnTakeFromPool` / `OnReturnedToPool` gèrent l'activation ;
- adapté aux listes d'items (amis, quêtes, récompenses, tutoriels).

## 6. `UIObject` et `UILifecycleOwner`

### 6.1 `UIObject`

| Offset | Champ |
|---:|---|
| `+0x20` | `_isInitialized` |
| `+0x28` | `Owner` (`UILifecycleOwner`) |
| `+0x30` | `_rectTransform` |

Méthodes : `Inject(UILifecycleOwner)`, `Initialize()`, `Release()`,
`Destroy()`, `RectTransform` (cache).

### 6.2 `UILifecycleOwner`

| Offset | Champ | Rôle |
|---:|---|---|
| `+0x10` | `IsInitialized` | état |
| `+0x18` | `ReleaseEvent` | callback |
| `+0x20` | `Root` | `UIObject` racine |
| `+0x28` | `PrefabType` | clé |
| `+0x30` | `_uiContainer` | `UIContainer` Doozy |
| `+0x38` | `_pool` | pool d'origine |
| `+0x40` | `_serializableModelReceivers` | ViewModels |
| `+0x48` | `_createHandlers` | `ICreateHandler` |
| `+0x50` | `_initializeHandlers` | `IInitializeHandler` |
| `+0x58` | `_resetHandlers` | `IReleaseHandler` |
| `+0x60` | `_destroyHandlers` | `IDestroyHandler` |

Méthodes :

| Méthode | Rôle |
|---|---|
| `Create(menuDeps, gameDeps, root)` | construit le owner |
| `Create(..., prefabType)` | avec clé |
| `Initialize()` | appelle `Create` puis `Initialize`, puis `TransitionIn` |
| `TransitionIn()` | animation d'entrée |
| `TransitionOut(bool isInstant)` | animation de sortie |
| `Release()` | appelle les `IReleaseHandler`, rend au pool |
| `Destroy()` | appelle les `IDestroyHandler` |
| `UpdateSerializableModel(ISerializableModel)` | injecte le modèle |
| `OnHiddenCompleted()` | fin de transition |
| `ContainerDeactivatesGameObject` | politique du `UIContainer` |
| `IsTransitioningIn` | état |

Les tableaux de handlers sont collectés **à la création** du owner. Un
composant ajouté après l'instanciation ne sera pas vu.

## 7. Navigation

### 7.1 `NavigationStack`

| Membre | Rôle |
|---|---|
| `_navigationStack` | `List<INavigationStackable>` |
| `NavigationStackCountChanged` | callback de taille |
| `Add(INavigationStackable)` | empile |
| `Clear()` | vide |
| `OnRelease(INavigationStackable)` | retire |
| `IsStackEmpty` | état |
| `OnCancel(Signal)` | dépile sur signal `Cancel` |

### 7.2 `UINavigationStackVM<T>`

ViewModel de base des écrans empilables :

| Membre | Rôle |
|---|---|
| `_acceptCloseInput` | accepte le retour |
| `_pool` | pool |
| `_navigationStack` | pile |
| `Initialize()` | s'ajoute à la pile |
| `Release()` | se retire |
| `Back()` | retour |
| `AcceptCloseInput` | propriété |

`UINavigationStackVM<T>` implémente aussi `IInjectMenuDependencies`.

## 8. `MenuFlowController`

Voir [03_flow_graph.md](03_flow_graph.md) pour les nœuds. Côté runtime :

| Membre | Rôle |
|---|---|
| `_flowGraph` | graphe |
| `_travelToNode` | cible |
| `_signalRouter` | bus |
| `Init(SignalRouter, FlowGraph)` | branchement |
| `TravelToScreen(object model)` | navigation avec modèle |
| `TravelToScreen()` | navigation simple |
| `TravelToScreen(UILink)` | navigation par prefab |
| `TravelToScreen(UILinkWithModel)` | idem avec modèle |
| `GoBack()` | retour |
| `ReturnToRootNode()` | racine |
| `CheckActiveTarget()` | clé active |
| `BreadthFirstSearchNode(FlowNode)` | chemin |
| `TravelToNode(FlowNode)` | exécution |
| `OnActiveNodeChanged()` | réaction |
| `HandleApplicationQuit()` | nettoyage |

`UILink` contient `PrefabKey` ; `UILinkWithModel` ajoute `Model`. C'est le
mécanisme utilisé par les signaux `UIObjectRequestSignal` enregistrés par
`RGameMainMenuState.TransitionIn`.

## 9. `UIPopupController`

Composant de `UIPopupCanvas`.

| Champ | Valeur |
|---|---|
| `_simpleDialog` | `ShowUIObject` id `89`, canvas `0` |
| `_spinnerDialog` | `ShowUIObject` id `107`, canvas `0` |
| `_popupTypeToTilteTable` | `PopUpTitleTable.asset`, GUID `22c2367473bfa8f4d9cfeacc02d2740d` |
| `_purchaseErrorStringTable` | `PurchaseErrorStringTable.asset`, GUID `88440368dd87c284f914fe6b20237367` |
| `_serverErrorStringTable` | `ServerErrorStringTable.asset`, GUID `aea32c21a87e7394eba5e443537e0f72` |

Méthodes et signaux :

| Méthode | Signal | Effet |
|---|---|---|
| `HandleShowSimpleDialog` | `UIShowSimpleDialogSignal` | prend `_simpleDialog`, injecte titre/description |
| `HandleShowSpinnerDialog` | `UIShowSpinnerDialogSignal` | prend `_spinnerDialog`, garde `SpinnerDialogVM` |
| `HandleDismissSpinnerDialog` | `UIHideSpinnerDialogSignal` | libère le spinner |
| `HandleShowPurchaseErrorDialog` | `UIShowPurchaseErrorDialogSignal` | dialogue d'erreur d'achat |
| `HandleShowServerErrorDialog` | `UIShowServerErrorDialogSignal` | dialogue d'erreur serveur |
| `OnSimpleDialogRelease` | — | remet `_simpleDialogObject` à null |
| `GetTitle(PopupType)` | — | table de titres |

`Init(IMenuDependenciesProvider)` récupère le pool. `Root` (`IUIRoot`) retourne
le `Transform` du canvas.

## 10. `UILoginFlowController`

Composant de `UIMenuCanvas`, hérite de `UIObject` et implémente
`ICreateHandler`.

| Champ | Rôle |
|---|---|
| `_accountService` | compte |
| `_frontServer` | front |
| `_gameServer` | jeu |
| `_signalRouter` | bus |
| `_reconnectClientConfig` | configuration de reconnexion |
| `_uiPool` | pool |
| `_isTrackingGameConnection` | état |
| `_activeModal` | `UIObject` modal actif |
| `_activeShowUIObject` | `ShowUIObject` actif |
| `_hasConnected` | état |
| `_disconnectSequenceHandle` | coroutine |
| `_connectingModal` | id `67` |
| `_reconnectingModal` | id `67` |
| `_disconnectedModal` | id `67` |
| `_connectionIdleModal` | id `67` |
| `_servicesUnavailableModal` | id `67` |
| `_underMaintenanceModal` | id `67` |

Les six modales utilisent le même prefab `Menu/Common_ConnectionDialog.prefab`
(`ModalConfirmVM`, id `67`), avec des `ModalConfirmModel` différents
(`references.RefIds`). `UpdateView(ConnectionStatus)` choisit la modale ;
`ShowModal` masque l'ancienne puis affiche la nouvelle ; `HideExistingModal`
libère l'active. `RetryLogin`, `DisconnectSequence`, `OnQuitApplication` et
`OnModalReleased` complètent le cycle.

## 11. Séquence : ouvrir `OptionsMenu`

```text
clic sur le bouton Options du MainMenu
  → signal Doozy ButtonId « MainMenu/OptionMenu »
  → FlowController / MenuFlowController
  → nœud « OptionsMenu »
  → ShowUIObject.Show(pool)
       _prefabKey._id = 4
       _canvasLayer = 2 (Dialog)
       _model = ShowUIBlurModel { ShowBlur = 0 }
  → UIPoolManager.TakeByKey(4, Dialog)
       → UIDialogCanvasLayer.Root
       → pool id 4
  → instanciation / prise de OptionsMenu.prefab
  → UILifecycleOwner.Initialize
       → UIOptionsMenu.Initialize
       → ShowUIBlurVM.UpdateModel(ShowUIBlurModel)
  → écran visible
```

Retour :

```text
signal « MainMenu/Back »
  → MenuFlowController.GoBack()
  → libération de OptionsMenu
  → retour au nœud MainMenu
  → UIMenuController.HandleNavigationCompleteSignal
       → CheckActiveTarget() != clé précédente
       → CheckTutorialTrigger(false)
```

## 12. Séquence : ouvrir `LoadoutScreen`

Même chaîne, mais `_canvasLayer = 5` (`WorldLeft`). Sans cockpit,
`GetWorldUIRoot` retombe sur `UIMenuCanvas`. Le prefab `EditDeckScreen.prefab`
(id `3`) est donc dessiné dans le même canvas world-space que `MainMenu`.

## 13. Points de panne

| Symptôme | Cause probable |
|---|---|
| `TakeByKey` retourne `null` | id absent de `UIPrefabTable`, ou prefab non chargé |
| écran noir / vide | canvas `World*` sans cockpit ni repli |
| modèle non injecté | le root ne porte pas de `ISerializableModelReceiver` |
| modal qui ne se ferme pas | `Release` non appelé, ou pool modal garde `_modalObject` |
| deuxième modale qui remplace la première | comportement normal d'`UIObjectModalPool` |
| `UpdateVisibility(true)` sans effet | branche cockpit / `FeatureToggles` fausse |
| tutoriel déclenché au mauvais moment | `CheckTutorialTrigger` appelé sur changement de cible |
| écran libéré trop tôt | `Release` manuel alors que le pool le possède |

Voir [09_echecs_et_pieges.md](09_echecs_et_pieges.md) pour les pièges
d'analyse.
