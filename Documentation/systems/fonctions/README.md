# Fonctions — comportement par méthode

**Rôle** : décrire le comportement **exact** des méthodes transverses de la pile
(`RGameInstance` et helpers partagés), avec VA, algorithme, appelants et pièges.

Les méthodes propres à un système sont dans la fiche du système
([`../services/`](../services/README.md)).

| Fiche | Méthodes | VA |
|---|---|---|
| [01_initsystems.md](01_initsystems.md) | `RGameInstance.InitSystems` | `0x183DE1510` |
| [02_boucles.md](02_boucles.md) | `ProcessUpdate`, `ProcessLateUpdate`, `ResetSystems`, `Dispose` | `0x183DE3A20`, `0x183DE3CC0`, `0x183DE2810`, `0x183DE2A30` |
| [03_init_getsystem_timescale.md](03_init_getsystem_timescale.md) | `Init`, `GetSystem<T>`, `SetTimeScale` | `0x183DE1390`, `0x181583420`, `0x183DE3A00` |
| [04_contrats_par_interface.md](04_contrats_par_interface.md) | les 4 interfaces + `ResetMode` | — |
| [05_helpers_partages.md](05_helpers_partages.md) | `TryGetMapBaseFund`, `TransferEventHandle`, `SetFloatMaterialShaderParam`, `ScheduleBatchedJobs`, `PresentAvailableSimFrame` | voir fiche |

---

## Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé** : lu dans le désassemblage.
- **inféré** : déduit, marqué comme tel.
- Un corps vide partagé est noté `EMPTY` (adresse `0x186AF170`).

---

## Voir aussi

- [`../02_contrat_et_ordre.md`](../02_contrat_et_ordre.md)
- [`../services/README.md`](../services/README.md)