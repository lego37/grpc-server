# Transformeurs enum

**Identité** : `EnumToValueTransformer<T>` (+ `EnumKeyValuePair`),
`EnumToBoolTransformer`, `EnumToLocalizedStringTransformer`,
`EnumToSpriteTransformer`, `EnumToColorKeyTransformer`,
`EnumFlagsToValueArrayTransformer<T>`, `EnumFlagsToLocalizedStringsTransformer`,
`EnumFlagsToConcatenatedStringTransformer`, `EnumHasFlagTransformer`,
`ISerializeTypeTransformer` — **prouvé**.
**Sources** : `DiffableCs/RGame.UI.DoozyRuntime.Bindy/…/Transformers/*.cs`,
`DiffableCs/RGame/Uncapped/UI/Doozy/Runtime/Bindy/Transformers/*.cs` ;
`_integ_tf_sem.u8.txt`.

## 1. Rôle et frontière

Convertir une **valeur d'enum** (ou un masque de flags) en valeur d'affichage.
**Ne possède pas** l'énumération (fournie par `SerializableType EnumType`).

## 2. Cartographie

| Type | Champs / base | Sortie |
|---|---|---|
| `EnumToValueTransformer<T>` | `_defaultValue` (`T`), `EnumType` (`SerializableType`), `EnumValues` (`EnumKeyValuePair<T>[]`) | `T` |
| `EnumKeyValuePair` (struct imbriqué) | `Key` (`int`) @0x0, `Value` (`T`) | — |
| `EnumToBoolTransformer` | `EnumToValueTransformer<bool>` | `bool` |
| `EnumToLocalizedStringTransformer` | `EnumToValueTransformer<LocalizedString>` | `LocalizedString` |
| `EnumToSpriteTransformer` | `EnumToValueTransformer<Sprite>` | `Sprite` |
| `EnumToColorKeyTransformer` | `EnumToValueTransformer<IntKey<ColorType>>` | `IntKey<ColorType>` |
| `EnumFlagsToValueArrayTransformer<T>` | `EnumToValueTransformer<T>` | `T[]` |
| `EnumFlagsToLocalizedStringsTransformer` | `EnumFlagsToValueArrayTransformer<LocalizedString>` | `LocalizedString[]` |
| `EnumFlagsToConcatenatedStringTransformer` | idem + `_separator` (`LocalizedString`) @0x38 | `string` |
| `EnumHasFlagTransformer` | `ValueTransformer`, `EnumType`@0x20, `Flag` (`int`)@0x28 | `bool` |
| `ISerializeTypeTransformer` | interface : `BackingFieldName`, `SerializableType` | — |

## 3. Flux d'exécution

- `EnumToValueTransformer<T>.Transform(source, target)` :
  1. vérifie `source.GetType() == EnumType` (sinon log :
     `"Source type <T> doesn't match transformer EnumType <E> for
     EnumToValueTransformer<<T>>"`, prouvé 0x182E4D900/0x182E4E250) ;
  2. `int key = (int)source` ; retourne `EnumValues.FirstOrDefault(kv =>
     kv.Key == key).Value`, sinon `_defaultValue`.
  Description : `"Converts an enum of type '<E>' to a <T>"`.
- `EnumFlagsToValueArrayTransformer<T>.Transform` : `TransformHelper(source,
  false)` → décompose `enumFlagsValue` en `EnumValues` dont `Key & flags != 0`
  (lambda `b__0`), projette `.Value` (lambda `b__1`), retourne `T[]`.
  `TransformForBindingCompatability` = `TransformHelper(source, true)`.
- `EnumFlagsToConcatenatedStringTransformer.Transform` : `base.Transform(...)`
  puis `string.Join(_separator.GetLocalizedString(), values.Select(x =>
  x.GetLocalizedString()))`.
- `EnumHasFlagTransformer.Transform` : `((Enum)source).HasFlag((Enum)Flag)`
  (description : `"Compares 2 enum flags of type '<E>' to check if they one
  contains the flags of the other"`).

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `EnumToValueTransformer<T>` | `System.Enum`, `SerializableType` | enum | `T` |
| `EnumFlagsToValueArrayTransformer<T>` | `System.Enum.HasFlag` (inliné) | flags | `T[]` |
| `EnumFlagsToConcatenatedString` | `LocalizedString.GetLocalizedString` (0x1847A0F40), `string.Join` | `T[]` | `string` |
| `EnumHasFlag` | `System.Enum.HasFlag` | flags | `bool` |

## 5. Points d'entrée

Référencer l'asset sur le `Bindable` cible. `EnumType` et `EnumValues` se
configurent dans l'inspecteur (grâce à `ISerializeTypeTransformer`).

## 6. Contraintes

- Le type source **doit** être `EnumType` ; sinon `Transform` loggue et renvoie
  `_defaultValue` (`0x182E4D900` compare les types).
- `EnumValues` est édité par l'inspecteur via `ISerializeTypeTransformer`
  (`BackingFieldName` = `"<EnumValues>k__BackingField"`).
- `EnumFlagsToConcatenatedString` dépend d'un `_separator` non nul (sinon
  `string.Join(null, …)`).

## 7. Exemples techniques

```csharp
public class EnumToSpriteTransformer : EnumToValueTransformer<Sprite> { }
// EnumType = typeof(UnitClass) ; EnumValues = [{0, lightSprite},{1, heavySprite}]
// Transform(UnitClass.Heavy, null) -> heavySprite
// Transform((UnitClass)99, null)   -> _defaultValue
```

## 8. Recettes

```powershell
python -u _utils_summarize.py _integ_dis_tf.u8.txt 0x182E4D900 0x183AFA3E0 0x183AFAB50
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `EnumToValueTransformer` mappe `Key → Value` + `_defaultValue` | prouvé | 0x182E4D900 + `EnumKeyValuePair`/`_defaultValue` |
| message de type incompatible | prouvé | `"Source type … doesn't match transformer EnumType …"` |
| `EnumFlagsToValueArray` décompose les flags | prouvé | 0x182E49880 (`EnumKeyValuePair`, `b__0`/`b__1`) |
| `EnumFlagsToConcatenatedString` joint avec `_separator` | prouvé | 0x183AFA3E0 (`LocalizedString[]`, `string.Join`) |
| `EnumHasFlag` = `HasFlag(Flag)` | prouvé | 0x183AFAB50 + description |

**État** : complet.