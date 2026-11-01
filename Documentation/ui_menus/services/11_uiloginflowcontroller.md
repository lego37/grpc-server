# 11 — `UILoginFlowController`

**Rôle** : afficher la bonne modale selon l'état de connexion au front et au serveur de jeu. C'est le service qui empêche le joueur de rester bloqué sur un menu mort quand le réseau tombe.

**Ce que cette fiche n'est pas** : la documentation des services gRPC/réseau (voir `Documentation/reseau_et_steam/`) ni les dialogues d'achat (voir [10](10_uipopupcontroller_et_dialogues.md)).

---

## 1. Identité

| Élément | Valeur |
|---|---|
| Type | `UILoginFlowController : UIObject, IInjectMenuDependencies, ICreateHandler` |
| GameObject | `UIMenuCanvas` |
| `m_Script.fileID` | `-1820458009` |
| Modale unique | `Menu/Common_ConnectionDialog.prefab`, id `67` |
| ViewModel | `ModalConfirmVM` |

Un seul composant, posé sur le canvas du menu, gère **six** situations avec **un seul** prefab et six `ModalConfirmModel` différents.

---

## 2. Contrat

### 2.1 Champs

| Offset | Champ | Type |
|---:|---|---|
| `0x38` | `_accountService` | `AccountService` |
| `0x40` | `_frontServer` | `FrontServerIntegration` |
| `0x48` | `_gameServer` | `GameServerIntegration` |
| `0x50` | `_signalRouter` | `SignalRouter` |
| `0x58` | `_reconnectClientConfig` | `ReconnectingClientConfig` |
| `0x60` | `_uiPool` | `IUIObjectPool` |
| `0x68` | `_isTrackingGameConnection` | `bool` |
| `0x70` | `_activeModal` | `UIObject` |
| `0x78` | `_activeShowUIObject` | `ShowUIObject` |
| `0x80` | `_hasConnected` | `bool` |
| `0x84` | `_disconnectSequenceHandle` | `CoroutineHandle` |
| `0x88` | `_connectingModal` | `ShowUIObject` |
| `0x90` | `_reconnectingModal` | `ShowUIObject` |
| `0x98` | `_disconnectedModal` | `ShowUIObject` |
| `0xA0` | `_connectionIdleModal` | `ShowUIObject` |
| `0xA8` | `_servicesUnavailableModal` | `ShowUIObject` |
| `0xB0` | `_underMaintenanceModal` | `ShowUIObject` |

Tous les `ShowUIObject` pointent l'id `67`.

### 2.2 Méthodes

| Méthode | Rôle |
|---|---|
| `Create()` | abonnements |
| `Initialize()` | état initial |
| `Inject(IMenuDependenciesProvider)` | dépendances |
| `UpdateView(ConnectionStatus)` | choisit la modale |
| `ShowModal(ShowUIObject)` | masque l'ancienne, affiche la nouvelle |
| `HideExistingModal()` | libère `_activeModal` |
| `HideReconnectUI()` | cache les éléments de reconnexion |
| `OnConnectionStatusChanged(ConnectionStatusSignal)` | réagit au signal |
| `OnGameStateCleanedUp(SimulationShutdownReason)` | nettoyage |
| `OnModalReleased()` | remet `_activeModal` à `null` |
| `RetryLogin()` | nouvelle tentative |
| `DisconnectSequence()` | coroutine de déconnexion |
| `OnStartJoiningGame()` | passe en suivi de partie |
| `OnQuitApplication()` | sortie |
| `Release()` / `Destroy()` | nettoyage |

### 2.3 États et contexte

```csharp
public enum ConnectionStatus { Disconnected = 0, Connecting = 1, Connected = 2 }

public enum DisconnectContext { None = 0, Standard = 1, ServicesUnavailable = 2 }

public struct ConnectionStatusSignal
{
    public ConnectionStatus Status { get; }
    public DisconnectContext DisconnectContext { get; }
}
```

### 2.4 `ModalConfirmModel`

```csharp
public class ModalConfirmModel : ISerializableModel
{
    public LocalizedString Title;            // +0x10
    public LocalizedString Body;             // +0x18
    public LocalizedString ConfirmButtonText;// +0x20
    public LocalizedString CancelButtonText; // +0x28
    [SerializeReference] public IMeta Meta;  // +0x30
    public bool CloseOnConfirm;              // +0x38
    public bool CloseOnCancel;               // +0x39
    public CloseAction DefaultCloseAction;   // +0x3C

    internal class CountDownAutoCancel : IMeta { public int Duration; }
    internal class InvokeUnityEvent     : IMeta { public UnityEvent ConfirmEvent, CancelEvent; }
    internal class SendSignal           : IMeta { public string ConfirmCategory, ConfirmEvent, CancelCategory, CancelEvent; }
}
```

`ModalConfirmVM : UINavigationStackVM<ModalConfirmModel>, ISerializableModelReceiver` :

- `_title`, `_body`, `_bodyArg`, `_confirmButtonText`, `_cancelButtonText` (`+0x70`…`+0x90`) ;
- `CloseOnConfirm` `+0x98`, `ConfirmPerformed` `+0xA0`, `CancelPerformed` `+0xA8` ;
- `CloseAction { None = 0, Confirm = 1, Cancel = 2 }` ;
- `UpdateModel(ISerializableModel)` applique le modèle ;
- `StartCountdown(int)` permet l'auto-annulation (`CountDownAutoCancel`).

Le fait que ce soit un `UINavigationStackVM` implique que la modale **s'empile** et accepte le retour (`Back()`).

---

## 3. Séquence

```text
Create()
  → abonnements : ConnectionStatusSignal, SimulationShutdownReason, ReleaseEvent

OnConnectionStatusChanged(signal)
  → UpdateView(signal.Status)
        Disconnected :
            si DisconnectContext == ServicesUnavailable → _servicesUnavailableModal
            sinon                                        → _disconnectedModal
        Connecting   : _connectingModal  (ou _reconnectingModal si _hasConnected)
        Connected     : HideExistingModal(), _hasConnected = true

ShowModal(showUIObject)
  → HideExistingModal()
  → _activeModal = showUIObject.Show(_uiPool)
  → _activeShowUIObject = showUIObject

OnModalReleased()
  → _activeModal = null; _activeShowUIObject = null
```

`RetryLogin()` relance l'authentification ; `DisconnectSequence()` gère la transition de sortie (délai de remise en état).

---

## 4. Les six modales

| Champ | Situation |
|---|---|
| `_connectingModal` | première connexion au front |
| `_reconnectingModal` | reconnexion après une perte |
| `_disconnectedModal` | déconnexion standard |
| `_connectionIdleModal` | inactivité / timeout |
| `_servicesUnavailableModal` | services indisponibles |
| `_underMaintenanceModal` | maintenance |

Toutes utilisent le prefab `67` avec un `ModalConfirmModel` différent. `references.RefIds` du `ShowUIObject` transporte le modèle préconfiguré. C'est le mécanisme qui évite six prefabs.

---

## 5. Service jumeau : `UIGameConnectionStatus`

La connexion **en partie** est gérée par un second composant (`UIObject`, `IInjectGameDependencies`) :

| Champ | Type |
|---|---|
| `_signalRouter` | `SignalRouter` |
| `_reconnectClientConfig` | `ReconnectingClientConfig` |
| `_gameServerIntegration` | `GameServerIntegration` |
| `_uiPool` | `IUIObjectPool` |
| `_activeModal` | `UIObject` |
| `_reconnectingHandle` | `CoroutineHandle` |
| `_forceRetryCount` | `int` |
| `_delayedGameConnection` | `bool` |
| `_shortReconnectingModal` | `ShowUIObject` |
| `_longReconnectingModal` | `ShowUIObject` |
| `_gameConnectionActionDelayedModal` | `ShowUIObject` |
| `_connectionIdleModal` | `ShowUIObject` |

Il réagit aux signaux `GameConnectionLost`, `GameConnectionRestablished`, `GameConnectionActionReceiveDelayed`, `GameConnectionActionReceiveRestored` et utilise `ReconnectingClientConfig.ShortReconnectingTime` / `LongReconnectingTime` pour choisir entre la modale courte et longue.

`UIInGameContent` (HUD) contient aussi un indicateur de connexion, mais ce n'est pas le même service.

---

## 6. Recette de reconstruction

### 6.1 Machine à états de connexion

```csharp
public sealed class ConnectionModalService
{
    readonly UiPoolManager _pool;
    readonly Dictionary<ConnectionKey, ModalSpec> _specs = new();

    UiView _active;

    public void OnStatusChanged(ConnectionStatus status, DisconnectContext context)
    {
        var key = Resolve(status, context);
        if (_active != null && _currentKey == key) return;

        HideActive();

        if (key == ConnectionKey.None) return;

        var spec = _specs[key];
        _active = _pool.Take(UiId.ConnectionDialog, CanvasType.Menu);
        _active.UpdateModel(new ModalConfirmModel
        {
            Title             = spec.Title,
            Body              = spec.Body,
            ConfirmButtonText = spec.ConfirmText,
            CancelButtonText  = spec.CancelText,
            CloseOnConfirm    = spec.CloseOnConfirm,
            Meta              = spec.Meta,
        });
        _active.Initialize();
        _currentKey = key;
    }

    static ConnectionKey Resolve(ConnectionStatus status, DisconnectContext ctx) => status switch
    {
        ConnectionStatus.Connected   => ConnectionKey.None,
        ConnectionStatus.Connecting  => ConnectionKey.Connecting,
        ConnectionStatus.Disconnected when ctx == DisconnectContext.ServicesUnavailable
                                     => ConnectionKey.ServicesUnavailable,
        ConnectionStatus.Disconnected => ConnectionKey.Disconnected,
        _ => ConnectionKey.None,
    };

    void HideActive()
    {
        if (_active == null) return;
        _active.Release();
        _pool.Release(_active);
        _active = null;
        _currentKey = ConnectionKey.None;
    }
}
```

### 6.2 Règles

| Règle | Raison |
|---|---|
| un seul prefab, six modèles | évite six assets à maintenir |
| `ShowModal` masque **avant** d'afficher | le pool modal ne garde qu'un objet |
| `OnModalReleased` remet les références à `null` | évite une référence morte |
| `_hasConnected` distingue « connexion » et « reconnexion » | message différent |
| `ReconnectingClientConfig` règle la durée | courte vs longue selon le temps d'attente |

---

## 7. Points de panne

| Symptôme | Cause | Correctif |
|---|---|---|
| deux modales empilées | `HideExistingModal` non appelé | masquer avant d'afficher |
| modale qui ne se ferme pas | `OnModalReleased` non branché | vérifier `ReleaseEvent` |
| mauvais message de déconnexion | `DisconnectContext` ignoré | tester `ServicesUnavailable` |
| reconnexion affichée trop tard | `_hasConnected` faux | mettre à jour sur `Connected` |
| `MissingReferenceException` sur `_activeModal` | libération externe | passer par `HideExistingModal` |
| modale de maintenance jamais vue | `_underMaintenanceModal` non assigné | valider les six références |

---

## 8. Vérification

1. Les six `ShowUIObject` pointent l'id `67`.
2. Passer de `Connecting` à `Connected` libère la modale.
3. `Disconnected` + `ServicesUnavailable` affiche la modale « services indisponibles », pas la standard.
4. La modale est bien un `ModalConfirmVM` et accepte `Back()`.
5. `UIGameConnectionStatus` reste indépendant de `UILoginFlowController` (deux composants distincts).

---

## Liens

- Popups et dialogues : [10_uipopupcontroller_et_dialogues.md](10_uipopupcontroller_et_dialogues.md)
- Cycle de vie : [07_uilifecycleowner_et_viewmodels.md](07_uilifecycleowner_et_viewmodels.md)
- Navigation : [08_uimenucontroller_et_navigation.md](08_uimenucontroller_et_navigation.md)
- Services réseau : `Documentation/reseau_et_steam/`
