# 07 — Pièges et limites

**Rôle** : erreurs prouvées ou déductibles du binaire, et limites explicites.

---

## 1. Pièges de comportement

| Piège | Réalité prouvée | Parade |
|---|---|---|
| `MetCost == true` implique assez de **supply** | faux : le retour est `primary && secondary`, la supply est seulement stockée dans `AbilityCostResult` (`0x183E6BB90`) | tester `result.HasEnoughSupply` séparément |
| `Passive` a un caster | `InstantiateCasterForAbility` retourne **`null`** pour `CastType = 9` (`0x18379E442`) | tester `caster != null` |
| un cast non implémenté échoue silencieusement | il lève `NotImplementedException("No Implementation for '{0}' Ability Caster")` | câbler la factory |
| le caster change quand `CastType` change | le caster est **mis en cache** par `AbilityGroup` (`_instantiatedCasters`) | recréer la factory / le groupe |
| `TargetUnitOrGround` teste le sol d'abord | faux : `CompositeAbilityCaster` est LIFO, l'unité (empilée en dernier) est testée d'abord | ordre d'empilement |
| `Range` proto en mètres | `Range` est un `long` converti par `2^-32` (`0x1864E3F74`) | utiliser `TargetAbilityConstraintConfig.Range` |
| `CurrentCharges >= 1` suffit pour tout | non : une aptitude sans charge utilise le cooldown (`CanCast`) | `12_couts` |

---

## 2. Pièges de données

| Piège | Détail |
|---|---|
| messages proto vides | `AttackAbility`, `MoveAbility`, `WorkerAbility`, `BuildExpansionAbility`, `RallyPointAbility`, `SelfDestruct(Denied)Ability`, `HoldPositionAbility`, `SpawnWorkerAbility`, `PatrolAbility`, `CancelDelayedCommandAbility` n'ont **aucun champ** : ce sont des marqueurs de oneof |
| durées en `long` | `lifetime`, `cooldown`, `warmUpTime`, `researchTimeMs`... sont entiers (ms) |
| `AttackAbilityUpgrade` vs `OutOfCombatUpgrade` | deux messages distincts selon le contexte |
| `TargetPriorityFilterType` n'est pas un enum | c'est une **classe asset** (`Name` + `TargetFilters`) |
| `AbilityConfig.canExecuteImmediately` / `executeImmediately` | deux champs booléens distincts (1 et 7) |

---

## 3. Pièges d'offset

| Piège | Détail |
|---|---|
| offsets des `Definition` | `AbilityDefinition` commence à `+0x18` (après l'en-tête `ScriptableObject`) |
| `_delayable` | booléen à `+0x1D`, suivi de `_resourceCost` à `+0x20` (alignement) |
| champs des `*AbilityConfig` | `AbilityConfig` de base : `_resourceCost` `+0x10`, `_charges` `+0x20`, `Delayable` `+0x30` |
| `AbilityCaster` | `<AbilityGroup>k__BackingField` `+0x10`, `ContextualCasting` `+0x20` |
| `SimAbilityCharge` | offsets flatbuffer `+0/+4/+8/+12/+16` (struct inline) |

---

## 4. Limites de la documentation

| Limite | Détail | Contournement |
|---|---|---|
| définitions de `Modifier` / `AttackModifier` | assets hors périmètre (LOT-08) | [`../RGame/`](../RGame/README.md) |
| conditions (`CastAbilityCondition`, ...) | LOT-11 | [`../signals/`](../signals/README.md) pour le mécanisme |
| IA natives qui choisissent une aptitude | [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md) | — |
| exécution native des `InputAction` | [`../HDRP/02_simulation_native.md`](../HDRP/02_simulation_native.md) | — |
| corps `RGame.dll` | **stubs** | désassembler `GameAssembly.dll` |

---

## 5. Fausses pistes

| Affirmation | Correction |
|---|---|
| « `AbilityConfig` est un seul type » | c'est une **hiérarchie** de ~20 classes, une par `AbilityOneofCase` |
| « `AbilityGroup` = l'aptitude » | le groupe porte le **style** et le **type de cast** ; l'aptitude est l'`AbilityDefinition` |
| « les coûts sont dans le proto uniquement » | `ResourceCost` existe aussi côté `Uncapped` (asset) et est converti |
| « `Range` est en float dans le proto » | `long` (scalé) |
| « `TargetGroundOrUnitAbilityCaster` implémente le choix » | il est vide ; la logique est dans `CompositeAbilityCaster` |

---

## 6. Voir aussi

- [`05_contraintes.md`](05_contraintes.md)
- [`12_couts_charges_et_cooldowns.md`](12_couts_charges_et_cooldowns.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)