# FSM `RGameSingleton` — comportement des états

**Niveau** : **prouvé** (désassemblage annoté) + **observé** (transitions).
**Sources** : `GameAssembly.dll`, `names_index.tsv`, `DiffableCs/RGame/Uncapped/RGameSingleton.cs`.
**Renvoi** : graphe de transitions et offsets détaillés dans
[`../02_cycle_de_vie_et_etats.md`](../02_cycle_de_vie_et_etats.md).

---

## 1. Rôle et frontière

`RGameSingleton` est une **machine à états** : chaque état est une classe
`FSMState<RGameSingleton>` avec `TransitionIn()`, `Update() -> FSMStatus`,
`TransitionOut()`. Le singleton possède un champ par état (`0x2B8`–`0x320`) ;
la machine appelle l'état courant à chaque `Update`.

`Update` retourne un `FSMStatus` : `Running` (rester) ou `Finished` (passer à
l'état suivant fixé par `TransitionOut`).

---

## 2. Flux global

```text
RGameInitialState
  ├─ ReplayFiles non vide  -> RGameReplayFileState
  ├─ ReplaySmokeTest       -> RGameReplaySmokeTestState
  ├─ AISmokeTest           -> RGameAiSmokeTestState
  ├─ Tutorial01/02 (FTUE)  -> RGameTutorial01State / ...
  └─ sinon                 -> RGameMainMenuState
RGameMainMenuState ─(signal)─> RGamePredictJoiningGameState -> RGameJoiningGameState
RGameJoiningGameState ─> RGameLoadingGameState ─> RGameLoadingGameUIState ─> RGameInGameState
RGameInGameState ─> RGamePostGameState ─> RGameJoiningGameState (rejouer) ou MainMenu
```

---

## 3. Comportement par état (méthode par méthode)

### 3.1 `RGameInitialState`

| Méthode | RVA | Comportement |
|---|---:|---|
| `TransitionIn` | `0x3DEC3C0` | appelle `RGameSingleton.Init()` (`0x3DE6B00`), lit `VariableRegister.Instance`, s'abonne (delegate `Combine`). |
| `Update` | `0x3DEC5A0` | `Simulation.ResetAll()` (`0x3E92380`) ; `VariableRegister.Instance.ResetReturningPlayerUserSettings()` ; `InitializeAudioMixer(AudioMixer)` ; `EstablishHotkeyRebindsFromVariableRegister()` ; `AutoSetQuality()` (`0x3CC7E10`) ; `HasFeatureFlag(FeatureUnlockBit)` ×3 ; journalise `-- [Account] - Checking to see if completed Tutorial: True/False` ; aiguille vers Tutorial/MainMenu/Replay. |
| `LoginResponseSuccess(LoginResponse)` | `0x3DEC240` | retire le handler (`Delegate.Remove`). |
| `ResetReturningPlayerUserSettings` | `0x3DECC90` | `ResetReturningPlayerUserSettings()` + `InitializeAudioMixer` + `EstablishHotkeyRebindsFromVariableRegister`. |

> `AutoSetQuality` écrit un `GraphicsPreset` ; `HasFeatureFlag` décide
> FTUE/Releases. Ces appels sont la **cause** des embranchements documentés
> dans `../02`.

### 3.2 `RGameMainMenuState`

| Méthode | RVA | Comportement |
|---|---:|---|
| `TransitionIn` | `0x3DECF20` | `UIMenuController.Initialize()` (`0x3D502F0`) ; abonne la navigation. |
| `Update` | `0x3DED2D0` | lit un `Nullable<int>` (mode) ; si vide, `InvalidOperationException_InvalidOperation_NoValue` (état d'attente). |
| `TransitionOut` | `0x3DED3F0` | `UIMenuController.Release()` (`0x3D50610`). |
| `OnPredictJoiningGame(PredictJoiningGameSignal)` | `0x3DED620` | écrit le mode en `[state+0x2C]`. |
| `OnJoiningGame(JoiningGameSignal)` | `0x3DED680` | écrit le mode en `[state+0x24]`. |
| `OnStartFTUE` | `0x8359E0` | force le FTUE. |
| `Simulation_GamePresentationStartedUIFlow` | `0x3DED260` | retour au menu si la présentation échoue. |

### 3.3 `RGamePredictJoiningGameState`

| Méthode | RVA | Comportement |
|---|---:|---|
| `TransitionIn` | `0x3DED710` | prépare la prédiction. |
| `Update` | `0x3DED8B0` | attend le `Nullable<int>` (mode) ; `NoValue` sinon. |
| `TransitionOut` | `0x3DED9D0` | — |
| `OnJoiningGame` | `0x3DEDB80` | fixe `[state+0x28]` (rejoint) et le mode. |
| `OnPredictJoiningGameFailed` | `0x2AF4420` | fixe l'échec → retour menu. |

### 3.4 `RGameJoiningGameState`

| Méthode | RVA | Comportement |
|---|---:|---|
| `TransitionIn` | `0x3DEDC10` | affiche l'écran de chargement (`ShowLoadingScreenSignal`). |
| `Update` | `0x3DEDC90` | attend `GameServerIntegration.HasActiveGameConnectionInfo()` (`0x3E50530`) **et** `GameInstanceState == 3`. |

### 3.5 `RGameLoadingGameState`

| Méthode | RVA | Comportement |
|---|---:|---|
| `TransitionIn` | `0x3DEDE00` | abonne `Simulation_GamePresentationStartedUIFlow`. |
| `TransitionOut` | `0x3DEE0C0` | — |
| `Simulation_GamePresentationStartedUIFlow` | `0x3DEE140` | passe à l'état UI de chargement. |
| `Simulation_SimulationShutdownUIFlow` | `0x3DEE1B0` | annule. |

### 3.6 `RGameLoadingGameUIState`

| Méthode | RVA | Comportement |
|---|---:|---|
| `TransitionIn` | `0x3DEE2D0` | `RGameSingleton.Simulation_GamePresentationStartedUIFlow()` (`0x3DE9060`). |
| `TransitionOut` | `0x3DEE570` | — |
| `OnLoadedGameUI` | `0x835950` | écrit `[singleton+0x20] = 1` (HUD prêt). |
| `Update` | `0x3DEE6B0` | passe à `RGameInGameState` quand `[+0x20]` est vrai et `UIManager[0x1B0] == 0`. |
| `Simulation_SimulationShutdownUIFlow` | `0x3DEE740` | annule. |

### 3.7 `RGameInGameState`

| Méthode | RVA | Comportement |
|---|---:|---|
| `TransitionIn` | `0x3DEE860` | active le HUD de partie. |
| `TransitionOut` | `0x3DEEA70` | désactive. |
| `Simulation_SimulationShutdownUIFlow` | `0x3DEEB20` | sort vers PostGame/MainMenu selon les args. |

### 3.8 `RGamePostGameState`

| Méthode | RVA | Comportement |
|---|---:|---|
| `TransitionIn` | `0x3DEEC00` | `UIPostGameController.Initialize()` (`0x3B79C50`) ; abonne le flow. |
| `Update` | `0x3DEEEC0` | attend la fin du flow post-game. |
| `TransitionOut` | `0x3DEEF70` | `UIPostGameController.Release(bool)` (`0x3B79E40`). |
| `UIPostGameFlow_OnEnd` | `0x3DEF0A0` | fin → JoiningGame. |
| `OnJoiningGame` | `0x3DEF110` | rejoint une nouvelle partie. |
| `Simulation_GamePresentationStartedUIFlow` | `0x3DEF170` | — |

### 3.9 États de replay et smoke tests

| Méthode | RVA | Comportement |
|---|---:|---|
| `RGameReplayFileState.TransitionIn` | `0x3DF48B0` | lit `VariableRegister.Instance.ReplayFiles`, `Path.Combine(streamingAssets, entry)`, `RunSmokeTestReplayUpdate(files)` (`0x3DEA020`), `RunCoroutine`. |
| `RGameReplayFileState.Update` | `0x3DF4B10` | `IsRunning(coroutine)` (`0x3B30CAA0`). |
| `RGameReplaySmokeTestState.TransitionIn` | `0x3DF4BD0` | construit `StreamingAssets/SmokeTestReplay`, `Directory.GetFiles(dir,"*.rep")`, log `Starting replay smoke test number of files: {0}`, `RunSmokeTestReplayUpdate`, `RunCoroutine`, `add_GamePresentationStartedEvent`. |
| `RGameReplaySmokeTestState.Update` | `0x3DF4F40` | `IsRunning(coroutine)`. |
| `RGameAiSmokeTestState.TransitionIn` | `0x3DF5000` | `RunCoroutine(RunAISmokeTestUpdate)`. |
| `RGameAiSmokeTestState.Update` | `0x3DF5790` | `IsRunning(coroutine)`. |
| `RGameAiSmokeTestState.GetTargetEnvironmentAISmokeTest` | `0x3DF50E0` | choisit l'environnement. |
| `RGameAiSmokeTestState.AISmokeTestTimeout` | `0x3DF5570` | timeout. |

---

## 4. Dépendances

| État | Dépend de |
|---|---|
| `Initial` | `RGameSingleton.Init`, `VariableRegister`, `FeatureToggles`, `Audio` |
| `MainMenu` | `UIMenuController`, `NavigationStack` |
| `Joining` | `GameServerIntegration.HasActiveGameConnectionInfo` |
| `LoadingUI` | `RGameSingleton.Simulation_GamePresentationStartedUIFlow`, HUD |
| `InGame` | `Simulation` (événements) |
| `PostGame` | `UIPostGameController` |
| `Replay*` | `Replay`, `RunSmokeTestReplayUpdate`, `CoroutineHandle` |

---

## 5. Points d'entrée

- **Ajouter un état** : une classe `FSMState<RGameSingleton>` + un champ dans
  le singleton + une transition dans le `TransitionOut` précédent (voir
  `../02` pour le graphe exact).
- **Forcer un état** : `AISmokeTest`, `ReplayFiles`, `ReplaySmokeTest`
  (variables/args prouvés).
- **Bloquer une transition** : le `Nullable<int>` de `MainMenu`/`PredictJoining`
  doit être renseigné, sinon l'`Update` lève.

---

## 6. Contraintes

1. **Le mode transite dans des `Nullable<int>`** (`+0x24`, `+0x28`, `+0x2C`) :
   un état ne peut avancer que si le handler `OnJoiningGame` /
   `OnPredictJoiningGame` l'a écrit.
2. **`Update` peut lever** (`InvalidOperationException`) si le `Nullable` est
   vide — c'est le mécanisme d'attente, pas un bug.
3. **`TransitionOut` fixe l'état suivant** ; ne pas modifier l'ordre sans
   mettre à jour le graphe (`../02`).

---

## 7. Exemples techniques

```csharp
enum FSMStatus { Running, Finished }

abstract class FSMState<T> {
    public abstract void TransitionIn();
    public abstract FSMStatus Update();
    public abstract void TransitionOut();
}

// Exemple : JoiningGameState
class RGameJoiningGameState : FSMState<RGameSingleton> {
    public override void TransitionIn() { /* ShowLoadingScreenSignal */ }
    public override FSMStatus Update() {
        bool ok = gameplay.GameServer.HasActiveGameConnectionInfo()
                  && gameplay.GameInstanceState == 3;
        return ok ? FSMStatus.Finished : FSMStatus.Running;
    }
    public override void TransitionOut() { /* fixe l'état suivant */ }
}
```

**Réimplémentation** : garder le pattern `TransitionIn/Update/TransitionOut` et
le `Nullable<int>` de mode ; recâbler les abonnements d'événements dans
`TransitionIn` et les libérer dans `TransitionOut`.

---

## 8. Preuves

| Affirmation | Preuve |
|---|---|
| Comportement de chaque méthode | `il2cpp_disasm.py` sur les RVA du tableau |
| Noms/signatures | `names_index.tsv` |
| Graphe de transitions | [`../02_cycle_de_vie_et_etats.md`](../02_cycle_de_vie_et_etats.md) |

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python il2cpp_disasm.py 0x3dec5a0 0x3ded2d0 0x3dec90 0x3df4bd0
```