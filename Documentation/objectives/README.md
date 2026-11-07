# Objectifs, FTUE et Proving Grounds (`Uncapped.ObjectiveFramework`)

**But** : documenter **toute la pile** du contenu solo de Battle Aces : les
**119 types** du framework d'objectifs, les **207 assets** structurants, les
**deux graphes d'état Visual Scripting** (FTUE et tutoriel menu) et le flux
d'exécution complet — de façon à **écrire du code** qui rejoue le FTUE, ajoute
une étape ou reconstruit un tutoriel.

**Périmètre** :

- `DiffableCs/RGame/Uncapped/ObjectiveFramework/` (92 fichiers) ;
- `DiffableCs/RGame.ObjectiveFramework/` (24 fichiers) ;
- `Assets/MonoBehaviour/` (136 `ObjectiveDefinition`, 26 tips, 22 steps menu,
  16 groupes de tips, 1 `OpponentObjectiveDefinition`) ;
- `Assets/` (1 `MissionDefinition`, 1 `ObjectiveController`, 2
  `ProvingGroundsDefinition`) ;
- **graphes** : `FTUEtutorial.asset`, `MainMenuTutorial.asset` (StateGraph) +
  `AttackMissionCommon.asset`, `ObjectiveStage.asset` (macros).

**Ce que cette documentation n'est pas** :

- ce n'est pas une fiche UI : les écrans et ViewModels sont dans
  [`../ui_menus/`](../ui_menus/README.md) ; ici on documente les **objectifs** ;
- ce n'est pas une fiche conditions : les conditions concrètes (`Condition`,
  `AnyTechUpCondition`, ...) sont dans LOT-11 ;
- ce n'est pas une fiche capacités : les `AbilityGroup` manipulés par les
  unités sont dans [`../abilities/`](../abilities/README.md) ;
- ce n'est pas une fiche signaux : `GameIntroCompletedSignal`,
  `ReadyToPlaySignal` sont dans [`../signals/`](../signals/README.md).

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**.
Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll`, de `il2cpp.json`, des dumps managés ou des **assets**
(graphes Visual Scripting sérialisés en JSON). Voir
[`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Découverte structurante** : la logique des missions n'est **pas** dans le C#
seul. Les deux missions (`FTUEtutorial`, `MainMenuTutorial`) sont des
**StateGraph** Unity Visual Scripting dont les états embarquent des **unités
personnalisées** (`Uncapped.ObjectiveFramework.*`, catégorie `RGame`). Le C#
fournit les unités, le `ObjectiveOwner` et l'UI ; l'**enchaînement** est dans
les assets. Ce dossier documente les deux.

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions | **complet** |
| [01_cartographie_stack.md](01_cartographie_stack.md) | 119 types, enums, assets | **complet** |
| [02_flux_execution.md](02_flux_execution.md) | chargement → graphe → objectif → UI | **complet** |
| [03_dependances.md](03_dependances.md) | qui dépend de quoi | **complet** |
| [04_points_entree_et_extensions.md](04_points_entree_et_extensions.md) | où intervenir | **complet** |
| [05_contraintes.md](05_contraintes.md) | Unity, AssetReference, StateGraph | **complet** |
| [06_recettes.md](06_recettes.md) | recettes reproductibles | **complet** |
| [07_pieges_et_limites.md](07_pieges_et_limites.md) | pièges vérifiés, limites | **complet** |
| [08_verifications.md](08_verifications.md) | commandes et résultats | **complet** |
| [09_modele_de_donnees.md](09_modele_de_donnees.md) | définitions d'objectifs et de mission | **complet** |
| [10_assets_et_graphes.md](10_assets_et_graphes.md) | 207 assets, StateGraph, macros | **complet** |
| [11_cycle_de_vie_objectif.md](11_cycle_de_vie_objectif.md) | enter/exit/update, statuts, méta | **complet** |
| [12_unites_visual_scripting.md](12_unites_visual_scripting.md) | les unités de graphe | **complet** |
| [13_ui_et_popups.md](13_ui_et_popups.md) | UI d'objectif, tips, popups | **complet** |
| [services/README.md](services/README.md) | index des 11 fiches de service | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 7 fiches de fonctions | **complet** |
| [annexes/graphes.md](annexes/graphes.md) | dump des graphes (états, unités) | **complet** |

---

## 2. Résumé en une page

```text
Assets
  MissionDefinition (DefaultFTUETutorialMission)
    GameMode, GameScene, MissionMusic, TaskCompleteSFX, couleurs
  ObjectiveController (RGame/Content/FTUE/ObjectiveController.asset)
    UIConvasController, MissionDef, BuildExpansionAbilityGroup
  ObjectiveDefinition (136) : Title, Description, Dependency,
    SkipIfObjectiveComplete, MetaDataArray (IObjectiveMeta[]),
    Conditions (Condition[])
  DynamicTutorialTipDefinition / GroupDefinition (26 + 16)
  MenuObjectiveStepDefinition (22)
  ProvingGroundsDefinition (2), OpponentObjectiveDefinition (1)
  StateGraph FTUEtutorial (3 états) / MainMenuTutorial (6 états)
  Macros AttackMissionCommon / ObjectiveStage

Exécution
  ObjectiveController.Init       (coroutine) -> charge UIConvasController,
                                  MissionDef, musique, SFX, crée ObjectiveOwner
  ObjectiveController.StartMission(eventName)
      -> StateMachine (Visual Scripting) déclenche l'état [eventName]
  Le StateGraph exécute ses unités :
      EnterObjective  -> ObjectiveOwner.EnterObjective()
      ObjectiveUpdateNode -> attend GetObjectiveStatus()
      ExitObjective   -> ObjectiveOwner.ExitObjective(status, skip)
      SetArmyResources / SpawnUnitTypeOnMarker / ArmyBuildExpansion /
      CameraToMapMarker / Highlight* / WaitFor* / ...
  ObjectiveOwner
      LoadAsset -> PreEnterCleanUp -> EnterObjective -> UpdateActiveTask
      -> ExitObjective -> CleanUpTaskHistory
  UI : ObjectiveUIController (titre, description, pointeur, tips)
  Statut : ObjectiveStatus { Pending, DependencyFailed, CanSkip, Complete }
```

**Faits structurants** :

1. `ObjectiveController.StartMission(eventName)` **ne contient aucune logique
   de mission** : elle vérifie `_loadingFinished` puis déclenche la
   `StateMachine` (`+0x88`) par un appel virtuel (`0x183D73AD0`).
2. `FTUEtutorial` a **3 états** (départ, `Tutorial1`, `Tutorial2`) et 3
   transitions déclenchées par les événements `Tutorial1` / `Tutorial2`.
3. `MainMenuTutorial` a **6 états** et 10 transitions (`StartProvingGroundsTutorial`,
   `StartDeckBuildingTutorial`, `StartDeckBuildingGuardianShieldTutorial`,
   `HighlightPractiveVAI`, `StartDeckRecommendationTutorial`, `EndTutorial`).
4. `ObjectiveOwner.EnterObjective` journalise `"Enter Objective: {nom}"` ;
   `ExitObjective` journalise `"Exit Objective: {0} reason {1}"`, appelle
   `ObjectiveCleanUp(status)` puis `UpdateActiveTask()`.

---

## 3. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Comprendre le modèle | `09_modele_de_donnees.md` |
| Comprendre le flux | `02_flux_execution.md` → `11_cycle_de_vie_objectif.md` |
| Comprendre les graphes | `10_assets_et_graphes.md` → `annexes/graphes.md` |
| Ajouter une étape FTUE | `06_recettes.md` → `04_points_entree_et_extensions.md` |
| Diagnostiquer une étape bloquée | `07_pieges_et_limites.md` → `11` §statuts |
| Reconstruire un tutoriel | `12_unites_visual_scripting.md` |

---

## 4. Avancement

| Livrable | État |
|---|---|
| Index + 14 fiches transverses | **complet** |
| 11 fiches de service (119 types) | **complet** |
| 7 fiches de fonctions | **complet** |
| Annexe graphes | **complet** |
| Audit de couverture (119 types, 0 absent) | **complet** |

Toute fiche dont l'état n'est pas « complet » est un **bug de documentation** :
voir [`../LEDGER/09_roadmap_documentation.md`](../LEDGER/09_roadmap_documentation.md)
(lot LOT-05).

---

## 5. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé** : lu dans un désassemblage, `il2cpp.json`, un dump managé ou un
  asset.
- **observé** : constaté au runtime.
- **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce
  dossier n'est « inférée »** : l'enchaînement des états et le rôle des unités
  sont lus dans les **JSON des graphes**.
- **reconstruction** : proposition, pas le retail.
- Les offsets (`+0x10`) sont ceux du dump managé (`Field offset`).