# `SystemCirclingBehavior::Step` — orbiter autour d'une cible

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Adresse** : `0x180168180` (`vtable[1]`)
**Signature native** : `void Step(SystemCirclingBehavior* self, JobContext* ctx)`
**Niveau** : **prouvé** (orchestration, reset, trois passes) + **limite**
(labels `0x41D88184`, `0xFB2A2048`)
**Appelée par** : sous-monde de `SystemPathing`, après le surround.
**Appelle** : `0x180160940` → `0x180161E60` ; 4 catégories puis 8 catégories.

---

## 1. Rôle

Faire **tourner** une unité autour d'une cible (avions, unités de harcèlement) :
maintenir une distance radiale et une vitesse tangentielle, avec inversion de
sens si nécessaire.

Le système gère aussi un **reset** des entités sorties du comportement
(drapeau `+0x69`).

---

## 2. Cartographie

| Hash | Rôle |
|---|---|
| `0x41D88184` | composant d'état de circling (stride `0x70`) |
| `0x4FD5B184` | `PositionComponent` |
| `0xFB2A2048` | intention de mouvement |
| `0x2E6DBF31` | marqueur de mouvement |
| `0x180161E60` | noyau de calcul orbital |

Layout partiel de `0x41D88184` (stride `0x70`) :

```text
+0x00  int32  mode            (3 = ? , 1 = actif)
+0x04  int32  mode_precedent
+0x08  int32  target_index    (-1 = aucun)
+0x30  ref    ressource       (refcount)
+0x68  u8     actif
+0x69  u8     a_quitter
```

---

## 3. Orchestration (prouvée)

```text
Step(self, ctx):
  # 1) reset des entités sorties du circling
  for e in view(0x41D88184):
      s = component(e)
      if s[0x69] != 0:
          s[0x04] = s[0x00]        # mémorise l'ancien mode
          s[0x00] = 3              # mode "inactif"
          s[0x08] = -1             # cible effacée
          release(s[0x30])         # décrémente le refcount
          s[0x30] = 0
          s[0x68] = 0
          s[0x69] = 0

  # 2) passe A : entités avec Position + circling
  viewA = min(Position, 0x41D88184)
  FUN_180160940(viewA, ctx)        # -> FUN_180161E60 par entité

  # 3) passe B : Position + 0xFB2A2048 + 0x2E6DBF31 + circling
  viewB = min(Position, 0xFB2A2048, 0x2E6DBF31, 0x41D88184)
  FUN_180160210(viewB, ctx)
  FUN_18015D9E0(viewB, ctx)
  FUN_18015E110(viewB, ctx)
  FUN_18015E840(viewB, ctx)

  # 4) passe C : table de 10 entrées (FUN_180160B60)
  viewC = min(table)
  FUN_180160490(viewC, ctx)
  FUN_18015DC60(viewC, ctx)
  FUN_18015E390(viewC, ctx)
  FUN_18015EAB0(viewC, ctx)
  FUN_18015EF60(viewC, ctx)
  FUN_18015F410(viewC, ctx)
  FUN_18015F8C0(viewC, ctx)
  FUN_18015FD70(viewC, ctx)
```

---

## 4. Noyau `FUN_180161E60` (orbite)

```text
orbit(e, pos, state):
  # 1) centre de l'orbite = cible (state.target)
  center = target_position(state)

  # 2) vecteur radial
  radial = pos - center
  r      = length(radial)

  # 3) angle courant
  theta = atan2(radial.y, radial.x)

  # 4) avance angulaire
  omega = state.angular_speed * dt
  if state.direction < 0: omega = -omega
  theta += omega

  # 5) rayon désiré (corrigé si trop loin / trop près)
  desired_r = state.radius
  if r > desired_r: radial *= desired_r / r

  # 6) nouvelle position cible
  slot = center + (cos(theta), sin(theta)) * desired_r
  state.theta = theta
  state.slot  = slot
```

Les primitives `sub`, `mul`, `sqrt`/`rsqrt`, `recip` sont celles de
[`00_math_fixed.md`](00_math_fixed.md). Les trigonométries passent par les
tables du binaire (pas de `sinf`/`cosf` flottants).

---

## 5. Réimplémentation propre

```cpp
void SystemCirclingBehavior::Step(Registry& reg, float dt) {
    // 1) reset
    for (Entity e : reg.view<CirclingState>()) {
        auto& s = reg.get<CirclingState>(e);
        if (s.leave) {
            s.mode = Mode::Inactive;
            s.target = kInvalid;
            s.active = false;
            s.leave = false;
        }
    }

    // 2) orbite
    for (Entity e : reg.view<PositionComponent, CirclingState>()) {
        auto& p = reg.get<PositionComponent>(e);
        auto& s = reg.get<CirclingState>(e);
        if (s.mode == Mode::Inactive) continue;

        Vec2f radial = p.current.xy() - s.center;
        float r = length(radial);
        float theta = atan2f(radial.y, radial.x)
                    + s.angularSpeed * dt * s.direction;

        Vec2f slot = s.center
                   + Vec2f{cosf(theta), sinf(theta)} * s.radius;

        s.theta = theta;
        reg.get<MoveIntent>(e).target = slot;
    }
}
```

**Points d'entrée** : `Mode`, `angularSpeed`, `radius`, `direction`.
Conserver le reset (`leave`) pour éviter qu'une unité reste bloquée en orbite.

---

## 6. Pièges

1. **Le mode 3 signifie « inactif »** : ne pas confondre avec un mode actif.
2. **`+0x08 = -1` = pas de cible** : le noyau doit court-circuiter.
3. **Le reset libère une ressource (`+0x30`, refcount)** : oublier le `release`
   fuit.
4. **Ne pas utiliser `atan2f` flottant pour un portage fidèle** : le natif
   utilise des tables ; pour un portage fonctionnel, `atan2f` convient.
5. **Trois passes** : la passe A initialise l'orbite, les passes B/C écrivent
   l'intention et le marqueur. Les fusionner change l'ordre des écritures.

---

## 7. Preuves

| Affirmation | Preuve |
|---|---|
| Reset `+0x69` → mode 3, cible -1, release | boucle initiale de `0x180168180` |
| Passe A `0x180160940` → `0x180161E60` | appels |
| Passes B/C et 8 catégories | appels de `0x180168180` |
| Stride `0x70` du composant d'orbite | `* 0x70` dans `0x180160940` |

```powershell
python Documentation/IA_Navigation_Collisions/outils/ba_dis_range.py `
  "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\Simulation.dll" `
  180168180 0x400
```