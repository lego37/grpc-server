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
python -u _ai_types.py     # 57 types
python -u _ai_extract.py > _ai_api.txt
```

Attendu : `57 types` ; API contenant `AIFuzzyTuning`, `AIManager`, `AIProgram`,
`HQRule`, `UnitRule`, `UnitAbilityRule`, `TacticalGroupRule`, les organisers.

---

## 3. Lien natif

```powershell
python -u il2cpp_disasm.py 0x183B96720 > _dis_ai_update.txt
```

Attendu : `FlatBufferBuilder` (`0x180AF6870`), `BuildFlatBuffer`
(`0x183B94650`), `ToSizedArray` (`0x180AF4B60`), `GCHandle.Alloc`
(`0x183473550`), `TypeInfo:AIProgram`, messages d'erreur exacts.

---

## 4. Sérialisation

```powershell
python -u il2cpp_disasm.py 0x183B94650 > _dis_ai_build.txt
```

Attendu : `GetUnitRules` (`0x1837B73F0`), `GetHQRules` (`0x1837B74A0`),
`GetUnitGroupAbilityRules` (`0x183B7550`), `GetTacticalGroupRules`
(`0x183B7600`), `CreateFuzzySet` (`0x1839F5BA0`).

---

## 5. Organisers

```powershell
python -u il2cpp_disasm.py 0x183DA65E0 0x183DA6D00 > _dis_ai_org.txt
```

Attendu : `AIProfileOrganizer.GetRules` (`0x183DA65E0`) et
`HQRule.get_Rules` (`0x183DA6D00`).

---

## 6. Conversions

```powershell
python -u il2cpp_disasm.py 0x183E1C5B0 0x183DFFB30 0x183E0C640 > _dis_ai_proto.txt
```

Attendu : `AIProfile.ToProto` → `AIConfigDefinition.ToProto` (`0x183DFFB30`) ;
`AIManagementConfigDefinition.ToProto` (`0x183E0C640`) →
`AIConfigsByGameMode.ToProto`, `AIPlayerNameConfig.ToProto`,
`AICharacter.ToProto`, `ABTestingBotConfig.ToProto`.

---

## 7. Couverture du lot

```powershell
python -u _audit_roadmap_types.py --types-file _ai_types.txt
```

Attendu : `TOTAL 57 types, 0 absents de la documentation`.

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
| types du lot | 57, 0 absent |
| `UpdateAIRuleData` | flatbuffer + `AIProgram.AIUpdateRule` |
| `BuildFlatBuffer` | 4 `Get*Rules` + `CreateFuzzy*` |
| organisers | `GetRules` par organiser |
| conversions | `AIProfile`/`AIConfigDefinition`/`AIManagementConfig` |
| moteur natif | `AIProgram` (P/Invoke) |

---

## 10. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`06_recettes.md`](06_recettes.md)