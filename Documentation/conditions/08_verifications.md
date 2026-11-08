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
python -u _cond_types.py     # 135 types
python -u _cond_extract.py > _cond_api.txt
```

Attendu : `135 types` ; API contenant `Condition`, `GroupCondition`,
`NotCondition`, `FundCondition`, `EntityLabel`, `PresentationLabel`,
`LabelFilter`, `EventRequirementConditional`, `PresentationLabelCache`.

---

## 3. Combineur

```powershell
python -u il2cpp_disasm.py 0x183BC31F0 0x183BC4140 0x183BD1650 > _dis_cond_logic.txt
```

Attendu : `GroupCondition.Evaluate` = `jmp 0x183BD1650` ;
`NotCondition.Evaluate` = `call 0x183BD1650` (`EvaluateRequirement`).

---

## 4. Labels

```powershell
python -u il2cpp_disasm.py 0x183BD0D30 0x183BD12B0 0x183BD0EE0 > _dis_cond_labels.txt
```

Attendu : `CheckCurrentSimFrameLabelRequirement` → `PassesSimFrameLabels` →
`CheckLabelTriggerCondition`.

---

## 5. Sync et IA

```powershell
python -u il2cpp_disasm.py 0x18377FCD0 0x183B972B0 > _dis_cond_labels.txt
```

Attendu : `PresentationLabelCache.SyncSimFedLabels` (`0x18377FCD0`) ;
`AIManager.UpdateLabelBufferFromSim` (`0x183B972B0`) → `TypeInfo:AIProgram`,
`TryUpdateSimLabelsBuffer` (`0x183E626D0`).

---

## 6. Exigences d'état

```powershell
python -u il2cpp_disasm.py 0x183BD9BA0 0x183BE4A60 0x183BE3F20 0x183BDA680 > _dis_cond_core.txt
```

Attendu : `FromToStateRequirement` (`0x183BD9BA0`), `ToStateRequirement`
(`0x183BE4A60`), `StateLabelRequirement` (`0x183BE3F20`),
`EventRequirementConditional.ResolveEventRequirement` (`0x183BDA680`).

---

## 7. Couverture du lot

```powershell
python -u _audit_roadmap_types.py --types-file _cond_types.txt
```

Attendu : `TOTAL 135 types, 0 absents de la documentation`.

---

## 8. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'   # broken 0
python -u _check_fences.py                                                        # odd_fences 0
```

---

## 9. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| types du lot | 135, 0 absent |
| combineur AND/OR | `EvaluateRequirement` `0x183BD1650` |
| conditions de label | `PassesSimFrameLabels` `0x183BD12B0` |
| sync des labels | `SyncSimFedLabels` `0x18377FCD0` |
| lien IA | `UpdateLabelBufferFromSim` `0x183B972B0` |
| exigences d'état | `FromToState`/`ToState`/`StateLabel` |

---

## 10. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`06_recettes.md`](06_recettes.md)
