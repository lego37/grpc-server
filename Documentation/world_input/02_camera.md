# 02 — Caméra

**Rôle** : décrire les types caméra restants.

---

## 1. `CameraShakeEventData`

| Offset | Champ |
|---:|---|
| `0x18` | `ShakeDuration` (float) |
| `0x1C` | `ShakeAmount` (float) |
| `0x20` | `DecreaseFactor` (float) |

Méthode : `Trigger(EventContext)` (`0x183BBC350`).

C'est un **event data** (déclenché par le pipeline d'événements) : il décrit un
tremblement de caméra d'une durée `ShakeDuration`, d'amplitude `ShakeAmount`,
décru selon `DecreaseFactor`.

```csharp
[Serializable]
public sealed class CameraShakeEventData : EventData
{
    public float ShakeDuration;    // 0x18
    public float ShakeAmount;      // 0x1C
    public float DecreaseFactor;   // 0x20

    public void Trigger(EventContext ctx)
    {
        // demander un shake à la caméra pour ShakeDuration,
        // avec décroissance DecreaseFactor
    }
}
```

## 2. Types caméra déjà documentés

`CameraController`, `CameraFrustumRenderer`, `CameraOnLocation`,
`CameraMoveCondition` sont couverts par [`../ui_menus/`](../ui_menus/README.md)
et [`../conditions/10_conditions_par_domaine.md`](../conditions/10_conditions_par_domaine.md).

---

## 3. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `CameraShakeEventData.Trigger` | prouvé | `0x183BBC350` |
| champs/offsets | prouvé | `_world_api.txt` |

**État** : complet.

---

## 4. Voir aussi

- [`services/02_camera.md`](services/02_camera.md)
- [`../ui_menus/README.md`](../ui_menus/README.md)
