# 06 — Recettes reproductibles

**Rôle** : commandes et procédures exactes.

Toutes les commandes partent de `E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Inventorier les types et assets

```powershell
python -u _objectives_types.py                 # 119 types
python -u _objectives_extract.py > _objectives_api.txt
python -u _objectives_table.py > _objectives_table.md
python -u _objectives_assets.py > _objectives_assets.txt
python -u _objectives_graph.py > _objectives_graph.txt
```

Attendu : `119 types` ; 207 assets ; 2 StateGraph + 2 macros.

---

## 2. Extraire un graphe Visual Scripting

Les graphes sont des `_json` sérialisés dans
`Assets/MonoBehaviour/<Nom>.asset`. Script de lecture :

```python
import json, os
path = r"...\Assets\MonoBehaviour\FTUEtutorial.asset"
text = open(path, encoding="utf-8", errors="replace").read()
raw = text[text.find("'", text.find("_json:")) + 1:text.rfind("'")]
graph = json.loads(raw)["graph"]
print(len(graph["elements"]))
```

`_objectives_graph.py` fait cela pour les 4 graphes et imprime :
présence de `FlowState` (StateGraph) ou non (macro), les unités et leurs
`defaultValues`, et les transitions avec l'événement.

---

## 3. Reproduire une mission

1. **Charger la scène** : `MissionDefinition.GameScene` de
   `DefaultFTUETutorialMission` ;
2. **Créer le contrôleur** : instancier `ObjectiveController` (asset) et
   appeler `Init(gameDeps, menuDeps, game)` jusqu'à `_loadingFinished` ;
3. **Démarrer** : `StartMission("Tutorial1")` ou `"Tutorial2"` ;
4. **Laisser le graphe tourner** : les unités déclenchent
   `EnterObjective` / `ObjectiveUpdateNode` / `ExitObjective` ;
5. **Fournir les dépendances** : `ObjectiveOwner` doit être créé et initialisé
   avec `Camera`, `IMenuDependenciesProvider`, `IGameDependenciesProvider`,
   `IObjectiveController`.

---

## 4. Écrire un nœud d'attente

```csharp
[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class WaitForUnitSpawn : WaitUnit
{
    [DoNotSerialize] public ValueInput UnitType;
    [DoNotSerialize] public ValueOutput Unit;

    protected override void Definition()
    {
        UnitType = ValueInput<IntKey<UnitType>>("UnitType", default);
        Unit = ValueOutput<uint>("Unit", flow => _unit);
        base.Definition();
    }

    protected override IEnumerator Await(Flow flow)
    {
        // attendre le spawn via ObjectiveOwner / UnitManager
        _unit = 0;
        while (!TryGetSpawnedUnit(out _unit)) yield return null;
        yield return null;
    }
}
```

---

## 5. Vérifier un asset et son graphe

```powershell
# asset par (fileID, GUID)
Select-String -Path 'Assets\MonoBehaviour\0_AttackFailure.asset' -Pattern "m_Script:"

# references serialisees (meta/conditions)
Select-String -Path 'Assets\MonoBehaviour\0_AttackFailure.asset' -Pattern "rid:"

# graphe : etats et transitions
python -u _objectives_graph.py | Select-String "FTUEtutorial"
```

---

## 6. Vérifier la couverture

```powershell
python -u _audit_roadmap_types.py --types-file _objectives_types.txt   # 119, 0 absent
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
python -u _check_fences.py --root objectives
```

---

## 7. Voir aussi

- [`04_points_entree_et_extensions.md`](04_points_entree_et_extensions.md)
- [`annexes/graphes.md`](annexes/graphes.md)
- [`08_verifications.md`](08_verifications.md)