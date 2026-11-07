# fonctions/ — fiches de fonctions

**Rôle** : documentation **par fonction** des mécanismes transverses du lot.

| Fiche | Sujet | Méthodes / VA | État |
|---|---|---|---|
| [01_entityconfig_fromproto.md](01_entityconfig_fromproto.md) | construction runtime | `EntityConfig.FromProto` `0x183E6CB70` | **complet** |
| [02_valeurs_et_predicats.md](02_valeurs_et_predicats.md) | valeurs et prédicats | `GetAttributeValue` `0x183E6DD90`, prédicats `0x1806D5BA0`…`0x183B8C740`, modificateurs `0x183B8D1A0`… | **complet** |
| [03_tables_et_cles.md](03_tables_et_cles.md) | tables et clés | `IntegerElement` `0x180856A20`, `IntKey` `0x1818FCB40`, `IntTable` `0x1818FDFA0`/`0x1818FE120` | **complet** |
| [04_label_filters.md](04_label_filters.md) | filtres de labels | `Passes` `0x1817D18A0`, `PassesFilter` `0x1817D15E0`/`0x1817D17C0` | **complet** |
| [05_conversion_global.md](05_conversion_global.md) | conversion globale | `GlobalConfigToProto.ToProto` `0x183DB25E0`, `GlobalConfig.FromProto` `0x183E6F820` | **complet** |
| [06_service_data.md](06_service_data.md) | config de service | `ServiceDataConfigDefinition.ToProto` `0x183E14C20`, `ProgressionManagementConfigDefinition.ToProto` `0x183E125E0` | **complet** |

---

## Ordre de lecture

1. `01` (construction) ; 2. `02` (calculs) ; 3. `03` (indexation) ;
4. `04` (labels) ; 5. `05` (conversion) ; 6. `06` (service).

---

## Voir aussi

- [`../services/README.md`](../services/README.md)
- [`../README.md`](../README.md)