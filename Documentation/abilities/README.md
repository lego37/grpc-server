# Capacités et combat (`Uncapped` abilities, ciblage, coûts, statuts)

**But** : documenter **toute la pile** des capacités du client retail `37822`,
de façon à **écrire du code** qui charge une `AbilityDefinition`, la convertit en
`AbilityConfig`, choisit le bon `IAbilityCaster`, cible, valide le coût, produit
un `InputAction` et applique des `StatusEffect` — sans deviner aucune règle.

**Périmètre** : **118 types** de `Uncapped` (capacités, casters, ciblage,
statuts, données de coût) + **57 messages protobuf** `GamePb` + **5 types
flatbuffer** de simulation.

- `DiffableCs/RGame/Uncapped/Ability*.cs`, `*AbilityDefinition.cs`,
  `*AbilityConfig.cs`, `*Caster*.cs`, `StatusEffect*.cs`, `Target*.cs`,
  `ResourceCost.cs`, `Charges.cs`, `Prerequisite.cs`, `LabelFilter.cs` ;
- `DiffableCs/RGame.Generated/GamePb/AbilityConfig.cs` et messages associés ;
- `DiffableCs/RGame.Generated/Uncapped/Flatbuffers/SimAbilityCharge.cs`,
  `EntityAbilityChargesBuffer.cs`, `EntityStatusEffectsBuffer.cs`,
  `UnitGroupAbilityOutput.cs`, `AbilityUseTrack.cs`.

**Ce que cette documentation n'est pas** :

- ce n'est pas une deuxième fiche deck : les **slots** d'aptitudes du deck sont
  dans [`../deck_unite/`](../deck_unite/README.md) ; ici on documente le **cast** ;
- ce n'est pas une fiche EntityConfig : les `ModifierDefinition`,
  `AttackModifierDefinition`, `EntityConfig` et prédicats sont dans LOT-08
  ([`../RGame/`](../RGame/README.md), à compléter) ; ici on documente leur
  **utilisation** par les capacités ;
- ce n'est pas une fiche IA : les règles IA qui choisissent une aptitude sont
  dans [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md) ;
- ce n'est pas une fiche signaux : `CastAtTargetSignal` est documenté dans
  [`../signals/`](../signals/README.md).

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**
(stubs). Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll` (build `37822`), de la table `il2cpp.json` ou des dumps
managés. Voir [`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Règle de résolution** : les types ne sont pas regroupés dans un namespace
dédié ; la liste exacte des **118 types** est figée dans
`serveur/analysis/_abilities_types.txt` et auditée par
`_audit_roadmap_types.py --types-file`. Les messages protobuf sont extraits par
`_abilities_protos.py`.

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions | **complet** |
| [01_cartographie_stack.md](01_cartographie_stack.md) | les 118 types, champs, offsets | **complet** |
| [02_flux_execution.md](02_flux_execution.md) | chargement → config → caster → commande | **complet** |
| [03_dependances.md](03_dependances.md) | qui dépend de quoi | **complet** |
| [04_points_entree_et_extensions.md](04_points_entree_et_extensions.md) | où intervenir, comment étendre | **complet** |
| [05_contraintes.md](05_contraintes.md) | Unity, protobuf, fixed-point, thread | **complet** |
| [06_recettes.md](06_recettes.md) | recettes reproductibles | **complet** |
| [07_pieges_et_limites.md](07_pieges_et_limites.md) | pièges vérifiés, limites | **complet** |
| [08_verifications.md](08_verifications.md) | commandes et résultats attendus | **complet** |
| [09_modele_de_donnees.md](09_modele_de_donnees.md) | `AbilityDefinition` → `AbilityConfig` → proto | **complet** |
| [10_assets_et_chargement.md](10_assets_et_chargement.md) | ScriptableObjects, tables, conversion | **complet** |
| [11_ciblage_et_filtres.md](11_ciblage_et_filtres.md) | constraints, priority filters, placement | **complet** |
| [12_couts_charges_et_cooldowns.md](12_couts_charges_et_cooldowns.md) | `MetCost`, charges, cooldown, repeat | **complet** |
| [13_statuts_et_modifiers.md](13_statuts_et_modifiers.md) | `StatusEffect`, `Modifier` | **complet** |
| [14_aptitudes_specifiques.md](14_aptitudes_specifiques.md) | les 20+ aptitudes concrètes | **complet** |
| [services/README.md](services/README.md) | index des 12 fiches de service | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 6 fiches de fonctions | **complet** |
| [annexes/protos.md](annexes/protos.md) | 57 messages `GamePb` (champs + numéros) | **complet** |
| [annexes/flatbuffers.md](annexes/flatbuffers.md) | 5 types flatbuffer de simulation | **complet** |

---

## 2. Résumé en une page

```text
Assets (ScriptableObject)
  AbilityDefinition (abstraite)      _resourceCost, _prerequisite, _charges,
    ├─ AttackAbilityDefinition        _group, _secondaryGroup, _delayable
    ├─ BuildExpansionAbilityDefinition
    ├─ BuildUnitFromDeckAbilityDefinition
    ├─ ApplyStatusEffectAbilityDefinition
    └─ ... (~22)
  AbilityGroup (ScriptableObject)    CastType, IsRepeatable, SmartCasting,
                                     UIVisibilityState, ButtonVisual, cursor...
  AbilityTable / AbilityPresentationTable / AbilityRepeatTimeTable
  StatusEffectTable / TargetPriorityFilterTable

Conversion runtime
  AbilityDefinition.ToProto()        -> GamePb.AbilityConfig (oneof)
  AbilityConfig.FromProto(...)       -> config runtime (coûts, ciblage)
  StaticGameData                     -> tables indexées par clé

Entrée joueur
  AbilityButtonAction (UI) -> IAbilityInputHandler.OnActivateAbilityInputAction
    -> UnitSelector.ActivateAbility(button, info)
       -> IAbilityGrid.GetAbilityGroup(button) -> AbilityGroup
       -> AbilityCasterFactory.GetAbilityCaster(group)
          -> switch (group.CastType) -> caster concret
       -> caster.Activate(...) puis caster.ProcessMapInput/ProcessPointerInput
          -> CasterInputResult { ICommand, ContinueCasting, AbilityGroup, ... }

Commande
  ExecuteTargetUnitCommand / ExecuteTargetGroundCommand -> InputAction.ToProto()
  -> Simulation (natif) exécute et renvoie les buffers de frame

Coût / charges / statuts
  AbilityConfig.MetCost(resources, armyId, out AbilityCostResult)
  AbilityConfig.CanCast(frameBuffers, entityId, armyId)
  SimAbilityChargeExtensions.CanCast(SimAbilityCharge)
  StatusEffect (Definition, Table, Modifiers) + ApplyStatusEffectAbility
```

**Fait structurant** : `AbilityCasterFactory.InstantiateCasterForAbility`
**mappe directement** `AbilityCastType` (2..10) sur 9 classes concrètes, et lève
`NotImplementedException("No Implementation for '{0}' Ability Caster")` hors
plage. C'est le point unique qui décide du comportement d'entrée.

**Second fait structurant** : `TargetUnitOrGround` n'est pas une classe mais un
`CompositeAbilityCaster(2)` qui empile un `TargetGroundAbilityCaster` puis un
`TargetUnitAbilityCaster` ; le parcours est **LIFO** (l'unité est testée avant
le sol).

**Troisième fait structurant** : `AbilityConfig.MetCost(..., out result)`
retourne **primary && secondary**, pas la supply ; la supply est calculée et
stockée dans `AbilityCostResult.HasEnoughSupply` mais n'est pas incluse dans le
booléen retourné (prouvé `0x183E6BB90`).

---

## 3. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Comprendre le modèle | `09_modele_de_donnees.md` → `annexes/protos.md` |
| Comprendre le cast | `02_flux_execution.md` → `services/03_ability_casters.md` → `fonctions/02_caster_factory.md` |
| Ajouter une aptitude | `04_points_entree_et_extensions.md` → `06_recettes.md` |
| Diagnostiquer « le bouton ne cast pas » | `07_pieges_et_limites.md` → `12_couts_charges_et_cooldowns.md` |
| Comprendre le ciblage | `11_ciblage_et_filtres.md` → `services/05_ciblage.md` |
| Comprendre les statuts | `13_statuts_et_modifiers.md` |

---

## 4. Avancement

| Livrable | État |
|---|---|
| Index + 15 fiches transverses | **complet** |
| 12 fiches de service (118 types) | **complet** |
| 6 fiches de fonctions | **complet** |
| 2 annexes (protos, flatbuffers) | **complet** |
| Réimplémentation C# par méthode | **complet** |
| Audit de couverture (118 types, 0 absent) | **complet** |

Toute fiche dont l'état n'est pas « complet » est un **bug de documentation** :
voir [`../LEDGER/09_roadmap_documentation.md`](../LEDGER/09_roadmap_documentation.md)
(lot LOT-04).

---

## 5. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé** : lu dans un désassemblage, un dump managé ou un asset.
- **observé** : constaté au runtime.
- **inféré** : déduit sans observation directe ; à ce jour **aucune affirmation
  de ce dossier n'est « inférée »** : les points qui l'étaient (mapping
  `CastType` → caster, ordre du composite, retour de `MetCost`) ont été prouvés
  par désassemblage.
- **reconstruction** : proposition, pas le retail.
- Les offsets de champs (`+0x10`) sont ceux du dump managé (`Field offset`).