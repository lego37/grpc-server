# 07 — Pièges et limites

**Rôle** : erreurs vérifiées et limites explicites.

---

## 1. Pièges de comportement

| Piège | Réalité prouvée | Parade |
|---|---|---|
| `StartMission` joue la mission | elle ne fait que `StateMachine.Trigger(eventName)` (`0x183D73AD0`) | chercher l'enchaînement dans le graphe |
| `StartMission` fonctionne au boot | ignorée tant que `_loadingFinished == false` (`+0x90`) | attendre `FinishedLoading()` |
| `ObjectiveOwner` est optionnel | les unités de graphe échouent sans lui | l'initialiser dans `Init` |
| `ObjectiveDefinition.Title` est un texte | c'est une `LocalizedString` (clé) | résoudre la localisation |
| les conditions d'un objectif sont dans le C# | elles sont dans `Conditions[]` (LOT-11) | éditer l'asset |
| un state « attend » tout seul | c'est `ObjectiveUpdateNode.Await` qui boucle | vérifier le graphe |

## 2. Piège `fileID` sans GUID (prouvé)

`FTUEtutorial.asset` et `MainMenuTutorial.asset` ont
`m_Script: {fileID: -1457404357, guid: 6eb707c38b47581331543c5818683537}`
(VisualScripting `StateGraphAsset`), alors que l'annexe A.15 les comptait comme
`OpponentObjectiveDefinition (FTUE)` (`fileID=-1457404357`).

**Conséquence** : un comptage d'assets par fileID seul est faux dès que deux
assemblies réutilisent un fileID. Toujours vérifier le **GUID**
(`dd44eea2348736c5433002f2f1066f5a` = assembly de jeu).

---

## 3. Pièges de graphe

| Piège | Détail |
|---|---|
| lire les graphes dans `DiffableCs` | impossible : ils sont dans les assets (`_json`) |
| un `Literal` référence un `ObjectiveDefinition` par index (`_objectReferences`) | l'index n'est pas un fileID |
| un état sans unité visible | il délègue à une **macro** (`SubgraphUnit` → `Macro`), ex. `AttackMissionCommon` |
| `BoltUnityEvent` | l'événement de transition vient de ce nœud (nom = `Tutorial1`/`Tutorial2`/...) |
| confondre Doozy `FlowGraph` et Visual Scripting | `GlobalMenuFlowGraph` est Doozy ; `FTUEtutorial` est Visual Scripting |

---

## 4. Limites explicites

| Limite | Détail | Renvoi |
|---|---|---|
| conditions concrètes | hors périmètre | LOT-11 |
| ViewModels UI | documentés ailleurs | [`../ui_menus/`](../ui_menus/README.md) |
| `ProvingGroundsDefinition` | 2 assets, champs non listés dans les 119 types | [`09_modele_de_donnees.md`](09_modele_de_donnees.md) |
| édition du graphe | nécessite l'éditeur Unity (unités compilées) | [`05_contraintes.md`](05_contraintes.md) |
| corps `RGame.dll` | stubs | désassembler `GameAssembly.dll` |

---

## 5. Fausses pistes

| Affirmation | Correction |
|---|---|
| « le FTUE est dans le C# » | il est dans le **StateGraph** `FTUEtutorial` |
| « les 2 StateGraph sont des objectifs adverses » | ce sont des graphes (GUID VisualScripting) |
| « `ObjectiveController.asset` contient la mission » | il référence `MissionDef` ; la logique est dans le graphe |
| « `Objectives` de `DynamicObjectiveDefinition` s'exécutent en boucle » | `TriggerConditions` + `CadenceRules` contrôlent |
| « `TargetedPopupUITrigger` est autonome » | il dépend de `TargetedPopupUIDependencies` |

---

## 6. Voir aussi

- [`05_contraintes.md`](05_contraintes.md)
- [`10_assets_et_graphes.md`](10_assets_et_graphes.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)