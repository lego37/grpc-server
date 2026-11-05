# Pipeline de mouvement — contrats des systèmes restants

**Niveau** : contrats **inférés** (nom + doc existante + composants connus).
Chaque système a un `Step` (`vtable[1]`) appelé une fois par pas ; les contrats
ci-dessous suffisent pour écrire une réimplémentation, mais les sous-fonctions
doivent encore être décompilées pour le détail exact (voir la colonne « reste »).

| Système | `Step` | Rôle | Entrées → sorties | Reimplementation | Reste |
|---|---|---|---|---|---|
| `SystemPathValidation` | `0x1800F1C20` | valider/nettoyer les requêtes de chemin avant le solveur | `PathStateComponent` → file de requêtes | rejeter les cibles invalides/hors carte, dédupliquer | sous-fonctions |
| `SystemPathfind` | `0x1800F6EB0` | collecter les demandes et lancer l'A* | `PathStateComponent` + `PathfindService` → waypoints | voir `../../04_pathfinding.md` §5.3/§4 | décrit |
| `SystemPathing` | `0x1800F9540` | gate : exécuter le sous-monde si `Position`+`Velocity` existent | vues → sous-monde (10 systèmes) | voir `../../04_pathfinding.md` §5.4 | décrit |
| `SystemCollisionFilter` | `0x180179190` | préparer/filtrer les entités collisionnables | vues → flags `\|= 0x40` + paires | [`01_collision_filter.md`](01_collision_filter.md) | complet |
| `SystemSpatialClustering` | `0x180194450` | reconstruire les clusters spatiaux | `Position`+`Footprint` → `SpatialCluster` | [`04_spatial_clustering.md`](04_spatial_clustering.md) | contrat |
| `SystemAreaModifier` | `0x1801435F0` | appliquer les modificateurs de zone (vitesse, dégâts, buffs) | `AreaModifierComponent` + `Position` → composants modifiés | pour chaque entité dans une zone active, appliquer le modificateur | sous-fonctions |
| `SystemEntityVelocity` | `0x18017AEA0` | calculer la vitesse | `Position`+`Velocity`+mouvement → `Velocity` | [`03_entity_velocity.md`](03_entity_velocity.md) | contrat |
| `SystemLocalSteering` | `0x1801898E0` | éviter/pousser localement (séparation, obstacles proches) | `CollidedComponent` + `Position`/`Velocity` → intention de mouvement | somme de forces de répulsion + direction désirée, bornée | [`06_local_steering.md`](06_local_steering.md) |
| `SystemCircumventObstacles` | `0x180169500` | contourner les obstacles statiques | `Position` + `Footprint` → direction corrigée | raycast/évitement sur les bords de carte et obstacles | sous-fonctions |
| `SystemAttackSurround` | `0x18015B290` | répartir les attaquants autour d'une cible | `Position` + cible → position de surround | anneau autour de la cible, angle par attaquant | sous-fonctions |
| `SystemCirclingBehavior` | `0x180168180` | orbiter autour d'une cible | `Position` → direction orbitale | angle + rayon, avance tangentielle | sous-fonctions |
| `SystemCollision` | `0x180175890` | détecter les contacts et publier les événements | `Collision`/`Filter`/`Collided` → événements | voir `../../05_collisions.md` §3/§5/§8 | décrit |
| `SystemPositionUpdate` | `0x18018E270` | écrire la position finale | `Velocity`+corrections → `Position` | [`02_position_update.md`](02_position_update.md) | contrat |
| `SystemHeight` | `0x1800E8580` | résoudre les hauteurs avant le pathfinding | `Position` + terrain → `Position.y` | échantillonner la grille de hauteur / collider | sous-fonctions |

## Ordre d'exécution (prouvé, `04_pathfinding.md` §5.4)

```text
Height → … → PathValidation → Pathfind → Pathing
  └─ sous-monde : CollisionFilter → SpatialClustering → AreaModifier
                  → EntityVelocity → LocalSteering → CircumventObstacles
                  → AttackSurround → CirclingBehavior → Collision
                  → PositionUpdate
```

## Règles de réimplémentation

1. **Ne pas fusionner** `SystemEntityVelocity` et `SystemPositionUpdate` : l'un
   calcule la vitesse, l'autre écrit la position (utile pour le replay/rollback).
2. **Ordre** : le sous-monde est exécuté par `SystemPathing` pour les entités qui
   ont `Position` + `Velocity` ; les autres sont ignorées.
3. **Composants** : toujours vérifier `Position` (`0x4FD5B184`) et
   `Velocity` (`0xFC9BDF18`) avant d'agir.
4. **Collisions** : `SystemCollision` écrit `CollidedComponent`
   (`0xB8122282`) ; `LocalSteering`/`PositionUpdate` le consomment.

## Prochaine étape de documentation

Décompiler chaque `Step` listé « sous-fonctions » et créer
`05_local_steering.md`, `06_circumvent.md`, `07_attack_surround.md`,
`08_circling.md`, `09_area_modifier.md`, `10_path_validation.md`,
`11_height.md` avec le template de [`README.md`](README.md).