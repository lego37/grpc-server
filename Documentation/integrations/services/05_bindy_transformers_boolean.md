# Transformeurs booléens et prédicats

**Identité** : `BooleanToValueTransformer<T>`, `BooleanToFloatTransformer`,
`BooleanToLocalizedStringTransformer`, `BooleanToMaterialTransformer`,
`BooleanToSpriteTransformer`, `BooleanToColorKeyTransformer`,
`BooleanToVector2Transformer`, `BooleanToVector3Transformer`,
`BooleanInverterTransformer`, `IsNotNullValueTransformer`,
`IsNotNullOrEmptyValueTransformer`, `IsEmptyLocalizedStringTransformer` —
`Uncapped.UI.Doozy.Runtime.Bindy.Transformers` — **prouvé**.
**Sources** : `DiffableCs/RGame.UI.DoozyRuntime.Bindy/…/Transformers/*.cs`,
`DiffableCs/RGame/Uncapped/UI/Doozy/Runtime/Bindy/Transformers/*.cs` ;
désassemblage `_integ_dis_tf.u8.txt` + `_integ_tf_sem.u8.txt`.

## 1. Rôle et frontière

Convertir une **valeur booléenne** (ou une présence) en valeur d'affichage.
**Ne possède pas** la mécanique de binding (voir
[`04_bindy_binding.md`](04_bindy_binding.md)).

## 2. Cartographie

| Type | Base / champs | Sortie |
|---|---|---|
| `BooleanToValueTransformer<T>` | `ValueTransformer` ; `_trueValue`/`_falseValue` (`T`) | `T` |
| `BooleanToFloatTransformer` | `BooleanToValueTransformer<float>` | `float` |
| `BooleanToLocalizedStringTransformer` | `BooleanToValueTransformer<LocalizedString>` | `LocalizedString` |
| `BooleanToMaterialTransformer` | `BooleanToValueTransformer<Material>` | `Material` |
| `BooleanToSpriteTransformer` | `BooleanToValueTransformer<Sprite>` | `Sprite` |
| `BooleanToColorKeyTransformer` | `BooleanToValueTransformer<IntKey<ColorType>>` | `IntKey<ColorType>` |
| `BooleanToVector2Transformer` | `BooleanToValueTransformer<Vector2>` | `Vector2` |
| `BooleanToVector3Transformer` | `BooleanToValueTransformer<Vector3>` | `Vector3` |
| `BooleanInverterTransformer` | `ValueTransformer` | `bool` |
| `IsNotNullValueTransformer` | `ValueTransformer` | `bool` |
| `IsNotNullOrEmptyValueTransformer` | `ValueTransformer` | `bool` |
| `IsEmptyLocalizedStringTransformer` | `ValueTransformer` ; `_boolValue`@0x20 | `bool` |

Tous portent `[CreateAssetMenu(menuName = "Doozy/Bindy/Transformer/Uncapped/…",
order = -950)]` (sauf `BooleanToValueTransformer<T>`, abstrait).

## 3. Flux d'exécution

- `BooleanToValueTransformer<T>.Transform(source, target)` :
  `return ((bool)source) ? _trueValue : _falseValue;` — description prouvée
  `"Converts a boolean to one of two values"` (7 instanciations:
  `Object`, `Single`, `IntKey<object>`, shared, `Vector2`, `Vector3`).
- `BooleanInverterTransformer.Transform` : `return !((bool)source);` —
  description `"Inverts the value of a boolean such that 'false becomes true'
  and 'true becomes false'"`.
- `IsNotNullValueTransformer.Transform` : `return source != null;` —
  description `"Converts any value to false if it's null, and true otherwise"`.
- `IsNotNullOrEmptyValueTransformer.Transform` : `return !string.IsNullOrEmpty(
  (string)source);` — description `"Converts a string to false if it's null or
  empty, and true otherwise"`.
- `IsEmptyLocalizedStringTransformer.Transform` :
  `return !LocalizedReference.get_IsEmpty()` (0x18479FB20) + dépendance
  `LocalizationSettings.Instance` (0x1847E3BD0) ; `_boolValue` est la valeur
  sérialisée de repli. Description `"Converts a localized to false if it's
  empty, and true otherwise"`.

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `BooleanToValueTransformer<T>` | `Doozy.ValueTransformer` | `bool` | `T` |
| `IsEmptyLocalizedString` | `Unity.Localization` (`LocalizedReference`, `LocalizationSettings`) | `LocalizedString` | `bool` |
| `IsNotNullOrEmpty` | mscorlib (`string.IsNullOrEmpty`) | `string` | `bool` |

## 5. Points d'entrée

Référencer l'asset du transformeur sur le `Bindable` cible (champ
`transformer`). Aucun enregistrement.

## 6. Contraintes

- `fromTypes` = `{ bool }` (prouvé : `TypeInfo:bool` + `Type[]`), `toTypes` =
  `{ T }` ; un type source différent rend `CanFormat` faux.
- `BooleanToLocalizedString` passe par l'instanciation **partagée** IL2CPP
  (`__Il2CppFullySharedGenericType`) car `LocalizedString` est un struct.
- `IsEmptyLocalizedString` dépend de `LocalizationSettings` initialisé.

## 7. Exemples techniques

```csharp
[CreateAssetMenu(menuName = "Doozy/Bindy/Transformer/Uncapped/BooleanToFloat", order = -950)]
public class BooleanToFloatTransformer : BooleanToValueTransformer<float> { }

// asset : _trueValue = 1f, _falseValue = 0f
// Transform(true, null)  -> 1f
// Transform(false, null) -> 0f
```

## 8. Recettes

```powershell
python -u _integ_tf_sem.py    # section "BooleanInverterTransformer" … 
python -u _utils_summarize.py _integ_dis_tf.u8.txt 0x182AB03C0 0x183AF9EF0 0x183AFB450
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `BooleanToValueTransformer` choisit vrai/faux | prouvé | 0x182AB0020/0x182AB03C0 (`TypeInfo:bool`, `_trueValue`/`_falseValue`) |
| `BooleanInverter` = `!(bool)source` | prouvé | 0x183AF9EF0 (`TypeInfo:bool`) + description |
| `IsNotNull` = `source != null` | prouvé | description + `TypeInfo:bool` |
| `IsNotNullOrEmpty` = `!string.IsNullOrEmpty` | prouvé | description + `TypeInfo:string` |
| `IsEmptyLocalizedString` utilise `LocalizedReference.get_IsEmpty` | prouvé | 0x183AFB450 → 0x18479FB20 |

**État** : complet.