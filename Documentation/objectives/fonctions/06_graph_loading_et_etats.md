# fonctions/06 — Chargement et états du graphe

**Rôle** : expliquer comment le StateGraph est sérialisé, chargé et déclenché.

**État** : **complet**.

---

## 1. Sérialisation

Les graphes sont des `MonoBehaviour` avec un champ `_json` contenant une
**chaîne JSON échappée** :

```yaml
m_Script: {fileID: -1457404357, guid: 6eb707c38b47581331543c5818683537, type: 3}
m_Name: FTUEtutorial
_json: '{"graph":{"title":null,...,"elements":[...]}}'
```

- `graph.elements` contient des `FlowState` (états), `FlowStateTransition`
  (transitions) et, pour les macros, des unités + connexions.
- Chaque `FlowState` a un `nest.embed.elements` (les unités de l'état).

## 2. Déclenchement

`ObjectiveController.StartMission(eventName)` (`0x183D73AD0`) appelle la
`StateMachine` (`+0x88`). Les transitions sont déclenchées par les
`BoltUnityEvent` dont le `name` est l'événement :

- `Tutorial1`, `Tutorial2` (FTUE) ;
- `StartProvingGroundsTutorial`, `StartDeckBuildingTutorial`,
  `StartDeckBuildingGuardianShieldTutorial`, `HighlightPractiveVAI`,
  `StartDeckRecommendationTutorial`, `EndTutorial` (menu).

## 3. `FTUEtutorial`

```text
state 3 (Start)
  ├─ Tutorial1 ──► state 15  (202 unités)
  └─ Tutorial2 ──► state 825 (141 unités)
state 15
  └─ Tutorial2 ──► state 825
```

## 4. `MainMenuTutorial`

```text
state 3 (Start)
  ├─ StartProvingGroundsTutorial ──► 15  ──EndTutorial──► 3
  ├─ StartDeckBuildingTutorial ──► 86   ──EndTutorial──► 3
  ├─ StartDeckBuildingGuardianShieldTutorial ──► 292 ──EndTutorial──► 3
  ├─ HighlightPractiveVAI ──► 450      ──EndTutorial──► 3
  └─ StartDeckRecommendationTutorial ──► 482 ──EndTutorial──► 3
```

## 5. Macros

- `ObjectiveStage` : `EnterObjective → ObjectiveUpdateNode → ExitObjective`.
- `AttackMissionCommon` : `ConditionCheck` × 2 + sous-graphes.

## 6. Lire un graphe (recette)

```powershell
python -u _objectives_graph.py > _objectives_graph.txt
```

Puis pour un asset précis (`Assets/MonoBehaviour/FTUEtutorial.asset`) :

```python
import json
text = open(path, encoding="utf-8").read()
raw = text[text.find("'", text.find("_json:")) + 1:text.rfind("'")]
graph = json.loads(raw)["graph"]
```

## 7. `_objectReferences`

Les `Literal` des graphes référencent les assets (ObjectiveDefinition, markers,
UnitDefinition) par **index** dans `_objectReferences`. Pour résoudre :

1. lire l'index dans l'unité (`"value":{"$content":N}`) ;
2. `_objectReferences[N]` → `{fileID, guid}` ;
3. résoudre le GUID dans l'export.

## 8. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `_json` sérialisé | prouvé | asset lu |
| états/transitions | prouvé | `_objectives_graph.txt` |
| `StartMission` → StateMachine | prouvé | `0x183D73AD0` |

**État** : complet.

---

## 9. Voir aussi

- [`../10_assets_et_graphes.md`](../10_assets_et_graphes.md)
- [`../annexes/graphes.md`](../annexes/graphes.md)