# fonctions/02 — Dégradés vers le matériau

**Rôle** : prouver la sérialisation des dégradés RichFX.
**État** : **complet**.

---

## 1. `GradientColorKeyExtension.ToVector`

```csharp
public static Vector4 ToVector(GradientColorKey key);
```

Convertit une clé (`color`, `time`) en `Vector4` utilisable par le shader.

## 2. `GradientUtility`

```csharp
static readonly GradientColorKey[] _defaultColorKeys;   // 0x0
static readonly GradientAlphaKey[] _defaultAlphaKeys;   // 0x8
static readonly int[] _colorKeyPropertyIDs;             // 0x10

public static Gradient DefaultGradient { get; }
public static int GetColorKeyPropertyID(int index);
public static void SetColorKeys(Material material, GradientColorKey[] colorKeys);
```

`SetColorKeys` écrit chaque clé dans le matériau via l'ID de propriété
`_ColorKey<index>` ; `GetColorKeyPropertyID(index)` renvoie l'ID.

## 3. `GradientParameter`

`VolumeParameter<Gradient>` : un paramètre de Volume qui expose un `Gradient`
(utilisé par `Overlay.gradient` et `Recolor.fillGradient`). `OnEnable` déclenche
la mise à jour du cache.

## 4. Réimplémentation

```csharp
public static class GradientUtility
{
    public static void SetColorKeys(Material m, GradientColorKey[] keys)
    {
        for (int i = 0; i < keys.Length; i++)
            m.SetVector(GetColorKeyPropertyID(i), keys[i].ToVector());
    }
    public static int GetColorKeyPropertyID(int index) => _colorKeyPropertyIDs[index];
}
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/méthodes | prouvé | `_richfx_api.u8.txt` |
| usage par `Overlay`/`Recolor` | prouvé | champs `@0x68` |

**État** : complet.

---

## 6. Voir aussi

- [`../06_gradient_et_utilitaires.md`](../06_gradient_et_utilitaires.md)
- [`../services/05_gradient_et_utilitaires.md`](../services/05_gradient_et_utilitaires.md)