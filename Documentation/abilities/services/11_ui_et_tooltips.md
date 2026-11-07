# services/11 — UI, boutons et infobulles

**Namespace** : `Uncapped` (+ `Uncapped.UI` pour les VM liées). **État** : **complet**.

| Type | Champs (offset) | Rôle |
|---|---|---|
| `AbilityButtonAction` | `_slot`@0x70, `_mappedAbilityGroup`@0xB8, `_mappedCasters`@0xB0, `_abilityRepeatTimeElement`@0x178, `_abilityInputHandler`@0x180, `_buttonActivatedInfo`@0x188, `_signalRouter`@0x190, `_simulation`@0x198, `_globalConfig`@0x1A0, `_abilityRepeatTimeTable`@0x1A8, `_stateOverrides`@0x1B1 | bouton |
| `AbilityButtonStateOverrides` | `Interactable`@0x0, `Completed`@0x1 | état forcé |
| `AbilityTooltip` | `_abilityGroupNameText`@0x40, `_unitAbilityCasters`@0x58, coûts@0x90..0xB8, `_simulation`@0xE8, `_signalRouter`@0xF0 | infobulle |
| `TooltipUnitCasters` | `_unitImages`@0x20 (`MaxUnlocks = 3`) | unités lanceuses |
| `UnitAbilityCrispOutput` | — (`ApplyToAsIndex`) | sortie CRISP |
| `UnitAbilityPanel` | `MappedSlots` (`AbilityGroup[6]`)@0x18, `_attack`@0x20, `_holdPosition`@0x28, 6 boutons @0x30..0x44 | panneau |

---

## Comportement

### `AbilityButtonAction`

- `MapAbilityCasters(AbilityGroup, UnitSelectionSet)` : associe groupe + unités.
- `ProcessUpdate()` : met à jour cooldown/charges/ressources ; appelle
  `TryShowReadyHighlight(ArmyResources)` et `ShowNotEnoughResources()`.
- `PerformButtonDown`/`PerformButtonUp` → `_abilityInputHandler` :
  - `OnActivateAbilityInputAction` (`UnitSelector` `0x183BF7100`) ;
  - `OnAbilityRepeatCastChange` (`0x183BF7110`).
- `_stateOverrides` (`Nullable<AbilityButtonStateOverrides>`) force
  `Interactable`/`Completed` (objectifs/tutoriels).
- `SimFrameUpdated()` : rafraîchit l'état depuis les buffers de frame.

### `UnitAbilityPanel`

- `NumSlots = 6` ; `MappedSlots` mappe `Slot` → `AbilityGroup` ;
- `GetAbilityGroup(Slot)` / `GetAbilityGroup(AbilityButton)` / `IsValidButton` :
  implémentent `IAbilityGrid` ;
- `Awake`/`OnValidate` initialisent les boutons ; `SetUnitAbility(group, slot)`
  affecte un slot.

### `AbilityTooltip`

- `SetTooltipData(ShowAbilityTooltipSignal)` /
  `SetTooltipData(ShowAbilityTooltipSignalSimple)` : remplit l'UI ;
- `HideTooltip(HideAbilityTooltipSignal)` ;
- `Initialize`/`Release` s'abonnent aux signaux
  ([`../signals/`](../../signals/README.md)).

---

## Réimplémentation (bouton)

```csharp
public void PerformButtonAction(ButtonActivationInfo info)
{
    if (_mappedAbilityGroup == null) return;
    _abilityInputHandler.OnActivateAbilityInputAction(_slot, info);
}

public void ProcessUpdate()
{
    var config = GetMappedAbilityConfig();      // depuis le groupe
    bool ready = config.MetCost(_simulation.LocalResources, _armyId, out var cost)
                 && config.CanCast(_simulation.CurrentFrame, _entityId, _armyId);
    TryShowReadyHighlight(_simulation.LocalResources);
    if (!cost.HasEnoughPrimaryResource || !cost.HasEnoughSecondaryResource)
        ShowNotEnoughResources();
}
```

---

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_abilities_api.txt` |
| `IAbilityInputHandler` | prouvé | `0x183BF7100` |
| panneau 6 slots | prouvé | `NumSlots = 6` |
| signaux tooltip | prouvé | [`../signals/services/08`](../../signals/services/08_ui_navigation_tooltips_et_chargement.md) |

**État** : complet.

---

## Voir aussi

- [`../04_points_entree_et_extensions.md`](../04_points_entree_et_extensions.md)
- [`../signals/services/08_ui_navigation_tooltips_et_chargement.md`](../../signals/services/08_ui_navigation_tooltips_et_chargement.md)