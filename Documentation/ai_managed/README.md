# IA managée (profils, règles, lien natif)

**But** : documenter **toute la pile IA managée** du client retail `37822` : les
**57 types** qui décrivent un profil, assemblent des **règles floues**
(`Uncapped.AI`), les convertissent en **flatbuffer** et les poussent au **moteur
natif** (`AIProgram`), jusqu'au pilotage des joueurs IA (`AIManager`,
`AIPlayerProcess`).

**Périmètre** :

- `DiffableCs/RGame/Uncapped/AI/` (22 types : `HQRule`, `UnitRule`,
  `UnitAbilityRule`, `TacticalGroupRule`, collections, organisers, interfaces) ;
- runtime/authoring `Uncapped` : `AIProfile`, `AIProfileTable`,
  `AIProfileByWeight`, `AIProfilesByGameMode`, `AIProvingGroundsProfile`,
  `AIFuzzyTuning`, `AIManagementConfigDefinition`, `AIConfigDefinition`,
  `AICharacter*`, `AIDeck*`, `AICheatModifier*`, `AICosmeticCollection`,
  `AIPlayerNameManagementConfigDefinition`, `AIManager`, `AIPlayer`,
  `AIPlayerProcess`, `AIProgram`, `AIUnitDataFloat/Tag`, `AIFuzzyInfoBuffer` ;
- modèle de règle : `RuleEntry<T>`, `RulesList<T>`, `TacticalGroupCrispOutput` ;
- enums/states : `AIDifficultyCategory`, `AIType`, `AIStatus`,
  `AIS_EnabledConfig`, `AIRating`.

**Ce que cette documentation n'est pas** :

- ce n'est **pas** le moteur flou natif (fuzzy sets, inférence, pathfinding) :
  il est documenté dans [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md) ;
- ce n'est pas une fiche unités/aptitudes : `UnitGroupInput`,
  `ActiveAbilityGroup`, `AbilityGroup` sont référencés (LOT-04) ;
- ce n'est pas une fiche réseau : `PlayerGameHandle`, `GameModeConfig` (LOT-03/
  réseau) ;
- ce n'est pas une fiche cosmétiques : `Cosmetics`/`CosmeticItem` (docs
  `cosmetiques/`).

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**.
Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll`, de `il2cpp.json` ou des dumps managés. Voir
[`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Faits structurants** :

1. `AIFuzzyTuning` (asset) porte `IRuleOrganizer[] Rules` et expose
   `GetUnitRules`, `GetHQRules`, `GetUnitGroupAbilityRules`,
   `GetTacticalGroupRules`, `GetAllRules`, `LookUpRuleById`, `UpdateToDll`.
2. `AIManager.UpdateAIRuleData(armyId, tuning)` (`0x183B96720`) construit un
   `FlatBufferBuilder`, appelle `BuildFlatBuffer` (`0x183B94650`), sérialise en
   `byte[]`, l'épingle (`GCHandle`) et le pousse au natif via `AIProgram`.
3. `BuildFlatBuffer` appelle les 4 `Get*Rules()` et sérialise les
   `FuzzySet`, `CrispWeightValue`, `AIUnitDataFloat`, `AIUnitDataTag`.
4. `AIProgram` est le **pont P/Invoke** : `AIInit`, `AIStep`,
   `AIUpdateSimFrame`, `AIUpdateRule`, `GetAIInputAction`, `AICreateWorld`,
   `AIDestroyWorld`, ... ; `SetFuzzyLogicDll` choisit la DLL (`PluginOptions`).
5. Les règles sont des `ScriptableObject` (`HQRule`, `UnitRule`,
   `UnitAbilityRule`, `TacticalGroupRule`) et des organisers
   (`HQRuleSingle`, `HQRuleGroup`, `HQRuleInlineGroup`, `UnitRule*`,
   `UnitAbilityRuleGroup`, `TacticalRuleGroup`, `AIProfileOrganizer`).

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions | **complet** |
| [01_cartographie_stack.md](01_cartographie_stack.md) | 57 types, familles | **complet** |
| [02_flux_execution.md](02_flux_execution.md) | init → profil → règles → natif → input | **complet** |
| [03_dependances.md](03_dependances.md) | qui dépend de quoi | **complet** |
| [04_points_entree_et_extensions.md](04_points_entree_et_extensions.md) | où intervenir | **complet** |
| [05_contraintes.md](05_contraintes.md) | flatbuffers, P/Invoke, assets | **complet** |
| [06_recettes.md](06_recettes.md) | recettes reproductibles | **complet** |
| [07_pieges_et_limites.md](07_pieges_et_limites.md) | pièges vérifiés, limites | **complet** |
| [08_verifications.md](08_verifications.md) | commandes et résultats | **complet** |
| [09_modele_de_donnees.md](09_modele_de_donnees.md) | profils, configs, decks, personnages | **complet** |
| [10_regles_et_organizers.md](10_regles_et_organizers.md) | 22 types `Uncapped.AI` | **complet** |
| [11_lien_natif.md](11_lien_natif.md) | `AIFuzzyTuning` → flatbuffer → `AIProgram` | **complet** |
| [12_runtime_aiplayer.md](12_runtime_aiplayer.md) | `AIManager`, `AIPlayerProcess` | **complet** |
| [services/README.md](services/README.md) | index des 6 fiches de service | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 5 fiches de fonctions | **complet** |

---

## 2. Résumé en une page

```text
ASSETS (ScriptableObject)
  AIProfileTable (IntTable<AIProfile>)
    AIProfile { Enable, GameMode, Name, AIConfigDefinition, AIFuzzyTuning }
      AIConfigDefinition -> AIRating, AICheatModifierBy*, AIDeck[]
      AIFuzzyTuning
        [SerializeReference] IRuleOrganizer[] Rules
          AIProfileOrganizer -> AIProfileObject.Rules
          HQRuleSingle / HQRuleGroup / HQRuleInlineGroup
          UnitRuleSingle / UnitRuleGroup
          UnitAbilityRuleGroup
          TacticalRuleGroup
        FuzzySetTuning, CrispValues, AllowedUnits

RUNTIME
  AIManager (ScriptableObject, IDisposable)
    Init(...) ; InitForGame(sim, serverManager)
    ActiveAIProfile/ActiveAIProfileId ; SetDefaultAIOverride
    UpdateAIRuleData(armyId, tuning)           0x183B96720
      -> new FlatBufferBuilder
      -> BuildFlatBuffer(builder, tuning)      0x183B94650
           GetUnitRules / GetHQRules / GetUnitGroupAbilityRules /
           GetTacticalGroupRules -> FuzzySet, CrispWeightValue,
           AIUnitDataFloat, AIUnitDataTag
      -> ToSizedArray + GCHandle.Alloc
      -> AIProgram.AIUpdateRule(world, armyId, ptr, size)
    AIPlayerProcess (par armée) : Init, Host/Join, UpdateAI
    AIProgram : AIInit, AIStep, AIUpdateSimFrame, AIUpdateRule,
                GetAIInputAction, AICreateWorld, AIDestroyWorld, ...
```

**Chaîne de décision** :

```text
AIProfile -> AIFuzzyTuning -> IRuleOrganizer.GetRules()
   -> IRuleSet<Input,Output> (HQRule/UnitRule/UnitAbilityRule/TacticalGroupRule)
   -> flatbuffer (BuildFlatBuffer)
   -> AIProgram.AIUpdateRule
   -> moteur natif (fuzzy) -> AIProgram.GetAIInputAction
   -> AIPlayerProcess lit l'InputAction et émet les commandes
```

---

## 3. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Comprendre les données | `09_modele_de_donnees.md` |
| Comprendre les règles | `10_regles_et_organizers.md` |
| Comprendre le lien natif | `11_lien_natif.md` |
| Comprendre le runtime | `12_runtime_aiplayer.md` |
| Ajouter une règle / un profil | `06_recettes.md` → `04_points_entree` |
| Diagnostiquer une IA muette | `07_pieges_et_limites.md` |

---

## 4. Avancement

| Livrable | État |
|---|---|
| Index + 13 fiches transverses | **complet** |
| 6 fiches de service (57 types) | **complet** |
| 5 fiches de fonctions | **complet** |
| Audit de couverture (57 types, 0 absent) | **complet** |

Toute fiche dont l'état n'est pas « complet » est un **bug de documentation** :
voir [`../LEDGER/09_roadmap_documentation.md`](../LEDGER/09_roadmap_documentation.md)
(lot LOT-10).

---

## 5. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé** : lu dans un désassemblage, `il2cpp.json` ou un dump managé.
- **observé** : constaté au runtime.
- **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce
  dossier n'est « inférée »**.
- **reconstruction** : proposition, pas le retail.
- Les offsets (`+0x10`) sont ceux du dump managé (`Field offset`).
- Le moteur flou natif est **hors périmètre** : voir
  [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md).