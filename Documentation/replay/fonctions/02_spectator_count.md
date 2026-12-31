# fonctions/02 — `UIObserverContent.UpdateSpectatorCount`

**Rôle** : prouver la mise à jour du compteur de spectateurs.
**État** : **complet**.

---

## 1. Signatures

```csharp
void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider deps);  // 0x183B76DA0
public void UpdateSpectatorCount();                                          // 0x183B76E60
```

## 2. Comportement prouvé

```text
UpdateSpectatorCount :
1. format "{0}"             (0x186B51450)
2. lit le nombre de spectateurs via GameServerIntegration (+0x30)
3. TMP_Text.SetText("{0}", count)   (0x184D95270)
```

## 3. Réimplémentation

```csharp
void IInjectGameDependencies.Inject(IGameDependenciesProvider deps)
{
    _gameServerIntegration = deps.GameServerIntegration;   // 0x30
}

public void UpdateSpectatorCount()
{
    _spectatorCount.SetText("{0}", _gameServerIntegration.SpectatorCount);
    // _observerObject (0x28) : affiché si des spectateurs sont présents
}
```

## 4. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Inject` | prouvé | `0x183B76DA0` |
| `UpdateSpectatorCount` | prouvé | `0x183B76E60` |
| `"{0}"` + `SetText` | prouvé | `0x186B51450` / `0x184D95270` |

**État** : complet.

---

## 5. Voir aussi

- [`../02_replay_ui.md`](../02_replay_ui.md)
- [`../services/02_replay_ui.md`](../services/02_replay_ui.md)