# `SystemLocalSteering::Step` — direction locale, évitement et contournement

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Adresse** : `0x1801898E0` (`vtable[1]` ; constructeur `0x1801810F0`)
**Signature native** : `void Step(SystemLocalSteering* self, JobContext* ctx)`
**Niveau** : **prouvé** (orchestration, deux noyaux, primitives) + **limite**
(labels `0x3548B443`, `0x55BD2E33`, `0x350FC0AA`)
**Appelée par** : sous-monde de `SystemPathing`, une fois par pas.
**Appelle** : 8 catégories (`0x18017F940`, `0x18017B970`, `0x18017C450`,
`0x18017CD90`, `0x18017D6E0`, `0x18017E040`, `0x18017FD70`, `0x18017BD80`),
`0x180180440`, `0x180188D40`, et deux noyaux : `0x180181780` (6 catégories) et
`0x180182F50` (2 catégories).

---

## 1. Rôle

Calculer la **direction locale** d'une entité :

1. direction désirée vers le prochain waypoint / l'ancre de formation ;
2. **séparation** des voisins et **évitement** des obstacles proches ;
3. correction après collision (`CollidedComponent`) ;
4. écriture d'une **intention de mouvement** consommée par
   `SystemEntityVelocity`, puis `SystemPositionUpdate`.

C'est le système qui « pousse » réellement les unités qui se chevauchent. Il ne
faut **pas** le confondre avec `SystemCollision` (détection) ni avec
`SystemPositionUpdate` (intégration).

---

## 2. Cartographie

| Hash | Composant | Rôle |
|---|---|---|
| `0xA6415C77` | `CollisionFilterComponent` | filtre de voisinage |
| `0x43AA0C09` | vue « entités mobiles » | source principale |
| `0x4FD5B184` | `PositionComponent` | **lu** |
| `0xFC9BDF18` | `VelocityComponent` | **lu/écrit** |
| `0xB8122282` | `CollidedComponent` | **lu** (correction) |
| `0x0BC75F94` | `FootprintComponent` | rayon de séparation |
| `0x7BDB80E5` | `PathStateComponent` | waypoint courant |
| `0x4B5B21` | état d'ancrage | si présent et `+0x22 != 0` → ignorer |
| `0x350FC0AA` | ancre / cible de formation | **limite** |
| `0x55BD2E33` | pool d'obstacles | utilisé par le noyau 2 |
| `0x3548B443` | service d'évitement | **limite** |

---

## 3. Orchestration (prouvée)

```text
Step(self, ctx):
  filter = registry.pool(0xA6415C77)     # FUN_180145870
  mobile = registry.view(0x43AA0C09)     # FUN_18017B850
  view   = min(filter, mobile)           # optimisation : plus petite vue

  FUN_180180440(...)                     # préparation du job

  # 8 catégories (join de 5 pools + noyau)
  FUN_18017F940(...)   # catégorie 1 -> noyau 0x180181780
  FUN_18017B970(...)   # catégorie 2 -> noyau 0x180181780
  FUN_18017C450(...)   # catégorie 3 -> noyau 0x180181780
  FUN_18017CD90(...)   # catégorie 4 -> noyau 0x180181780
  FUN_18017D6E0(...)   # catégorie 5 -> noyau 0x180181780
  FUN_18017E040(...)   # catégorie 6 -> noyau 0x180181780
  FUN_18017FD70(...)   # catégorie 7 -> noyau 0x180182F50 (obstacles)
  FUN_18017BD80(...)   # catégorie 8 -> noyau 0x180182F50 (obstacles)

  FUN_180188D40(self)                    # finalisation / publication
```

Chaque catégorie est le **même join** sur cinq pools, avec un ordre de pools
différent selon l'archétype. Le noyau reçoit toujours : entité, position
courante, intention, paramètres de steering, état.

---

## 4. Noyau 1 — `FUN_180181780` : steering vers cible (`6` catégories)

Signature :

```text
void steering(self, entity, target, intent, flags, ..., params, entity_state)
```

Algorithme prouvé :

```text
steering(self, entity, target, intent, flags, params, state):
  # 0) entité ancrée/désactivée -> aucune steering
  if has(0x4B5B21, entity) and state[0x22] != 0:
      return

  # 1) cible = waypoint / ancre
  desired = *target

  # 2) si un mode bit 1/2 est actif, lire les paramètres de steering
  if flags & 6: params = get_steering_params(...)

  # 3) delta = desired - position  (Fixed)
  d = sub(desired, position)

  # 4) si la cible est quasi confondue avec la position -> rien
  if near(d.x, 0) and near(d.y, 0): return

  # 5) si l'entité ne suit pas de chemin :
  #    résoudre l'ancre (0x350FC0AA ou FUN_18017B380)
  #    puis requête de position (FUN_1800A0AF0)
  if not following_path(state):
      anchor = resolve_anchor(entity)          # 0x350FC0AA
      desired = query_position(anchor)         # FUN_1800A0AF0

  # 6) normaliser la direction, puis appliquer la vitesse
  len  = sqrt(d.x² + d.y² + d.z²)
  dir  = d * recip(len)                        # FUN_1800150F0
  # clamp si trop proche
  if len < speed * dt:
      dir = dir * (len / (speed * dt))

  # 7) correction d'obstacle / de pente
  corrected = FUN_1800A3620(dir, ...)

  # 8) re-normaliser le résultat et écrire 3 Fixed
  out = normalize(corrected)

  # 9) allouer une commande "LocalSteeringAnchored" (0x68 octets)
  cmd = alloc(0x68)                            # FUN_180288A90
  cmd.kind = LocalSteeringAnchored
  cmd.entity = entity
  cmd.direction = out
  emit(cmd)
```

Constantes et appels clés :

| Appel | Rôle |
|---|---|
| `FUN_18029CD90` / `FUN_18029FC50` | contexte monde / temps (numéro de pas) |
| `FUN_1802A0D30` | paramètres de steering de l'entité |
| `FUN_18017B380` | résolution d'ancre |
| `FUN_1800A0AF0` | requête de position sur la carte |
| `FUN_1800A3620` | correction obstacle / grille |
| `FUN_180288A90(0x68)` | allocation de la commande de steering |
| `LocalSteeringAnchored` | type RTTI de la commande produite |

---

## 5. Noyau 2 — `FUN_180182F50` : contournement d'obstacles (`2` catégories)

Ce noyau est utilisé quand l'entité possède le pool d'obstacles `0x55BD2E33`.
Il :

1. vérifie l'état via `FUN_180159EC0(param+7)` ;
2. si inactif : marque `state[0x69] = 1` et retire l'entité du pool
   `0x6A658B3C` ;
3. sinon :
   - calcule la direction vers la cible,
   - interroge la grille d'obstacles (`FUN_180185D60`, masque de cellules),
   - résout les cellules bloquées (`FUN_18017B710(0x55BD2E33)`),
   - choisit un détour (`FUN_180187EE0`),
   - écrit la direction corrigée dans le composant d'obstacle (`+0x48`).

C'est la version « **circumnavigation** » du steering : elle ne pousse pas
directement, elle choisit un cap qui longe l'obstacle.

---

## 6. Réimplémentation propre

```cpp
struct Vec2f { float x, y; };

void SystemLocalSteering::Step(Registry& reg, float dt) {
    for (Entity e : reg.view<PositionComponent, VelocityComponent>()) {
        if (reg.has<AnchoredState>(e) && reg.get<AnchoredState>(e).frozen)
            continue;

        auto& p = reg.get<PositionComponent>(e);
        Vec2f desired = desiredDirection(reg, e);   // PathState / ancre

        // séparation des voisins
        Vec2f push{};
        for (Entity o : broadphase.neighbors(p.current, radius(reg, e))) {
            if (!filter_pass(reg, e, o)) continue;
            Vec2f d = p.current.xy() - position(reg, o).xy();
            float dist = length(d);
            float r = radius(reg, e) + radius(reg, o);
            if (dist > 0 && dist < r)
                push += d / dist * (r - dist);
        }

        // correction de collision
        push += correctionFromCollided(reg, e);

        Vec2f dir = normalize(desired + push);
        dir = avoidObstacles(reg, e, p.current.xy(), dir);

        setIntent(reg, e, dir);   // consommé par SystemEntityVelocity
    }
}
```

**Points d'entrée** : `desiredDirection`, `filter_pass`, `avoidObstacles`.
Conserver `AnchoredState.frozen` comme court-circuit.

---

## 7. Pièges

1. **Détection ≠ résolution** : `SystemCollision` marque
   `CollidedComponent` ; ce système le consomme.
2. **Le rayon de séparation est `FootprintComponent` (`0x0BC75F94`)**, pas
   `UnitRadius`.
3. **Le filtre de voisinage est `CollisionFilterComponent` (`0xA6415C77`)** :
   l'ignorer fait pousser des unités qui ne devraient pas interagir.
4. **Deux noyaux, deux comportements** : le noyau 1 pousse vers une cible ; le
   noyau 2 contourne un obstacle. Ne pas appliquer le noyau 1 aux entités du
   pool `0x55BD2E33`.
5. **`state[0x22] != 0` = figé** : ne pas déplacer.

---

## 8. Preuves

| Affirmation | Preuve |
|---|---|
| 8 catégories, 2 noyaux | appels dans `0x1801898E0` + `FUN_180181780` / `FUN_180182F50` |
| Court-circuit ancre `0x4B5B21` + `+0x22` | `if (*(char*)(param_8+0x22) != 0) return;` |
| Normalisation `rsqrt(len²)` | `FUN_1800155E0` ×3 → `FUN_180014FF0` |
| Commande `LocalSteeringAnchored` 0x68 o | RTTI + `FUN_180288A90(0x68)` |
| Grille d'obstacles `0x55BD2E33` | `FUN_18017B710` + `FUN_180185D60` |

```powershell
python Documentation/IA_Navigation_Collisions/outils/ba_dis_range.py `
  "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\Simulation.dll" `
  180181780 0x900
```