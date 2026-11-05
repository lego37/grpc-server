# Fonctions des systèmes natifs — comportement et réimplémentation

**But** : documenter **ce que fait chaque fonction** (pas seulement son adresse),
ses entrées/sorties, son algorithme, et **comment la réimplémenter proprement**.
Chaque fiche est autonome et suit le template ci-dessous.

**Source** : `Simulation.dll` build `37822` (hash dans
[`../../LEDGER/03_preuves_et_versions.md`](../../LEDGER/03_preuves_et_versions.md)).
Les adresses sont des VA (`0x180000000` + RVA).

---

## Template d'une fiche

```markdown
# <Système>::<Fonction> — <rôle en une phrase>

**Adresse** : 0x...  **Signature** : ...  **Niveau** : prouvé/inféré
**Appelée par** : ...  **Appelle** : ...

## 1. Rôle
## 2. Entrées / sorties (composants, structures)
## 3. Algorithme (étapes numérotées)
## 4. Effets de bord
## 5. Réimplémentation (pseudo-code)
## 6. Pièges / dépendances
## 7. Preuves
```

---

## Index et avancement

| # | Système / fonction | Fiche | État |
|---:|---|---|---|
| 1 | `SystemCollisionFilter::Step` | [`01_collision_filter.md`](01_collision_filter.md) | **complet** |
| 2 | `SystemPositionUpdate::Step` | [`02_position_update.md`](02_position_update.md) | contrat + orchestration |
| 3 | `SystemEntityVelocity::Step` | [`03_entity_velocity.md`](03_entity_velocity.md) | contrat + orchestration |
| 4 | `SystemSpatialClustering::Step` | [`04_spatial_clustering.md`](04_spatial_clustering.md) | contrat + orchestration |
| 5 | `SystemLocalSteering::Step` | [`06_local_steering.md`](06_local_steering.md) | contrat + orchestration |
| 6 | `SystemCircumventObstacles::Step` | [`05_pipeline_mouvement.md`](05_pipeline_mouvement.md) | contrat |
| 7 | `SystemAttackSurround::Step` | [`05_pipeline_mouvement.md`](05_pipeline_mouvement.md) | contrat |
| 8 | `SystemCirclingBehavior::Step` | [`05_pipeline_mouvement.md`](05_pipeline_mouvement.md) | contrat |
| 9 | `SystemAreaModifier::Step` | [`05_pipeline_mouvement.md`](05_pipeline_mouvement.md) | contrat |
| 10 | `SystemPathValidation::Step` | [`05_pipeline_mouvement.md`](05_pipeline_mouvement.md) | contrat |
| 11 | `SystemPathfind::Step` | `../../04_pathfinding.md` §5.3 | décrit |
| 12 | `SystemPathing::Step` | `../../04_pathfinding.md` §5.4 | décrit |
| 13 | `SystemCollision::Step` | `../../05_collisions.md` §3 | décrit |
| 14 | `SystemHeight::Step` | [`05_pipeline_mouvement.md`](05_pipeline_mouvement.md) | contrat |

> **Avancement** : les fiches « contrat + orchestration » décrivent le `Step`
> (tâches soumises, composants lus/écrits) mais pas encore chaque sous-fonction.
> Elles sont utilisables pour écrire du code au niveau système ; les fiches
> « complet » descendent au niveau fonction.

---

## Composants nommés (rappel)

| Hash | Composant | Taille |
|---|---|---|
| `0x4FD5B184` | `PositionComponent` | `0x48` |
| `0xFC9BDF18` | `VelocityComponent` | `0x90` |
| `0x6F37CC7D` | `CollisionComponent` | `0x38` |
| `0xA6415C77` | `CollisionFilterComponent` | `0x08` |
| `0xB8122282` | `SystemCollision::CollidedComponent` | `0x10` |
| `0x0BC75F94` | `FootprintComponent` | `0x30` |
| `0x9FE7D027` | `SpatialClusterComponent` | — |
| `0xE4D83805` | `BypassSpatialHashComponent` | — |
| `0x52AA3BF7` | `ClusterComponent` | — |
| `0x7BDB80E5` | `PathStateComponent` | — |
| `0x93E140FA`, `0x4E6DD725`, `0xADB52B9D`, `0xFB2A2048`, `0x2E6DBF31` | hashes utilisés par les vues de collision / mouvement, **non nommés** | — |

---

## Comment ajouter une fiche

1. Décompiler le `Step` puis ses **sous-fonctions** (les `Step` sont des
   orchestrateurs de tâches : `FUN_180291B10` + attente `FUN_180291C00`).
2. Identifier les composants lus/écrits par leurs hashes.
3. Décrire l'algorithme en étapes, puis le pseudo-code de réimplémentation.
4. Renseigner l'index ci-dessus et mettre à jour
   [`../../LEDGER/06_matrice_services.md`](../../LEDGER/06_matrice_services.md).