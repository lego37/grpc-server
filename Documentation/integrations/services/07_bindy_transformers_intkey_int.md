# Transformeurs IntKey / Int

**Identité** : `IntKeyToValueTransformer<T>` (+ `IdValuePair`),
`IntKeyToBoolTransformer`, `IntKeyToIntTransformer`,
`IntKeyToLocalizedStringTransformer`, `IntKeyToSpriteTransformer`,
`IntKeyToVector2Transformer`, `IntKeyToVector3Transformer`,
`IntKeyToEntityConfigPredicateTransformer`, `IntToValueTransformer<T>`
(+ `IntConditionValuePair`), `IntToBoolTransformer` — **prouvé**.
**Sources** : `DiffableCs/RGame/Uncapped/UI/Doozy/Runtime/Bindy/Transformers/*.cs` ;
`_integ_tf_sem.u8.txt`.

## 1. Rôle et frontière

Convertir une **clé d'index** (`IntKey<T>`) ou un **entier** en valeur
d'affichage. **Ne possède pas** les tables de jeu (`StaticTables`) ni les
prédicats (`IEntityConfigPredicate`).

## 2. Cartographie

| Type | Champs / base | Sortie |
|---|---|---|
| `IntKeyToValueTransformer<T>` | `IntKeyType` (`SerializableType`), `_defaultValue` (`T`), `IntKeyValues` (`IdValuePair<T>[]`) | `T` |
| `IdValuePair` (struct imbriqué) | `Id` (`uint`) @0x0, `Value` (`T`) | — |
| `IntKeyToBoolTransformer` | `IntKeyToValueTransformer<bool>` | `bool` |
| `IntKeyToIntTransformer` | `IntKeyToValueTransformer<int>` | `int` |
| `IntKeyToLocalizedStringTransformer` | `IntKeyToValueTransformer<LocalizedString>` | `LocalizedString` |
| `IntKeyToSpriteTransformer` | `IntKeyToValueTransformer<Sprite>` | `Sprite` |
| `IntKeyToVector2Transformer` | `IntKeyToValueTransformer<Vector2>` | `Vector2` |
| `IntKeyToVector3Transformer` | `IntKeyToValueTransformer<Vector3>` | `Vector3` |
| `IntKeyToEntityConfigPredicateTransformer` | `_predicate` (`IntKey<EntityConfigPredicateElement>`) @0x20 | `bool` |
| `IntToValueTransformer<T>` | `_defaultValue` (`T`), `Values` (`IntConditionValuePair<T>[]`) | `T` |
| `IntConditionValuePair` (struct imbriqué) | `Conditions` (`ComparisonNodeInt[]`), `Value` (`T`) | — |
| `IntToBoolTransformer` | `IntToValueTransformer<bool>` | `bool` |

## 3. Flux d'exécution

- `IntKeyToValueTransformer<T>.Transform(source, target)` :
  1. vérifie `source is IntKeyType` (sinon log
     `"Source type … doesn't match transformer IntKeyType … for
     IntKeyToValueTransformer<…>"`) ;
  2. `uint id = ((IIntKey)source).Id` ;
  3. `foreach (kv in IntKeyValues) if (kv.Id == id) return kv.Value;`
  4. sinon `_defaultValue`. Chaînes associées (couleurs/tables) :
     `"ID = {0} (IntKey<{1}>)"`, `"[Invalid Key {0}]"`, `"Custom Key"`.
  Description : `"Converts an key (element) in an IntTable to a <T>"`.
- `IntKeyToEntityConfigPredicateTransformer.Transform` :
  1. `entityConfig = StaticTables.GetElement<EntityConfig>(_predicate)` /
     `(IntKey<UnitType>)source` (appels `0x18121CCB0`) ;
  2. évalue `IEntityConfigPredicate` (`IStaticGameDataProvider`,
     `IReadOnlyDictionary<IntKey<UnitType>, EntityConfig>`) ;
  3. retourne `bool`.
  Description : `"Evaluate a predicate (condition) on a Unit that returns
  true/false"`.
- `IntToValueTransformer<T>.Transform` : pour chaque `IntConditionValuePair`,
  évalue `Conditions` (`ComparisonNodeInt[]`) ; retourne le premier `Value`
  dont toutes les conditions sont vraies, sinon `_defaultValue`.
  Description : `"Converts an integer to a <T> based on conditions"`.

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `IntKeyToValueTransformer<T>` | `IIntKey` (interface `Uncapped`) | `IntKey<T>` | `T` |
| `IntKeyToEntityConfigPredicate` | `StaticTables` (0x18121CCB0), `IEntityConfigPredicate`, `IStaticGameDataProvider` | `IntKey<UnitType>` | `bool` |
| `IntToValueTransformer<T>` | `ComparisonNodeInt` (conditions) | `int` | `T` |

## 5. Points d'entrée

Référencer l'asset sur le `Bindable` cible ; `IntKeyType`/`IntKeyValues`
s'éditent via `ISerializeTypeTransformer`.

## 6. Contraintes

- Le source **doit** être une `IntKey<IntKeyType>` ; sinon `_defaultValue`.
- `IntKeyValues` est sérialisé via `"<IntKeyValues>k__BackingField"`.
- `IntKeyToEntityConfigPredicate` exige `StaticTables` initialisées (données
  statiques du jeu).
- `IntToValueTransformer` dépend de `ComparisonNodeInt[]` (conditions
  sérialisées) : une condition vide ⇒ `true`.

## 7. Exemples techniques

```csharp
public class IntKeyToSpriteTransformer : IntKeyToValueTransformer<Sprite> { }
// IntKeyType = typeof(UnitType) ; IntKeyValues = [{1, infantry}, {2, tank}]
// Transform(new IntKey<UnitType>(2), null) -> tank
// Transform(new IntKey<UnitType>(99), null) -> _defaultValue
```

## 8. Recettes

```powershell
python -u _utils_summarize.py _integ_dis_tf.u8.txt 0x1818F9870 0x183D6F570 0x1818FE670
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `IntKeyToValue` mappe `Id → Value` + `_defaultValue` | prouvé | 0x1818F9870 (`IdValuePair`, `_defaultValue`) |
| chaînes `"ID = {0} (IntKey<{1}>)"` / `"[Invalid Key {0}]"` | prouvé | 0x1818F9870 (`StaticTables`, `IIntKey`) |
| `IntKeyToEntityConfigPredicate` résout via `StaticTables` | prouvé | 0x183D6F570 (`0x18121CCB0`, `IEntityConfigPredicate`) |
| `IntToValueTransformer` évalue `Conditions` | prouvé | 0x1818FE670 (`IntConditionValuePair`, `ComparisonNodeInt`) |

**État** : complet.