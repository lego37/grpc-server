# 07 — Pièges et limites

**Rôle** : erreurs vérifiées et limites explicites.

---

## 1. Pièges de comportement

| Piège | Réalité prouvée | Parade |
|---|---|---|
| `LogicOperator.Default` = « aucune combinaison » | traité comme `AND` (`0x183BD1650`) | mettre `OR` explicitement |
| `GroupCondition` combine selon son propre opérateur | chaque enfant porte son `LogicOperator` | régler les enfants, pas le groupe |
| `NotCondition` = « not des enfants » | inverse le résultat du tableau (`+0x18`) | passer un tableau |
| une condition de cible marche sans UI | `TargetLabelCondition` loggue `"no target input provided..."` et échoue | fournir `IUnitTargetInputData` |
| `SelfLabelCondition` lit les labels de l'événement | utilise `CheckCurrentSimFrameLabelRequirement` | vérifier la frame courante |
| `FundCondition` lit un instantané | passe par `Simulation`/buffers | ne pas mettre en cache entre frames |
| `GameTimeCondition` = temps de jeu jeu | utilise `get_ElapsedUnscaledSimTimeSeconds` | ne pas confondre avec le temps réel |
| une exigence d'état compare l'état courant | `ToStateRequirement` compare `State` | utiliser `FromToStateRequirement` pour une transition |

## 2. Pièges de labels

| Piège | Détail |
|---|---|
| `IntKey<T>` orphelin | un label absent de sa table (`EntityLabelTable`, ...) ne matche jamais |
| `RequiredLabels` **et** `ExcludedLabels` | les deux sont appliqués ; un exclu l'emporte |
| `HasNoLabels` | vrai si les deux tableaux sont vides : le filtre passe toujours |
| `EntityLabel` vs `PresentationLabel` | deux systèmes distincts ; ne pas les confondre |
| `SimPresentationLabelType` | source = simulation (`Value = 3`) ; mappée par `PresentationLabelCache` |
| `PresentationLabelCache.SyncSimFedLabels` | doit être appelé avant de lire les labels présentation |
| `CachedLabelSet<T>` | comparer par le set, pas par énumération ad hoc |

## 3. Pièges d'exigences

| Piège | Détail |
|---|---|
| `EventRequirementFromTable = -1` | signifie « utiliser `CustomRequirement` » (`0x183BDA680`) |
| `EventRequirementElement.Conditions` null | `Evaluate` doit tolérer l'absence de conditions |
| `EventTriggerRequirementCache` immuable | `MarkAsImmutable` empêche tout ajout ultérieur |
| limites du cache | `MaxEntityStateEvents = 32`, `MaxEntityStateTransitionEvents = 4` |
| `RequirementList` | agrège des `EventRequirementConditional` (`+0x10`) |
| `MonitorRequirementContextData` vs `RequirementContextData` | deux contextes distincts pour `IEventRequirementMonitor` |

## 4. Pièges UI/éditeur

| Piège | Détail |
|---|---|
| renommer une condition | casse les assets `EventRequirementElement` sérialisés |
| `[SerializeField]` privé | ne pas renommer sans `[FormerlySerializedAs]` |
| `StringVariable` | les noms d'aptitudes/hotkeys sont des variables localisées |
| `CommandPanel` | certaines conditions le récupèrent par injection, pas par asset |

## 5. Limites explicites

| Limite | Détail | Renvoi |
|---|---|---|
| déclenchement de l'événement | hors périmètre (EventOwner) | [`../vfx/03`](../vfx/03_evenements_et_eventowner.md) |
| moteur flou natif | hors périmètre | [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md) |
| `GenericLabelFilter<T>` générique | corps non indexé | [`11`](11_labels_et_caches.md) |
| conditions UI | dépendent de LOT-12 | roadmap |
| conditions de carte | dépendent de LOT-13 | roadmap |
| conditions de quête | dépendent de LOT-14 | roadmap |
| corps `RGame.dll` | stubs | désassembler `GameAssembly.dll` |

## 6. Fausses pistes

| Affirmation | Correction |
|---|---|
| « `Condition` est une interface » | c'est une **classe abstraite** (`IEvaluateContextConditional` est l'interface) |
| « `Evaluate` lit les assets à chaque appel » | il lit la **frame** courante (`Simulation`) |
| « `LabelFilter` est un `int` » | c'est `GenericLabelFilter<EntityLabel>` (deux tableaux) |
| « les conditions sont exécutées par `AIManager` » | elles sont exécutées par l'`EventOwner`/`EventRunner` |
| « `PresentationLabel` = `EntityLabel` » | deux tables et deux filtres distincts |
| « `FetchContextValue` évalue » | il **remplit** le contexte pour l'UI |

## 7. Voir aussi

- [`05_contraintes.md`](05_contraintes.md)
- [`11_labels_et_caches.md`](11_labels_et_caches.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)
