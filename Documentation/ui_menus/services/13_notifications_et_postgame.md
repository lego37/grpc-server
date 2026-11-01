# 13 — Notifications, post-partie et vidéo

**Rôle** : décrire les trois services de surcouche qui vivent en dehors du menu : les notifications (matchmaking, lobby), l'enchaînement post-partie et le lecteur de cinématiques.

**Ce que cette fiche n'est pas** : la documentation des écrans post-partie en détail (voir [`../15_dialogues_secondaires.md`](../15_dialogues_secondaires.md) et [`../14_ecrans_deck_shop_battlepass.md`](../14_ecrans_deck_shop_battlepass.md)).

---

## 1. Notifications

### 1.1 `UINotificationController`

| Élément | Valeur |
|---|---|
| Type | `UINotificationController : MonoBehaviour, IUIRoot` |
| GameObject | `UINotificationCanvas` |
| `CanvasType` | `Notification = 3` |
| Sorting layer | `NotificationUI`, order `25` |
| `m_Script.fileID` | (sur le canvas, voir [12](12_canvas_et_rendu.md)) |

| Offset | Champ | Type |
|---:|---|---|
| `0x20` | `_signalRouter` | `SignalRouter` |
| `0x28` | `_matchmakingNotification` | `MatchmakingNotification` |
| `0x30` | `_customGameNotification` | `CustomGameNotification` (sérialisé) |
| `0x38` | `_activeNotifications` | `Dictionary<UIObject, IUINotification>` |

Méthodes : `Init(IMenuDependenciesProvider)`, `DismissAll()`, `OnNotificationSignal(UINotificationDataSignal)`, `OnDismissNotificationSignal(DismissUINotificationSignal)`, `OnDismissAllNotificationSignal(DismissAllUINotificationsSignal)`, `OnDestroy`, `Root`.

### 1.2 Modèle d'une notification

```csharp
public interface IUINotification { void Dismiss(); }

public interface IUINotification<T> : IUINotification
{
    T ObjectInstance { get; }
    IUIObjectPool UIPool { get; }
}
```

| Implémentation | ViewModel | Spécificité |
|---|---|---|
| `MatchmakingNotification` | `MatchmakingStatusPanelVM` | deux `UINotificationTimer` (file d'attente, invitation) ; réagit à `MatchmakingStatusSignal` |
| `CustomGameNotification` | `CustomGameStatusPanelVM` | quatre `LocalizedString` sérialisées (`_lobbyClosedTitle`, `_lobbyClosedButtonText`, `_lobbyCreationFailedBodyText`, `_lobbyClosedBody`) ; réagit aux changements de lobby |

Les deux sont instanciées **dans le contrôleur** (champs sérialisés ou construits), pas via le catalogue : ce ne sont pas des `UIPrefabType`.

### 1.3 Signaux

| Signal | Champs |
|---|---|
| `UINotificationDataSignal` | `Instance : UIObject`, `Owner : IUINotification` |
| `DismissUINotificationSignal` | `Instance : UIObject` |
| `DismissAllUINotificationsSignal` | (vide) |

### 1.4 `UINotificationTimer`

```csharp
public class UINotificationTimer
{
    private float _startTime;         // +0x10
    private float _lastUpdateTime;    // +0x14
    private Action<float, bool> _updateCallback; // +0x18
    private float _duration;          // +0x20
    private float _updateInterval;    // +0x24
    private bool _expired;            // +0x28
    private CoroutineHandle _timerUpdateHandle; // +0x2C

    public bool Expired { get; }
    public void Init(float duration, float interval, Action<float, bool> callback);
    public void Stop();
}
```

Le callback reçoit le temps courant et un booléen `finished`. C'est un timer à **intervalle**, pas un simple `InvokeRepeating` : il permet d'afficher un décompte continu.

### 1.5 Cycle

```text
signal UINotificationDataSignal
  → OnNotificationSignal
      ├─ si Owner == null : ignorer
      ├─ _activeNotifications[Instance] = Owner
      └─ afficher l'instance dans UINotificationCanvas

signal DismissUINotificationSignal
  → OnDismissNotificationSignal
      └─ Owner.Dismiss() + retirer de _activeNotifications

signal DismissAllUINotificationsSignal
  → DismissAll() (parcourt le dictionnaire)
```

---

## 2. Post-partie

### 2.1 `UIPostGameController`

`MonoBehaviour, IUIRoot, IInjectGameDependencies, IInjectMenuDependencies, ICreateHandler, IDestroyHandler`.

| Offset | Champ | Type |
|---:|---|---|
| `0x20` | `_showProvingGroundsTips` | `ShowUIObject<ProvingGroundsTrainingTipsVM>` |
| `0x28` | `_showMatchResultContent` | `ShowUIObject<MatchResultVM>` |
| `0x30` | `_showQuestProgressContent` | `ShowUIObject<QuestProgressVM>` |
| `0x38` | `_showBattlepassContent` | `ShowUIObject<BattlepassPostGameVM>` |
| `0x40` | `_showProvingGroundsResultContent` | `ShowUIObject<ProvingGroundsMatchResultController>` |
| `0x48` | `_showLeaguePromotion` | `ShowUIObject<LeaguePromotionVM>` |
| `0x50` | `_showAdditionalRewardsGranted` | `ShowUIObject<RewardGrantedDialogVM>` |
| `0x58` | `_rewardCurrencyType` | `IntKey<Entitlement>` |
| `0x60` | `_onRankUp` | `UIEventConfigList` |
| `0x68` | `_uiPool` | `IUIObjectPool` |
| `0x70` | `_matchData` | `MatchDataManager` |
| `0x78` | `_audioManager` | `IAudioManager` |
| `0x80` | `_serviceManager` | `ServiceManager` |
| `0x88` | `_signalRouter` | `SignalRouter` |
| `0x90` | `_fsm` | `FSM<UIPostGameController>` |
| `0x98`–`0xC0` | six états | `MatchResultState` … `AdditionalRewardsState` |

### 2.2 États

| État | ViewModel | `ShowUIObject` |
|---|---|---|
| `MatchResultState` | `MatchResultVM` | `_showMatchResultContent` |
| `RankPromotionState` | `LeaguePromotionVM` | `_showLeaguePromotion` |
| `ProvingGroundsState` | `ProvingGroundsMatchResultController` | `_showProvingGroundsResultContent` |
| `QuestProgressState` | `QuestProgressVM` | `_showQuestProgressContent` |
| `BattlepassState` | `BattlepassPostGameVM` | `_showBattlepassContent` |
| `AdditionalRewardsState` | `RewardGrantedDialogVM` | `_showAdditionalRewardsGranted` |

`BasePostGameFSMState` porte `_nextScreen : PostGameScreens` et gère `TransitionIn`, `TransitionOut`, `Update`.

### 2.3 Enchaînement

```csharp
public struct UIPostGameFlowSignal
{
    internal enum PostGameScreens
    {
        None = 0, MatchResult = 1, ProvingGroundsRewards = 2, LeaguePromotion = 3,
        QuestProgress = 4, BattlePassRewards = 5, AdditionalRewardsGranted = 6, End = 7,
    }

    public PostGameScreens Next;
}

public struct UIPostGameFlowEndSignal { }
```

```text
UIPostGameFlowSignal{Next}
  → OnPostGameFlowSignal
      → _fsm.ChangeState(état correspondant)
          → TransitionOut précédent
          → TransitionIn suivant (ShowUIObject<T>.Show + UpdateSerializableModel)

UIPostGameFlowEndSignal
  → RGamePostGameState.UIPostGameFlow_OnEnd
      → sortie du flux post-partie
```

Méthodes : `Create()`, `Initialize()`, `ProcessUpdate()`, `Release()`, `Release(bool clearBotGameSetting)`, `OnShowLoadingScreen(ShowLoadingScreenSignal)`, `OnEnterCustomGameLobbySignal(EnterCustomGameLobbySignal)`, `Destroy()`.

`ShowLoadingScreenSignal` porte `LoadingScreenGameMode : GameMode` : c'est le post-partie qui décide du mode affiché sur l'écran de chargement suivant.

`MatchResultState.BuildMatchResultModel()` et `QuestProgressState.BuildQuestProgressModel()` construisent les modèles à partir de `MatchDataManager`.

---

## 3. Vidéo

### 3.1 `VideoPlayerCanvasController`

`MonoBehaviour, IInjectGameDependencies, ICreateHandler, IDestroyHandler`.

| Offset | Champ | Type |
|---:|---|---|
| `0x20` | `_cinematicCanvasAsset` | `AssetReference` |
| `0x28` | `_uiCamera` | `Camera` |
| `0x30` | `_uiPool` | `IUIObjectPool` |
| `0x38` | `_signalRouter` | `SignalRouter` |
| `0x40` | `_musicManager` | `MusicManager` |
| `0x48` | `_cinematicHandle` | `AsyncOperationHandle<GameObject>` |
| `0x68` | `_isIntroLoaded` | `bool` |

Méthodes : `Create`, `Destroy`, `PlayCinematic(PlayCinematicSignal)`, `ReleaseVideo()`, `OnCinematicFinished(VideoPlayer)`, `OnCinematicSkipped(CinematicController)`, `OnVideoReadyToPlay(VideoPlayer)`.

Canvas associé : `UIVideoPlayerCanvas`, render mode `0` (ScreenSpaceOverlay), sorting layer `OverlayUI`, order `999`.

### 3.2 Cycle

```text
signal PlayCinematicSignal
  → PlayCinematic
      ├─ charger _cinematicCanvasAsset (InstantiateAsync)
      ├─ positionner/taille selon la résolution (canvasWidth × canvasHeight)
      ├─ brancher OnVideoReadyToPlay
      └─ jouer
terminé / sauté
  → OnCinematicFinished / OnCinematicSkipped
      → ReleaseVideo() : libère le handle et le canvas
```

`_isIntroLoaded` évite un double chargement. `ReleaseVideo()` est aussi appelé par `RGameInit.TriggerUIFinish` à la fin du boot : la vidéo d'intro et les cinématiques de jeu partagent le même service.

---

## 4. Recette de reconstruction

### 4.1 Service de notifications

```csharp
public sealed class NotificationService
{
    readonly UiPoolManager _pool;
    readonly SignalRouter _signals;
    readonly Dictionary<GameObject, INotification> _active = new();

    public NotificationService(UiPoolManager pool, SignalRouter signals)
    {
        _pool = pool; _signals = signals;
        _signals.Subscribe<UINotificationDataSignal>(OnShow);
        _signals.Subscribe<DismissUINotificationSignal>(OnDismiss);
        _signals.Subscribe<DismissAllUINotificationsSignal>(_ => DismissAll());
    }

    void OnShow(UINotificationDataSignal s)
    {
        if (s.Owner == null) return;
        _active[s.Instance.gameObject] = s.Owner;
    }

    void OnDismiss(DismissUINotificationSignal s)
    {
        if (!_active.Remove(s.Instance.gameObject, out var owner)) return;
        owner.Dismiss();
    }

    void DismissAll()
    {
        foreach (var kv in _active) kv.Value.Dismiss();
        _active.Clear();
    }
}
```

### 4.2 Machine post-partie

```csharp
public sealed class PostGameFlow
{
    readonly Dictionary<PostGameScreens, IPostGameState> _states = new();
    PostGameScreens _current = PostGameScreens.None;

    public void Advance(PostGameScreens next)
    {
        if (_current == next) return;
        _states.TryGetValue(_current, out var previous);
        previous?.TransitionOut();

        _current = next;
        _states.TryGetValue(next, out var currentState);
        currentState?.TransitionIn();
    }

    public void End() => Advance(PostGameScreens.End);
}
```

### 4.3 Vidéo

```csharp
public async Task PlayAsync(AssetReference canvasAsset, Camera uiCamera)
{
    if (_handle.IsValid()) return;
    _handle = canvasAsset.InstantiateAsync();
    var canvas = await _handle.Task;
    FitToScreen(canvas, uiCamera);
    // brancher le VideoPlayer, jouer, puis ReleaseVideo()
}
```

---

## 5. Points de panne

| Symptôme | Cause | Correctif |
|---|---|---|
| notification non fermée | `Owner` absent du signal | renseigner `Owner` |
| notification orpheline | `Instance` détruite sans `Dismiss` | surveiller `OnDestroy` du canvas |
| deux notifications identiques | pas de dédoublonnage | indexer par `GameObject` |
| post-partie bloqué | `UIPostGameFlowEndSignal` jamais posté | terminer explicitement le flux |
| écran post-partie sans données | `BuildMatchResultModel` avant `MatchDataManager` prêt | attendre les données |
| vidéo qui reste | `ReleaseVideo` non appelé | appeler sur fin **et** sur skip |
| double chargement vidéo | `_isIntroLoaded` ignoré | tester le flag |
| son de victoire manquant | `_onRankUp` non déclenché | vérifier `UIEventConfigList` |

---

## 6. Vérification

1. Un `UINotificationDataSignal` sans `Owner` est ignoré.
2. `DismissAllUINotificationsSignal` vide bien `_activeNotifications`.
3. `UIPostGameFlowSignal{Next = MatchResult}` déclenche `MatchResultState.TransitionIn`.
4. `UIPostGameFlowEndSignal` termine le flux (`End`).
5. `PlayCinematic` puis `OnCinematicSkipped` libère le canvas et le handle.
6. Les 7 `ShowUIObject<T>` du post-partie ont des ids présents dans `UIPrefabTable`.

---

## Liens

- Canvas : [12_canvas_et_rendu.md](12_canvas_et_rendu.md)
- Dialogues : [10_uipopupcontroller_et_dialogues.md](10_uipopupcontroller_et_dialogues.md)
- Écrans deck/boutique/battlepass : [`../14_ecrans_deck_shop_battlepass.md`](../14_ecrans_deck_shop_battlepass.md)
- Dialogues secondaires : [`../15_dialogues_secondaires.md`](../15_dialogues_secondaires.md)
