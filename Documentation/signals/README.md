# Signaux (`Uncapped.Signals` + routeur `SignalRouter`)

**But** : documenter **toute la pile** du bus de signaux typé du client retail
`37822`, de façon à **écrire du code** qui publie, écoute, désabonne et étend
des signaux sans deviner le mécanisme : le routeur (`SignalRouter`), les
collections de handlers (`HandlerCollection<TSignal>`), les **86 types** de
`Uncapped.Signals`, leurs champs, leurs producteurs et leurs abonnés.

**Périmètre** : `Uncapped.Signals` — 84 fichiers, **86 types** (81 signaux,
2 enums imbriqués, 1 classe), + le mécanisme `Uncapped.SignalRouter`.

- `DiffableCs/RGame/Uncapped/SignalRouter.cs` (routeur, namespace `Uncapped`) ;
- `DiffableCs/RGame/Uncapped/Signals/*.cs` (86 types, namespace
  `Uncapped.Signals`) ;
- hors périmètre strict mais **transportés par le même routeur** :
  `Uncapped.UI.Signals` (10 types, voir [`../ui_menus/`](../ui_menus/README.md))
  et les signaux d'autres namespaces (`Uncapped.PlayerPingSignal`,
  `Uncapped.CastAtTargetSignal`, `Uncapped.Steam*`) — listés en
  [`04_points_entree_et_extensions.md`](04_points_entree_et_extensions.md) §4.

**Ce que cette documentation n'est pas** :

- ce n'est pas une deuxième fiche UI : les signaux **transportent** des
  références UI (`VM`, `UIEmoteDisplay`), mais le rendu est décrit dans
  [`../ui_menus/`](../ui_menus/README.md) ;
- ce n'est pas une fiche systèmes : l'usage par les 31 systèmes est dans
  [`../systems/`](../systems/README.md) ; ici on documente le **bus** et les
  **messages** ;
- ce n'est pas une fiche VFX/audio : les signaux `LooseVFX`/`LooseAudio` sont
  décrits ici comme **messages**, leur consommation est dans
  [`../vfx/`](../vfx/README.md) et dans la documentation audio (LOT-07, à venir).

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**
(stubs). Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll` (build `37822`), de la table `il2cpp.json` ou d'une
observation runtime. Voir [`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Règle de résolution** : les méthodes **génériques** (`PostSignal<TSignal>`,
`AddSignalReceiver<TSignal>`, `RemoveSignalReceiver<TSignal>`,
`HandlerCollection<TSignal>.*`) ne sont **pas** indexées par nom dans
`names_index.tsv`. Elles sont résolues via
`il2cpp.json → addressMap.methodDefinitions` / `constructedGenericMethods`
(outil `find_group.py`), et leurs **appelants** via les `MethodInfo*`
(`addressMap.methodInfoPointers`, outil `_signals_map.py`). Chaque fiche
indique l'origine de chaque adresse.

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions d'adresse, limites | **complet** |
| [01_cartographie_stack.md](01_cartographie_stack.md) | routeur + 86 types, champs et offsets | **complet** |
| [02_flux_execution.md](02_flux_execution.md) | boot, publication, distribution, cycle d'abonnement | **complet** |
| [03_dependances.md](03_dependances.md) | qui crée le routeur, qui publie/écoute quoi | **complet** |
| [04_points_entree_et_extensions.md](04_points_entree_et_extensions.md) | où intervenir, comment étendre | **complet** |
| [05_contraintes.md](05_contraintes.md) | struct vs class, boxing, thread, Unity | **complet** |
| [06_recettes.md](06_recettes.md) | recettes reproductibles (publier/écouter/tracer) | **complet** |
| [07_pieges_et_limites.md](07_pieges_et_limites.md) | pièges vérifiés, alias de code, limites | **complet** |
| [08_verifications.md](08_verifications.md) | commandes de vérification et résultats attendus | **complet** |
| [services/README.md](services/README.md) | index des 12 fiches de service (86 types) | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 5 fiches de fonctions | **complet** |

---

## 2. Résumé en une page

```text
Mécanisme (namespace Uncapped)
  SignalRouter                       bus typé
    +0x10  _typeLookup               Dictionary<Type,int>   (Type -> index)
    +0x18  _handlerCollections       List<IHandlerCollection>
    PostSignal<TSignal>(TSignal)     lookup -> HandlerCollection<TSignal>.Handle
    PostSignal(object)               GetType() -> IHandlerCollection.Handle
    AddSignalReceiver<TSignal>(Action<TSignal>)
    RemoveSignalReceiver<TSignal>(Action<TSignal>)

  SignalRouter+HandlerCollection<TSignal>   (une par Type enregistré)
    +0x10  _handlers                 List<Action<TSignal>>   (ordre d'abonnement)
    +0x18  _pendingCollectionChanges List<CollectionChange<TSignal>> (lazy)
    +0x20  _handlingCount            int
    Add / Remove                     direct, ou différé si _handlingCount > 0
    Handle(TSignal)                  incrémente, itère _handlers, invoque,
                                     décrémente, applique les changements en attente

Messages (namespace Uncapped.Signals, 86 types)
  81 structs + CinematicFinishedSignal (classe) + FlowState / PostGameScreens
  Champs publics ou propriétés get-only ; champs indexés soit par offset
  managé, soit par une référence du type (Map, VisualEffect, VM...).
```

**Fait structurant** : un signal est une **valeur typée** ; le routeur ne fait
**aucune allocation par signal** (pas de `object` boxé sur le chemin typé).
`PostSignal<TSignal>` résout le handler par `Type` puis appelle un `Handle`
**typé** ; seul `PostSignal(object)` (chemin non typé) passe par un `object`.

**Second fait structurant** : l'ordre de distribution est l'**ordre
d'abonnement**. Un abonné qui s'ajoute/se retire **pendant** la distribution
est mis en file et appliqué **après** (`_pendingCollectionChanges`), ce qui
évite de modifier la liste en cours d'itération.

**Troisième fait structurant** : deux signaux déclarés
(`UIPostGamePGRewardDismissSignal`, `UIPostGamePGUnitChoicePopupSignal`) sont
**absents du binaire** (0 occurrence dans `il2cpp.json`) : code mort dans ce
build. Voir [`services/12_signaux_morts_et_generiques.md`](services/12_signaux_morts_et_generiques.md).

---

## 3. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Comprendre le bus | `01_cartographie_stack.md` §1 → `services/01_signalrouter.md` |
| Prouver l'ordre de distribution | `services/02_handler_collection.md` → `fonctions/02_handler_collection_et_ordre.md` |
| Publier/écouter un signal | `fonctions/03_cycle_abonnement.md` → `services/03`…`12` |
| Trouver qui émet/écoute un signal | `03_dependances.md` → `fonctions/04_carte_producteurs_consommateurs.md` |
| Ajouter un signal | `04_points_entree_et_extensions.md` → `fonctions/05_ajouter_un_signal.md` |
| Diagnostiquer un signal ignoré | `07_pieges_et_limites.md` |

---

## 4. Avancement

| Livrable | État |
|---|---|
| Index + 9 fiches transverses | **complet** |
| 12 fiches de service (couvrant les 86 types) | **complet** |
| 5 fiches de fonctions | **complet** |
| **Producteurs/abonnés par signal** (`_signals_map.tsv`) | **complet** |
| Réimplémentation C# par méthode (`services/*` §« Réimplémentation ») | **complet** |
| Audit de couverture (86 types, 0 absent) | **complet** |

Toute fiche dont l'état n'est pas « complet » est un **bug de documentation** :
voir [`../LEDGER/09_roadmap_documentation.md`](../LEDGER/09_roadmap_documentation.md)
(lot LOT-03).

---

## 5. Conventions

- `VA = 0x180000000 + RVA` ; les RVA sont ceux de `names_index.tsv`.
- **prouvé** : lu dans un désassemblage, un dump managé ou un asset.
- **observé** : constaté au runtime (log, capture).
- **inféré** : déduit de plusieurs faits concordants, sans observation directe ;
  à ce jour **aucune affirmation de ce dossier n'est « inférée »** : l'ordre de
  distribution, autrefois « inféré » dans
  [`../RGame/03_services_et_composition.md`](../RGame/03_services_et_composition.md) §8,
  est **prouvé** ici.
- **reconstruction** : proposition, pas le retail.
- Les offsets de champs (`+0x10`) sont ceux du dump managé (`Field offset`)
  lorsqu'il les fournit, sinon ceux lus dans le désassemblage (précisé à chaque
  fois).
