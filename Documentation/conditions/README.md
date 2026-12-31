# Conditions, exigences et labels

**But** : documenter **toute la pile des conditions managées** du client retail
`37822` : les **conditions** (`Condition` et ses 55 sous-classes) qui décident
*si* un événement se déclenche, les **exigences** d'événement
(`IEventRequirement`/`IEventRequirementMonitor`) et le **système de labels**
(`EntityLabel`, `PresentationLabel`, filtres et caches) qui alimente à la fois
le gameplay et le moteur IA natif.

**Périmètre** : **135 types** : **133** du namespace `Uncapped` + **2** dans
`Uncapped.Collections` (`PresentationLabelCache`, `SimPresentationLabelType`) :

- **contrat** (19) : `IEvaluateContext`, `IEvaluateContextConditional`,
  `ICondition<T>`, `Condition`, `LogicOperator`, `IEventRequirement`,
  `IEventRequirementMonitor`, `IStateRequirement`, `ILabelRequirement`,
  `IStreakRequirement`, `ITargetRequirement`, `IGenericLabelFilter`,
  `IStreakTarget`, `ICastableCondition`, `IAudioStateCondition`,
  `IMenuUIStateCondition`, `IQuestFilter` ;
- **conditions** (55) : économie, temps/tech, combat/unités, état/label,
  UI/tutoriel ;
- **exigences** (25) : `EventRequirementConditional`, `EventRequirementElement`,
  `RequirementList`, états, streaks, prérequis ;
- **labels et caches** (27) : `EntityLabel`, `PresentationLabel`, filtres
  génériques, `PresentationLabelCache`, `CachedLabelSet`, `LabelSetAlgebra`,
  `HealthPresentationLabelCondition` ;
- **filtres de quête** (6) ;
- **filtres de secteur** (3) : `DirectionalSectorPriorityFilterType`,
  `DirectionalSectorPriorityFilterTable`, `SectorFilterAndAbilitiesOr`.

**Ce que cette documentation n'est pas** :

- ce n'est **pas** le moteur d'événements VFX (déclenchement, `EventOwner`,
  `UnitStateEvent`) : voir [`../vfx/03`](../vfx/03_evenements_et_eventowner.md) ;
- ce n'est pas l'IA managée qui *consomme* les labels :
  voir [`../ai_managed/`](../ai_managed/README.md) (`AIManager.UpdateLabelBufferFromSim`) ;
- ce n'est pas `EntityConfig` (prédicats/valeurs) : voir
  [`../entity_config/`](../entity_config/README.md) ;
- ce n'est pas le moteur flou natif : voir
  [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md).

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**.
Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll`, de `il2cpp.json` ou des dumps managés. Voir
[`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Faits structurants** :

1. Toute condition est un `ScriptableObject`/classe dérivée de `Condition`,
   évaluée par `bool Evaluate(EventContext)` et documentée par
   `bool FetchContextValue(IContextValue, EventContext)`.
2. `Condition` porte un `LogicOperator` (`+0x10` : `Default=0`, `AND=1`,
   `OR=2`) utilisé par `GroupCondition`/`NotCondition`.
3. `GroupCondition.Evaluate` (`0x183BC31F0`) et `NotCondition.Evaluate`
   (`0x183BC4140`) délèguent au **combineur partagé**
   `EvaluateRequirement(IEvaluateContextConditional[], EventContext)`
   (`0x183BD1650`) qui applique AND/OR.
4. Les conditions de **labels** passent par
   `CheckCurrentSimFrameLabelRequirement` (`0x183BD0D30`) →
   `PassesSimFrameLabels` (`0x183BD12B0`), qui lit les buffers de labels de la
   frame de simulation (`UnitLabelType`) et de présentation
   (`PresentationLabelType`).
5. `AIManager.UpdateLabelBufferFromSim(LabelRegistryType)` (`0x183B972B0`)
   pousse les labels au **moteur IA natif** (`AIProgram`), via
   `TryUpdateSimLabelsBuffer` (`0x183E626D0`).
6. `PresentationLabelCache.SyncSimFedLabels` (`0x18377FCD0`) synchronise les
   sets `SimPresentationLabelType` → `PresentationLabelType`.

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions | **complet** |
| [01_cartographie_stack.md](01_cartographie_stack.md) | 135 types, familles | **complet** |
| [02_flux_execution.md](02_flux_execution.md) | du label à la décision | **complet** |
| [03_dependances.md](03_dependances.md) | qui dépend de quoi | **complet** |
| [04_points_entree_et_extensions.md](04_points_entree_et_extensions.md) | où intervenir | **complet** |
| [05_contraintes.md](05_contraintes.md) | Unity, `ScriptableObject`, offline | **complet** |
| [06_recettes.md](06_recettes.md) | recettes reproductibles | **complet** |
| [07_pieges_et_limites.md](07_pieges_et_limites.md) | pièges vérifiés, limites | **complet** |
| [08_verifications.md](08_verifications.md) | commandes et résultats | **complet** |
| [09_contrat_conditions.md](09_contrat_conditions.md) | contract `IEvaluateContext`/`Condition` | **complet** |
| [10_conditions_par_domaine.md](10_conditions_par_domaine.md) | les 55 conditions | **complet** |
| [11_labels_et_caches.md](11_labels_et_caches.md) | labels, filtres, caches | **complet** |
| [12_exigences_evenement.md](12_exigences_evenement.md) | exigences d'événement | **complet** |
| [services/README.md](services/README.md) | index des 6 fiches de service | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 5 fiches de fonctions | **complet** |

---

## 2. Résumé en une page

```text
CONTRAT
  IEvaluateContext.Evaluate(EventContext) -> bool
  IEvaluateContextConditional : + LogicOperator (Default/AND/OR)
  Condition (abstract) : LogicOperator @0x10 ; Evaluate ; FetchContextValue
  IEventRequirement : Evaluate + Name
  IEventRequirementMonitor : Requirement ; IsRepresentativeRequirement ; MeetRequirement

COMBINEUR
  GroupCondition.Evaluate  0x183BC31F0 -> EvaluateRequirement(conditional[], ctx)
  NotCondition.Evaluate    0x183BC4140 -> EvaluateRequirement(...)
                            EvaluateRequirement @0x183BD1650 (AND=1 / OR=2)

CONDITIONS (55)
  economie / temps-tech / combat-unites / etat-label / UI-tutoriel
  Evaluate(EventContext) ; FetchContextValue(IContextValue, EventContext)

LABELS
  EntityLabel (table) ; PresentationLabel (table) ; TransformLabel ; ...
  LabelFilter : GenericLabelFilter<EntityLabel>
  PresentationLabelFilter : GenericLabelFilter<PresentationLabel>
  GenericLabelFilter<T> : RequiredLabels / ExcludedLabels / PassesFilter(set)
  PresentationLabelCache.SyncSimFedLabels  0x18377FCD0
  CheckCurrentSimFrameLabelRequirement     0x183BD0D30
    -> PassesSimFrameLabels                0x183BD12B0

EXIGENCES
  EventRequirementConditional -> ResolveEventRequirement  0x183BDA680
  FromToStateRequirement / ToStateRequirement / StateLabelRequirement
  RequirementList / EventRequirementElement / EventRequirementTable

LIEN IA
  AIManager.UpdateLabelBufferFromSim(LabelRegistryType)  0x183B972B0
    -> Simulation.TryUpdateSimLabelsBuffer              0x183E626D0
    -> AIProgram.* (delegate natif)
```

**Chaîne de décision** :

```text
EventContext + EventOwner
  -> Condition.Evaluate(ctx)  (chaque sous-classe)
      -> (combineur) EvaluateRequirement -> LogicOperator AND/OR
      -> (labels) CheckCurrentSimFrameLabelRequirement -> PassesSimFrameLabels
  -> IEventRequirement.Evaluate(ctx)
  -> EventRequirementElement (IEventRequirementMonitor).MeetRequirement(ctx)
  -> le déclenchement effectif est géré par l'EventOwner (voir vfx/03)
```

---

## 3. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Comprendre le contrat | `09_contrat_conditions.md` |
| Choisir/ajouter une condition | `10_conditions_par_domaine.md` → `06_recettes.md` |
| Comprendre les labels | `11_labels_et_caches.md` |
| Comprendre les exigences | `12_exigences_evenement.md` |
| Relier aux événements | `../vfx/03_evenements_et_eventowner.md` |
| Diagnostiquer une condition muette | `07_pieges_et_limites.md` |

---

## 4. Avancement

| Livrable | État |
|---|---|
| Index + 13 fiches transverses | **complet** |
| 6 fiches de service (135 types) | **complet** |
| 5 fiches de fonctions | **complet** |
| Audit de couverture (135 types, 0 absent) | **complet** |

Toute fiche dont l'état n'est pas « complet » est un **bug de documentation** :
voir [`../LEDGER/09_roadmap_documentation.md`](../LEDGER/09_roadmap_documentation.md)
(lot LOT-11).

---

## 5. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé** : lu dans un désassemblage, `il2cpp.json` ou un dump managé.
- **observé** : constaté au runtime.
- **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce
  dossier n'est « inférée »**.
- **reconstruction** : proposition, pas le retail.
- Les offsets (`+0x10`) sont ceux du dump managé (`Field offset`).
- Les corps génériques (`GenericLabelFilter<T>`, `CachedLabelSet<T>`) ne sont
  pas indexés : comportement prouvé par les **sites d'appel** non génériques.
