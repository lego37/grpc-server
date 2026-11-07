# services/08 — Commandes et entrées

**Namespace** : `Uncapped`. **État** : **complet**.

| Type | Champs (offset) | Rôle |
|---|---|---|
| `CasterInputResult` | `Command`@0x0, `ContinueCasting`@0x8, `AbilityGroup`@0x10, `IsHoveringOverUnit`@0x18 | résultat d'un caster |
| `ExecuteTargetGroundCommand` | `CastersByType`@0x10, `Position`@0x18, `Queued`@0x24, `_mapPerspective`@0x28 | commande sol |
| `ExecuteTargetUnitCommand` | `CastersByType`@0x10, `TargetId`@0x18, `Queued`@0x1C, `IsFocusFire`@0x1D, `IsStickyPriorityTarget`@0x1E | commande unité |
| `IExecuteAbilityCommand` | interface `CastersByType`, `Queued` | contrat de commande |
| `IAbilityInputHandler` | `OnActivateAbilityInputAction`, `OnAbilityRepeatCastChange` | entrée → cast |
| `IAbilityGrid` | `GetAbilityGroup(AbilityButton)`, `IsValidButton(AbilityButton)` | mapping bouton → groupe |
| `ICreateUnitDeckAbility` | `EntityConfig` | unité de deck |

---

## Comportement

### `CasterInputResult`

Résultat retourné par chaque `ProcessMapInput`/`ProcessPointerInput` :

```csharp
public readonly struct CasterInputResult
{
    public readonly ICommand Command;         // +0x0
    public readonly bool ContinueCasting;     // +0x8
    public readonly AbilityGroup AbilityGroup;// +0x10
    public readonly bool IsHoveringOverUnit;  // +0x18
}
```

`UnitSelector` examine `Command` (non nul = cast produit) et `ContinueCasting`
(garder le caster actif).

### `ExecuteTargetUnitCommand` → proto

`ToProto()` produit `GamePb.InputAction` avec :
- `executeCommand` (oneof, champ 1) → `TargetUnitCommandData` :
  `targetEntityId` 1, `isFocusFire` 2, `isStickyPriorityTarget` 3.

### `ExecuteTargetGroundCommand` → proto

`ToProto()` → `TargetGroundCommandData` : `position` 1.

### `IAbilityInputHandler`

Implémenté par `UnitSelector` (`0x183BF7100`, `0x183BF7110`) : appelé par
`AbilityButtonAction` (`OnActivateAbilityInputAction`).

### `IAbilityGrid`

Implémenté par `UnitAbilityPanel` (`GetAbilityGroup(Slot)` /
`GetAbilityGroup(AbilityButton)` / `IsValidButton`). Fournit le `AbilityGroup`
pour un bouton.

---

## Réimplémentation

```csharp
public readonly struct CasterInputResult
{
    public readonly ICommand Command;
    public readonly bool ContinueCasting;
    public readonly AbilityGroup AbilityGroup;
    public readonly bool IsHoveringOverUnit;
}

public sealed class ExecuteTargetUnitCommand : ICommand, IExecuteAbilityCommand
{
    public IEnumerable<ExecuteCommandEntityTypeData> CastersByType { get; }
    public uint TargetId { get; }
    public bool Queued { get; }
    public bool IsFocusFire { get; }
    public bool IsStickyPriorityTarget { get; }
    public InputAction ToProto() => new InputAction { ExecuteCommand = new ExecuteCommand { /* ... */ } };
}
```

---

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_abilities_api.txt` |
| `IAbilityInputHandler` sur `UnitSelector` | prouvé | `0x183BF7100` |
| proto commandes | prouvé | `_abilities_protos.txt` |

**État** : complet.

---

## Voir aussi

- [`05_ciblage_et_contraintes.md`](05_ciblage_et_contraintes.md)
- [`../02_flux_execution.md`](../02_flux_execution.md) §6
- [`../annexes/protos.md`](../annexes/protos.md)