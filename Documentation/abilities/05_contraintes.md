# 05 — Contraintes

**Rôle** : ce que le système de capacités impose (moteur, protobuf, fixed-point,
thread).

---

## 1. Contraintes de données

| Contrainte | Détail | Preuve |
|---|---|---|
| 1 proto = 1 classe runtime | `AbilityConfig` (oneof) ↔ ~20 classes `*AbilityConfig` | `CreateAbilityByType` `0x183E6B150` |
| index par `IntKey` | `IntKey<Ability>`, `IntKey<StatusEffect>`, `IntKey<Modifier>`, `IntKey<AttackModifier>` | champs des configs |
| coûts bornés | `ResourceCost.PrimaryResourceMax = SecondaryResourceMax = 10000` | `ResourceCost.cs` |
| charges bornées à l'édition | `Charges` : `[Range(0,10)]` charges, `[Range(0,1000)]` cooldown/lifetime | `Charges.cs` |
| `Range` proto en entier | `TargetAbilityConstraint.Range` est un `long`, converti en float par `FromProto` (constante `2^-32` `0x1864E3F74`) | `0x1837B5C70` |
| durées proto en entier | `lifetime`, `cooldown`, `warmUpTime`... sont des `long` (ms) ; conversion runtime côté config | `annexes/protos.md` |

---

## 2. Contraintes Unity

| Sujet | Détail |
|---|---|
| `AbilityDefinition` / `AbilityGroup` / tables | `ScriptableObject` (`CreateAssetMenu`, `[SerializeField]`) |
| casting d'asset | `IntKey<T>` référence une entrée de table, pas un objet |
| localisation | `LocalizedString` (`_localizedName`, `_localizedDesc`, `InGameTooltipTag`) |
| sprites / prefabs | `AbilityPresentationElement.Icon` (`+0x18`), `UnitPlacementRules._previewPrefab` |
| curseurs | `IntKey<CursorElement>` (`CursorOverride`, `ContextHoverCursor`, ...) |
| UI | `AbilityButtonAction` hérite d'un comportement UI (pointer enter/exit, tweens) |
| material instances | `IMaterialInstancePool` (preview de placement, tooltip coût) |

---

## 3. Contraintes de cast

| Contrainte | Détail | Preuve |
|---|---|---|
| un caster par `AbilityGroup` | cache `_instantiatedCasters` (`+0x80`) | `0x18379DE40` |
| `Passive` (9) → pas de caster | `InstantiateCasterForAbility` retourne `null` | `0x18379E442` |
| cast non implémenté → exception | `NotImplementedException` | `0x18379E4DB` (chaîne) |
| `TargetUnitOrGround` = composite | 2 casters empilés, parcours LIFO | `0x18379DF10`, `0x18379F050` |
| ordre de validation | `MetCost` puis `CanCast` (charges, tech) | `12` |

---

## 4. Contraintes de coût

`AbilityConfig.MetCost(resources, armyId, out AbilityCostResult)` retourne
`HasEnoughPrimaryResource && HasEnoughSecondaryResource` ; la supply est
calculée (`HasEnoughSupply`) mais **n'est pas incluse** dans le booléen retourné
(preuve : `0x183E6BB90`, `setae` final sur `[r14]`/`[r14+1]`). Ne pas écrire du
code qui suppose que `MetCost == true` implique assez de supply.

`CanCast` ajoute (selon le type) : charges (`SimAbilityCharge`), prérequis de
tech (`TryGetArmyTechInfo` `0x183C6F480`), labels d'unité.

---

## 5. Contraintes de simulation

| Sujet | Détail |
|---|---|
| déterminisme | les commandes partent en proto (`InputAction`) ; le natif exécute |
| charges | `SimAbilityCharge` (flatbuffer) : `CurrentCharges` float, `MaxCharges`, `AvailableRecharges`, `Cooldown` |
| statuts | `EntityStatusEffectsBuffer` (flatbuffer) |
| thread | création de commandes sur le thread principal ; ne pas appeler un caster depuis un job |

---

## 6. Contraintes de version

| Contrainte | Détail |
|---|---|
| build figé | tous les offsets viennent du build `37822` |
| `RGame.dll` = stubs | seule `GameAssembly.dll` fait foi |
| champs `DEPRECATED_*` | `AbilityGroupType.DEPRECATED_Patrol = 3` : ne pas réutiliser la valeur |

---

## 7. Limites connues

- `AttackAbility`, `BuildExpansionAbility`, `WorkerAbility`, `MoveAbility`,
  `PatrolAbility`, `RallyPointAbility`, `SelfDestruct(Denied)Ability`,
  `HoldPositionAbility`, `SpawnWorkerAbility` sont des **messages protobuf
  vides** (marqueurs de type) : toute la donnée est dans les champs communs
  d'`AbilityConfig` ou dans la définition d'asset.
- Les définitions de `Modifier` / `AttackModifier` (assets) sont hors périmètre
  (LOT-08) ; ici on documente leur **référence** par `IntKey<...>`.

---

## 8. Voir aussi

- [`12_couts_charges_et_cooldowns.md`](12_couts_charges_et_cooldowns.md)
- [`07_pieges_et_limites.md`](07_pieges_et_limites.md)
- [`annexes/protos.md`](annexes/protos.md)