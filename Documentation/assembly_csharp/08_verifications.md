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

## 2. Types

```powershell
python -u _asm_types.py     # 13 types
```

Attendu : 10 scripts (`Colorblindness`, `colorblindness_Types`,
`colorblindness_Types_Parameter`, `CustomizeHighlightColor`,
`FullscreenSamplesEffectSelection`, `FullscreenEffectsEnum`, `TimeOfDayEnum`,
`InteractiveSquishSSU`, `LinkDirectionalToCustomNightSky`, `SamplesShowcase`)
+ 3 générés (`MonoScriptData`, `__StaticArrayInitTypeSize`,
`__JobReflectionRegistrationOutput__13868738786055675395`).

---

## 3. Post-process

```powershell
python -u il2cpp_disasm.py 0x1807CE4A0 0x1807CE680
```

Attendu : `Shader.Find("HDRPSamples/ColorblindFilter")`, message d'erreur,
`SetFloat("_Intensity")`, `EnableKeyword("_TYPE_*")`.

---

## 4. Plein écran

```powershell
python -u il2cpp_disasm.py 0x1807CFA50 0x1807CF140 0x1807CFE80
```

Attendu : `InstantiateNewEffect` / `SwitchEffect` / `RemoveEffect`.

---

## 5. Couverture du lot

```powershell
python -u _audit_roadmap_types.py "(global)"
```

Attendu : `TOTAL 92 types, 0 absents de la documentation` (les 13 noms uniques
couvrent les 77 occurrences).

---

## 6. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'   # broken 0
python -u _check_fences.py                                                        # odd_fences 0
```

---

## 7. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| types du lot | 13 uniques, 0 absent |
| colorblind | `Setup` `0x1807CE4A0`, `Render` `0x1807CE680` |
| plein écran | `InstantiateNewEffect` `0x1807CFA50` |
| infrastructure | `MonoScriptData` / `__StaticArrayInitTypeSize` / `__JobReflectionRegistrationOutput` |

---

## 8. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`06_recettes.md`](06_recettes.md)