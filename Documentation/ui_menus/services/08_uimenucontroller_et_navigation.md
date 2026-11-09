# 08 — `UIMenuController` et navigation

**Rôle** : le contrôleur racine du menu. Il possède la pile de navigation, affiche `MainMenu`, s'abonne aux signaux (cockpit, feature toggles, matchmaking, navigation) et pilote les tutoriels. C'est lui qui décide **quand** le menu existe à l'écran.

**Ce que cette fiche n'est pas** : le flow graph Doozy (voir [09](09_flow_graph_service.md)) ni les ViewModels d'écran (voir [`../06_viewmodels_bindy.md`](../06_viewmodels_bindy.md)).

---

## 1. `UIMenuController`

```csharp
public class UIMenuController : MonoBehaviour, IUIRoot,
    IInjectMenuDependencies, IInjectGameDependencies, ICreateHandler
```

### 1.1 Champs

| Offset | Champ | Type | Rôle |
|---:|---|---|---|
| `0x20` | `_navigationStack` | `NavigationStack` | pile des écrans |
| `0x28` | `_pool` | `IUIObjectPool` | pools d'UI |
| `0x30` | `_menuSceneManager` | `IMenuSceneManager` | canvas / cockpit |
| `0x38` | `_menuFlowGraph` | `IMenuFlowController` | navigation |
| `0x40` | `_featureToggles` | `FeatureToggles` | UI 3D, releases |
| `0x48` | `_frontServerIntegration` | `FrontServerIntegration` | front |
| `0x50` | `_signalRouter` | `SignalRouter` | bus |
| `0x58` | `_showMainMenu` | `ShowUIObject` | id `1`, canvas `4` |
| `0x60` | `_showComplianceDialog` | `ShowUIObject<KoreanComplianceDialogVM>` | id `129` |
| `0x68` | `_tutorialController` | `UIMenuTutorialController` | tutoriels |
| `0x70` | `_mainMenu` | `UIObject` | instance active |
| `0x78` | `_complianceDialog` | `KoreanComplianceDialogVM` | modèle |
| `0x80` | `_menuDependencies` | `IMenuDependenciesProvider` | dépendances menu |
| `0x88` | `_gameDependencies` | `IGameDependenciesProvider` | dépendances jeu |

`Root` (`IUIRoot`) retourne le `Transform` du `UIMenuCanvas`.

### 1.2 `Initialize()` — `0x183D502F0`

```text
1. _tutorialController.Init(gameDeps, menuDeps, gameObject)   // 0x183B86760
2. UpdateVisibility(true)                                     // 0x183D50455
3. abonnements :
     MenuSceneManager.CockpitActivated        → OnCockpitLoaded
     FeatureToggles (UI 3D)                   → On3dUIEnabledChanged
     UIFlowGraphNavigationCompleteSignal      → HandleNavigationCompleteSignal
     MatchmakingStatusSignal                  → OnMatchmakingStatusChanged
4. _tutorialController.CheckTutorialTrigger(true)
```

**Ce n'est pas `UIPoolManager.Init`** qui est appelé ici (erreur fréquente) : c'est `UIMenuTutorialController.Init`.

### 1.3 `UpdateVisibility(bool)` — `0x183D509C0`

Branche `false` :

```text
NavigationStack : dépiler
MenuFlowController.ReturnToRootNode()
libérer _mainMenu (+0x70) via le pool
```

Branche `true` :

```text
si IMenuSceneManager (+0x30) autorise :
    puis FeatureToggles (+0x40) et un booléen [+0x30][+0x10]
    _mainMenu = _showMainMenu.Show(_pool)      // 0x183D50D29
```

Le booléen `[+0x30][+0x10]` est **prouvé** : `FeatureToggles.Is3dUIEnabled`
(`UIMenuController._featureToggles` `+0x40` → `FeatureToggles.Is3dUIEnabled`
`ObservableValue<bool>` `+0x30` → valeur `+0x10`). `OnCockpitLoaded` et
`On3dUIEnabledChanged` rappellent `UpdateVisibility(true)`.

### 1.4 Autres méthodes

| Méthode | Rôle |
|---|---|
| `OnCockpitLoaded` | rappelle `UpdateVisibility(true)` |
| `On3dUIEnabledChanged(ValueChangedArgs<bool>)` | réagit au changement d'UI 3D |
| `HandleNavigationCompleteSignal(UIFlowGraphNavigationCompleteSignal)` | compare `CheckActiveTarget()`, déclenche `CheckTutorialTrigger(false)` si la cible a changé |
| `OnJudgeLogin(JudgeLoginData)` | conformité / login |
| `OnMatchmakingStatusChanged(MatchmakingStatusSignal)` | état matchmaking |
| `Release` | libère les ressources de l'écran |
| `Root` | `Transform` du canvas |

---

## 2. Pile de navigation

### 2.1 `NavigationStack`

```csharp
public class NavigationStack
{
    private List<INavigationStackable> _navigationStack;   // +0x10
    public Action<int> NavigationStackCountChanged;        // +0x18
    private SignalReceiver Receiver;                       // +0x20
    private SignalStream Stream;                           // +0x28
    private SignalRouter _signalRouter;                    // +0x30

    public bool IsStackEmpty { get; }
    public void Init(SignalRouter signalRouter);
    public void Add(INavigationStackable stackable);
    public void OnRelease(INavigationStackable stackable);
    public void Clear();
    private void OnCancel(Signal signal);   // signal « Cancel » (Échap / B)
}
```

- `Init` branche le receiver sur le signal `Cancel` : un appui sur Échap dépile automatiquement.
- `Add` incrémente la taille et notifie `NavigationStackCountChanged`.
- `OnRelease` retire un élément déjà libéré sans le dépiler deux fois.
- `Clear` vide la pile (utilisé quand le menu est masqué).

### 2.2 `INavigationStackable`

```csharp
public interface INavigationStackable
{
    bool AcceptCloseInput { get; }
    void Back();
}
```

Deux implémentations :

| Type | Nature | Usage |
|---|---|---|
| `UINavigationStackVM<T> : ViewModel<T>` | ViewModel d'écran | écrans empilables |
| `UINavigationBack : UIObject` | composant de prefab | bouton retour qui appelle `Back()` |

`UINavigationStackVM<T>` ajoute `_acceptCloseInput`, `_pool`, `_navigationStack`, `Initialize()` (s'insère dans la pile), `Release()` (se retire), `Back()`.

`UINavigationBack` est un `UIObject` : il est posé directement sur le `GameObject` d'un bouton retour et implémente `INavigationStackable`.

### 2.3 Flux

```text
écran empilable
  → UINavigationStackVM.Initialize()
      → NavigationStack.Add(this)

retour
  → signal Cancel (Échap / bouton)
  → NavigationStack.OnCancel
      → dernier INavigationStackable.AcceptCloseInput ?
           oui → Back()
           non → remonter la pile
```

---

## 3. État audio du menu

Le menu possède un état audio qui suit la navigation. Ce ne sont pas des `UIAnimator` : c'est un service séparé.

### 3.1 `MenuUIState`

```csharp
public class MenuUIState
{
    public UI ScreenName;                              // +0x10 (stream Doozy)
    public IntKey<MenuUIStateLabel> StateLabelIntKey;  // +0x14
    public bool CanTrigger;                            // +0x18
    public DateTime LastTriggeredUTCTime;              // +0x20
    public SignalStream ScreenSignalStream { get; }    // +0x28
}
```

`MenuUIStateTable : IntTable<MenuUIStateLabel, MenuUIStateTable>` ; `MenuUIStateLabel` porte `Name` (`+0x18`).

### 3.2 `MenuUIAudioManager`

`BaseListener`, `IReleaseHandler`, `IInjectGameDependencies`.

| Champ | Type |
|---|---|
| `_announcerManager` | `AnnouncerManager` |
| `_uiScreenSignalStream` | `List<SignalStream>` |
| `MenuUIStates` | `MenuUIState[]` |

Méthodes : `Init()`, `ConnectReceiver()`, `ProcessSignal(Signal)`, `LoadUIState()`, `SaveUIState()`, `ResetUIState()`, `UpdateMenuUIStates()`, `Release()`, `MenuUISavedStates` (variable persistée).

### 3.3 Conditions de déclenchement

```csharp
public interface IMenuUIStateCondition
{
    void EvaluateNextTriggerState(ref MenuUIState state);
    void UpdateCurrentTriggerState(ref MenuUIState state);
}
```

| Implémentation | Effet |
|---|---|
| `TriggerOnceCondition` | une seule fois |
| `RepeatTriggerCondition` | à chaque entrée |
| `TriggerAfterTimeCondition` | après un délai (`TriggerCooldownTimeString`) |

`MenuUIAnnouncer : Announcer` porte `MenuUIStateAudioPair[]` : chaque paire associe un stream (`UI`), un label d'état, une condition et un `AudioContainer`.

**Usage** : c'est ce qui décide si la musique/voix du menu change quand on navigue. Ce n'est pas nécessaire pour reconstruire les écrans, mais c'est nécessaire pour un menu audio fidèle.

---

## 4. `UIMenuTutorialController`

```csharp
public class UIMenuTutorialController
{
    [SerializeField] private StateMachine _stateMachine;    // +0x10
    [SerializeField] private UIMenuTutorialTrigger[] _tutorials; // +0x18
    private SignalRouter _signalRouter;                     // +0x20
    private MenuObjectiveOwner _objectiveOwner;             // +0x28
    private bool _shouldDelayTrigger;                       // +0x30
    private CoroutineHandle _delayedTriggerCheck;           // +0x34

    public void Init(IGameDependenciesProvider gameDeps, IMenuDependenciesProvider menuDeps, GameObject root);
    public void CheckTutorialTrigger(bool isInitialization);
    public void StartMission(string eventName);
    public void EndMission();
    public void Release();

    private void HandleCinematicStartedSignal(PlayCinematicSignal signal);
    private void HandleCinematicFinishedSignal(CinematicFinishedSignal signal);
    private void HandleMainMenuPopupFlowState(MainMenuEntryPopupFlowStateSignal signal);
}
```

- `Init` reçoit le `GameObject` du `UIMenuController` : il cherche les tutoriels et leurs ancres dans le menu.
- `CheckTutorialTrigger(true)` est appelé au démarrage ; `CheckTutorialTrigger(false)` à chaque changement de cible de navigation.
- `DelayedCheckTutorialTrigger` est une coroutine : le déclenchement peut être différé.
- Les signaux cinématiques et « popup flow » suspendent/reportent le tutoriel.

---

## 5. Recette de reconstruction

### 5.1 Routeur de menu

```csharp
public sealed class MenuRouter
{
    readonly UiPoolManager _pool;
    readonly NavigationStack _stack = new();
    readonly IMenuFlowController _flow;

    UiView _rootScreen;

    public void Initialize()
    {
        _stack.Init(_signalRouter);              // signal Cancel
        ShowRoot();
        _tutorialController.CheckTutorialTrigger(true);
    }

    void ShowRoot()
    {
        _rootScreen = _pool.Take(UiId.MainMenu, CanvasType.WorldCenter);
        _rootScreen.Initialize();
    }

    public void SetVisible(bool visible)
    {
        if (!visible)
        {
            _stack.Clear();
            _flow.ReturnToRootNode();
            if (_rootScreen != null) { _pool.Release(_rootScreen); _rootScreen = null; }
            return;
        }

        ShowRoot();
    }

    public void OnNavigationComplete()
    {
        var active = _flow.CheckActiveTarget();
        if (active != _lastActive) { _tutorialController.CheckTutorialTrigger(false); _lastActive = active; }
    }
}
```

### 5.2 Écran empilable

```csharp
public abstract class NavigationScreen : UiView
{
    public bool AcceptCloseInput { get; protected set; } = true;

    protected NavigationStack Stack;

    public override void Initialize()
    {
        base.Initialize();
        Stack.Add(this);
    }

    public override void Release()
    {
        Stack.OnRelease(this);
        base.Release();
    }

    public void Back() => Stack.Back();
}
```

### 5.3 Règles

| Règle | Raison |
|---|---|
| un seul `MainMenu` à la fois | c'est un écran racine |
| `UpdateVisibility(false)` vide la pile **avant** de libérer | sinon un écran peut rappeler `Back()` sur un pool vide |
| le tutoriel est vérifié après chaque navigation | il dépend de la cible active |
| `AcceptCloseInput` par écran | certains écrans ne doivent pas se fermer sur Échap |

---

## 6. Points de panne

| Symptôme | Cause | Correctif |
|---|---|---|
| `MainMenu` absent | branche cockpit / feature toggle fausse | forcer le repli sans cockpit |
| retour qui ne fait rien | pile vide ou `AcceptCloseInput = false` | vérifier `NavigationStack.IsStackEmpty` |
| double retour | `Back()` appelé par le bouton **et** par le signal `Cancel` | poser `AcceptCloseInput = false` pendant la transition |
| tutoriel joué trop tôt | `CheckTutorialTrigger(true)` avant l'affichage | appeler après `ShowRoot` |
| menu audio figé | `MenuUIStateTable` non chargée | la charger dans le pré-menu |
| écran encore actif après masquage | `Release` non appelé | vider la pile et libérer |
| `NullReferenceException` dans `Initialize` | `_showMainMenu` non assigné | valider le prefab |

---

## 7. Vérification

1. `Initialize()` appelle bien `UIMenuTutorialController.Init`, puis `UpdateVisibility(true)`, puis les 4 abonnements.
2. `UpdateVisibility(false)` vide la pile, revient à la racine et libère le menu.
3. Un signal `Cancel` dépile un écran qui accepte la fermeture.
4. `HandleNavigationCompleteSignal` déclenche le tutoriel **seulement** si la cible a changé.
5. `MenuUIAudioManager.LoadUIState()`/`SaveUIState()` persistent bien l'état entre deux sessions.

---

## Liens

- Flow graph : [09_flow_graph_service.md](09_flow_graph_service.md)
- Cycle de vie : [07_uilifecycleowner_et_viewmodels.md](07_uilifecycleowner_et_viewmodels.md)
- Canvas : [12_canvas_et_rendu.md](12_canvas_et_rendu.md)
- Démarrage : [`../02_boot.md`](../02_boot.md)
- Runtime (fiche générale) : [`../05_runtime.md`](../05_runtime.md)
- Animations : [`../shaders/11_animations_et_transitions.md`](../shaders/11_animations_et_transitions.md)
