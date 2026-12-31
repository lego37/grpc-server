# 05 — Pièges et limites

**Rôle** : erreurs vérifiées et limites explicites.

---

## 1. Pièges de lecture

| Piège | Réalité prouvée | Parade |
|---|---|---|
| `GetScaledValue` est toujours log | en slo-mo avec flag, c'est linéaire | vérifier `UseTruePlaybackScalingInSloMo` |
| `LogScalar` peut valoir 0 | borné `[Range(0.05, 1)]` | ne pas mettre 0 |
| une seule échelle pour tout | 5 `SpectatorPlaybackScalar` indépendants | régler chaque canal |
| la vitesse dépasse les bornes | `MinPlaybackSpeed`/`MaxPlaybackSpeed` | clamper |

## 2. Pièges de sélection / caméra

| Piège | Détail |
|---|---|
| `SpectatedPlayerOption` est public | c'est une classe **imbriquée privée** |
| comparer par référence | c'est un record : utiliser `Equals`/`op_Equality` |
| `LiveState` = état du jeu | c'est l'état de **lecture** du replay (retard) |
| la caméra suit la cible instantanément | `Min/MaxSecondsToTween` + `SecondsToLookAhead` lissent |
| `PeekFrame` renvoie la position | il renvoie `bool` avec `out Vector3` |

## 3. Pièges UI

| Piège | Détail |
|---|---|
| `ReplayUI` est une classe | c'est un **champ** `ShowUIObject<UIInGameReplayController>` |
| `UIObserverContent` affiche toujours | dépend du nombre de spectateurs |
| oublier l'injection | `IInjectGameDependencies.Inject` doit avoir rempli `_gameServerIntegration` |

## 4. Limites explicites

| Limite | Détail | Renvoi |
|---|---|---|
| format `.rep` | hors périmètre | [`../HDRP/10_replays.md`](../HDRP/10_replays.md) |
| `Replay`/`ReplayFrameAllocator` | déjà documentés | [`../RGame/09_replay.md`](../RGame/09_replay.md) |
| rendu visuel Unity 6 | hors périmètre | `unity/REPLAY_FR.md` |
| corps `RGame.dll` | stubs | désassembler |

## 5. Voir aussi

- [`01_spectateur.md`](01_spectateur.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)