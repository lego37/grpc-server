# 07 — Pièges et limites

**Rôle** : erreurs vérifiées et limites explicites.

---

## 1. Pièges de comportement

| Piège | Réalité prouvée | Parade |
|---|---|---|
| `GetAttributeValue` renvoie `-1` | il renvoie `0` (`xorps xmm0,xmm0`) si absent (`0x183E6DD90`) | tester `TryGetAttributeValue` |
| un attribut manquant vaut `null` | `Attributes` est un `GameAttribute[]` ; absent = 0 | vérifier `AttrCount` |
| `IsValidInBuildReleaseForSlot` = égalité | c'est `(flags & slot) == slot` (`0x183E6DE60`) | passer un flag unique |
| `AlwaysFailsPredicate` peut passer | `xor al,al; ret` → **false** | ne pas l'utiliser comme passe-partout |
| `DoesSplashDamagePredicate` regarde les dégâts | il regarde `AttrSplashDamageRadius` (`AttributeType=7`) > 0 (`0x183B8C6D0`) | vérifier le rayon |
| `PerCostValueModifier` divise toujours | warning + valeur inchangée si coût ≤ 0 (`0x183B8D220`) | fournir un `ResourceCost` |
| `IntKey` par défaut = valide | id `0` = `InvalidKeyId` | utiliser `IntKey.InvalidKey` consciemment |

## 2. Pièges de tables

| Piège | Détail |
|---|---|
| `IntKey.Name` introuvable | renvoie `[Invalid Key {0}]` si la table n'est pas chargée |
| `IntTable` non rebuild | `_fastLookUp` doit être reconstruit (`RebuildFastLookup`) |
| duplicata d'id | `OnDuplicateKeyFound` réécrit `_id` silencieusement |
| `CustomKeyId` | `0xFFFFFFFF` = `"Custom Key"`, pas une entrée de table |
| sérialisation | une `IntKey<>` sérialise un `uint` : déplacer une entrée casse les références |

## 3. Pièges de conversion

| Piège | Détail |
|---|---|
| temps flottants | doivent passer par `FloatTimeToFixed64Time` (échelle fixe) |
| `GamePb.*` mutable | c'est un DTO ; ne pas l'utiliser comme runtime |
| `RepeatedField` | lecture seule côté runtime : copier vers `T[]` |
| `FromProto` sans `StaticGameData` | abilities/labels non résolus + warning « mainline server has a new version? » |
| overrides | `OverrideToProto` doit chaîner `_baseConverter.ToProto` |
| enum | `AttributeType` est **généré** ; l'éditer casse l'alignement |

## 4. Pièges de filtres

| Piège | Détail |
|---|---|
| sens de `UndesirableLabels` | proto = exclus ; runtime = `ExcludedLabels` |
| jeu vide | `RequiredLabels` vide = passe toujours ; `ExcludedLabels` vide = n'exclut rien |
| cache | après modification des tableaux, le `SparseSet` doit être invalidé |
| `LabelFilter` vs `PresentationLabelFilter` | deux espaces de labels distincts (`EntityLabel` vs `PresentationLabel`) |

## 5. Limites explicites

| Limite | Détail | Renvoi |
|---|---|---|
| `AbilityDefinition`, `AttackDefinition`, `UnitDefinition` | LOT-04 | [`../abilities/`](../abilities/README.md) |
| `ProvingGroundsDefinition`, `ObjectiveFramework` | LOT-05 | [`../objectives/`](../objectives/README.md) |
| `AI*Definition` | LOT-10 | — |
| runtime quêtes/social/régions | LOT-14 | — |
| DPS exact | compilé LINQ ; structure prouvée | [`10_valeurs_calculees_et_predicats.md`](10_valeurs_calculees_et_predicats.md) |
| corps `RGame.dll` | stubs | désassembler `GameAssembly.dll` |

## 6. Fausses pistes

| Affirmation | Correction |
|---|---|
| « `EntityConfig` est un asset » | le runtime est construit par `FromProto` ; l'asset est côté serveur/convertisseur |
| « `GlobalConfig` = `GlobalConfigDefinition` » | l'un est runtime, l'autre est un `ScriptableObject` |
| « `IntegerElement` contient le nom » | `GetName()` est abstrait ; l'id est `_id` |
| « `IntKey` est une référence » | c'est un `uint` |
| « `GamePb` est la source de vérité » | c'est un DTO généré |
| « `DoesBonusDamageToLabel` renvoie le bonus » | c'est un `bool` (bonus > 0) |

## 7. Voir aussi

- [`05_contraintes.md`](05_contraintes.md)
- [`11_tables_et_integer_element.md`](11_tables_et_integer_element.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)