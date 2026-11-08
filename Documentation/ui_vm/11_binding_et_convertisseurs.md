# 11 — Binding, opérateurs et convertisseurs

**Rôle** : décrire les opérateurs de binding et les convertisseurs Bindy.

---

## 1. Opérateurs de binding (4)

| Opérateur | VA | Comportement prouvé |
|---|---|---|
| `BindableIntSumOperator` | `0x183C7AAA0` | `PerformOperation(a,b) = a + b` (`lea eax,[rdx+r8]`) |
| `BindableIntDifferenceOperator` | `0x183C7AA50` | `PerformOperation(a,b) = a - b` (`sub edx,r8d`) |
| `BindableIntComaprisonOperator` | `0x183C7A9B0` | compare via `_comparisonOperator` (`EqualityOperator`, `+0x60`) |
| `TagTextWithColorOperator` | `0x183C7AAF0` | `"<color=#" + ToHexString(Color) + ">" + text + "</color>"` |

```csharp
// TagTextWithColorOperator.PerformOperation — 0x183C7AAF0
protected override string PerformOperation(string text, IntKey<ColorType> colorTag)
{
    Color color = StaticTables.GetColor(colorTag);           // StaticTables 0x186B41368
    return "<color=#" + ColorUtility.ToHtmlStringRGB(color) + ">"
         + text + "</color>";                                 // "<color=#" 0x186B03550, "</color>" 0x186B3D960
}
```

`BindableIntComaprisonOperator` s'appuie sur `EqualityOperator` (comparaison
`==`, `!=`, `<`, `<=`, `>`, `>=`).

## 2. Convertisseurs Bindy (6)

| Convertisseur | Source → Cible |
|---|---|
| `DoubleToStringConverter` | `double` → `string` |
| `EnumArrayToAbstractEnumArrayConverter` | `enum[]` → `Enum[]` |
| `EnumValueToAbstractEnumConverter` | `enum` → `Enum` |
| `LocalizedStringToSingleElementStringArrayConverter` | `LocalizedString` → `string[]` |
| `StringToSingleElementStringArrayConverter` | `string` → `string[]` |
| `ColorKeyToColorConverter` | `IntKey<ColorType>` → `Color` (couleur invalide = `InvalidColor`) |

Contrat commun :

```csharp
public abstract class BaseConverter
{
    public abstract Type sourceType { get; }
    public abstract Type targetType { get; }
    public abstract bool CanConvert(Type source, Type target);
    public abstract object Convert(object value, Type target);
    public virtual bool registerToConverterRegistry => false;
}
```

`ColorKeyToColorConverter` : `InvalidColor`@`0x0` (retour si la clé est
invalide) ; `Convert` (`0x183C76F60`).
`DoubleToStringConverter.CanConvert` (`0x183AF2B60`), `Convert`
(`0x183AF2D30`).

## 3. Enregistrement

```text
UncappedConverterRegistry   (RGame/Uncapped/UI/UncappedConverterRegistry.cs)
  -> collecte les convertisseurs dont registerToConverterRegistry == true
  -> les expose à Bindy (Doozy)
```

## 4. Interpolation (utilitaires de réglage)

| Utilitaire | VA | Rôle |
|---|---|---|
| `LinearInterpolationUtil.NormalizeValue(v,min,max,def)` | `0x183D177A0` | valeur → `[0,1]` |
| `LinearInterpolationUtil.DenormalizeValue(v,min,max,def)` | `0x183D177F0` | `[0,1]` → valeur |
| `LinearInterpolationUtil.Remap(v,oMin,oMax,tMin,tMax)` | `0x183B08150` | remap linéaire |
| `LogInterpolationUtil.ConvertToLogScale(v,min,max)` | `0x183D17830` | slider → valeur log |
| `LogInterpolationUtil.ConvertFromLogScale(v,min,max)` | `0x183D178E0` | valeur log → slider |

Utilisés par les sliders audio/qualité.

## 5. Receivers de bind (TMP)

| Receiver | Rôle |
|---|---|
| `TMPDropdownEnumBindReceiver` | `TMP_Dropdown` ↔ enum (`EnumType`, `StringOptions`, `EnumValueChanged`) |
| `TMPDropdownStringListBindReceiver` | `TMP_Dropdown` ↔ `List<string>` (`DropdownValueChanged`) |
| `SelectableBindReceiver` | état `IsSelected` d'un `Selectable` |

## 6. Réimplémentation

```csharp
public sealed class MyIntOperator : BindableIntOperator
{
    protected override int PerformOperation(int a, int b) => a + b;   // 0x183C7AAA0
}

public sealed class MyEnumToStringConverter : BaseConverter
{
    public override Type sourceType => typeof(MyEnum);
    public override Type targetType => typeof(string);
    public override bool CanConvert(Type s, Type t) => s == sourceType && t == targetType;
    public override object Convert(object value, Type target) => value.ToString();
    public override bool registerToConverterRegistry => true;
}
```

## 7. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| sum = `a + b` | prouvé | `0x183C7AAA0` |
| difference = `a - b` | prouvé | `0x183C7AA50` |
| rich text couleur | prouvé | `0x183C7AAF0`, `"<color=#"` |
| conversion écran | prouvé | `0x183D0F570` |
| interpolation log/linéaire | prouvé | `0x183D17830` / `0x183D177A0` |

**État** : complet.

---

## 8. Voir aussi

- [`06_recettes.md`](06_recettes.md)
- [`services/04_binding_et_convertisseurs.md`](services/04_binding_et_convertisseurs.md)
