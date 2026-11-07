# services/08 — Popups ciblés

**Namespace** : `Uncapped.ObjectiveFramework`. **État** : **complet**.

| Type | Champs / signature | Rôle |
|---|---|---|
| `TargetPopupUIDefinition` | — | définition (asset) |
| `TargetedPopupUIProperties` (struct) | — | propriétés d'instanciation |
| `TargetedPopupUIDependencies` | — | caméras/pools |
| `TargetedPopupUIBase` | — | base (`KeepAlive`, `Release`) |
| `TargetedPopupUITrigger` | — | base des triggers (`Init`, `Release`, `TriggerPopup`) |
| `FocusFirePopupUI` | `_unitsInvolved`@0xA0, `_refAbility`@0xA8, `_unitIdRemoveCache`@0xB0 | popup focus fire |
| `FocusFirePopupUITrigger` | `ReferenceAbility`@0x60 | déclencheur |
| `GuardianShieldPopupUI` | (core) | popup bouclier |
| `GuardianShieldPopupUITrigger` | `_hqId`@0x60, `_unitInDeck`@0x64 | déclencheur |
| `ReleasePopup` | `_instance`@0x10, `_updatePosition`@0x30, `_worldCamera`@0x38, `_uiCamera`@0x40, `_follow`@0x48, `_rectTransform`@0x50, `_definition`@0x58, `_popupText`@0x60 | suivi d'un popup |

---

## Comportement

- `TargetedPopupUITrigger.TriggerPopup()` instancie un popup et le positionne
  sur une cible ; `Init(TargetedPopupUIDependencies)` reçoit les caméras.
- `FocusFirePopupUI` suit les unités impliquées (`_unitsInvolved`) et
  `KeepAlive()` maintient le popup tant que des unités sont concernées.
- `GuardianShieldPopupUITrigger` n'affiche le popup que si le bouclier du HQ
  est dans le deck (`_unitInDeck`).
- `ReleasePopup.Follow(uiCamera, worldCamera, popup, target, canvas)` met à
  jour la position chaque frame.

## Réimplémentation

```csharp
public class TargetedPopupUITrigger : ScriptableObject
{
    public virtual void Init(TargetedPopupUIDependencies deps) { }
    public virtual void Release() { }
    public virtual void TriggerPopup() { /* instancie + Follow */ }
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_objectives_api.txt` |
| `FocusFirePopupUI._refAbility` | prouvé | `IntKey<Ability>` |
| `ReleasePopup.Follow` | prouvé | signature |

**État** : complet.

---

## Voir aussi

- [`../13_ui_et_popups.md`](../13_ui_et_popups.md)
- [`../services/07_ui_objective.md`](07_ui_objective.md)