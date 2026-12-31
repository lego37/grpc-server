# EntityConfig, valeurs, prédicats et conversion (`Uncapped` data)

**But** : documenter la **couche de données de configuration** du client retail
`37822` : les **89 types** qui décrivent une entité (`EntityConfig`), calculent
ses valeurs (DPS, portée, attributs), filtrent par labels, indexent par clés
entières (`IntKey`/`IntTable`/`IntegerElement`) et convertissent les assets
`ScriptableObject` en protobuf (`*ToProto`).

**Périmètre** :

- `DiffableCs/RGame/Uncapped/EntityConfig*.cs` et `IEntityConfig*.cs` ;
- tables et clés : `IntegerElement`2`, `IntTable`2`, `IntKey`1`, `IInt*`,
  `IntKeyConsts`, attributs `IntKey*` ;
- filtres de labels : `*LabelFilter*`, `IGenericLabelFilter`,
  `GenericLabelFilter`1` et `GamePb.LabelFilter` ;
- configuration globale : `GlobalConfig`, `GlobalConfigDefinition`,
  `ClientGlobalConfigDefinition`, `GamePb.GlobalConfig` ;
- conversion : `GameDataConverter`, `IToProtoConverter`, `BaseToProto`,
  `OverrideToProto`, `*ToProto` (global, armées, actions initiales, capacités) ;
- définitions transverses : rotation d'unités, modificateurs d'attaque,
  recommandations de deck, quêtes, saisons, progression, battle pass, bundles,
  entitlements, cosmétiques, régions, social, sondages, services.

**Ce que cette documentation n'est pas** :

- ce n'est pas une fiche capacités : `AbilityDefinition`, `AttackDefinition`,
  `UnitDefinition`, `ModifierDefinition`, `StatusEffectDefinition`,
  `GeneratorDefinition` appartiennent à LOT-04 ;
- ce n'est pas une fiche objectifs : `ProvingGroundsDefinition`,
  `ObjectiveFramework/*` appartiennent à LOT-05 ;
- ce n'est pas une fiche IA : `AI*Definition`, `AIManagementConfigDefinition`...
  appartiennent à LOT-10 ;
- ce n'est pas une fiche quêtes/social en runtime : les **définitions** sont ici,
  mais leur exécution (LOT-14) est ailleurs.

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**.
Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll`, de `il2cpp.json` ou des dumps managés. Voir
[`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Faits structurants** :

1. `EntityConfig.FromProto(GamePb.EntityConfig, StaticGameData)`
   (`0x183E6CB70`) est le **point d'entrée** : il copie les champs proto vers le
   runtime, résout les abilities via `StaticTables.GetAbilityConfig(uint)`
   (`0x183E722D0`), construit `LabelSet` (`SparseSet`) et applique
   `AttackConfig.FromProto` (`0x1837AFAD0`).
2. `EntityConfig.GetAttributeValue` (`0x183E6DD90`) parcourt `Attributes`
   (`+0x50`) et renvoie `value` (`+0x14`) du `GameAttribute` dont `type`
   (`+0x10`) correspond, sinon `0`.
3. Les **prédicats** (`IEntityConfigPredicate.PassesCondition`) et les
   **valeurs calculées** (`IEntityConfigFieldValueCalculator.GetValue`) ont des
   corps **désassemblés et prouvés** (voir
   [`10_valeurs_calculees_et_predicats.md`](10_valeurs_calculees_et_predicats.md)).
4. `IntKey<T>` est un `uint` (`_id`) : `0` = `InvalidKeyId`, `0xFFFFFFFF` =
   `CustomKeyId` ; `ToProto()` renvoie cet id.
5. `GlobalConfigToProto.ToProto` (`0x183DB25E0`) convertit les **temps float**
   en **fixed64** via `GameTimeConversion.FloatTimeToFixed64Time`
   (`0x183AFE3F0`).

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions | **complet** |
| [01_cartographie_stack.md](01_cartographie_stack.md) | 89 types, familles, offsets | **complet** |
| [02_flux_execution.md](02_flux_execution.md) | asset → proto → runtime → calculs | **complet** |
| [03_dependances.md](03_dependances.md) | qui dépend de quoi | **complet** |
| [04_points_entree_et_extensions.md](04_points_entree_et_extensions.md) | où intervenir | **complet** |
| [05_contraintes.md](05_contraintes.md) | Unity, protobuf, tables, fixed64 | **complet** |
| [06_recettes.md](06_recettes.md) | recettes reproductibles | **complet** |
| [07_pieges_et_limites.md](07_pieges_et_limites.md) | pièges vérifiés, limites | **complet** |
| [08_verifications.md](08_verifications.md) | commandes et résultats | **complet** |
| [09_modele_entityconfig.md](09_modele_entityconfig.md) | champs runtime/proto | **complet** |
| [10_valeurs_calculees_et_predicats.md](10_valeurs_calculees_et_predicats.md) | valeurs et prédicats prouvés | **complet** |
| [11_tables_et_integer_element.md](11_tables_et_integer_element.md) | `IntKey`/`IntTable`/`IntegerElement` | **complet** |
| [12_conversion_config.md](12_conversion_config.md) | `GlobalConfig` → proto → runtime | **complet** |
| [13_definitions_transverses.md](13_definitions_transverses.md) | 32 définitions de données | **complet** |
| [14_assets_et_chargement.md](14_assets_et_chargement.md) | assets, tables, chargement | **complet** |
| [services/README.md](services/README.md) | index des 8 fiches de service | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 6 fiches de fonctions | **complet** |

---

## 2. Résumé en une page

```text
ASSETS (ScriptableObject)
  GlobalConfigDefinition            champs de partie (durées, coûts, filtres)
  ClientGlobalConfigDefinition      réglages client (slots cosmétiques, decks)
  EntityConfig (asset? -> proto)    données d'unité
  *Definition (quêtes, saisons…)    données de méta-progression

CONVERSION (aller)
  GlobalConfigToProto.ToProto      -> GamePb.GlobalConfig
  DevGlobalConfigToProto           -> overrides dev
  FTUEGlobalConfigToProto          -> overrides FTUE
  AbilityDefinitionToProto         -> GamePb.AbilityConfig
  ArmyToProto / FTUE*              -> GamePb.ArmyConfig
  InitialActionToProto / FTUE*     -> GamePb.InputAction
  ServiceDataConfigDefinition      -> GamePb.ServiceDataConfig
  GameDataConverter                -> 4 convertisseurs + listes de types

PROTOBUF (GamePb)
  EntityConfig, GlobalConfig, LabelFilter, ServiceDataConfig…

RUNTIME (Uncapped)
  EntityConfig.FromProto(proto, StaticGameData)
    -> UnitType, UnitRadius, SupplyCost, VisionRange, LeaderPriority,
       Selectable, Targetable, UnitPlacementRules, ResourceCost,
       Prerequisite, Charges, GameAttribute[], CastType, DeckSlotFlags,
       Labels[], LabelSet (SparseSet), FowPersistence, AttackConfig,
       Abilities[], CreateUnitAbilityVisual
  GetAttributeValue / TryGetAttributeValue  (attributs typés)
  GetActiveAbility / GetActiveAbilityGroups

VALEURS ET PRÉDICATS
  IEntityConfigFieldValueCalculator  (DPS, portée, attribut)
  IEntityConfigPredicate             (always-fails, labels, bonus, splash)
  IEntityConfigValueModifier         (conditionnel, par coût, par supply)
  IEntityConfigRangeModifier         (override de portée par unité)

TABLES ET CLÉS
  IntegerElement<TElement,TTable>  _edit(+0x10) _id(+0x14)
  IntKey<TElement>                 _id(uint) ; 0 invalide, 0xFFFFFFFF custom
  IntTable<TElement,TTable>        _elements[] + _fastLookUp
  LabelFilter / GenericLabelFilter  RequiredLabels / ExcludedLabels
```

**Chaîne de conversion** :

```text
GlobalConfigDefinition --ToProto--> GamePb.GlobalConfig --FromProto--> GlobalConfig (runtime)
GamePb.EntityConfig    --FromProto--> EntityConfig (runtime) --calcule--> valeurs
```

---

## 3. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Comprendre les données d'unité | `09_modele_entityconfig.md` |
| Comprendre les calculs | `10_valeurs_calculees_et_predicats.md` |
| Comprendre les tables | `11_tables_et_integer_element.md` |
| Comprendre la conversion | `12_conversion_config.md` |
| Ajouter une définition | `13_definitions_transverses.md` → `04_points_entree` |
| Diagnostiquer une valeur `0` | `07_pieges_et_limites.md` |

---

## 4. Avancement

| Livrable | État |
|---|---|
| Index + 15 fiches transverses | **complet** |
| 8 fiches de service (89 types) | **complet** |
| 6 fiches de fonctions | **complet** |
| Audit de couverture (89 types, 0 absent) | **complet** |

Toute fiche dont l'état n'est pas « complet » est un **bug de documentation** :
voir [`../LEDGER/09_roadmap_documentation.md`](../LEDGER/09_roadmap_documentation.md)
(lot LOT-08).

---

## 5. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé** : lu dans un désassemblage, `il2cpp.json` ou un dump managé.
- **observé** : constaté au runtime.
- **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce
  dossier n'est « inférée »**.
- **reconstruction** : proposition, pas le retail.
- Les offsets (`+0x10`) sont ceux du dump managé (`Field offset`).