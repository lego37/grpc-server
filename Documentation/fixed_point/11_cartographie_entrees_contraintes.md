# 11 — Cartographie, points d'entrée et contraintes

**Rôle** : synthèse transversale du lot LOT-19 (sections 1.3, 1.6 et 1.7 du
[contrat](../LEDGER/00_contrat_de_documentation.md)). Faits repris des fiches
`01`–`06` ; aucune affirmation nouvelle.

**Niveau** : `prouvé` (dump managé `Field offset` + `il2cpp.json`).

---

## 1. Cartographie de la stack

| Couche | Composants | Détail |
|---|---|---|
| Assembly | `RGame.FMath` (12 types) + `RGame.FTS` (5 types) | 17 types uniques |
| Amont | `System` (`int`, `long`, `IntPtr`, `Exception`, `IComparable`, `IEquatable`) | aucune dépendance Unity pour les maths |
| Interop | `System.Runtime.InteropServices` (`DllImport`), `UnityEngine` (`Attribute`, `FieldInfo`) | chargeur FTS |
| Aval | `GameTimeConversion` (`RGame.Util`), `Simulation`, `aiprogram` | temps fixed64, plugins natifs |

**Types et représentation** :

| Famille | Types | Donnée |
|---|---|---|
| Scalaires | `F32`, `F64` | `int Raw` (Q16.16) / `long Raw` (Q32.32) |
| Vecteurs | `F32Vec2/3/4`, `F64Vec2/3/4` | `RawX/Y/Z/W` |
| Rotation | `F64Quat` | 4 `long` |
| Maths statiques | `Fixed32`, `Fixed64`, `FixedUtil` | constantes + fonctions (`Abs`, `Sin`, `Atan2`, `Div`, `Sqrt`) |
| Chargeur natif | `NativePluginLoader`, `PluginAttr`, `PluginFunctionAttr`, `SystemLibrary`, `NativePluginLoadException` | `LoadLibrary`/`GetProcAddress` |

**Données** : aucune donnée sérialisée ; structures en mémoire (`Raw`). Le temps
de simulation est un **fixed64** (`GameTimeConversion`).

**Amont / aval** : amont = `System` + interop ; aval = simulation déterministe
et plugins natifs (`Simulation.dll`, `aiprogram.dll`).

---

## 2. Points d'entrée

| Objectif | Point d'entrée | Preuve |
|---|---|---|
| Convertir un temps rendu → sim | `GameTimeConversion.FloatTimeToFixed64Time` | [`05_usage_simulation.md`](05_usage_simulation.md) |
| Faire des maths déterministes | `F32.FromFloat`, `F64.FromDouble`, puis opérateurs / `Fixed32.*` / `Fixed64.*` | [`03_fonctions_math.md`](03_fonctions_math.md) |
| Revenir au rendu | `F32.Float`, `F64.Double` | [`04_conversions.md`](04_conversions.md) |
| Charger un plugin natif | `NativePluginLoader.LoadByPluginClassType(Type)` (`0x3B79CA70`) → `LoadAll()` → `SystemLibrary.LoadLibrary`/`GetProcAddress` | [`06_ftes_native_plugins.md`](06_ftes_native_plugins.md) |
| Brancher une fonction native | champ décoré `[PluginFunctionAttr("Nom")]` (délégué rempli par réflexion) | [`06_ftes_native_plugins.md`](06_ftes_native_plugins.md) |
| Décharger | `NativePluginLoader.UnloadAll()` (`0x3B79C330`) | [`06_ftes_native_plugins.md`](06_ftes_native_plugins.md) |

---

## 3. Contraintes

1. **Déterminisme** : la simulation n'utilise pas `float`/`double` ; toute valeur
   doit passer par `F32`/`F64` (mêmes résultats sur toutes les machines).
2. **Plages** : Q16.16 ≈ ±32 768 ; Q32.32 ≈ ±2^31. Dépasser sature/renverse —
   voir [`09_pieges_et_limites.md`](09_pieges_et_limites.md).
3. **Précision** : `FixedUtil` utilise des **LUT/polynômes** (`Qmul29`, `Qmul30`,
   `*Poly*Lut*`) ; ne pas remplacer par `Math.Sin`/`Math.Sqrt` en float.
4. **IL2CPP / stubs** : les corps réels sont dans `GameAssembly.dll` ; le
   `RGame.dll` exporté n'a que des stubs.
5. **Interop** : `NativePluginLoader` dépend du nom de DLL (`?SimulationDllPathIdxStandAlone`)
   et de l'OS (`x86_64`) ; `DllImport`/`LoadLibrary` doivent rester sur le bon
   chemin de plugin.
6. **Build** : Unity `2022.3.40f1`, sans PDB pour les DLL natives.

---

## 4. Preuves et état

| Affirmation | Preuve |
|---|---|
| 17 types, 0 absent | `_audit_roadmap_types.py FixMath FixPointCS FTS` → 17 |
| Q16.16 / Q32.32 | `01_representation.md` (constantes `Shift`/`One`) |
| Chargeur natif | `06_ftes_native_plugins.md` |
| État | **complet** |