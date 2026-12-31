# services/04 — Binding et convertisseurs (10)

**Namespace** : `Uncapped.UI`. **État** : **complet**. **Types** : 10.

---

## Opérateurs de binding (4)

| Opérateur | VA | Comportement |
|---|---|---|
| `BindableIntSumOperator` | `0x183C7AAA0` | `PerformOperation(a,b) = a + b` (`lea eax,[rdx+r8]`) |
| `BindableIntDifferenceOperator` | `0x183C7AA50` | `PerformOperation(a,b) = a - b` (`sub edx,r8d`) |
| `BindableIntComaprisonOperator` | `0x183C7A9B0` | comparaison via `_comparisonOperator`@`0x60` (`EqualityOperator`) |
| `TagTextWithColorOperator` | `0x183C7AAF0` | rich text `"<color=#HEX>text</color>"` |

`TagTextWithColorOperator` construit la chaîne via `Color.ToHexString`
(`0x184F452A0`) et les littéraux `"<color=#"` (`0x186B03550`), `">"`
(`0x186B4FE98`), `"</color>"` (`0x186B3D960`).

## Convertisseurs Bindy (6)

| Convertisseur | Source → Cible | Preuve |
|---|---|---|
| `ColorKeyToColorConverter` | `IntKey<ColorType>` → `Color` | `Convert` `0x183C76F60` ; `InvalidColor`@`0x0` |
| `DoubleToStringConverter` | `double` → `string` | `CanConvert` `0x183AF2B60`, `Convert` `0x183AF2D30` |
| `EnumArrayToAbstractEnumArrayConverter` | `enum[]` → `Enum[]` | `CanConvert`/`Convert` |
| `EnumValueToAbstractEnumConverter` | `enum` → `Enum` | `CanConvert`/`Convert` |
| `LocalizedStringToSingleElementStringArrayConverter` | `LocalizedString` → `string[]` | `CanConvert`/`Convert` |
| `StringToSingleElementStringArrayConverter` | `string` → `string[]` | `CanConvert`/`Convert` |

Contrat :

```csharp
public override Type sourceType { get; }
public override Type targetType { get; }
public override bool CanConvert(Type source, Type target);
public override object Convert(object value, Type target);
public override bool registerToConverterRegistry { get; }
```

Enregistrement par `UncappedConverterRegistry` (voir
[`05_composants_et_accessors.md`](05_composants_et_accessors.md)).

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| sum = `a + b` | prouvé | `0x183C7AAA0` |
| difference = `a - b` | prouvé | `0x183C7AA50` |
| rich text couleur | prouvé | `0x183C7AAF0` |
| convertisseurs | prouvé | `_uivm_api.txt` |

**État** : complet.

---

## Voir aussi

- [`../11_binding_et_convertisseurs.md`](../11_binding_et_convertisseurs.md)
- [`../06_recettes.md`](../06_recettes.md)
