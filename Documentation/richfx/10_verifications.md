# 10 — Vérifications

**Rôle** : commandes et résultats attendus. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Identité du build

```powershell
Get-FileHash 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll' -Algorithm SHA256
```

Hash dans [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Types

```powershell
python -u _richfx_types.py     # 60 types uniques
```

Attendu : les 55 effets + `GradientParameter`, `GradientUtility`,
`GradientColorKeyExtension`, `ColorPalettes`, `RichFXExampleSceneController`.

---

## 3. Shader

```powershell
python -u il2cpp_disasm.py 0x1807EA150 0x1807F3450 > _dis_richfx.txt
```

Attendu : `CoreUtils.CreateEngineMaterial("Hidden/InanEvin/RichFX/BloomStreak")` ;
`Shader.Find("Hidden/InanEvin/RichFX/GrayScale")`.

---

## 4. Couverture du lot

```powershell
python -u _audit_roadmap_types.py IE.RichFX
```

Attendu : `TOTAL 63 types, 0 absents de la documentation` (60 noms uniques).

---

## 5. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'   # broken 0
python -u _check_fences.py                                                        # odd_fences 0
```

---

## 6. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| types du lot | 60 uniques, 0 absent |
| shader | `Hidden/InanEvin/RichFX/<Effet>` |
| chargement | `CreateEngineMaterial` / `Shader.Find` |
| contrat | `Setup`/`Render`/`IsActive`/`Cleanup` |

---

## 7. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`08_recettes.md`](08_recettes.md)