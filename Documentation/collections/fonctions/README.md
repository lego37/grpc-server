# Fonctions — comportement par méthode

**Rôle** : décrire le comportement **exact** des méthodes transverses de la
pile (algorithmes partagés), avec VA, algorithme, appelants et pièges.

Les méthodes propres à une famille sont aussi décrites dans sa fiche
([`../services/`](../services/README.md)) ; ici on regroupe les **algorithmes
réutilisés**.

| Fiche | Méthodes | VA clés |
|---|---|---|
| [01_sparse_core.md](01_sparse_core.md) | `Lookup`, `Add`, `GetIndex`, `TryFindIndex`, `Contains`, `Remove`, `AddUnchecked`, `RemoveUnchecked`, `Fill*`, opérations d'ensembles | voir fiche |
| [02_entityid.md](02_entityid.md) | `CreateVersionedId`, `GetMaskedId`, `GetVersionNum` | `0x1837863E0`, `0x1832B8EF0`, `0x1832B8EE0` |
| [03_selection.md](03_selection.md) | `GetSelectionLeader`, `PickBestLeader`, `CalculateCentermostUnit`, `FindControlGroupFocusUnit`, `StreamSubsetByAbilityGroup`, `GetUnitsOfType` | voir fiche |
| [04_component_buffers.md](04_component_buffers.md) | `AddValuesAndMapRange`, `MapRange`, `Remove`, `TryGetValue`, `Clear`, `Fill_Unchecked`, `Rebuild`, `Update`, `FlipPerspective`, `Populate*`, `RingBuffer.Pop` | voir fiche |
| [05_constructeurs_et_capacites.md](05_constructeurs_et_capacites.md) | constructeurs des sparse sets/data sets, constantes, `Dispose`, `MarshallForJob` | voir fiche |

---

## Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé** : lu dans le désassemblage.
- Un corps générique non indexé est noté ; la preuve passe par une
  instanciation concrète.

---

## Voir aussi

- [`../01_cartographie_stack.md`](../01_cartographie_stack.md)
- [`../services/README.md`](../services/README.md)
