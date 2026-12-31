# Collections et component buffers (`Uncapped.Collections` + `Uncapped.Collections.ComponentBuffers`)

**But** : documenter **toute la pile** des collections et des buffers de
composants du client retail `37822`, de façon à **écrire du code** qui lit et
écrit l'état de simulation sans deviner aucun offset : sparse sets, sparse
data sets, buffers de composants indexés par `entityId`, buffers de frame de
simulation, sélection d'unités, structures génériques (`RingBuffer`, `Pool`,
`PriorityQueue`, `OrderedDictionary`, `FixedCapacityArray`).

**Périmètre** : 77 types, 53 fichiers.

- `DiffableCs/RGame.Collections/Uncapped/Collections/` (34 fichiers, 56 types) ;
- `DiffableCs/RGame/Uncapped/Collections/` (`UnitSet.cs`,
  `UnitSelectionSet.cs`, `IReadOnlyUnitSet.cs`, `IReadOnlyUnitSelectionSet.cs`) ;
- `DiffableCs/RGame.Collections/Uncapped/Collections/ComponentBuffers/`
  (19 fichiers, 21 types) ;
- `DiffableCs/RGame/Uncapped/Collections/ComponentBuffers/`
  (`EntityComponentBuffers.cs`, `SimFrameComponentBuffersExtensions.cs`).

**Ce que cette documentation n'est pas** :

- ce n'est pas une deuxième fiche systèmes : l'**usage** des buffers par les 31
  systèmes est dans [`../systems/`](../systems/README.md) ; ici on documente le
  **contenant** et son contrat mémoire ;
- ce n'est pas une fiche VFX ni une fiche UI : `SimFrameComponentBuffers`
  alimente les deux, mais le rendu est traité ailleurs ;
- ce n'est pas une fiche `Simulation.dll` : la production des flatbuffers
  (`SimGetMapFrame`) est décrite dans [`../HDRP/02_simulation_native.md`](../HDRP/02_simulation_native.md).

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**
(stubs). Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll` (build `37822`), des dumps managés (`DiffableCs`) ou d'une
observation runtime. Voir [`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Règle d'offset** : les corps des méthodes **génériques** (`SparseDataSet<T>`,
`RingBuffer<T>`, `FixedCapacityArray<T>`, `Pool<T>`, `PriorityQueue<,>`) ne
sont **pas** indexés par nom dans `names_index.tsv` (code partagé / inliné).
Leur structure est prouvée par les **instanciations concrètes** qui *sont*
indexées (`ComponentBuffer<Range>`, `ComponentArrayBuffer<StatusEffectData>`,
`NativeSparseDataSet<…>`) et par les méthodes d'instanciation appelées par les
collections non génériques (`UnitSet`, `SimFrameCollection`). Chaque fiche
indique explicitement l'origine de chaque offset.

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions d'adresse, limites | **complet** |
| [01_cartographie_stack.md](01_cartographie_stack.md) | tous les types, champs et offsets | **complet** |
| [02_flux_execution.md](02_flux_execution.md) | ordre d'usage (frame → buffers → lecture) | **complet** |
| [03_dependances.md](03_dependances.md) | qui possède quoi, qui lit quoi | **complet** |
| [04_points_entree_et_extensions.md](04_points_entree_et_extensions.md) | où intervenir, comment étendre | **complet** |
| [05_contraintes.md](05_contraintes.md) | Unity, NativeArray, structs, threading | **complet** |
| [06_recettes.md](06_recettes.md) | recettes reproductibles (lire/créer/patcher) | **complet** |
| [07_pieges_et_limites.md](07_pieges_et_limites.md) | pièges vérifiés, alias de code, limites | **complet** |
| [08_verifications.md](08_verifications.md) | commandes de vérification et résultats attendus | **complet** |
| [services/README.md](services/README.md) | index des 14 fiches de service (77 types) | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 5 fiches de fonctions | **complet** |

---

## 2. Résumé en une page

```text
Couche basse (indexation entière)
  AbstractSparseSet       maxValue, capacity, valueMask, Count, Capacity, _version
    SparseSet             _dense uint[]  + _sparse int[]         (managé)
    NativeSparseSet       _dense NativeArray<uint> + _sparse     (non managé)
      NativeEntityIdSet   identique, sémantique EntityId
    EntityIdSet           + helpers versionnés (20 bits id / 12 bits version)
  SparseDataSet<T>        _values T[] + _ids SparseSet
    ComponentBuffer<T>    id = entityId
  NativeSparseDataSet<T>  _valuesArray NativeArray<T> + _ids NativeSparseSet
    NativeComponentBuffer<T>

Sélection
  UnitSet                 Unit[] _units + EntityIdSet _entityIds
  UnitSelectionSet        LedUnitSet _allUnits + Dictionary par type + leader

Frame de simulation
  SimFrameComponentBuffers    30+ buffers remplis depuis un flatbuffer
  SimFrameCollection          RingBuffer<SimFrameComponentBuffers>

Génériques
  FixedCapacityArray<T>   FixedCapacityArrayView<T>
  RingBuffer<T>           Pool<T>   PriorityQueue<,>   OrderedDictionary<,>
  ImmutableList<T>        IndexSetCollection   FastParallelArrayEnumerator<T1,T2>
```

**Fait structurant** : tout est **indexé par `uint` (entityId)**, pas par
index de tableau. `SparseDataSet<T>` et `ComponentBuffer<T>` acceptent des
« trous » (ids absents) ; la lecture passe par `Lookup` (`NotFound` /
`OutOfRange` / `Collision` / `Found`) ou par `SparseSet.GetIndex` qui **lève**
`KeyNotFoundException` si l'id n'existe pas.

**Second fait structurant** : les buffers de frame
(`SimFrameComponentBuffers`) sont **remplis une fois par frame** depuis le
flatbuffer fourni par `Simulation` ; ils sont **exposés en lecture seule**
(`IReadOnlySimFrameComponentBuffers`) aux systèmes et à l'UI.

---

## 3. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Comprendre l'indexation sparse | `01_cartographie_stack.md` §1 → `services/01_abstractsparseset.md` |
| Lire un composant par entité | `services/07_componentbuffer.md` → `fonctions/01_sparse_core.md` |
| Lire un buffer de frame | `services/10_simframe_buffers.md` → `services/11_simframecollection.md` |
| Comprendre la sélection/le leader | `services/13_unitselectionset.md` → `fonctions/03_selection.md` |
| Écrire/patcher une lecture | `06_recettes.md` → `08_verifications.md` |
| Diagnostiquer un `KeyNotFound`/collision | `07_pieges_et_limites.md` |

---

## 4. Avancement

| Livrable | État |
|---|---|
| Index + 9 fiches transverses | **complet** |
| 14 fiches de service (couvrant les 77 types) | **complet** |
| 5 fiches de fonctions | **complet** |
| **Réimplémentation C# par méthode** (`services/*` §10, `14` §13) | **complet** |
| Preuves (`_dis_coll_*.txt`, `_collections_dis*.txt`) | **complet** |
| Audit de couverture (77 types, 0 absent) | **complet** |

> Chaque fiche de service se termine par une section **« Réimplémentation (code
> propre) »** qui donne le C# exact de chaque méthode : la documentation permet
> d'**écrire du code** (remplacer une fonction « juste appelée »), pas seulement
> de décrire le fonctionnement.

> **Corps des génériques prouvés** : les méthodes des types génériques
> (`RingBuffer<T>`, `Pool<T>`, `PriorityQueue<,>`, `FixedCapacityArray<T>`,
> `SparseDataSet<T>`, `NativeSparseDataSet<T>`, `OrderedDictionary<,>`,
> `ImmutableList<T>`, `FastParallelArrayEnumerator<,>`) sont désormais
> **désassemblées** : `serveur/Il2CppInspector_output/il2cpp.json`
> (`addressMap`) fournit l'adresse de chaque instanciation concrète
> (outil `serveur/analysis/find_group.py`). Voir
> [`00_sources_et_preuves.md`](00_sources_et_preuves.md) §2.3 et
> [`services/14_generiques.md`](services/14_generiques.md) §13.

Toute fiche dont l'état n'est pas « complet » est un **bug de documentation** :
voir [`../LEDGER/09_roadmap_documentation.md`](../LEDGER/09_roadmap_documentation.md)
(lot LOT-02).

---

## 5. Conventions

- `VA = 0x180000000 + RVA` ; les RVA sont ceux de `names_index.tsv`.
- **prouvé** : lu dans un désassemblage, un dump managé ou un asset.
- **observé** : constaté au runtime (log, capture).
- **inféré** : déduit de plusieurs faits concordants, sans observation directe ;
  à ce jour **aucune affirmation de ce dossier n'est « inférée »** : les points
  qui l'étaient ont été prouvés par désassemblage.
- **reconstruction** : proposition, pas le retail.
- Les offsets de champs (`+0x10`) sont ceux du dump managé (`Field offset`)
  lorsqu'il les fournit, sinon ceux lus dans le désassemblage (précisé à chaque
  fois).
