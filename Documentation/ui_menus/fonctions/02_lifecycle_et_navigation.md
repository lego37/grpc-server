# Cycle de vie et navigation — `UILifecycleOwner`, `UIMenuController`, `NavigationStack`, `ShowUIObject`

**Niveau** : **prouvé** (désassemblage annoté).
**Sources** : `GameAssembly.dll`, `names_index.tsv`, `DiffableCs`.
**Renvoi** : [`../services/07_uilifecycleowner_et_viewmodels.md`](../services/07_uilifecycleowner_et_viewmodels.md),
[`../services/08_uimenucontroller_et_navigation.md`](../services/08_uimenucontroller_et_navigation.md).

---

## 1. Rôle et frontière

- `ShowUIObject` : description déclarative d'un écran (type + modèle) ; appelle
  le pool.
- `UILifecycleOwner` : cycle de vie d'un `UIObject` (initialize, transitions,
  release) et application du modèle aux `ISerializableModelReceiver`.
- `UIMenuController` : racine du menu ; affiche `MainMenu`, possède la pile de
  navigation.
- `NavigationStack` : pile des écrans, dépilement sur `Cancel`.

---

## 2. Cartographie

| Type | Champs | Rôle |
|---|---|---|
| `ShowUIObject` | `+0x10` model, `+0x18` receivers, `+0x20` modal, `+0x24` key, `+0x28` type | description |
| `UIObject` | `+0x28` model | instance |
| `UILifecycleOwner` | root, prefabType, `IsInitialized`, `IsTransitioningIn`, `ContainerDeactivatesGameObject` | cycle de vie |
| `UIMenuController` | `+0x20` stack, `+0x28` pool, `+0x30` menuSceneManager, `+0x38` flow, `+0x40` toggles, `+0x58` showMainMenu, `+0x70` mainMenu | racine |
| `NavigationStack` | `+0x10` liste, `+0x18` countChanged, `+0x20` receiver, `+0x28` stream, `+0x30` router | pile |

---

## 3. Flux

```text
UIMenuController.Initialize()                      0x3D502F0
  UITutorialController.Init(gameDeps, menuDeps, go) # 0x3B86760
  UpdateVisibility(true)                            # 0x3D509C0
  abonnements (cockpit, 3D UI, navigation, matchmaking)
  UITutorialController.CheckTutorialTrigger(false)  # 0x3B86C40

UIMenuController.UpdateVisibility(true)            0x3D509C0
  si autorisé: _mainMenu = _showMainMenu.Show(pool) # 0x3D628C0 @ 0x3D50D29
  sinon      : navigationStack.Clear() ; flow.ReturnToRootNode() ; release

ShowUIObject.Show(pool)                            0x3D628C0
  uiObject = pool.Take<T>(type|key)                 # 0x180291EB0 / 0x1804EA3C0
  model = uiObject.model
  foreach r in show.receivers: r.UpdateSerializableModel(model)
```

---

## 4. Comportement des méthodes

### 4.1 `UIMenuController.Initialize()` — `0x3D502F0`

```text
Initialize():
  tutorial.Init(gameDeps, menuDeps, gameObject)     # 0x3B86760
  UpdateVisibility(true)                            # 0x3D509C0
  CockpitActivated          += OnCockpitLoaded
  FeatureToggles(3D UI)     += On3dUIEnabledChanged
  UIFlowGraphNavigationCompleteSignal += HandleNavigationCompleteSignal
  MatchmakingStatusSignal   += OnMatchmakingStatusChanged
  tutorial.CheckTutorialTrigger(false)              # 0x3B86C40
```

### 4.2 `UIMenuController.UpdateVisibility(bool)` — `0x3D509C0`

```text
UpdateVisibility(visible):
  if visible:
      if menuSceneManager autorise et FeatureToggles et IsCockpitLoaded:
          _mainMenu = _showMainMenu.Show(_pool)     # 0x3D628C0
  else:
      navigationStack.Clear()
      flow.ReturnToRootNode()
      release _mainMenu
```

Le booléen de cockpit est `MenuSceneManager.IsCockpitLoaded` (`0x3B6F910`,
voir [`../02_boot.md`](../02_boot.md)).

### 4.3 `UIMenuController.Release()` — `0x3D50610`

Libère les ressources de l'écran et les abonnements.

### 4.4 `ShowUIObject.Show(IUIObjectPool)` — `0x3D628C0`

```text
Show(pool):
  if modal: uiObject = pool.Take<T>(type)           # 0x180291EB0
  else     : uiObject = pool.Take<T>(key)           # 0x1804EA3C0
  model = uiObject.model                            # +0x28
  receivers = this.receivers                        # +0x18
  foreach r in receivers: r.UpdateSerializableModel(model)
  return uiObject
```

### 4.5 `UILifecycleOwner.Create(menuDeps, gameDeps, uiObject)` — `0x3C8E770`

```text
Create(a, b, obj): return Create(a, b, obj, default(IntKey<UIPrefabType>))  # 0x3C8E800
```

### 4.6 `UILifecycleOwner.Initialize()` — `0x3C8E8A0` / `Release()` — `0x3C8E9B0`

Activent/désactivent le conteneur et notifient les handlers
(`IInitializeHandler`, `IReleaseHandler`).

### 4.7 `UILifecycleOwner.TransitionIn()` — `0x3C8EC70`

Joue les `UIAnimator` d'entrée (voir
[`../shaders/11_animations_et_transitions.md`](../shaders/11_animations_et_transitions.md)) ;
met `IsTransitioningIn`.

### 4.8 `UILifecycleOwner.TransitionOut(bool)` — `0x3C8EE80`

```text
TransitionOut(instant):
  si ContainerDeactivatesGameObject:
      abonne OnHiddenCompleted à la fin de l'animation   # 0x1850ACB60
  joue les animations de sortie
```

### 4.9 `UILifecycleOwner.OnHiddenCompleted()` — `0x3C8EFC0`

Retire l'écouteur (`RemoveListener`, `0x1850AB1C0`) une fois l'animation finie.

### 4.10 `UILifecycleOwner.UpdateSerializableModel(ISerializableModel)` — `0x3C8F200`

Pousse le modèle vers le `UIObject` (bindings Bindy).

### 4.11 `UILifecycleOwner.Destroy()` — `0x3C8EAF0`

```text
Destroy(): Release() ; détruit l'instance
```

### 4.12 `NavigationStack.Init(SignalRouter)` — `0x3B76610`

```text
Init(router):
  receiver = new SignalReceiver()
  receiver.Reset()                                  # 0x1808FA6E0
  stream = SignalStream.GetStream("Input", "Cancel") # 0x1808FC310
  stream.Subscribe(receiver.OnCancel)
```

### 4.13 `NavigationStack.Add(INavigationStackable)` — `0x3B768D0`

Ajoute à la liste (`+0x10`), incrémente le compteur et notifie
`NavigationStackCountChanged` (`+0x18`).

### 4.14 `NavigationStack.OnRelease(INavigationStackable)` — `0x3B769A0`

Retire un élément déjà libéré (sans double dépilement).

### 4.15 `NavigationStack.Clear()` — `0x3B76A30`

Vide la liste.

### 4.16 `NavigationStack.OnCancel(Signal)` — `0x3B76B90`

Sur `Cancel` (Échap / B) : dépile le dernier élément et appelle `Back()` sur
l'`INavigationStackable` si `AcceptCloseInput`.

---

## 5. Dépendances

| Méthode | Dépend de |
|---|---|
| `UIMenuController.Initialize` | `UIMenuTutorialController`, `NavigationStack`, `FeatureToggles` |
| `UpdateVisibility` | `ShowUIObject`, `MenuSceneManager.IsCockpitLoaded`, `UIPoolManager` |
| `Show` | `IUIObjectPool.Take<T>`, `ISerializableModelReceiver` |
| `UILifecycleOwner` | `UIContainer`, `UIAnimator`, `IInitializeHandler`/`IReleaseHandler` |
| `NavigationStack` | `SignalRouter`, `SignalStream` |

---

## 6. Points d'entrée

- **Ajouter un écran** : `UIPrefabTable` + `ShowUIObject` + entrée de flow.
- **Forcer l'affichage** : `UIMenuController.UpdateVisibility(true)`.
- **Intercepter le retour** : `NavigationStack.OnCancel`.

---

## 7. Contraintes

1. **`ShowUIObject.Show` n'instancie pas** : le pool le fait.
2. **`UpdateVisibility(true)` exige le cockpit chargé** (`IsCockpitLoaded`).
3. **`TransitionOut` désactive l'objet seulement si
   `ContainerDeactivatesGameObject`**.
4. **Unity** : les transitions passent par `UIAnimator` (Doozy), pas par le
   code de `UIContainer`.

---

## 8. Exemples techniques / réimplémentation

```csharp
public UIObject Show(IUIObjectPool pool) {
    var obj = modal ? pool.Take<T>(type) : pool.Take<T>(key);
    var model = obj.Model;
    foreach (var r in receivers) r.UpdateSerializableModel(model);
    return obj;
}

public void UpdateVisibility(bool visible) {
    if (!visible) {
        navigation.Clear();
        flow.ReturnToRootNode();
        ReleaseMainMenu();
        return;
    }
    if (sceneManager.IsCockpitLoaded && featureToggles.ThreeDUI)
        mainMenu = showMainMenu.Show(pool);
}
```

---

## 9. Preuves

| Affirmation | Preuve |
|---|---|
| `Initialize` → `UpdateVisibility(true)` | `il2cpp_disasm.py 0x3d502f0` |
| `Show` à `0x3D50D29` | `0x3d509c0` |
| `Show` = pool + modèle | `0x3d628c0` |
| `NavigationStack` sur `Input/Cancel` | `0x3b76610` |
| `TransitionOut` + `ContainerDeactivatesGameObject` | `0x3c8ee80` |

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python il2cpp_disasm.py 0x3d502f0 0x3d509c0 0x3d628c0 0x3b76610 0x3c8ee80
```