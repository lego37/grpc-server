# Fonctions des systèmes natifs — comportement et réimplémentation

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**But** : documenter **ce que fait chaque fonction** (pas seulement son adresse),
ses entrées/sorties, son algorithme, et **comment la réimplémenter proprement**.
Chaque fiche est autonome et suit le template ci-dessous.

**Source** : `Simulation.dll` / `aiprogram.dll`, build `37822` (hashes dans
[`../../LEDGER/03_preuves_et_versions.md`](../../LEDGER/03_preuves_et_versions.md)).
Les adresses sont des VA (`0x180000000` + RVA).

---

## Template d'une fiche

```markdown
# <Système>::<Fonction> — <rôle en une phrase>

**Adresse** : 0x...  **Signature** : ...  **Niveau** : prouvé/limite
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
| 0 | Primitives `fmath::Fixed` (Q32.32) | [`00_math_fixed.md`](00_math_fixed.md) | **complet** |
| 1 | `SystemCollisionFilter::Step` | [`01_collision_filter.md`](01_collision_filter.md) | **complet** |
| 2 | `SystemPositionUpdate::Step` | [`02_position_update.md`](02_position_update.md) | **complet** |
| 3 | `SystemEntityVelocity::Step` | [`03_entity_velocity.md`](03_entity_velocity.md) | **complet** |
| 4 | `SystemSpatialClustering::Step` | [`04_spatial_clustering.md`](04_spatial_clustering.md) | **complet** |
| 5 | Pipeline de mouvement (navigation) | [`05_pipeline_mouvement.md`](05_pipeline_mouvement.md) | index |
| 6 | `SystemLocalSteering::Step` | [`06_local_steering.md`](06_local_steering.md) | **complet** |
| 7 | `SystemCircumventObstacles::Step` | [`07_circumvent.md`](07_circumvent.md) | **complet** |
| 8 | `SystemAttackSurround::Step` | [`08_attack_surround.md`](08_attack_surround.md) | **complet** |
| 9 | `SystemCirclingBehavior::Step` | [`09_circling.md`](09_circling.md) | **complet** |
| 10 | `SystemAreaModifier::Step` | [`10_area_modifier.md`](10_area_modifier.md) | **complet** |
| 11 | `SystemPathValidation::Step` | [`11_path_validation.md`](11_path_validation.md) | **complet** |
| 12 | `SystemHeight::Step` | [`12_height.md`](12_height.md) | **complet** |
| 13 | IA native (`AIStep`, 7 systèmes, `GetAIInputAction`) | [`13_ai_native.md`](13_ai_native.md) | **complet** |
| — | `SystemPathfind` / `SystemPathing` / A\* | [`../04_pathfinding.md`](../04_pathfinding.md) | **complet** |
| — | `SystemCollision` / composants / événements | [`../05_collisions.md`](../05_collisions.md) | **complet** |

> **Avancement** : toutes les fiches de systèmes natives sont **complètes** au
> niveau comportement (rôle, E/S, algorithme, pseudo-code). La fidélité
> bit-à-bit du `Fixed` est décrite dans `00_math_fixed.md` ; les labels de
> composants non nommés sont explicitement marqués **limite**.

---

## Ordre d'exécution du sous-monde (prouvé)

```text
SystemPathing (0x1800F8E80) enregistre 10 systèmes, dans cet ordre :
  1. SystemCollisionFilter      ctor 0x180178020   Step 0x180179190
  2. SystemSpatialClustering    ctor 0x180191F50   Step 0x180194450
  3. SystemAreaModifier         ctor 0x180143140   Step 0x1801435F0
  4. SystemEntityVelocity       ctor 0x18017A6A0   Step 0x18017AEA0
  5. SystemLocalSteering        ctor 0x1801810F0   Step 0x1801898E0
  6. SystemCircumventObstacles  ctor 0x180168DE0   Step 0x180169500
  7. SystemAttackSurround       ctor 0x180151EC0   Step 0x18015B290
  8. SystemCirclingBehavior     ctor 0x180160FF0   Step 0x180168180
  9. SystemCollision            ctor 0x18016CF50   Step 0x180175890
 10. SystemPositionUpdate       ctor 0x18018C8C0   Step 0x18018E270
```

Source : constructeur `0x1800F9100` (appelé par `0x1800F8E80`), qui alloue et
enregistre les 10 systèmes dans cet ordre exact.

---

## Composants nommés (rappel)

| Hash | Composant | Taille |
|---|---|---:|
| `0x4FD5B184` | `PositionComponent` | `0x48` |
| `0xFC9BDF18` | `VelocityComponent` | `0x90` |
| `0x6F37CC7D` | `CollisionComponent` | `0x38` |
| `0xA6415C77` | `CollisionFilterComponent` | `0x08` |
| `0xB8122282` | `SystemCollision::CollidedComponent` | `0x10` |
| `0x0BC75F94` | `FootprintComponent` | `0x30` |
| `0x9FE7D027` | `SpatialClusterComponent` | — |
| `0xE4D83805` | `BypassSpatialHashComponent` | — |
| `0x52AA3BF7` | `ClusterComponent` (logique) | — |
| `0x7BDB80E5` | `PathStateComponent` | — |
| `0x6AB9A5A9` | `AreaModifierComponent` | — |
| `0x58715FF1` | état de mouvement (label limite) | `0x10` |
| `0x50BA40A0` | événement « position changée » | — |
| `0x2E6DBF31` | marqueur de mouvement | — |
| `0x350FC0AA` | ancre / rayon de cible (— limite, cf. note) | — |
| `0x55BD2E33` | pool d'obstacles (cache par tick) | — |

---

## Comment ajouter une fiche

1. Vérifier l'adresse : `procedure_pseudo_code` **et** disassemblage Capstone
   (`ba_dis_range.py`) — Ghidra fusionne parfois les petites fonctions.
2. Décompiler le `Step`, puis ses **sous-fonctions** (les `Step` sont des
   orchestrateurs de tâches / d'archétypes).
3. Identifier les composants lus/écrits par leurs hashes.
4. Décrire l'algorithme en étapes, puis le pseudo-code de réimplémentation.
5. Renseigner l'index ci-dessus et mettre à jour
   [`../../LEDGER/06_matrice_services.md`](../../LEDGER/06_matrice_services.md).

---

## Anti-répétition

- **Ghidra fusionne les petites fonctions** : `0x180194450` (Step de
  SpatialClustering) se décompile comme `FUN_1801943F0` (faux corps). Toujours
  confirmer par la vtable (`vtdump.py`) + Capstone.
- **Les `Step` ne calculent pas** : chercher les maths dans les sous-fonctions.
- **`fmath::Fixed` = Q32.32** : ne pas confondre avec des `float`.
- **Deux composants homonymes** : `SpatialClusterComponent` vs
  `ClusterComponent` ; `CollisionComponent` vs `CollisionFilterComponent`.
- Voir [`../../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../../LEDGER/02_erreurs_a_ne_pas_repeter.md).