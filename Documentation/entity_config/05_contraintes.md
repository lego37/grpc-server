# 05 — Contraintes

**Rôle** : ce que la couche de données impose.

---

## 1. Contraintes Unity

| Contrainte | Détail |
|---|---|
| `ScriptableObject` | `GlobalConfigDefinition`, `ClientGlobalConfigDefinition`, `IntTable`, `*Definition` |
| `[SerializeReference]` | `EntityConfigPredicateElement.Predicate`, `OverrideToProto._baseConverter` |
| `[SerializeField]` | champs privés (`_id`, `_labels`, ...) |
| `[CreateAssetMenu]` | `EntityConfigPredicateTable` |
| `LocalizedString` | `EntitlementDefinition`, `CosmeticDefinition`, `DeckRecommendationDefinition` |
| `AnimationCurve` | `SoundCollection` (LOT-07), pas ici |
| `GameObject` | `UnitPlacementRules._previewPrefab` |

## 2. Contraintes protobuf

| Contrainte | Détail |
|---|---|
| génération | `GamePb.*` est **généré** (`MessageParser`, `FieldCodec`) |
| champs répétés | `RepeatedField<T>` (`abilities_`, `labels_`, `attributes_`, ...) |
| nombres | proto `long`/`uint` ; `EntityConfig.unitRadius_` est `long` (`0x20`) |
| temps | `long` fixed64 ; conversion via `GameTimeConversion.FloatTimeToFixed64Time` (`0x183AFE3F0`) |
| inconnus | `UnknownFieldSet _unknownFields` (forward-compat) |
| champs | `public const int <X>FieldNumber` dans chaque message |

Le runtime **ne doit pas** dépendre du proto : `FromProto` copie vers les objets
`Uncapped`.

## 3. Contraintes des tables

| Contrainte | Détail |
|---|---|
| id | `IntegerElement._id` (`+0x14`) est un `uint` ; `_edit` (`+0x10`) marque l'édition |
| invalide | `IntKeyConsts.InvalidKeyId = 0`, `CustomKeyId = 0xFFFFFFFF` |
| absolut | `IntKey.InvalidKey` (id 0), `IntKey.CustomKey` (id max) |
| recherche | `IntTable._fastLookUp` (`Dictionary<uint, TElement>`) + `_elements[]` |
| nom | `IntKey.Name` : `0` → `INVALID_SELECTION`, `0xFFFFFFFF` → `"Custom Key"`, introuvable → `[Invalid Key {0}]` |
| duplication | `IntegerElement.OnDuplicateKeyFound(newKey)` réécrit `_id` |

## 4. Contraintes des filtres de labels

| Contrainte | Détail |
|---|---|
| requis | `RequiredLabels` : tous présents |
| exclus | `ExcludedLabels` : aucun présent |
| jeu vide | si `RequiredLabels` vide, tout passe ; si `ExcludedLabels` vide, rien n'est exclu |
| cache | `_requiredLabelSet` / `_excludedLabelSet` (`SparseSet`) invalidés puis reconstruits |
| protobuf | `GenericLabelFilter.ToProto()` → `GamePb.LabelFilter` (`RequiredLabels`/`UndesirableLabels`) |

## 5. Contraintes de valeurs

| Contrainte | Détail |
|---|---|
| attribut absent | `GetAttributeValue` renvoie `0` (pas `-1`) |
| division par coût | `PerCostValueModifier` **logge un warning** si coût total ≤ 0 et renvoie la valeur inchangée |
| division par supply | `PerSupplyValueModifier` idem (`supplyCost ≤ 0`) |
| condition | `ConditionalValueMultiplier` multiplie seulement si le prédicat passe |
| DPS | agrégation LINQ des abilities d'attaque (voir `10`) |

## 6. Contraintes de conversion

- Un `*ToProto` est **sans état** hormis les overrides (`OverrideToProto`).
- `BaseToProto.Inject(ClientGlobalConfigDefinition)` est appelé avant `ToProto`.
- `UpdateDynamicConfig(...)` peut modifier le proto selon la config dynamique
  (`DynamicGameConfig`, `FrontServerIntegration`, `Cosmetics`).
- Les overrides (`DevGlobalConfigToProto`, `FTUEGlobalConfigToProto`) ne doivent
  pas dupliquer la logique de base : ils dérivent de `OverrideToProto`.

## 7. Limites connues

- Les **corps** de `RGame.dll` exportés sont vides : le comportement vient du
  désassemblage de `GameAssembly.dll`.
- Les calculs DPS sont compilés en LINQ : le désassemblage prouve la
  **structure** (`Abilities` → `AttackAbilityConfig` → agrégation), pas chaque
  opérande arithmétique.
- Les messages `GamePb` (hors `EntityConfig`, `GlobalConfig`, `LabelFilter`)
  appartiennent à d'autres lots ; voir [`03_dependances.md`](03_dependances.md).
- Les définitions transverses documentent **les données** ; leur runtime est
  LOT-14.

## 8. Voir aussi

- [`07_pieges_et_limites.md`](07_pieges_et_limites.md)
- [`11_tables_et_integer_element.md`](11_tables_et_integer_element.md)
- [`12_conversion_config.md`](12_conversion_config.md)