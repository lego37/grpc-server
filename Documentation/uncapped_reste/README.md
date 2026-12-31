# Types `Uncapped` restants (LOT-23)

**But** : documenter les **276 types** du namespace catch-all `Uncapped` qui
n'étaient rattachés à aucun lot (le namespace agrège 7 assemblies). Le contrôle
de couverture `_audit_doc_coverage.py` les signalait comme « jamais mentionnés ».

**Périmètre** : types déclarés dans le namespace `Uncapped` des assemblies
`RGame`, `RGame.Util`, `RGame.Const`, `RGame.VariableRegister`,
`RGame.Collections`, `RGame.Interfaces`, `Assembly-CSharp` — **hors** types déjà
couverts par LOT-01 à LOT-22.

| Assembly | Types |
|---|---:|
| `RGame` | 228 |
| `RGame.Util` | 25 |
| `RGame.Collections` | 8 |
| `RGame.Const` | 6 |
| `RGame.VariableRegister` | 5 |
| `RGame.Interfaces` | 2 |
| `Assembly-CSharp` | 2 |
| **Total** | **276** |

**Principe de preuve** : le **stub `DiffableCs`** donne le contrat exact
(déclaration, champs + offset, signatures) — c'est ce qui permet d'écrire du
code. La **nature** de chaque type est `observé` (nom + membres). Le
**comportement** n'est affirmé (`prouvé`) que pour les types effectivement
désassemblés, listés dans [`01_cartographie.md`](01_cartographie.md) §3.

**Avancement** :

| Fiche | Sujet | État |
|---|---|---|
| [00](00_sources_et_preuves.md) | sources et preuves | complet |
| [01](01_cartographie.md) | cartographie, types notables, comportements prouvés | complet |
| [02](02_recettes.md) | recettes reproductibles | complet |
| [03](03_pieges_et_limites.md) | pièges et limites | complet |
| [04](04_verifications.md) | vérifications | complet |
| [05](05_flux_entrees_contraintes.md) | flux, points d'entrée, contraintes | complet |
| [`services/01`](services/01_rgame_util.md) | `RGame.Util` — 25 types | complet |
| [`services/02`](services/02_const_variableregister.md) | `RGame.Const` + `RGame.VariableRegister` — 11 types | complet |
| [`services/03`](services/03_collections_interfaces.md) | `RGame.Collections` + `RGame.Interfaces` — 10 types | complet |
| [`services/04`](services/04_assembly_csharp.md) | `Assembly-CSharp` — 2 types | complet |
| [`services/05`](services/05_rgame_a_f.md) | `RGame` A–F — 69 types | complet |
| [`services/06`](services/06_rgame_g_m.md) | `RGame` G–M — 60 types | complet |
| [`services/07`](services/07_rgame_n_s.md) | `RGame` N–S — 64 types | complet |
| [`services/08`](services/08_rgame_t_z.md) | `RGame` T–Z — 35 types | complet |

**Ce que chaque fiche de service contient** :

1. un tableau récapitulatif `Type | Nature | Usage` ;
2. pour **chaque** type : déclaration exacte, source du stub, nature observée,
   usage (fichiers de jeu citants + présence `il2cpp.json`), puis :
   - les valeurs d'énumération (nom + entier),
   - les champs (type + offset),
   - les signatures de membres (`csharp`).

**Rappel** : les points ouverts vivent dans
[`../LEDGER/04_points_ouverts.md`](../LEDGER/04_points_ouverts.md).