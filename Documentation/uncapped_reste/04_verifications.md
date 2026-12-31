# 04 — Vérifications

## 1. Couverture des 276 types

```powershell
python -u _audit_doc_coverage.py --missing Uncapped --limit 400
```

Attendu : `Uncapped : 1607 types, 276 absents de la documentation` **avant**
LOT-23, puis `0 absent` **après**.

## 2. Inventaire

```powershell
python -u _lot23_inventory.py
```

Attendu : `--- 276 types ---`, répartis :

| Assembly | Types |
|---|---:|
| `RGame` | 228 |
| `RGame.Util` | 25 |
| `RGame.Collections` | 8 |
| `RGame.Const` | 6 |
| `RGame.VariableRegister` | 5 |
| `RGame.Interfaces` | 2 |
| `Assembly-CSharp` | 2 |

## 3. Génération des fiches

```powershell
python -u _lot23_generate.py
```

Attendu :

```
01_rgame_util.md                      25 types
02_const_variableregister.md          11 types
03_collections_interfaces.md          10 types
04_assembly_csharp.md                  2 types
05_rgame_a_f.md                       69 types
06_rgame_g_m.md                       60 types
07_rgame_n_s.md                       64 types
08_rgame_t_z.md                       35 types
```

## 4. Comportements prouvés

| Type | Méthode | Preuve |
|---|---|---|
| `AudioUtil` | `ConvertDecibelToGainMultiplier` | `0x183AFD540` + constantes `10.0`/`20.0`/`-96.0` |
| `AudioUtil` | `ConvertSemitoneToPlayspeedMultiplier` | `0x183AFD5D0` + `2.0`/`12.0` |
| `AudioUtil` | `ConvertPlayspeedMultipliterToSemitone` | `0x183AFD640` + `Math.Log` |
| `BitOperations` | `TrailingZeroCount` | `0x183AFE010` (De Bruijn `0x077CB531`) |

## 5. Liens et fences

```powershell
python -u _check_ui_links.py --root "E:\Battle Aces (Beta)\work\Documentation"
python -u "C:\Users\lego37\AppData\Local\Temp\opencode\check_fences.py"
```

Attendu : `broken 0`, `odd_fences 0`.

## 6. État

| Élément | État |
|---|---|
| 276 types couverts | complet |
| 8 fiches de service générées | complet |
| 4 comportements prouvés | complet |
| nature observée (pas de comportement affirmé sans désassemblage) | conforme |