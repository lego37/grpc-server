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
python -u _uivm_types.py     # 192 types
python -u _uivm_extract.py > _uivm_api.txt
```

Attendu : `192 types` ; API contenant `ABExperimentsVM`, `MatchmakingStateModel`,
`MasterVolumeSettingModel`, `BindableIntSumOperator`, `DoubleToStringConverter`,
`UICanvasOverride`, `UIGameCompletedContent`.

---

## 3. Opérateurs de binding

```powershell
python -u il2cpp_disasm.py 0x183C7AAA0 0x183C7AA50 0x183C7A9B0 0x183C7AAF0 > _dis_uivm_core.txt
```

Attendu : `BindableIntSumOperator` = `lea eax,[rdx+r8]` ;
`BindableIntDifferenceOperator` = `sub edx,r8d` ;
`TagTextWithColorOperator` → `"<color=#"` (`0x186B03550`).

---

## 4. Mapping écran plein

```powershell
python -u il2cpp_disasm.py 0x183D0F570 0x183D0F560
```

Attendu : `FullScreenModeSettingModel.UncappedToUnityScreenMode`
(`0x183D0F570`), `UnityToUncappedScreenMode` (`0x183D0F560`).

---

## 5. Interpolation

```powershell
python -u il2cpp_disasm.py 0x183D17830 0x183D177A0 0x183D177F0
```

Attendu : `LogInterpolationUtil.ConvertToLogScale` (`0x183D17830`),
`LinearInterpolationUtil.NormalizeValue` (`0x183D177A0`),
`DenormalizeValue` (`0x183D177F0`).

---

## 6. Couverture du lot

```powershell
python -u _audit_roadmap_types.py --types-file _uivm_types.txt
```

Attendu : `TOTAL 192 types, 0 absents de la documentation`.

---

## 7. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'   # broken 0
python -u _check_fences.py                                                        # odd_fences 0
```

---

## 8. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| types du lot | 192, 0 absent |
| somme des opérateurs | `a + b` / `a - b` |
| rich text couleur | `"<color=#"` |
| mapping écran | `UncappedToUnityScreenMode` |
| interpolation | log + linéaire |

---

## 9. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`06_recettes.md`](06_recettes.md)
