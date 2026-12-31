# fonctions/02 — Opérateurs de binding

**Rôle** : prouver les opérateurs Bindy.
**État** : **complet**.

---

## 1. `BindableIntSumOperator.PerformOperation` — `0x183C7AAA0`

```asm
lea eax, [rdx + r8]      ; a + b
```

## 2. `BindableIntDifferenceOperator.PerformOperation` — `0x183C7AA50`

```asm
sub edx, r8d             ; a - b
```

## 3. `BindableIntComaprisonOperator.PerformOperation` — `0x183C7A9B0`

```text
compare a, b via _comparisonOperator (+0x60, EqualityOperator)
jmp <EqualityOperator.Compare>   (0x180081EB0)
```

## 4. `TagTextWithColorOperator.PerformOperation` — `0x183C7AAF0`

```text
color = StaticTables.GetColor(colorTag)    (StaticTables 0x186B41368)
hex   = Color.ToHexString(color)            (0x184F452A0)
return "<color=#" + hex + ">" + text + "</color>"
       0x186B03550       0x186B4FE98        0x186B3D960
```

## 5. Réimplémentation

```csharp
public sealed class BindableIntSumOperator : BindableIntOperator
{
    protected override int PerformOperation(int a, int b) => a + b;   // 0x183C7AAA0
}

public sealed class TagTextWithColorOperator : BindableTextOperator
{
    protected override string PerformOperation(string text, IntKey<ColorType> c)
        => $"<color=#{ColorUtility.ToHtmlStringRGB(StaticTables.GetColor(c))}>{text}</color>";
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| sum = `a + b` | prouvé | `0x183C7AAA0` |
| difference = `a - b` | prouvé | `0x183C7AA50` |
| comparaison | prouvé | `0x183C7A9B0` |
| rich text | prouvé | `0x183C7AAF0` |

**État** : complet.

---

## 7. Voir aussi

- [`../11_binding_et_convertisseurs.md`](../11_binding_et_convertisseurs.md)