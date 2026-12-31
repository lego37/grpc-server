# 06 — Gradient et utilitaires (3)

**Rôle** : décrire les utilitaires de dégradé et la scène de démonstration.

---

## 1. `GradientParameter`

`VolumeParameter<Gradient>`.

- Constructeur `GradientParameter()` ;
- `OnEnable()` (déclenche la mise à jour) ;
- utilisé par `Overlay` (`gradient`@`0x68`) et `Recolor` (`fillGradient`@`0x68`).

## 2. `GradientUtility`

| Offset | Champ |
|---:|---|
| `0x0` | `_defaultColorKeys` (`GradientColorKey[]`) |
| `0x8` | `_defaultAlphaKeys` (`GradientAlphaKey[]`) |
| `0x10` | `_colorKeyPropertyIDs` (`int[]`) |

Méthodes :

```csharp
public static Gradient DefaultGradient { get; }              // get_DefaultGradient
public static int GetColorKeyPropertyID(int index);
public static void SetColorKeys(Material material, GradientColorKey[] colorKeys);
```

`SetColorKeys` écrit les clés de couleur dans le matériau via des IDs de
propriété (préfixe par index).

## 3. `GradientColorKeyExtension`

```csharp
public static Vector4 ToVector(GradientColorKey key);
```

Convertit une `GradientColorKey` (couleur + time) en `Vector4` pour le GPU.

## 4. Réimplémentation

```csharp
public static class GradientColorKeyExtension
{
    public static Vector4 ToVector(this GradientColorKey key)
        => new Vector4(key.color.r, key.color.g, key.color.b, key.time);
}

public static class GradientUtility
{
    static readonly int[] _colorKeyPropertyIDs; // _ColorKey0..N
    public static int GetColorKeyPropertyID(int index) => _colorKeyPropertyIDs[index];
    public static void SetColorKeys(Material material, GradientColorKey[] colorKeys)
    {
        for (int i = 0; i < colorKeys.Length; i++)
            material.SetVector(GetColorKeyPropertyID(i), colorKeys[i].ToVector());
    }
}
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/méthodes | prouvé | `_richfx_api.u8.txt` |
| `GradientParameter` utilisé par Overlay/Recolor | prouvé | champs `@0x68` |

**État** : complet.

---

## 6. Voir aussi

- [`03_filtres_couleur.md`](03_filtres_couleur.md)
- [`05_glitch_et_cadrage.md`](05_glitch_et_cadrage.md)
- [`services/05_gradient_et_utilitaires.md`](services/05_gradient_et_utilitaires.md)