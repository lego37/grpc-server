# services/02 — Caméra (1)

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 1.

| Type | Champs (offset) | Méthode |
|---|---|---|
| `CameraShakeEventData` | `ShakeDuration`@`0x18`, `ShakeAmount`@`0x1C`, `DecreaseFactor`@`0x20` | `Trigger(EventContext)` `0x183BBC350` |

## Comportement

`CameraShakeEventData` est un **event data** : `Trigger(EventContext)`
demande un tremblement de caméra d'amplitude `ShakeAmount` sur `ShakeDuration`,
décru selon `DecreaseFactor`.

```csharp
[Serializable]
public sealed class CameraShakeEventData : EventData
{
    public float ShakeDuration;    // 0x18
    public float ShakeAmount;      // 0x1C
    public float DecreaseFactor;   // 0x20
    public void Trigger(EventContext ctx) { /* shake caméra */ }
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Trigger` | prouvé | `0x183BBC350` |
| champs/offsets | prouvé | `_world_api.txt` |

**État** : complet.

---

## Voir aussi

- [`../02_camera.md`](../02_camera.md)