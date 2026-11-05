# Pipeline de mouvement — vue d'ensemble et contrats

**Niveau** : orchestration **prouvée** ; le détail de chaque système est dans sa
fiche dédiée (voir la colonne « Fiche »).

| Système | `Step` | Rôle | Fiche |
|---|---|---|---|
| `SystemHeight` | `0x1800E8580` | projeter sur le terrain avant le pathfinding | [`12_height.md`](12_height.md) |
| `SystemPathValidation` | `0x1800F1C20` | valider/nettoyer les requêtes de chemin | [`11_path_validation.md`](11_path_validation.md) |
| `SystemPathfind` | `0x1800F6EB0` | collecter et lancer A\* | [`../04_pathfinding.md`](../04_pathfinding.md) §5.3 |
| `SystemPathing` | `0x1800F9540` | exécuter le sous-monde à 10 systèmes | [`../04_pathfinding.md`](../04_pathfinding.md) §5.4 |
| `SystemCollisionFilter` | `0x180179190` | préparer/filtrer les collisionnables | [`01_collision_filter.md`](01_collision_filter.md) |
| `SystemSpatialClustering` | `0x180194450` | reconstruire les clusters spatiaux | [`04_spatial_clustering.md`](04_spatial_clustering.md) |
| `SystemAreaModifier` | `0x1801435F0` | appliquer les modificateurs de zone | [`10_area_modifier.md`](10_area_modifier.md) |
| `SystemEntityVelocity` | `0x18017AEA0` | calculer la vitesse (seek/arrive) | [`03_entity_velocity.md`](03_entity_velocity.md) |
| `SystemLocalSteering` | `0x1801898E0` | direction locale, séparation, évitement | [`06_local_steering.md`](06_local_steering.md) |
| `SystemCircumventObstacles` | `0x180169500` | contourner les obstacles statiques | [`07_circumvent.md`](07_circumvent.md) |
| `SystemAttackSurround` | `0x18015B290` | répartir les attaquants autour d'une cible | [`08_attack_surround.md`](08_attack_surround.md) |
| `SystemCirclingBehavior` | `0x180168180` | orbiter autour d'une cible | [`09_circling.md`](09_circling.md) |
| `SystemCollision` | `0x180175890` | détecter les contacts, publier les événements | [`../05_collisions.md`](../05_collisions.md) §3 |
| `SystemPositionUpdate` | `0x18018E270` | écrire la position et l'orientation finales | [`02_position_update.md`](02_position_update.md) |

## Ordre d'exécution (prouvé)

```text
Height → ... → PathValidation → Pathfind → Pathing
  └─ sous-monde (constructeur 0x1800F9100, ordre exact) :
       CollisionFilter → SpatialClustering → AreaModifier
       → EntityVelocity → LocalSteering → CircumventObstacles
       → AttackSurround → CirclingBehavior → Collision
       → PositionUpdate
```

## Règles de réimplémentation

1. **Ne pas fusionner** `SystemEntityVelocity` et `SystemPositionUpdate` :
   l'un calcule la vitesse, l'autre écrit la position (utile pour le
   replay/rollback).
2. **Ordre** : le sous-monde est exécuté par `SystemPathing` pour les entités
   qui ont `Position` + `Velocity` ; les autres sont ignorées.
3. **Composants** : toujours vérifier `Position` (`0x4FD5B184`) et
   `Velocity` (`0xFC9BDF18`) avant d'agir.
4. **Collisions** : `SystemCollision` écrit `CollidedComponent`
   (`0xB8122282`) ; `LocalSteering` / `PositionUpdate` le consomment.
5. **Fixed** : les maths sont en Q32.32 ; voir
   [`00_math_fixed.md`](00_math_fixed.md) pour les primitives exactes.

## Voir aussi

- [`README.md`](README.md) — index et ordre du sous-monde.
- [`../04_pathfinding.md`](../04_pathfinding.md) — A\*, graphe de coins.
- [`../05_collisions.md`](../05_collisions.md) — contacts et événements.
- [`13_ai_native.md`](13_ai_native.md) — IA native (7 systèmes).