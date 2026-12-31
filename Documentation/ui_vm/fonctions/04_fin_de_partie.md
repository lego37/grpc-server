# fonctions/04 — Fin de partie (`UIGameCompletedContent`)

**Rôle** : prouver le pilotage de la fin de partie côté UI.
**État** : **complet**.

---

## 1. Rôle

`UIGameCompletedContent` (`MonoBehaviour`) affiche l'écran win/loss de fin de
partie et **arrête la simulation**.

## 2. Champs

| Offset | Champ |
|---:|---|
| `0x20` | `isWinner` |
| `0x18` | `waitTime` |
| `0x38` | `_endGamePopupDelayDuration` |
| `0x3C` | `_endGamePopupDisplayTime` |
| `0x40` | `_gameCompleteWinUIView` (`AssetReference`) |
| `0x48` | `_gameCompleteLossUIView` (`AssetReference`) |
| `0x50` | `_endGameContinueButton` |
| `0x58` | `_fadeOutPopupCoroutine` |
| `0x5C` | `_endGameCoroutine` |
| `0x60` | `_uiViewObject` (`AsyncOperationHandle<GameObject>`) |
| `0x80` | `_simulation` (`Simulation`) |
| `0x88` | `_serviceManager` (`ServiceManager`) |
| `0x90` | `_endGameResponseReceived` |
| `0x94` | `_shutdownReason` (`SimulationShutdownReason`) |
| `0x98` | `_signalRouter` |
| `0xA0` | `_matchData` (`MatchDataManager`) |

## 3. Coroutines

```text
Coroutine_EndSimulation(float waitTime)     -> arrêt de la simulation
Coroutine_DisplayPopup(bool isWinner)       -> UI win/loss
```

Charge l'UI View via `AsyncOperationHandle<GameObject>` (Addressables), avec
un délai (`_endGamePopupDelayDuration`) et une durée d'affichage
(`_endGamePopupDisplayTime`). `_endGameContinueButton` ferme l'écran.

## 4. Réimplémentation

```csharp
private IEnumerator<float> Coroutine_EndSimulation(float waitTime)
{
    yield return Timing.WaitForSeconds(waitTime);
    _simulation.Shutdown(_shutdownReason);
}

private IEnumerator<float> Coroutine_DisplayPopup(bool isWinner)
{
    yield return Timing.WaitForSeconds(_endGamePopupDelayDuration);
    var prefab = isWinner ? _gameCompleteWinUIView : _gameCompleteLossUIView;
    _uiViewObject = Addressables.InstantiateAsync(prefab);
    yield return _uiViewObject;
    // afficher _endGamePopupDisplayTime puis fermer via _endGameContinueButton
}
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_uivm_api.txt` |
| coroutines | prouvé | classes `d__18`/`d__21` |
| arrêt de simulation | prouvé | `_simulation`@`0x80` + coroutine |

**État** : complet.

---

## 6. Voir aussi

- [`../12_composants_ui_et_accessors.md`](../12_composants_ui_et_accessors.md)
- [`../services/05_composants_et_accessors.md`](../services/05_composants_et_accessors.md)