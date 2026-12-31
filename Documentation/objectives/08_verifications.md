# 08 — Vérifications

**Rôle** : commandes et résultats attendus. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Identité du build

```powershell
Get-FileHash 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll' -Algorithm SHA256
```

Hash dans [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Types et API

```powershell
python -u _objectives_types.py     # 119 types
python -u _objectives_extract.py > _objectives_api.txt
```

Attendu : `119 types` ; API avec `ObjectiveController`, `ObjectiveOwner`,
unités, UI.

---

## 3. Assets (par fileID + GUID)

```powershell
python -u _objectives_assets.py
```

Attendu :

```
ObjectiveDefinition 136 ; DynamicTutorialTipDefinition 26 ;
MenuObjectiveStepDefinition 22 ; DynamicTutorialTipGroupDefinition 16 ;
ProvingGroundsDefinition 2 ; OpponentObjectiveDefinition 1 ;
MissionDefinition 1 ; ObjectiveController 1
TOTAL assets structurants (hors graphes) : 205
StateGraph FTUEtutorial (3 etats, 3 transitions)
StateGraph MainMenuTutorial (6 etats, 10 transitions)
Macro AttackMissionCommon (40 elements) / ObjectiveStage (52 elements)
```

---

## 4. Graphes

```powershell
python -u _objectives_graph.py > _objectives_graph.txt
```

Attendu :

- `FTUEtutorial` : états `3`, `15`, `825` ; transitions
  `3->15 [Tutorial1]`, `3->825 [Tutorial2]`, `15->825 [Tutorial2]` ;
- état `15` = 202 unités (dont `SetArmyResources` ×13, `SpawnUnitTypeOnMarker`
  ×9, `CleanUpHistory` ×7) ;
- état `825` = 141 unités ;
- `MainMenuTutorial` : transitions `StartProvingGroundsTutorial`,
  `StartDeckBuildingTutorial`, `StartDeckBuildingGuardianShieldTutorial`,
  `HighlightPractiveVAI`, `StartDeckRecommendationTutorial`, `EndTutorial` ;
- `ObjectiveStage` : `EnterObjective`, `ObjectiveUpdateNode`, `ExitObjective`.

---

## 5. `StartMission` ne contient pas la logique

```powershell
python -u il2cpp_disasm.py 0x183D73AD0 > _dis_obj_start.txt
```

Attendu : `cmp byte [rcx+0x90],0` (`_loadingFinished`), `mov rcx,[rcx+0x88]`
(`_stateMachine`), `jmp [rax+0x348]` (appel virtuel de déclenchement).

---

## 6. Cycle `Enter`/`Exit`

```powershell
python -u il2cpp_disasm.py 0x183D7D500 0x183D7E8A0 > _dis_obj_life.txt
```

Attendu :

- `EnterObjective` : `Debug.Log("Enter Objective: " + nom)`, lecture
  `ElapsedUnscaledSimTimeSeconds` (`0x183E65040`), `StartFocus`
  (`0x183AEE2E0`), `DisplayKeyboardOnDefaultBinding` (`0x183D80840`) ;
- `ExitObjective` : `Debug.Log("Exit Objective: {0} reason {1}")`,
  `ObjectiveCleanUp` (`0x183D786A0`), `Addressables.ReleaseInstance`,
  `UpdateActiveTask` (`0x183D78DF0`).

---

## 7. Couverture du lot

```powershell
python -u _audit_roadmap_types.py --types-file _objectives_types.txt
```

Attendu : `TOTAL 119 types, 0 absents de la documentation`.

---

## 8. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'   # broken 0
python -u _check_fences.py --root objectives                                     # odd_fences 0
```

---

## 9. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| types du lot | 119, 0 absent |
| assets | 205 + 2 StateGraph = 207 |
| `FTUEtutorial` | 3 états / 3 transitions |
| `MainMenuTutorial` | 6 états / 10 transitions |
| `StartMission` | délègue à la `StateMachine` |
| piège fileID/GUID | 2 StateGraph ≠ `OpponentObjectiveDefinition` |

---

## 10. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`annexes/graphes.md`](annexes/graphes.md)
- [`../signals/08_verifications.md`](../signals/08_verifications.md)