# `SystemSpatialClustering::Step` — reconstruire les clusters spatiaux

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Adresse** : `0x180194450` (`vtable[1]` ; constructeur `0x180191F50`)
**Signature native** : `void Step(SystemSpatialClustering* self)`
**Niveau** : **prouvé** (orchestration, pools, taskflow) + **limite**
(algorithme de grille uniforme)
**Appelée par** : sous-monde de `SystemPathing`, juste après
`SystemCollisionFilter`.
**Appelle** : `0x180194110` (reset), `0x180194480` (affectation →
`0x180191390`), `0x180193200` (publication), `0x18008DA50` (libération).

> **Vérification de l'adresse** : `0x180194450` est bien le `Step`
> (`vtable[1]` de la vtable `0x180393800`, slot `0x180393808`), mais Ghidra
> fusionne cette petite fonction avec `FUN_1801943F0` et renvoie un faux corps.
> Le corps réel est obtenu par **Capstone** :
> `... call 0x180194110 ; call 0x180194480 ; call 0x180193200 ; jmp 0x18008DA50`.
> Voir [`../../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../../LEDGER/02_erreurs_a_ne_pas_repeter.md).

---

## 1. Rôle

Recalculer le **regroupement spatial** des entités pour le broadphase et le
hash spatial :

1. libérer les clusters du tick précédent ;
2. affecter chaque entité mobile à un **cluster** (cellule de grille) selon sa
   position et son `FootprintComponent` ;
3. publier les clusters (refcounts / callbacks) aux consommateurs.

C'est lui qui rend les collisions et le steering **linéaires** en nombre
d'entités : sans lui, chaque système parcourrait toutes les paires.

---

## 2. Cartographie

| Hash | Composant | Rôle |
|---|---|---|
| `0x4FD5B184` | `PositionComponent` | **lu** (clé de cellule) |
| `0x0BC75F94` | `FootprintComponent` | rayon (marge de cellule) |
| `0x9FE7D027` | `SpatialClusterComponent` | **écrit** (id de cluster) |
| `0xE4D83805` | `BypassSpatialHashComponent` | **exclut** l'entité |
| `0x4E6DD725` | composant position/clé | vue de travail |
| `0xADB52B9D` | position auxiliaire | vue de travail |
| `0xA6415C77` | `CollisionFilterComponent` | filtre |
| `0x29F5F986` | filtre d'entités | vue |
| `0x52AA3BF7` | `ClusterComponent` | **à ne pas confondre** (cluster logique d'armée) |

---

## 3. Orchestration (prouvée)

```text
Step(self):
  # 1) libérer les clusters du tick précédent
  FUN_180194110(self)
      # parcourt self[0x30 .. 0x38] (stride 0x10)
      # libère les buffers (FUN_1800E48F0) et remet les compteurs à zéro

  # 2) construire le graphe de tâches d'affectation
  FUN_180194480(self)
      # - pools : Footprint (0x0BC75F94), 0x4E6DD725, SpatialCluster (0x9FE7D027),
      #           BypassSpatialHash (0xE4D83805), Position (0x4FD5B184),
      #           0xADB52B9D, CollisionFilter (0xA6415C77), 0x29F5F986
      # - compose un graphe de tâches (taskflow) dont les nœuds
      #   appellent les fonctions d'affectation

  # 3) publier les clusters
  FUN_180193200(self)
      # copie les buffers de résultats dans les compteurs globaux
      # (self+0x10, self+0x18, self+0x20) et met à jour le maximum

  # 4) libérer la ressource de travail
  FUN_18008DA50(self[0x58])
```

`FUN_180194480` est un **compositeur de graphe** (`FUN_1801943F0` /
`FUN_180196DE0` / `FUN_180193D40`…) : les affectations réelles sont des nœuds
de taskflow. Le résultat est agrégé par `FUN_180193200` (copie de buffers,
mise à jour du high-water mark).

---

## 4. Algorithme d'affectation (limite, cohérent avec les pools)

```text
for e in entities(Position):
    if has(BypassSpatialHash, e):   continue
    r = has(Footprint, e) ? Footprint.radius : 0
    cell = grid.cell_of(Position(e), r)      # marge = rayon
    SpatialCluster(e).id = cell
    clusters[cell].push(e)
```

C'est une **grille uniforme** avec marge de rayon : une entité dont le
footprint déborde sur les cellules voisines est rattachée à la cellule de son
centre, et le consommateur élargit la recherche de `r`.

---

## 5. Réimplémentation propre

```cpp
struct SpatialClusterComponent { uint32_t id; };

void SystemSpatialClustering::Step(Registry& reg, Grid& grid) {
    // 1) vider
    for (auto& c : grid.cells) c.clear();

    // 2) affecter
    for (Entity e : reg.view<PositionComponent>()) {
        if (reg.has<BypassSpatialHashComponent>(e)) continue;

        auto& p = reg.get<PositionComponent>(e);
        float r = reg.has<FootprintComponent>(e)
                    ? reg.get<FootprintComponent>(e).radius : 0.0f;

        uint32_t id = grid.cellOf(p.current.x, p.current.z, r);
        reg.get_or_emplace<SpatialClusterComponent>(e).id = id;
        grid.cells[id].push_back(e);
    }

    // 3) publier
    grid.publish();
}
```

**Points d'entrée** : `Grid::cellOf` (taille de cellule), `Grid::cells`
(structure), `grid.publish()` (consommateurs broadphase/steering).

---

## 6. Pièges

1. **`BypassSpatialHashComponent` doit exclure l'entité** : sinon les objets
   purement visuels polluent le broadphase et ralentissent tout.
2. **`SpatialClusterComponent` (`0x9FE7D027`) ≠ `ClusterComponent`
   (`0x52AA3BF7`)** : le second est un cluster logique d'armée (IA), pas une
   cellule spatiale.
3. **Le tableau de clusters est indexé par cellule**, pas par entité : un
   cluster contient plusieurs entités.
4. **L'ordre `CollisionFilter → SpatialClustering → AreaModifier`** est
   significatif : le clustering consomme les filtres préparés par `01`.
5. **Ne pas persister les buffers de travail** : `FUN_18008DA50` les libère à
   chaque tick.

---

## 7. Preuves

| Affirmation | Preuve |
|---|---|
| Séquence reset → graphe → publication → release | décompilation `0x180194450` |
| Reset `self+0x30..0x38`, stride `0x10` | `0x180194110` |
| Pools `0x0BC75F94`, `0x9FE7D027`, `0xE4D83805` | `0x180194480` |
| Publication des buffers | `0x180193200` (`FUN_1801BDEB0`, `FUN_18018B8A0`) |
| Libération `self+0x58` | `FUN_18008DA50` |

```powershell
python Documentation/IA_Navigation_Collisions/outils/ba_dis_range.py `
  "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\Simulation.dll" `
  180194480 0x300
```