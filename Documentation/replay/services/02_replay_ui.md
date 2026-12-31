# services/02 — Replay UI et spectateurs (1)

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 1.

| Type | Base | Champs (offset) | Méthodes |
|---|---|---|---|
| `UIObserverContent` | `MonoBehaviour, IInjectGameDependencies` | `_spectatorCount`@`0x20` (`TMP_Text`), `_observerObject`@`0x28` (`GameObject`), `_gameServerIntegration`@`0x30` | `Inject` `0x183B76DA0`, `UpdateSpectatorCount` `0x183B76E60` |

## Comportement prouvé

- `Inject(IGameDependenciesProvider)` (`0x183B76DA0`) récupère
  `GameServerIntegration`.
- `UpdateSpectatorCount()` (`0x183B76E60`) formate `"{0}"` (`0x186B51450`) et
  appelle `TMP_Text.SetText` (`0x184D95270`).

## Types liés (déjà documentés)

`UIInGameReplayController` (overlay replay, `SpectatedPlayerOption`,
`LiveState`) : voir [`../02_replay_ui.md`](../02_replay_ui.md) et
[`../../RGame/09_replay.md`](../../RGame/09_replay.md).

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs `UIObserverContent` | prouvé | `_dis_replay` / source |
| `UpdateSpectatorCount` | prouvé | `0x183B76E60` |
| `"{0}"` + `SetText` | prouvé | `0x186B51450` / `0x184D95270` |

**État** : complet.

---

## Voir aussi

- [`../02_replay_ui.md`](../02_replay_ui.md)