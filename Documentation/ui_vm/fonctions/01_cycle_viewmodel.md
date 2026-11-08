# fonctions/01 — Cycle de vie d'un ViewModel

**Rôle** : prouver le cycle d'un VM.
**État** : **complet**.

---

## 1. Méthodes

| Méthode | Rôle | Preuve |
|---|---|---|
| `Initialize()` | init (abonnements) | `_uivm_api.txt` |
| `Inject(IMenuDependenciesProvider)` / `Inject(IGameDependenciesProvider)` | injection | `_uivm_api.txt` |
| `RefreshViewModel()` | pousser l'état vers les vues | `_uivm_api.txt` |
| `Release()` | désabonnement | `_uivm_api.txt` |

## 2. Séquence

```text
écran ouvert
  -> VM.Initialize()
  -> VM.Inject(deps)
  -> VM.RefreshViewModel()
  -> (models changent) -> VM.RefreshViewModel()
écran fermé
  -> VM.Release()
```

## 3. Exemples réels

- `ActiveBindingHotkeyVM` : `Initialize`, `Inject`, `RefreshViewModel`,
  `Release`, `DeactivateHotkeyBindPrompt`, co. `DoBindingWhenReady`.
- `InGamePlayerProfileVM` : `Inject` **menu** et **jeu**.
- `ProvingGroundsButtonVM` : `Initialize`, `Inject`,
  `OnProvingGroundsButtonClicked`, `RefreshViewModel`, `Release`.
- `HotkeyBindingResultVM` : `Initialize`, `Inject`, `RefreshViewModel`,
  `Release`, co. `StartCountdown`.
- `TimerBoolVM` : `TriggerActivation`, `TriggerCompletion`,
  `get_IsActiveValue`.

## 4. Réimplémentation

```csharp
public class MyVm : ViewModel
{
    public void Initialize() { }
    public void Inject(IMenuDependenciesProvider d) { _router = d.SignalRouter; }
    protected override void RefreshViewModel() { /* ... */ }
    public void Release() { /* désabonner */ }
}
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| cycle | prouvé | `_uivm_api.txt` |
| injections doubles | prouvé | `InGamePlayerProfileVM` |
| coroutines | prouvé | classes `d__N` |

**État** : complet.

---

## 6. Voir aussi

- [`../09_viewmodels.md`](../09_viewmodels.md)
- [`../services/01_viewmodels.md`](../services/01_viewmodels.md)