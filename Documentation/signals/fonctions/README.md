# fonctions/ — fiches de fonctions

**Rôle** : documentation **par fonction** (et non par type) des mécanismes
transverses du bus : cœur du routeur, ordre de distribution, cycle d'abonnement,
carte producteurs/consommateurs, ajout d'un signal.

| Fiche | Sujet | Méthodes / VA | État |
|---|---|---|---|
| [01_signalrouter_core.md](01_signalrouter_core.md) | cœur du routeur | ctor `0x183E57DA0`, `AddSignalReceiver<T>` `0x1811F2090`, `RemoveSignalReceiver<T>` `0x1811F4D00`, `PostSignal<T>` (11), `PostSignal(object)` `0x183E57C80` | **complet** |
| [02_handler_collection_et_ordre.md](02_handler_collection_et_ordre.md) | ordre, réentrance, file | `Handle` `0x1817E67A0`, `Add` `0x1817E63F0`, `Remove` `0x1817E65F0`, `HandlePendingCollectionChanges` `0x1817E6BC0`, `IHandlerCollection.Handle(object)` `0x1817E6980` | **complet** |
| [03_cycle_abonnement.md](03_cycle_abonnement.md) | qui s'abonne quand / se retire quand | paires `Initialize`/`Release`, abonnements tardifs d'objectifs | **complet** |
| [04_carte_producteurs_consommateurs.md](04_carte_producteurs_consommateurs.md) | table des 86 signaux | `_signals_map.tsv` | **complet** |
| [05_ajouter_un_signal.md](05_ajouter_un_signal.md) | recette d'ajout | code + tests + vérifications | **complet** |

---

## Ordre de lecture

1. `01` puis `02` pour le mécanisme ;
2. `03` pour le câblage de cycle de vie ;
3. `04` pour retrouver un producteur/abonné ;
4. `05` pour étendre.

---

## Voir aussi

- [`../services/README.md`](../services/README.md)
- [`../README.md`](../README.md)
- [`../08_verifications.md`](../08_verifications.md)