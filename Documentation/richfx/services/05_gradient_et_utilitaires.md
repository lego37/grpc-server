# services/05 — Gradient et utilitaires (3)

**Namespace** : `IE.RichFX`. **État** : **complet**. **Types** : 3.

| Type | Genre | Champs/méthodes |
|---|---|---|
| `GradientParameter` | param | `VolumeParameter<Gradient>` ; `GradientParameter()`, `OnEnable()` |
| `GradientUtility` | utilitaire | `_defaultColorKeys`@`0`, `_defaultAlphaKeys`@`0x8`, `_colorKeyPropertyIDs`@`0x10` ; `DefaultGradient`, `GetColorKeyPropertyID(int)`, `SetColorKeys(Material, GradientColorKey[])` |
| `GradientColorKeyExtension` | utilitaire | `static Vector4 ToVector(GradientColorKey)` |

## Comportement

- `GradientUtility.SetColorKeys` écrit les clés dans le matériau via des IDs de
  propriété indexés.
- `GradientColorKeyExtension.ToVector` convertit une clé en `Vector4`.
- `GradientParameter` est utilisé par `Overlay` (`gradient`@`0x68`) et
  `Recolor` (`fillGradient`@`0x68`).

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/méthodes | prouvé | `_richfx_api.u8.txt` |
| usage par Overlay/Recolor | prouvé | champs `@0x68` |

**État** : complet.

---

## Voir aussi

- [`../06_gradient_et_utilitaires.md`](../06_gradient_et_utilitaires.md)