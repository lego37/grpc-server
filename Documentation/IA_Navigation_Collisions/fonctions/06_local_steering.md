# `SystemLocalSteering::Step` — évitement/poussée locale

**Adresse** : `0x1801898E0` (`vtable[1]` ; ctor `0x1801810F0`)
**Signature** : `void Step(SystemLocalSteering* self, JobContext* ctx)`
**Niveau** : prouvé (orchestration, pools) + inféré (rôle exact des catégories)
**Appelée par** : sous-monde de `SystemPathing`, une fois par pas.
**Appelle** : `0x180180440`, `0x1801809E0`, `0x18017F940`, `0x18017B970`,
`0x18017C450`, `0x18017CD90`, `0x18017D6E0`, `0x18017E040`, `0x18017FD70`,
`0x18017BD80`, `0x180188D40`.

---

## 1. Rôle

Calculer le **mouvement local** d'une entité : direction désirée (chemin),
répulsion des voisins/obstacles, et correction après collision. Le résultat est
une **intention de mouvement** consommée par `SystemEntityVelocity` puis
`SystemPositionUpdate`.

C'est le système qui « pousse » les unités qui se chevauchent (avec
`SystemPositionUpdate`), pas `SystemCollision` (qui ne fait que détecter et
marquer, cf. [`../05_collisions.md`](../05_collisions.md) §8.3).

## 2. Entrées / sorties

| Élément | Sens |
|---|---|
| `0xA6415C77` | `CollisionFilterComponent` (filtrage des voisins) |
| `0x43AA0C09` | vue « entités mobiles » |
| `0x4FD5B184` | `PositionComponent` (lu) |
| `0xFC9BDF18` | `VelocityComponent` (lu/écrit) |
| `0xB8122282` | `SystemCollision::CollidedComponent` (correction) |
| `0x0BC75F94` | `FootprintComponent` (rayon de séparation) |
| `0x7BDB80E5` | `PathStateComponent` (direction désirée) |
| Sortie | intention de mouvement / vitesse locale |

## 3. Algorithme

```text
Step(self, ctx):
  # 1) choisir la vue la plus petite (optimisation)
  filter = FUN_180145870(reg, 0xA6415C77)
  mobile = FUN_18017B850(reg, 0x43AA0C09)
  view   = min(filter, mobile)          # sélection par taille

  # 2) préparer le job
  FUN_180180440(...)

  # 3) dispatcher par catégorie (8 sous-fonctions)
  FUN_18017F940(...)   # catégorie 1
  FUN_18017B970(...)   # catégorie 2
  FUN_18017C450(...)   # catégorie 3
  FUN_18017CD90(...)   # catégorie 4
  FUN_18017D6E0(...)   # catégorie 5
  FUN_18017E040(...)   # catégorie 6
  FUN_18017FD70(...)   # catégorie 7
  FUN_18017BD80(...)   # catégorie 8

  # 4) finalisation
  FUN_180188D40(self)
```

## 4. Effets de bord

- Écrit la vitesse/intention locale (lue par `SystemEntityVelocity`).
- Consomme `CollidedComponent` pour corriger les chevauchements.
- Utilise `FootprintComponent` comme rayon de séparation.

## 5. Réimplémentation (contrat)

```cpp
void SystemLocalSteering::Step(Registry& reg, float dt) {
    for (Entity e : view(reg, 0x43AA0C09)) {
        if (!reg.has<PositionComponent>(e)) continue;
        auto& p = reg.get<PositionComponent>(e);
        Vec2 desired = direction_from_path(reg, e);      // PathStateComponent
        Vec2 push{0,0};

        // répulsion des voisins (broadphase / collided)
        for (Entity o : neighbors(reg, p)) {
            if (!filter_pass(reg, e, o)) continue;
            float r = radius(reg, e) + radius(reg, o);
            float d = distance(p, position(reg, o));
            if (d > 0 && d < r)
                push += (p - position(reg, o)) / d * (r - d);
        }

        // correction des contacts déjà résolus
        push += correction_from<CollidedComponent>(reg, e);

        velocity(reg, e) = normalize(desired + push) * speed(reg, e);
    }
}
```

> Les 8 sous-fonctions correspondent à 8 catégories d'entités (taille, type,
> ancrage, etc.) ; les décoder est la prochaine étape. Le contrat ci-dessus
> permet déjà une réimplémentation fonctionnelle.

## 6. Pièges

- Ne pas confondre **détection** (`SystemCollision`, `CollidedComponent`) et
  **résolution** (ce système + `SystemPositionUpdate`).
- Le rayon de séparation est le **footprint** (`0x0BC75F94`), pas `UnitRadius`.
- Le filtre de voisinage est `CollisionFilterComponent` (`0xA6415C77`) ; ignorer
  le filtre fait pousser des unités qui ne devraient pas interagir.

## 7. Preuves

- `FUN_1801898E0` : pools `0xA6415C77`/`0x43AA0C09`, sélection du plus petit,
  appels des 8 sous-fonctions, `FUN_180188D40`.
- Voir [`../05_collisions.md`](../05_collisions.md) §8.3 pour la répartition
  détection/résolution.