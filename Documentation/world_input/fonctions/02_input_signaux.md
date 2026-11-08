# fonctions/02 — Entrée → signal

**Rôle** : prouver le lien `InputAction` → `SignalStream`.
**État** : **complet**.

---

## 1. `SignalInputAction.Subscribe` — `0x183B7EF50`

```text
1. lit InputAction (+0x18, InputActionReference)
2. lit StreamId (+0x10, PlayerInput)
3. s'abonne à l'action -> pousse dans _stream (+0x20, SignalStream)
```

## 2. `SignalInputAction.Unsubscribe` — `0x183B7F020`

```text
se désabonne de l'InputAction et du SignalStream
```

## 3. `SignalInputSubscriber`

```csharp
void IPlayerInputSubscriber.SubscribeInputActions(PlayerInputHandler h);    // 0x183B7F280
void IPlayerInputSubscriber.UnsubscribeInputActions(PlayerInputHandler h);  // 0x183B7F3B0
```

## 4. Réimplémentation

```csharp
public sealed class SignalInputAction
{
    public PlayerInput StreamId;                 // 0x10
    public InputActionReference InputAction;     // 0x18
    private SignalStream _stream;                // 0x20

    public void Subscribe()
    {
        InputAction.action.performed += OnPerformed;
        InputAction.action.Enable();
    }

    public void Unsubscribe()
    {
        InputAction.action.performed -= OnPerformed;
    }

    private void OnPerformed(InputAction.CallbackContext ctx)
        => _stream.Push(ctx.ReadValue<object>());
}
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Subscribe`/`Unsubscribe` | prouvé | `0x183B7EF50` / `0x183B7F020` |
| `SignalInputSubscriber` | prouvé | `0x183B7F280` / `0x183B7F3B0` |
| champs/offsets | prouvé | `_world_api.txt` |

**État** : complet.

---

## 6. Voir aussi

- [`../03_entrees_et_bindings.md`](../03_entrees_et_bindings.md)
- [`../services/03_entrees.md`](../services/03_entrees.md)