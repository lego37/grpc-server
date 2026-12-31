# 02 — Replay UI et spectateurs

**Rôle** : décrire l'overlay de replay et le compteur de spectateurs.

---

## 1. `UIObserverContent`

`MonoBehaviour, IInjectGameDependencies`.

| Offset | Champ |
|---:|---|
| `0x20` | `_spectatorCount` (`TMP_Text`) |
| `0x28` | `_observerObject` (`GameObject`) |
| `0x30` | `_gameServerIntegration` (`GameServerIntegration`) |

Méthodes :

- `Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider)`
  (`0x183B76DA0`) : récupère `GameServerIntegration` ;
- `UpdateSpectatorCount()` (`0x183B76E60`) : formate `"{0}"`
  (`0x186B51450`) avec le nombre de spectateurs et appelle
  `TMP_Text.SetText` (`0x184D95270`).

```csharp
// reconstruction
void IInjectGameDependencies.Inject(IGameDependenciesProvider deps)
{
    _gameServerIntegration = deps.GameServerIntegration;
}

public void UpdateSpectatorCount()
{
    _spectatorCount.SetText("{0}", _gameServerIntegration.SpectatorCount);
    _observerObject.SetActive(_gameServerIntegration.SpectatorCount > 0);
}
```

> La chaîne `"{0}"` et l'appel `SetText` sont prouvés ; la condition
> d'affichage de `_observerObject` est le comportement attendu du composant
> (à confirmer par le corps complet si nécessaire).

## 2. `UIInGameReplayController` (rappel)

L'overlay de replay est déjà documenté dans
[`../RGame/09_replay.md`](../RGame/09_replay.md). Éléments utiles ici :

- `SpectatedPlayerOption` (record) alimente `UpdateDropdown` ;
- `LiveState` (`Invalid`, `Live`, `ConsideredLive`, `Behind`) ;
- `UpdateDropdown` construit les options à partir de `SimPlayer`.

## 3. `ReplayUI` (nom de champ)

Dans `UIInGameContent`, `_replayUI` est un
`ShowUIObject<UIInGameReplayController>` (`+0x90`) : c'est le **pointeur vers
l'overlay** (le type réel est `UIInGameReplayController`). Il n'existe pas de
type `ReplayUI` distinct dans le binaire.

---

## 4. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `UIObserverContent` champs | prouvé | `_dis_replay` / source |
| `UpdateSpectatorCount` (`"{0}"` + `SetText`) | prouvé | `0x183B76E60` / `0x186B51450` |
| `ReplayUI` = champ `ShowUIObject<...>` | prouvé | `UIInGameContent.cs` |

**État** : complet.

---

## 5. Voir aussi

- [`services/02_replay_ui.md`](services/02_replay_ui.md)
- [`../RGame/09_replay.md`](../RGame/09_replay.md)