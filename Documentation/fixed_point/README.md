# Fixed-point et maths

**But** : documenter la **couche mathématique déterministe** du jeu :
représentation **fixed-point** (`FixMath`, `FixPointCS`), vecteurs/quaternions,
conversions float↔fixe, et le **chargeur de plugins natifs** (`FTS`) livré dans
le même assembly `RGame.FMath`.

**Périmètre** (17 types) :

- **FixMath** (9) : `F32`, `F32Vec2/3/4`, `F64`, `F64Vec2/3/4`, `F64Quat` ;
- **FixPointCS** (3) : `Fixed32`, `Fixed64`, `FixedUtil` ;
- **FTS** (5) : `NativePluginLoader`, `PluginAttr`, `PluginFunctionAttr`,
  `SystemLibrary`, `NativePluginLoadException`.

**Renvoi** : `RGame.FMath` est signalé comme **faux ami** dans
[`../RGame/12`](../RGame/12_echecs_limites_et_questions.md) §4.1 ; ici on
documente le contenu réel.

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**.
Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll`, de `il2cpp.json` ou des dumps managés. Voir
[`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Faits structurants** :

1. Représentation **Q16.16** pour `F32`/`Fixed32` (`Shift = 16`,
   `One = 65536`) et **Q32.32** pour `F64`/`Fixed64` (`Shift = 32`,
   `One = 4294967296`).
2. `F32` stocke un `int Raw` ; `F64` un `long Raw` ; les vecteurs stockent
   `RawX/RawY/(RawZ/RawW)` ; `F64Quat` stocke 4 `long`.
3. `FixPointCS.Fixed32/Fixed64` sont des **classes statiques** de fonctions
   (`Abs`, `Sin`, `Atan2`, `Div`, `Sqrt`, ...) et de constantes.
4. `FixedUtil` fournit les approximations polynomiales/LUT (`*Poly*Lut*`,
   `Qmul29`, `Qmul30`, `LogicalShiftRight`).
5. `FTS.NativePluginLoader` charge des DLL natives (`LoadLibrary`/`GetProcAddress`)
   et remplit des champs `[PluginFunction]` par réflexion.
6. Le **temps** de simulation est un **fixed64** (`GameTimeConversion`) — voir
   [`../entity_config/12_conversion_config.md`](../entity_config/12_conversion_config.md).

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions | **complet** |
| [01_representation.md](01_representation.md) | Q16.16 / Q32.32, constantes | **complet** |
| [02_vecteurs_et_quaternions.md](02_vecteurs_et_quaternions.md) | F32/F64 Vec, Quat | **complet** |
| [03_fonctions_math.md](03_fonctions_math.md) | API F32/F64/Fixed32/Fixed64/FixedUtil | **complet** |
| [04_conversions.md](04_conversions.md) | float↔fixe, int, double | **complet** |
| [05_usage_simulation.md](05_usage_simulation.md) | déterminisme, temps fixed64 | **complet** |
| [06_ftes_native_plugins.md](06_ftes_native_plugins.md) | chargeur de plugins natifs | **complet** |
| [07_dependances_et_flux.md](07_dependances_et_flux.md) | dépendances et flux | **complet** |
| [08_recettes.md](08_recettes.md) | recettes reproductibles | **complet** |
| [09_pieges_et_limites.md](09_pieges_et_limites.md) | pièges et limites | **complet** |
| [10_verifications.md](10_verifications.md) | commandes et résultats | **complet** |
| [11_cartographie_entrees_contraintes.md](11_cartographie_entrees_contraintes.md) | cartographie, points d'entrée, contraintes | **complet** |
| [services/README.md](services/README.md) | index des 2 fiches de service | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 2 fiches de fonctions | **complet** |

---

## 2. Résumé en une page

```text
REPRÉSENTATION
  F32  : struct { int Raw }   Q16.16 (Shift=16, One=65536)
  F64  : struct { long Raw }  Q32.32 (Shift=32, One=4294967296)
  Fixed32 : static class, constantes int (Pi=205887, E=178145, ...)
  Fixed64 : static class, constantes long (Pi=13493037705, ...)

VECTEURS / QUATERNIONS
  F32Vec2/3/4 { int RawX.. }   F64Vec2/3/4 { long RawX.. }
  F64Quat { long RawX/RawY/RawZ/RawW }
  Dot, Cross, Length, Distance, Normalize, Lerp/Slerp, LookRotation, ...

FONCTIONS
  F32/F64 : Sqrt, Sin, Cos, Tan, Asin, Acos, Atan, Atan2, Exp, Log,
            *Fast / *Fastest, Pow, Div, Min/Max/Clamp/Lerp
  Fixed32/Fixed64 : mêmes opérations en statique
  FixedUtil : AtanPoly*Lut*, Exp2Poly*, Log2Poly*Lut*, RcpPoly*, Qmul29/30

CONVERSIONS
  FromFloat/FromDouble/FromInt/FromRaw ; Float/Double ; F32 <-> F64
  GameTimeConversion.FloatTimeToFixed64Time  (temps de simulation)

FTS
  NativePluginLoader.LoadAll/UnloadAll (LoadLibrary/GetProcAddress)
  PluginAttr(PluginName) ; PluginFunctionAttr(FunctionName) ; SystemLibrary
```

---

## 3. Avancement

| Livrable | État |
|---|---|
| Index + 11 fiches transverses | **complet** |
| 2 fiches de service (17 types) | **complet** |
| 2 fiches de fonctions | **complet** |
| Audit de couverture (17 types, 0 absent) | **complet** |

---

## 4. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée.
- Les offsets (`+0x0`) sont ceux du dump managé (`Field offset`).