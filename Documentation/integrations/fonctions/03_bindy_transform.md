# Transformation de valeur (Bindy)

## 1. `BooleanToValueTransformer<T>.Transform(object source, object target)` — 0x182AB0020 (`object`), 0x182AB03C0 (`float`), …

```csharp
return ((bool)source) ? _trueValue : _falseValue;
```

- **Preuve** : `TypeInfo:bool`, `_trueValue`/`_falseValue`, description
  `"Converts a boolean to one of two values"`.
- `fromTypes = { typeof(bool) }`, `toTypes = { typeof(T) }`.

## 2. `BooleanInverterTransformer.Transform` — 0x183AF9EF0

```csharp
return !((bool)source);
```

## 3. `IsNotNullValueTransformer.Transform` — 0x183AFBC40

```csharp
return source != null;
```

## 4. `IsNotNullOrEmptyValueTransformer.Transform` — 0x183AFB8A0

```csharp
return !string.IsNullOrEmpty((string)source);
```

## 5. `IsEmptyLocalizedStringTransformer.Transform` — 0x183AFB450

```csharp
bool empty = ((LocalizedReference)source).IsEmpty;   // 0x18479FB20
return _boolValue ? empty : !empty;                  // repli sérialisé
```

Les deux dépendances prouvées sont `LocalizedReference.IsEmpty` et
`LocalizationSettings.Instance` ; `_boolValue` (@0x20) est la valeur
configurable de repli.

## 6. `EnumToValueTransformer<T>.Transform` — 0x182E4D900 (`bool`), 0x182E4E250 (`object`), …

```csharp
if (source.GetType() != EnumType)
    Debug.LogError($"Source type {source.GetType()} doesn't match transformer EnumType {EnumType} for EnumToValueTransformer<{typeof(T)}>");
int key = Convert.ToInt32(source);
foreach (EnumKeyValuePair<T> kv in EnumValues)
    if (kv.Key == key) return kv.Value;
return _defaultValue;
```

## 7. `EnumFlagsToValueArrayTransformer<T>.Transform` — 0x182E49880

```csharp
int flags = Convert.ToInt32(source);
var result = new List<T>();
foreach (EnumKeyValuePair<T> kv in EnumValues)
    if ((kv.Key & flags) != 0) result.Add(kv.Value);
return result.ToArray();
```

`TransformForBindingCompatability` = même chose mais renvoie aussi les entrées
non typées (compatibilité de binding).

## 8. `EnumHasFlagTransformer.Transform` — 0x183AFAB50

```csharp
return ((Enum)source).HasFlag((Enum)Enum.GetUnderlyingType(EnumType) /* Flag */);
```

`Flag` (@0x28) est l'entier du flag ; `EnumType` (@0x20) est le
`SerializableType`.

## 9. `IntKeyToValueTransformer<T>.Transform` — 0x1818F9870 (`bool`), 0x1818FA090 (`int`), …

```csharp
if (!(source is IntKeyType))
    Debug.LogError($"Source type … doesn't match transformer IntKeyType … for IntKeyToValueTransformer<…>");
uint id = ((IIntKey)source).Id;
foreach (IdValuePair<T> kv in IntKeyValues)
    if (kv.Id == id) return kv.Value;
return _defaultValue;
```

Chaînes d'affichage : `"ID = {0} (IntKey<{1}>)"`, `"[Invalid Key {0}]"`,
`"Custom Key"`.

## 10. `IntToValueTransformer<T>.Transform` — 0x1818FE670

```csharp
int v = (int)source;
foreach (IntConditionValuePair<T> pair in Values)
    if (pair.Conditions.All(c => c.Evaluate(v))) return pair.Value;
return _defaultValue;
```

(`ComparisonNodeInt.Evaluate` est de la bibliothèque de conditions du jeu.)

## 11. `IntKeyToEntityConfigPredicateTransformer.Transform` — 0x183D6F570

```csharp
EntityConfig cfg = StaticTables.GetElement<EntityConfig>(_predicate);
return cfg.EvaluatePredicate();                 // IEntityConfigPredicate
```

## 12. `FloatConditionTransformer.Transform` — 0x183D6F160

```csharp
float v = (float)source;
return Compare(v, _compareTo, _comparisonOperator);   // helper 0x180082010
```

`_comparisonOperator` @0x20, `_compareTo` @0x24.

## 13. `SubstringTransformer.Transform` — 0x183D700D0

```csharp
string s = (string)source;
int start = Math.Min(StartIndex, s.Length);
int len   = Math.Min(SubstringLength, s.Length - start);
return s.Substring(start, len);
```

## 14. `ExtractNumericalDigitsTransform.Transform` — 0x183D6EC80

```csharp
ulong v = Convert.ToUInt64(source);
ulong r = ExtractDigits(v, DigitsToExtract, PlaceValue);   // 0x183D6EB10
return Convert.ChangeType(r, target.GetType());
```

## 15. `DoubleToPercentageStringTransformer.Transform` — 0x183D6E270

```csharp
return Convert.ToDouble(source).ToString("P" + TransformPrecision);
```

## 16. `TimeSpanToDayCountTransformer.Transform` — 0x183D70510

```csharp
return ((TimeSpan)source).TotalDays.ToString("F0");
```

## 17. `TimeSpanToDurationDHMSTransformer.Transform` — 0x183AFC990

```csharp
var ts = (TimeSpan)source;
return _dayString.GetLocalizedString() + ts.ToString("d' 'hh':'mm':'ss");
```

## 18. `LocalizedStringFormatterTransformer.Transform` — 0x183AFC1E0

```csharp
object[] args = (source is string[] a) ? a : new object[]{ source };
return _formatString.GetLocalizedString(args);   // 0x1847A0FE0
```

## 19. `CanFormat` / `CanFormatFrom`

- `CanFormat(Type from, Type to)` (base) : `fromTypes.Contains(from) &&
  toTypes.Contains(to)`.
- `CanFormatFrom(Type)` : `fromTypes.Contains(from)`.

## 20. Cas limites

- Type source inattendu ⇒ `Transform` logue et retourne `_defaultValue` (les
  bases `Enum`/`IntKey`), pas d'exception.
- `Substring` borne via `Math.Min` : jamais d'exception.
- `ExtractNumericalDigits` : `Convert.ChangeType` peut lever si le type cible
  n'est pas numérique.
- `LocalizedStringFormatter` : `_formatString` vide ⇒ `GetLocalizedString`
  retourne la clé.