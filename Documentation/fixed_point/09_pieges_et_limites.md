# 09 — Pièges et limites

**Rôle** : erreurs vérifiées et limites explicites.

---

## 1. Pièges de représentation

| Piège | Réalité prouvée | Parade |
|---|---|---|
| `F32` = float | `F32` = `int` Q16.16 (`Raw`) | convertir via `.Float` |
| `F64` = double | `F64` = `long` Q32.32 (`Raw`) | convertir via `.Double` |
| `One` = 1 | `One = 1 << Shift` (65536 / 4294967296) | utiliser `Fixed32.One` |
| `Shift` identique | 16 (F32) vs 32 (F64) | vérifier le type |
| overflow silencieux | la multiplication doit passer en 64/128 bits | `Mul` élargi |

## 2. Pièges de conversion

| Piège | Détail |
|---|---|
| troncature | `FromFloat` peut tronquer ou arrondir (corps du stub) |
| `F64 → F32` | décalage de 16 bits, perte de précision |
| `Pi` ≠ `Math.PI` | `205887 / 65536 ≈ 3.14159` |
| temps de simulation | `long` fix64, pas `F64` |

## 3. Pièges d'API

| Piège | Détail |
|---|---|
| `F32`/`F64` non utilisés par `Uncapped` | bibliothèque autonome (scan) |
| `Fixed32`/`Fixed64` statiques | pas d'instance |
| `FixedUtil.Qmul29/Qmul30` | formats Q spécifiques (29/30 bits) |
| `*Fast`/`*Fastest` | approximations (précision réduite) |

## 4. Pièges FTS

| Piège | Détail |
|---|---|
| recherche DLL | `SafeDirectories` : la DLL doit être dans un répertoire sûr |
| `LoadLibrary` échoue | `NativePluginLoadException` |
| symbole absent | `GetProcAddress` renvoie `IntPtr.Zero` |
| déchargement | `UnloadAll`/`FreeLibrary` à faire |
| `[Plugin]`/`[PluginFunction]` | champs remplis par réflexion |

## 5. Limites explicites

| Limite | Détail | Renvoi |
|---|---|---|
| corps des méthodes `F32`/`F64` | stubs (maths internes non détaillées) | désassembler |
| tables LUT (`FixedUtil`) | valeurs non listées (données) | source |
| usage sim actuel | `long` fixed64 via `GameTimeConversion` | [`05`](05_usage_simulation.md) |
| plugins natifs (`Simulation`, `aiprogram`) | DLL hors `DiffableCs` | [`../RGame/`](../RGame/README.md) |

## 6. Voir aussi

- [`01_representation.md`](01_representation.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)