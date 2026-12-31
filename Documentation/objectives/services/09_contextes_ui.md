# services/09 — Contextes UI

**Namespace** : `Uncapped.ObjectiveFramework`. **État** : **complet**.

| Type | Champs | Rôle |
|---|---|---|
| `IContextValue` | — | interface marqueur |
| `IObjectiveContextProvider` | `LocStringArgsContext`, `UIFloatingKeyboardContext`, `UIFocusContext`, `WorldFocusContext` | fournit les 4 contextes |
| `UIFocusContextValue` (struct) | — | focus d'un élément UI |
| `UIFocusContextValues` | — | liste de focus |
| `WorldFocusContextValue` | — | focus monde |
| `UIFloatingKeyboardContextValue` | — | clavier flottant |
| `LocStringArgsContextValue` | `Variables`@0x10 | arguments de localisation |

---

## Comportement

- `ObjectiveOwner` implémente `IObjectiveContextProvider` et expose les 4
  contextes (`+0x108..+0x120`).
- `UIFocusContextValues` est passé à `ObjectiveUIController.StartFocus(...)` ;
  il décrit les éléments à mettre en avant (RectTransform, offset).
- `WorldFocusContextValue` décrit une cible dans le monde (position).
- `UIFloatingKeyboardContextValue` est passé à
  `RGameObjectiveUIController.DisplayKeyboardOnDefaultBinding(...)`.
- `LocStringArgsContextValue.Variables` : `List<KeyValuePair<string, IVariable>>`
  pour substituer des variables dans une `LocalizedString`.
- `ObjectiveExtensions.RefreshIContextValue(...)` met à jour un contexte à
  partir des conditions.

## Réimplémentation

```csharp
public interface IObjectiveContextProvider
{
    UIFocusContextValues UIFocusContext { get; }
    WorldFocusContextValue WorldFocusContext { get; }
    UIFloatingKeyboardContextValue UIFloatingKeyboardContext { get; }
    LocStringArgsContextValue LocStringArgsContext { get; }
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| 4 contextes exposés | prouvé | `IObjectiveContextProvider` |
| `LocStringArgsContextValue.Variables` `+0x10` | prouvé | `_objectives_api.txt` |
| `StartFocus` (`0x183AEE2E0`) | prouvé | désassemblage `EnterObjective` |

**État** : complet.

---

## Voir aussi

- [`../13_ui_et_popups.md`](../13_ui_et_popups.md)
- [`../11_cycle_de_vie_objectif.md`](../11_cycle_de_vie_objectif.md)