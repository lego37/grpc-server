# 03 — Entrées, bindings et colliders

**Rôle** : décrire les types d'entrée restants.

---

## 1. `InputActionElement`

| Offset | Champ |
|---:|---|
| `0x18` | `Name` (string) |
| `0x20` | `InputAction` (`InputActionReference`) |

`IntegerElement` : décrit une action d'entrée (`InputActionReference` Unity
Input System), indexée par `IntKey<InputActionElement>`. `GetName()`.

## 2. `InputActionBindingPair`

| Offset | Champ |
|---:|---|
| `0x0` | `InputActionIntKey` (`IntKey<InputActionElement>`) |
| `0x4` | `BindingIndex` (int) |

Associe une action à un **index de binding** (quelle touche de son
`InputActionReference`).

## 3. `SignalInputAction`

| Offset | Champ |
|---:|---|
| `0x10` | `StreamId` (`PlayerInput`) |
| `0x18` | `InputAction` (`InputActionReference`) |
| `0x20` | `_stream` (`SignalStream`) |

Méthodes : `Subscribe()` (`0x183B7EF50`), `Unsubscribe()` (`0x183B7F020`).

```text
SignalInputAction.Subscribe
  -> lie InputAction.performed -> SignalStream (StreamId)
```

## 4. `SignalInputSubscriber`

Implémente `IPlayerInputSubscriber` : `SubscribeInputActions(PlayerInputHandler)`
(`0x183B7F280`) et `UnsubscribeInputActions(PlayerInputHandler)` (`0x183B7F3B0`).

## 5. `BindButtonToInputAction`

`BindButtonToInputAction : AbstractBindButtonToInputAction, IHighlightDataProvider`.

| Offset | Champ |
|---:|---|
| `0x50` | `_button` (`Button`) |
| `0x58` | `_canShowHighlight` (bool) |
| `0x60` | `_optionalHighlightBehaviour` (`UIHighlightBehaviour`) |

Méthodes : `Awake`, `get_Button`, `InitButtonVisual`,
`RegisterButtonActionListener` (`0x183E9A940`), `UnregisterButtonActionListener`,
`PerformButtonDown(ButtonActivationInfo)` (`0x183E9AC00`),
`PerformButtonUp` (`0x183E9AC30`), `RefreshButtonVisual`, `ShouldHighlight`.

Relie un bouton UI à une action d'entrée (`[RequireComponent(typeof(Button))]`).

## 6. `ColliderFilter`

| Offset | Champ |
|---:|---|
| `0x0` | `AllFlags = 15` (const `Flags`) |
| `0x10` | `_collider` (`Collider`) |
| `0x18` | `_flags` (`Flags`) |

```csharp
[Flags]
internal enum Flags
{
    None = 0, Click = 1, Drag = 2, MeleeVfx = 4, RangedVfx = 8, ImpactVfx = 16,
}
```

> `AllFlags = 15` = `Click | Drag | MeleeVfx | RangedVfx` (les 4 premiers ;
`ImpactVfx = 16` n'est pas inclus).

Getters : `get_Collider` (`0x180717FA0`), `get_ColliderFlags` (`0x1806F9DB0`).

## 7. `ColliderFilterComponent`

| Offset | Champ |
|---:|---|
| `0x20` | `ColliderFilters` (`ColliderFilter[]`) |

Composant portant une liste de filtres de colliders (sélection du collider selon
l'usage : clic, drag, VFX).

---

## 8. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `SignalInputAction.Subscribe`/`Unsubscribe` | prouvé | `0x183B7EF50` / `0x183B7F020` |
| `SignalInputSubscriber` | prouvé | `0x183B7F280` / `0x183B7F3B0` |
| `BindButtonToInputAction` | prouvé | `0x183E9AC00` / `0x183E9AC30` |
| `ColliderFilter.Flags` | prouvé | `ColliderFilter.cs` |

**État** : complet.

---

## 9. Voir aussi

- [`services/03_entrees.md`](services/03_entrees.md)
- [`../ui_menus/README.md`](../ui_menus/README.md)
