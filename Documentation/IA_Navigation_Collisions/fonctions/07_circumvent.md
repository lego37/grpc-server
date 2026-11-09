# `SystemCircumventObstacles::Step` — contourner les obstacles statiques

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Adresse** : `0x180169500` (`vtable[1]`)
**Signature native** : `void Step(SystemCircumventObstacles* self)`
**Niveau** : **prouvé** (orchestration, pools, noyau) + **limite** (labels
`0x55BD2E33`, `0xADB52B9D`)
**Appelée par** : sous-monde de `SystemPathing`, après le steering local.
**Appelle** : noyau `0x180168BC0` → `0x180168E30` ; `0x1800378F0` (libération).

---

## 1. Rôle

Quand une unité suit un chemin mais qu'un **obstacle statique** (bâtiment,
rocher, bord de carte) intersecte la ligne directe, ce système calcule un
**détour** : il choisit un cap qui longe l'obstacle au lieu de pousser dedans.

Il travaille sur les entités présentes dans le pool d'obstacles `0x55BD2E33`
ou dans `0xADB52B9D`, puis **vide le pool d'obstacles** pour le tick suivant.

---

## 2. Cartographie

| Hash | Rôle |
|---|---|
| `0x55BD2E33` | pool « obstacles rencontrés ce tick » (consommé puis libéré) |
| `0xADB52B9D` | composant de position/clé (vue auxiliaire) |
| `0x4FD5B184` | `PositionComponent` (lu via le noyau) |
| `0x7BDB80E5` | `PathStateComponent` (cap désiré) |
| `0x4B5B21` | état d'ancrage (court-circuit) |

---

## 3. Orchestration (prouvée)

```text
Step(self):
  state = self[0x10]
  a = registry.pool(0x55BD2E33)          # obstacles
  b = registry.pool(0xADB52B9D)          # vue auxiliaire
  view = min(a, b)                       # plus petite vue

  FUN_180168BC0(view, self, 0)           # noyau de contournement

  # le pool d'obstacles est un cache par tick : on le vide
  FUN_1800378F0(registry.pool(0x55BD2E33))
```

Le noyau `0x180168BC0` sélectionne les entités et appelle
`0x180168E30` pour chacune.

---

## 4. Noyau `FUN_180168E30`

Signature :

```text
void circumvent(self, entity, params, out)
```

Algorithme prouvé :

```text
circumvent(self, entity, params, out):
  # 1) contexte monde / temps
  ctx = world_query(entity)                  # FUN_18029CD90
  time = ctx.time                            # FUN_18029FC50

  # 2) rayon de sécurité = 2 × params.radius
  radius2 = params.radius * 2

  # 3) produit scalaire / projection de la direction sur le plan de l'obstacle
  #    (vecteurs en +0x18, +0x20, +0x28, +0x30)
  ax = params.v20 - params.v30
  ay = params.v18 - params.v28
  dot = square(ax) + square(ay)              # FUN_1800145C0 / FUN_180014610
  limit = sqrt(dot)                          # FUN_1800155C0

  # 4) si la distance dépasse le rayon, garder la direction
  if params.distance < radius2 + limit:
      dir = params.forward
  else:
      dir = normalize(params.forward)        # FUN_1800155C0 + FUN_180014FF0

  # 5) choisir le côté du détour (gauche/droite) selon le signe
  if params.side_index != -1:
      dir = choose_side(dir, params)         # FUN_180014640

  # 6) correction finale
  out = adjust(dir, ...)                     # FUN_180169140
  # puis requêtes carte : FUN_1800A2E10, FUN_1801689F0
```

Les primitives `mul`, `add`, `sub`, `square`, `sqrt`, `rsqrt`, `recip` sont
celles de [`00_math_fixed.md`](00_math_fixed.md).

---

## 5. Réimplémentation propre

```cpp
Vec2f SystemCircumventObstacles::computeDetour(
        const Vec2f& pos, const Vec2f& desired,
        const Obstacle& ob, float radius)
{
    // vecteur du centre de l'obstacle vers la position
    Vec2f toUnit = pos - ob.center;
    float dist = length(toUnit);

    // déjà assez loin : garder le cap
    if (dist > ob.radius + radius + kMargin)
        return desired;

    // choisir la tangente la plus proche du cap désiré
    Vec2f tangent = perpendicular(normalize(toUnit));
    if (dot(tangent, desired) < 0) tangent = -tangent;

    // avancer le long de la tangente, en s'écartant légèrement
    Vec2f away = normalize(toUnit) * (ob.radius + radius + kMargin - dist);
    return normalize(desired + tangent + away);
}
```

**Point d'entrée** : remplacer `Obstacle` par votre représentation (cercle,
capsule, AABB) ; le reste de la logique (tangente + marge) reste identique.

---

## 6. Pièges

1. **Le pool `0x55BD2E33` est un cache par tick** : il est vidé à la fin. Ne
   pas le lire au tick suivant pour retrouver les obstacles.
2. **Ce système ne détecte pas les obstacles** : il consomme ceux déjà
   collectés par le steering (`06`). Sans le noyau 2 de `06`, le pool est vide.
3. **Ne pas confondre avec `SystemLocalSteering`** : `06` choisit la direction
   générale ; `07` corrige le cap autour d'un obstacle précis.
4. **Le détour doit rester dans la carte** : après le calcul, vérifier la
   validité de la cellule (`FUN_1800A2E10`).

---

## 7. Preuves

| Affirmation | Preuve |
|---|---|
| Sélection `min(0x55BD2E33, 0xADB52B9D)` | boucle de comparaison dans `0x180169500` |
| Noyau `0x180168BC0` → `0x180168E30` | appels |
| Libération du pool en fin de tick | `FUN_1800378F0` |
| Géométrie tangente (rayon ×2, dot, sqrt) | `0x180168E30` |

```powershell
python Documentation/IA_Navigation_Collisions/outils/ba_dis_range.py `
  "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\Simulation.dll" `
  180168E30 0x300
```