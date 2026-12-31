# services/03 — Entrées, bindings et colliders (7)

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 7.

| Type | Genre | Champs (offset) | Rôle |
|---|---|---|---|
| `InputActionElement` | class | `Name`@`0x18`, `InputAction`@`0x20` (`InputActionReference`) | action d'entrée |
| `InputActionBindingPair` | struct | `InputActionIntKey`@`0x0`, `BindingIndex`@`0x4` | action + index de binding |
| `SignalInputAction` | class | `StreamId`@`0x10`, `InputAction`@`0x18`, `_stream`@`0x20` | entrée → `SignalStream` |
| `SignalInputSubscriber` | class | — | `IPlayerInputSubscriber` |
| `BindButtonToInputAction` | class | `_button`@`0x50`, `_canShowHighlight`@`0x58`, `_optionalHighlightBehaviour`@`0x60` | bouton → action |
| `ColliderFilter` | class | `_collider`@`0x10`, `_flags`@`0x18` | masque d'usage collider |
| `ColliderFilterComponent` | class | `ColliderFilters`@`0x20` | liste de filtres |

## `SignalInputAction`

```csharp
public void Subscribe();    // 0x183B7EF50
public void Unsubscribe();  // 0x183B7F020
```

Lie `InputActionReference.performed` à un `SignalStream` identifié par
`StreamId`.

## `SignalInputSubscriber`

`IPlayerInputSubscriber.SubscribeInputActions(PlayerInputHandler)`
(`0x183B7F280`), `UnsubscribeInputActions(PlayerInputHandler)`
(`0x183B7F3B0`).

## `BindButtonToInputAction`

`BindButtonToInputAction : AbstractBindButtonToInputAction, IHighlightDataProvider`
(`[RequireComponent(typeof(Button))]`). `RegisterButtonActionListener`
(`0x183E9A940`), `PerformButtonDown` (`0x183E9AC00`), `PerformButtonUp`
(`0x183E9AC30`).

## `ColliderFilter`

```csharp
[Flags]
internal enum Flags { None=0, Click=1, Drag=2, MeleeVfx=4, RangedVfx=8, ImpactVfx=16 }
public const Flags AllFlags = 15;   // Click|Drag|MeleeVfx|RangedVfx
```

Getters : `get_Collider` (`0x180717FA0`), `get_ColliderFlags` (`0x1806F9DB0`).

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `SignalInputAction` | prouvé | `0x183B7EF50` / `0x183B7F020` |
| `SignalInputSubscriber` | prouvé | `0x183B7F280` / `0x183B7F3B0` |
| `BindButtonToInputAction` | prouvé | `0x183E9AC00` / `0x183E9AC30` |
| `ColliderFilter.Flags` | prouvé | `ColliderFilter.cs` |

**État** : complet.

---

## Voir aussi

- [`../03_entrees_et_bindings.md`](../03_entrees_et_bindings.md)