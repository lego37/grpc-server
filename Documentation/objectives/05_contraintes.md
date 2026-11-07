# 05 — Contraintes

**Rôle** : ce que le framework d'objectifs impose.

---

## 1. Contraintes Unity / Visual Scripting

| Contrainte | Détail |
|---|---|
| unités | doivent dériver de `Unit` / `WaitUnit` ; `[UnitCategory("RGame")]` |
| ports | déclarés dans `Definition()` (`ValueInput`, `ControlInput`, `ControlOutput`, `ValueOutput`) |
| asynchrone | `WaitUnit.Await(Flow)` renvoie un `IEnumerator` |
| graphe | `StateGraph` (états + transitions) ou `FlowGraph` (macro) |
| asset | les graphes sont des `MonoBehaviour` avec un champ `_json` **sérialisé** |
| edit | un graphe ne se recompile pas : il faut l'éditeur Unity + les unités |

## 2. Contraintes d'asset

| Contrainte | Détail |
|---|---|
| `ObjectiveDefinition` | `Title`/`Description` sont des `LocalizedString` (clé, pas texte) |
| références | `MetaDataArray`/`Conditions` sont des `[SerializeReference]` (`rid`) |
| `Addressables` | `MenuObjectiveStepDefinition.Highlighter` (`ShowUIObject`), `TargetPopupUIDefinition` |
| `MissionDefinition` | référence `GameSceneSO` + `GameMode` (GameDataConverter) |
| couleurs | `IntKey<ColorType>` (table de couleurs) |

## 3. Contraintes de cycle de vie

| Contrainte | Détail |
|---|---|
| `StartMission` avant chargement | ignoré si `_loadingFinished == false` (`+0x90`) |
| `ObjectiveOwner` obligatoire | les unités de graphe l'obtiennent du contexte |
| ordre | `LoadAsset → PreEnterCleanUp → EnterObjective → UpdateActiveTask → ExitObjective` |
| statuts | `Pending` / `DependencyFailed` / `CanSkip` / `Complete` |
| nettoyage | `CleanUpTaskHistory` + `ObjectiveCleanUp(status)` |

## 4. Contraintes de simulation/Temps

| Contrainte | Détail |
|---|---|
| horodatage | `ElapsedTimeContextData.ElapsedUnscaledSimTimeSeconds` (`0x183E65040`) |
| input | `TogglePlayerInputState` coupe/rend l'input (les tutos bloquent le joueur) |
| attente | `WaitSimSeconds`, `WaitForNextFrameUnit`, `WaitFor*` unités |

## 5. Contraintes de contenu

| Contrainte | Détail |
|---|---|
| 2 missions | FTUE (`FTUEtutorial`) et menu (`MainMenuTutorial`) |
| Proving Grounds | 2 `ProvingGroundsDefinition` + tips `PG*` |
| FTUE complet | `MarkFTUEFullyComplete` |
| tutoriel menu | `MarkMainMenuTutorialComplete` + `EndMainMenuTutorial` |
| deux variantes de tutoriel 2 | `RGameTutorial02State` vs `RGameLegacyTutorial02State` (voir [`../RGame/12`](../RGame/12_echecs_limites_et_questions.md) §Q3-Q4) |

## 6. Limites connues

- Les graphes ne sont **pas** lisibles dans `DiffableCs` (ils sont dans les
  assets) ; toute modification passe par l'éditeur Unity.
- Certaines conditions (`Condition[]`) sont hors périmètre (LOT-11) : leurs
  champs exacts ne sont pas repris ici.
- Les `ViewModels` utilisés par l'UI d'objectif sont documentés dans
  [`../ui_menus/`](../ui_menus/README.md).

## 7. Voir aussi

- [`07_pieges_et_limites.md`](07_pieges_et_limites.md)
- [`10_assets_et_graphes.md`](10_assets_et_graphes.md)