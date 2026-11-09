# `SystemPathValidation::Step` — valider et nettoyer les requêtes de chemin

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Adresse** : `0x1800F1C20` (`vtable[1]`)
**Signature native** : `void Step(SystemPathValidation* self)`
**Niveau** : **prouvé** (orchestration, pools, noyau) + **limite** (labels des
deux types RTTI comparés)
**Appelée par** : planificateur, **avant** `SystemPathfind`.
**Appelle** : `0x1800F0FA0` (table de dispatch), 5 catégories
(`0x1800F0BA0`, `0x1800EFE10`, `0x1800F0180`, `0x1800F04E0`, `0x1800F0840`),
noyau commun `0x1800F1290`.

---

## 1. Rôle

Avant de lancer A*, filtrer les **requêtes de chemin invalides** :

- entité morte / désactivée ;
- cible hors carte ou dans une cellule non franchissable ;
- chemin déjà valide (ne pas relancer A*) ;
- requête sans `PathStateComponent` ou sans position.

Le système **rejette** ou **normalise** la requête ; il n'écrit pas de
waypoints (c'est `SystemPathfind`).

---

## 2. Cartographie

| Hash | Composant | Rôle |
|---|---|---|
| `0x4FD5B184` | `PositionComponent` | position de départ |
| `0x7BDB80E5` | `PathStateComponent` | requête / état du chemin |
| `0xFB2A2048` | intention de mouvement | cible |
| `0x2E6DBF31` | marqueur de mouvement | filtre |
| `0xADB52B9D` | position auxiliaire | filtre |
| `0x93E140FA` | vue « pathfinding » | source |
| `0x18043EAA8`, `0x18043EA70` | deux `std::type_info` | types de requête acceptés/rejetés |

---

## 3. Orchestration (prouvée)

```text
Step(self):
  table = FUN_1800F0FA0(self.registry, tmp, 0)   # 7 entrées
  sentinel = table[6]

  # la plus petite vue détermine l'archétype
  if table[5] == sentinel: FUN_1800F0BA0(table, self, 0)
  if table[3] == sentinel: FUN_1800EFE10(table, self, 0)
  if table[2] == sentinel: FUN_1800F0180(table, self, 0)
  if table[1] == sentinel: FUN_1800F04E0(table, self, 0)
  if table[0] == sentinel: FUN_1800F0840(table, self, 0)
```

Chaque catégorie joint les pools de son archétype et appelle le noyau
`0x1800F1290`.

---

## 4. Noyau `FUN_1800F1290` — validation

```text
validate(self, entity, start, request, out, state, flags):
  # 1) entité morte / désactivée
  if state[0x22] != 0 and is_disabled(registry, entity):
      return

  # 2) la position de départ doit être dans le monde
  if not world_contains(world, start):
      return

  # 3) récupérer le composant de requête
  comp = get_component(registry, entity)
  if comp == null or comp.processor == null:
      return

  # 4) identifier le type de requête par RTTI
  ti = type_info(comp)
  if ti == 0x18043EAA8: return          # type A : ignoré
  if ti == 0x18043EA70:                 # type B : à valider
      if not is_valid(registry, entity):
          return

  # 5) normaliser / rejeter la cible
  #    (FUN_1800A0AD0 / FUN_1800A0B90 : accès aux cellules)
  target = clamp_to_map(request.target)
  if not walkable(target):
      request.valid = false
      return

  # 6) si le chemin est déjà valide, ne pas le recalculer
  if path_is_up_to_date(entity):
      return

  # 7) marquer la requête pour SystemPathfind
  request.queued = true
  out = target
```

Les fonctions `FUN_1800A0AD0`, `FUN_1800A0B90`, `FUN_1800A0AC0` accèdent aux
cellules de la carte ; `FUN_180294AB0` teste l'appartenance au monde.

---

## 5. Réimplémentation propre

```cpp
void SystemPathValidation::Step(Registry& reg) {
    for (Entity e : reg.view<PositionComponent, PathStateComponent>()) {
        auto& ps = reg.get<PathStateComponent>(e);
        if (ps.disabled) continue;

        Vec2f start = reg.get<PositionComponent>(e).current.xy();
        if (!world.contains(start)) { ps.valid = false; continue; }

        Vec2f target = ps.requestedTarget;
        if (!world.walkable(target)) {
            ps.valid = false;
            continue;                 // rejet : pas de A*
        }

        if (ps.upToDate) continue;    // déjà résolu
        ps.queued = true;             // SystemPathfind le prendra
    }
}
```

**Points d'entrée** : `world.contains`, `world.walkable`, `ps.upToDate`.
Supprimer ce système ferait calculer A* sur des cibles invalides (coût inutile,
voire blocage).

---

## 6. Pièges

1. **Ne pas écrire de waypoints ici** : c'est `SystemPathfind`.
2. **Deux types RTTI** (`0x18043EAA8`, `0x18043EA70`) : l'un est ignoré, l'autre
   validé. Les confondre fait passer des requêtes invalides.
3. **L'ordre `PathValidation → Pathfind → Pathing` est significatif** : sauter
   la validation fait planter le solveur sur des cibles hors carte.
4. **`0x93E140FA` est la vue « pathfinding »** ; elle contient aussi les
   entités de collision (`01`). Ne pas la vider.

---

## 7. Preuves

| Affirmation | Preuve |
|---|---|
| Table de dispatch 7 entrées | `FUN_1800F0FA0` |
| 5 catégories + noyau unique | appels de `0x1800F1C20` |
| Types RTTI comparés | `__std_type_info_compare(lVar4+8, 0x18043EAA8/0x18043EA70)` |
| Pools `0x4FD5B184`, `0x7BDB80E5`, `0xFB2A2048` | `0x1800F0FA0` |

```powershell
python Documentation/IA_Navigation_Collisions/outils/ba_dis_range.py `
  "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\Simulation.dll" `
  1800F1290 0x400
```