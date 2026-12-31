# services/04 — Connexion, matchmaking et prédiction (7 types)

**Namespace** : `Uncapped.Signals`.
**État** : **complet**.
Format : `Classe.Méthode` (`0xVA` de la méthode porteuse).

---

## 1. `GameConnectionLost`

- **Champs** : vide.
- **Post** : `GameServerIntegration.CleanupServiceConnection()` (`0x183E4DC50`).
- **Add** : `ConcedeFlowUIController.IInitializeHandler.Initialize()` (`0x183B43590`),
  `UIGameConnectionStatus.OnStartJoiningGame()` (`0x183C896B0`).
- **Rmv** : `ConcedeFlowUIController.IReleaseHandler.Release()` (`0x183B43E40`),
  `UIGameConnectionStatus.OnGameStateCleanedUp(SimulationShutdownReason)` (`0x183C899D0`).
- **Note** : perte de la connexion de partie ; l'UI de connexion et l'écran de
  concession l'écoutent.

## 2. `GameConnectionRestablished`

- **Champs** : vide.
- **Post** : `GameServerIntegration.ProcessJoinedGame(Error, JoinedGame)` (`0x183E506B0`).
- **Add / Rmv** : `UIGameConnectionStatus` (`0x183C896B0` / `0x183C899D0`).
- **Note** : rétablissement confirmé par un `JoinedGame` serveur.

## 3. `GameConnectionActionReceiveDelayed`

- **Champs** : vide.
- **Post** : `GameServerIntegration.UpdateConnectionDelayStatus()` (`0x183E4E280`).
- **Add / Rmv** : `UIGameConnectionStatus` (`0x183C896B0` / `0x183C899D0`).
- **Note** : les actions serveur arrivent en retard ; affiché par l'UI de
  connexion.

## 4. `GameConnectionActionReceiveRestored`

- **Champs** : vide.
- **Post** : `GameServerIntegration.UpdateConnectionDelayStatus()` (`0x183E4E280`),
  `GameServerIntegration.CleanupGameState(SimulationShutdownReason, bool)` (`0x183E51BA0`).
- **Add / Rmv** : `UIGameConnectionStatus` (`0x183C896B0` / `0x183C899D0`).

## 5. `JoiningGameSignal`

- **Champs** : `GameMode GameMode` @0x0.
- **Post** :
  `FriendVM.OnSpectate()` (`0x183D025C0`),
  `UIMainMenuEntryPopupFlow.OnSucceededToJoinGame(GameData, GameConnectionInfo)` (`0x183D09340`),
  `FrontServerIntegration.ProcessCreateGameResponse(CreateGameResponse, Error)` (`0x183E38E30`),
  `FrontServerIntegration.ProcessMatchmakingGameFound(MatchmakingGameFoundNotification, Error)` (`0x183E38F70`),
  `FrontServerIntegration.ProcessMessage(FrontClientConsumer)` (`0x183E39E60`),
  `FrontServerIntegration.ProcessCustomGameCreatedNotification(CustomGameCreatedNotification, Error)` (`0x183E40410`).
- **Add** : `RGameMainMenuState.TransitionIn()` (`0x183DECF20`),
  `RGamePredictJoiningGameState.TransitionIn()` (`0x183DED710`),
  `RGamePostGameState.TransitionIn()` (`0x183DEEC00`).
- **Rmv** : mêmes états, `TransitionOut()` (`0x183DED3F0`, `0x183DED9D0`, `0x183DEEF70`).
- **Note** : **6 producteurs différents** convergent (matchmaking, création,
  lobby custom, spectate, message front) ; la FSM de `RGameSingleton` écoute.

## 6. `PredictJoiningGameSignal`

- **Champs** : `GameMode GameMode` @0x0.
- **Post** : `CustomGameLobbyManager.PredictTryingToEnterGame()` (`0x183CAEDE0`).
- **Add** : `RGameMainMenuState.TransitionIn()` (`0x183DECF20`).
- **Rmv** : `RGameMainMenuState.TransitionOut()` (`0x183DED3F0`).
- **Note** : prédiction optimiste côté client (le lobby custom affiche l'état
  « entre » sans attendre le serveur).

## 7. `PredictJoiningGameFailedSignal`

- **Champs** : vide.
- **Post** :
  `CustomGameLobbyManager.LeaveLobby(bool)` (`0x183CAB820`),
  `CustomGameLobbyManager.OnLobbyCreated(Error)` (`0x183CAC770`),
  `CustomGameLobbyManager.OnLobbyClosed(LobbyCloseType)` (`0x183CACF90`),
  `CustomGameLobbyManager.OnCustomGameCreated(Error)` (`0x183CAD040`),
  `CustomGameLobbyManager.ValidateActionsAndPredictNewState(List<LobbyStateUpdateAction>, List<LobbyStateUpdateAction>)` (`0x183CAD7C0`),
  `CustomGameLobbyManager.PredictEnterGameFailed()` (`0x183CAEE70`).
- **Add** : `RGamePredictJoiningGameState.TransitionIn()` (`0x183DED710`).
- **Rmv** : `RGamePredictJoiningGameState.TransitionOut()` (`0x183DED9D0`).
- **Note** : annule la prédiction ; six chemins d'échec (serveur, timeout,
  fermeture de lobby, validation).

---

## Réimplémentation (code propre)

```csharp
public readonly struct JoiningGameSignal { public readonly GameMode GameMode; }
public readonly struct PredictJoiningGameSignal { public readonly GameMode GameMode; }
public readonly struct GameConnectionLost { }
public readonly struct GameConnectionRestablished { }
public readonly struct GameConnectionActionReceiveDelayed { }
public readonly struct GameConnectionActionReceiveRestored { }
public readonly struct PredictJoiningGameFailedSignal { }
```

Câblage : `GameServerIntegration.UpdateConnectionDelayStatus()` poste
`Delayed`/`Restored` selon l'état ; `UIGameConnectionStatus.OnStartJoiningGame()`
s'abonne aux quatre signaux de connexion.

---

## Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| 6 producteurs de `JoiningGameSignal` | prouvé | `_signals_map.tsv` |
| `UpdateConnectionDelayStatus` poste les 2 signaux de délai | prouvé | `0x183E4E280` (2 entrées) |
| champs | prouvé | `DiffableCs` |

État : **complet**.

---

## Voir aussi

- [`../03_dependances.md`](../03_dependances.md)
- [`../fonctions/04_carte_producteurs_consommateurs.md`](../fonctions/04_carte_producteurs_consommateurs.md)
- [`../reseau_et_steam/`](../../reseau_et_steam/README.md) (transport front/game)