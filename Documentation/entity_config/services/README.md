# services/ — fiches par service

**Rôle** : une fiche par famille, couvrant les **89 types** du lot LOT-08.

| Fiche | Famille | Types | État |
|---|---|---|---|
| [01_entityconfig_coeur.md](01_entityconfig_coeur.md) | `EntityConfig` runtime + proto | 2 | **complet** |
| [02_valeurs_et_predicats.md](02_valeurs_et_predicats.md) | valeurs et prédicats | 16 | **complet** |
| [03_predicate_table.md](03_predicate_table.md) | table de prédicats | 2 | **complet** |
| [04_tables_et_cles.md](04_tables_et_cles.md) | tables et clés | 9 | **complet** |
| [05_label_filters.md](05_label_filters.md) | filtres de labels | 9 | **complet** |
| [06_global_config.md](06_global_config.md) | configuration globale | 4 | **complet** |
| [07_conversion_proto.md](07_conversion_proto.md) | conversion protobuf | 15 | **complet** |
| [08_definitions_transverses.md](08_definitions_transverses.md) | définitions transverses | 32 | **complet** |

Total : **89 types**.

Conventions : offsets issus de `_entityconfig_api.txt` ; VA du désassemblage
(`VA = 0x180000000 + RVA`).

---

## Couverture

```powershell
python -u _audit_roadmap_types.py --types-file _entityconfig_types.txt
```

→ **89 types, 0 absent**.