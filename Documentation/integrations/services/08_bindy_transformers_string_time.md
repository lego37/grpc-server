# Transformeurs chaîne / temps / format

**Identité** : `SubstringTransformer`, `ExtractNumericalDigitsTransform`,
`DoubleToPercentageStringTransformer`, `TimeSpanToDayCountTransformer`,
`TimeSpanToDurationDHMSTransformer`, `LocalizedStringFormatterTransformer`,
`ISerializeTypeTransformer` — **prouvé**.
**Sources** : `DiffableCs/RGame/Uncapped/UI/Doozy/Runtime/Bindy/Transformers/*.cs`,
`DiffableCs/RGame.UI.DoozyRuntime.Bindy/…/Transformers/*.cs` ;
`_integ_tf_sem.u8.txt`.

## 1. Rôle et frontière

Mettre en forme du texte, des nombres et des durées. **Ne possède pas** la
localisation (`LocalizedString` de `Unity.Localization`).

## 2. Cartographie

| Type | Champs (offset) | Sortie |
|---|---|---|
| `SubstringTransformer` | `SubstringLength` (`ushort`) 0x20, `StartIndex` (`ushort`) 0x22 ; `static string ExampleValue` | `string` |
| `ExtractNumericalDigitsTransform` | `DigitsToExtract` (`ushort`) 0x20, `PlaceValue` (`ushort`) 0x22 ; `static ulong ExampleValue` | `ulong` (converti au type cible) |
| `DoubleToPercentageStringTransformer` | `TransformPrecision` (`int`) 0x20 | `string` |
| `TimeSpanToDayCountTransformer` | — | `string` |
| `TimeSpanToDurationDHMSTransformer` | `_dayString` (`LocalizedString`) 0x20 | `string` |
| `LocalizedStringFormatterTransformer` | `_formatString` (`LocalizedString`) 0x20 | `string` |
| `ISerializeTypeTransformer` | interface (`BackingFieldName`, `SerializableType`) | — |

## 3. Flux d'exécution

- `SubstringTransformer.Transform(source, target)` :
  `string s = (string)source; int start = Math.Min(StartIndex, s.Length);
  int len = Math.Min(SubstringLength, s.Length - start);
  return s.Substring(start, len);` — description `"Truncates or extracts a
  substring (fragment) from a line of text"`.
- `ExtractNumericalDigitsTransform.Transform(source, target)` :
  `ulong v = Convert.ToUInt64(source); ulong r = ExtractDigits(v,
  DigitsToExtract, PlaceValue); return Convert.ChangeType(r,
  target.GetType());` — description `"Extracts/masks certain digits from a
  numeric value (e.g. 123456 -> [--]345[-])"`.
- `ExtractDigits(ulong value, ushort extractCount, ushort placeValueOffset)`
  (0x183D6EB10) : extrait `extractCount` chiffres à partir du rang
  `placeValueOffset` (`placeValue 0 = unités, 1 = dizaines, …`).
- `DoubleToPercentageStringTransformer.Transform` :
  `Convert.ToDouble(source).ToString("P" + TransformPrecision)` (format `"P{0}"`
  prouvé). `CheckRange(int)` valide la précision.
- `TimeSpanToDayCountTransformer.Transform` :
  `((TimeSpan)source).TotalDays.ToString("F0")` (constante `"F0"` prouvée).
- `TimeSpanToDurationDHMSTransformer.Transform` : `TimeSpan.ToString(
  "d' 'hh':'mm':'ss")` (constante `"d' "` + `"hh':'mm':'ss"` prouvées), avec
  `_dayString.GetLocalizedString()` pour le libellé « jours ».
- `LocalizedStringFormatterTransformer.Transform` :
  `_formatString.GetLocalizedString(object[] args)` (0x1847A0FE0) où `args`
  vient de `source` (string) ou `string[]` ; bornes `0x13`/`0x1E` (19/30).

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `Substring` | mscorlib `Math` + `string.Substring` | `string` | `string` |
| `ExtractNumericalDigits` | `Convert.ToUInt64` (0x1834EA0C0), `Convert.ChangeType` (0x1834E60E0) | `object` | `object` |
| `DoubleToPercentageString` | `Convert.ToDouble` + `Number.FormatDouble` (`NumberFormatInfo.CurrentInfo`) | `double` | `string` |
| `TimeSpanToDayCount` | `TimeSpan.TotalDays` + `ToString("F0")` | `TimeSpan` | `string` |
| `TimeSpanToDurationDHMS` | `TimeSpan.ToString` | `TimeSpan` | `string` |
| `LocalizedStringFormatter` | `LocalizedString.GetLocalizedString(object[])` | `string`/`string[]` | `string` |

## 5. Points d'entrée

Référencer l'asset sur le `Bindable` cible. `LocalizedStringFormatter` est le
point d'entrée pour composer un texte localisé avec plusieurs arguments.

## 6. Contraintes

- `Substring` : bornes sûres via `Math.Min` (pas d'exception si `StartIndex`
  dépasse) ; `SubstringLength == 0` ⇒ chaîne vide.
- `ExtractNumericalDigits` : `placeValueOffset` est en base 0 (unités) et
  `DigitsToExtract ∈ [1,20]`, `PlaceValue ∈ [0,19]` (`[Range]` du source).
- `DoubleToPercentageString` : la précision est un **entier** (`TransformPrecision`)
  inséré dans le format `"P{0}"` ; `CheckRange` la borne.
- `TimeSpanToDurationDHMS` : la culture courante influence `TimeSpan.ToString`
  (mais le format est explicite).
- `LocalizedStringFormatter` : `_formatString` doit être une clé valide ; un
  argument manquant produit `{0}` littéral.

## 7. Exemples techniques

```csharp
// SubstringTransformer : StartIndex=2, SubstringLength=3
// "ABCDEFG" -> "CDE"

// ExtractNumericalDigitsTransform : DigitsToExtract=3, PlaceValue=1
// 123456 -> 345

// DoubleToPercentageStringTransformer : TransformPrecision=1
// 0.456 -> "45.6 %"

// TimeSpanToDayCountTransformer : TimeSpan.FromDays(2.9) -> "3" (F0)

// LocalizedStringFormatterTransformer :
// _formatString = "{0} / {1}" ; source = new[]{"A","B"} -> "A / B"
```

## 8. Recettes

```powershell
python -u _utils_summarize.py _integ_dis_tf.u8.txt 0x183D700D0 0x183D6EC80 0x183D6E270 0x183D70510 0x183AFC990 0x183AFC1E0
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `Substring` = `Math.*` + `string.Substring` | prouvé | 0x183D700D0 (`TypeInfo:Math`, `Substring`) |
| `ExtractNumericalDigits` = `ToUInt64` → `ExtractDigits` → `ChangeType` | prouvé | 0x183D6EC80 (3 appels) |
| `DoubleToPercentageString` = `"P{0}"` | prouvé | 0x183D6E270 (`"P{0}"`, `Number.FormatDouble`) |
| `TimeSpanToDayCount` = `"F0"` | prouvé | 0x183D70510 (`"F0"`) |
| `TimeSpanToDurationDHMS` = `"d' "` + `"hh':'mm':'ss"` | prouvé | 0x183AFC990 |
| `LocalizedStringFormatter` = `GetLocalizedString(object[])` | prouvé | 0x183AFC1E0 (`0x1847A0FE0`) |

**État** : complet.