# `SystemPositionUpdate::Step` — écrire la position et l'orientation finales du tick

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Adresse** : `0x18018E270` (`vtable[1]` ; constructeur `0x18018C8C0`)
**Signature native** : `void Step(SystemPositionUpdate* self, JobContext* ctx)`
**Niveau** : **prouvé** (orchestration, pools, formules, primitives) + **limite**
(labels des composants `0x58715FF1`, `0x50BA40A0`, `0x2E6DBF31`)
**Appelée par** : le planificateur de systèmes (`0x18008EA30`), une fois par pas
de simulation (`dt = 0.025 s`).
**Appelle** : `0x18018BC00`, `0x18018BDD0`, `0x18018A2F0`, `0x18018AA90`,
`0x18018B040`, `0x18018B390`, `0x18018B6D0`, `0x18018E010`, plus les nœuds de
tâches `0x180291B10` / `0x180291C00`.

---

## 1. Rôle

**Dernière étape du mouvement** : intégrer le résultat des systèmes précédents
(intentions de déplacement, steering, collisions) dans le
`PositionComponent` et la `VelocityComponent`, puis publier l'état final.

Deux points essentiels pour écrire du code :

1. Le `Step` **ne calcule rien** : il est un **ordonnanceur d'archétypes**. Il
   sélectionne la plus petite vue de composants, puis appelle un travailleur
   commun par catégorie d'entités.
2. Toutes les mathématiques passent par `fmath::Fixed` (Q32.32) et les
   primitives documentées dans [`00_math_fixed.md`](00_math_fixed.md). Il n'y a
   **aucun `float`** dans le chemin de position.

---

## 2. Cartographie des composants

| Hash | Composant | Taille | Rôle dans ce système |
|---|---|---:|---|
| `0x4FD5B184` | `PositionComponent` | `0x48` | **écrit** : position (3 × Fixed) + historique |
| `0xFC9BDF18` | `VelocityComponent` | `0x90` | **lu/écrit** : 6 triplets Fixed (vitesse, cap, historique) |
| `0x6F37CC7D` | `CollisionComponent` | `0x38` | reçoit une normale/impulsion (24 octets) |
| `0x58715FF1` | composant d'état de mouvement | `0x10` | écrit ; **label limite** |
| `0x50BA40A0` | événement « position changée » | — | publié si la position a changé |
| `0x2E6DBF31` | marqueur de mouvement | — | écrit dans la branche « inchangé » |
| `0xADB52B9D` | composant de position auxiliaire | — | utilisé par les vues |
| `0x43AA0C09` | vue « entités mobiles » | — | source des catégories |
| `0xCE07BCE`, `0xC4B5443F`, `0x41D88184` | vues de travail | — | sélection des entités |

**Layout de `VelocityComponent` (`0x90`)** — six triplets `Fixed` :

```text
+0x00  Vec3  v0   (vitesse courante, x/y/z)
+0x18  Vec3  v1
+0x30  Vec3  v2
+0x48  Vec3  v3
+0x60  Vec3  v4
+0x78  Vec3  v5   (historique / cap précédent)
```

**Layout de `PositionComponent` (`0x48`)** — au moins deux triplets `Fixed` :

```text
+0x00  Vec3  position courante
+0x18  Vec3  position précédente / offset
+0x30  autres champs (non lus par le worker)
```

---

## 3. Flux d'exécution exact

```text
Step(self, ctx):
  # 1) quatre vues de travail
  A = registry.view(0xCE07BCE)      # FUN_180056A40
  B = registry.view(0x43AA0C09)     # FUN_18017B850
  C = registry.view(0xC4B5443F)     # FUN_180145260
  D = registry.view(0x41D88184)     # FUN_18004CF10

  # 2) passe principale (nettoyage / filtre)
  FUN_18018BC00(self, ...)

  # 3) six catégories : chacune traite les entités d'un archétype
  FUN_18018BDD0(...)   # catégorie 1
  FUN_18018A2F0(...)   # catégorie 2
  FUN_18018AA90(...)   # catégorie 3
  FUN_18018B040(...)   # catégorie 4
  FUN_18018B390(...)   # catégorie 5
  FUN_18018B6D0(...)   # catégorie 6

  # 4) deux graphes de tâches, puis attente
  self[4] = 0 ; self[0xD] = 0
  FUN_180291B10(self[3], self + 5)
  FUN_180291B10(self[3], self + 0xE)
  while (!self[4] || !self[0xD]) FUN_180291C00(self[3])

  # 5) publication finale
  FUN_1800D0C20(self[1], 0x50BA40A0)
  FUN_18018E010(self)
```

### 3.1 Ce que fait chaque catégorie

Les six fonctions `0x18018BDD0`, `0x18018A2F0`, `0x18018AA90`, `0x18018B040`,
`0x18018B390`, `0x18018B6D0` ont **le même corps**, à l'ordre des cinq vues
près. Chacune :

1. prend une **liste d'entités** (vecteur de handles `uint32`) et sa table de
   chunks (`+0x48`) ;
2. ignore les handles sentinelles (`(h >> 20) == 0xFFF`) ;
3. vérifie que l'entité possède **les cinq composants** de l'archétype ;
4. récupère les pointeurs de composants ;
5. appelle le **travailleur commun** `FUN_18018D100`.

Le travailleur reçoit toujours les cinq rôles suivants, quel que soit
l'archétype :

```text
FUN_18018D100(ctx, entity,
               P_state,      # stride 0x04  : état de mouvement (int)
               P_intent,     # stride 0x258 : intention/steering (gros composant)
               P_position,   # stride 0x48  : PositionComponent
               P_velocity,   # stride 0x90  : VelocityComponent
               P_collision)  # stride 0x38  : CollisionComponent
```

> L'ordre des arguments est prouvé par les multiplications de stride dans
> `0x18018BDD0` (`0x38`, `600` = `0x258`, `0x48`, `0x90`, `4`).

---

## 4. Algorithme du travailleur `FUN_18018D100`

```text
worker(ctx, entity, state, intent, position, velocity, collision):
  # 0) entité figée / morte : ne rien faire
  if *state == 6:
      return

  # 1) seuil extrait du composant d'intention
  threshold = extract(intent, 0)          # FUN_180048BC0

  # 2) facteur d'échelle = 1 / ctx.scale   (Fixed)
  k = recip(ctx.scale)                    # FUN_1800150F0

  # 3) accumuler l'impulsion de collision dans la vitesse
  collision.x = mul(collision.x, k)       # FUN_1800145C0
  collision.y = mul(collision.y, k)
  collision.z = mul(collision.z, k)
  velocity.v0.x += collision.x            # FUN_180014890
  velocity.v0.y += collision.y
  velocity.v0.z += collision.z

  # 4) longueur du vecteur vitesse ; si > seuil, renormaliser
  len2 = square(v0.x) + square(v0.y) + square(v0.z)
  len  = sqrt(len2)                       # FUN_1800155C0
  if len > threshold:
      v0 = normalize(v0)                  # rsqrt + mul

  # 5) décaler l'historique (6 triplets)
  v5 = v4 ; v4 = v3 ; v3 = v2
  v2 = v1 ; v1 = v0
  v0 = ancienne valeur (rotation des triplets)

  # 6) recalculer le cap / les deux triplets de sortie
  heading = normalize(v0)
  velocity.v3 = heading_secondaire
  velocity.v4 = heading_principal

  # 7) vider la normale de collision (24 octets)
  collision.xyz = {0, 0, 0}

  # 8) composant d'état 0x58715FF1 (stride 0x10)
  m = get_or_emplace(0x58715FF1, entity)  # FUN_18018C380 + callbacks
  m.value = ...

  # 9) comparer la position à la valeur mémorisée
  if not equal(position.v0, m.position):  # FUN_1800145A0
      ev = get_or_emplace(0x50BA40A0, entity)   # FUN_18003EB90 + callbacks
      position.v3 = position.v0
      ev.dirty = 0
  else:
      if entity has 0x2E6DBF31:
          m.position = position.v0
```

### 4.1 Effets observables

| Effet | Preuve |
|---|---|
| `VelocityComponent` réécrit (6 triplets) | écritures `param_6[i]` |
| `PositionComponent` : triplets décalés + événement | `param_5[6..8] = param_5[0..2]` |
| `CollisionComponent` : 24 premiers octets remis à zéro | `param_3[...] = DAT_1804605F0/5F8/600` |
| Événement `0x50BA40A0` émis si position changée | `FUN_18003EB90` + callbacks |
| Marqueur `0x2E6DBF31` écrit sinon | branche `else` |
| Aucune action si `state == 6` | `if (*param_7 == 6) return;` |

---

## 5. Réimplémentation propre (C++)

```cpp
struct Vec3f { float x, y, z; };

struct PositionComponent { Vec3f current; Vec3f previous; /* +0x30 */ };
struct VelocityComponent {
    Vec3f v[6];                 // 6 triplets de 24 octets = 0x90
};
struct MoveState { int mode; }; // 0x04 ; mode 6 = figé

void SystemPositionUpdate::Step(Registry& reg, float dt, const WorldScale& w) {
    for (Entity e : reg.view<PositionComponent, VelocityComponent, MoveState>()) {
        MoveState& st = reg.get<MoveState>(e);
        if (st.mode == kFrozenMode) continue;      // == 6

        auto& p = reg.get<PositionComponent>(e);
        auto& v = reg.get<VelocityComponent>(e);

        // 1) intégrer la vitesse courante
        p.current = p.current + v.v[0] * dt;

        // 2) décaler l'historique
        for (int i = 5; i > 0; --i) v.v[i] = v.v[i - 1];

        // 3) recalculer le cap
        v.v[0] = normalize(v.v[0]);

        // 4) publier
        if (changed(p)) emit<PositionChanged>(e);
    }
}
```

> Le code natif travaille en `Fixed` et non en `float`. Pour un portage
> **fidèle**, remplacer `float` par `Fixed` et utiliser les primitives de
> [`00_math_fixed.md`](00_math_fixed.md) (`mul`, `add_to`, `rsqrt`, `recip`).
> Pour un portage **fonctionnel**, `float` suffit : les opérations sont les
> mêmes.

**Point d'entrée pour étendre** : remplacer la boucle par un système ECS
standard ; conserver `state.mode == 6` comme « ne pas bouger » et émettre
l'événement `0x50BA40A0` pour que le rendu/HUD se mette à jour.

---

## 6. Pièges

1. **Ne pas chercher les maths dans le `Step`** : elles sont dans
   `FUN_18018D100`.
2. **Ne pas fusionner avec `SystemEntityVelocity`** : ce système écrit la
   position, l'autre calcule la vitesse. L'ordre est significatif.
3. **Le mode `6` est un vrai court-circuit** : une entité figée ne doit subir
   aucune écriture.
4. **Les six catégories ne sont pas six passes indépendantes** : une entité
   n'appartient qu'à un seul archétype (le plus petit ensemble de composants).
   Les additionner traiterait deux fois la même entité.
5. **Le composant d'intention fait `0x258` octets** : ne pas le confondre avec
   `CollisionComponent` (`0x38`) ni avec `VelocityComponent` (`0x90`).

---

## 7. Preuves

| Affirmation | Preuve |
|---|---|
| Orchestration, 6 catégories, 2 graphes de tâches | décompilation `0x18018E270` |
| Strides `0x38`, `0x258`, `0x48`, `0x90`, `4` | décompilation `0x18018BDD0` |
| Worker commun et sémantique des primitives | décompilation `0x18018D100` + [`00_math_fixed.md`](00_math_fixed.md) |
| `state == 6` = court-circuit | `if (*param_7 == 6) return;` |
| Événement `0x50BA40A0` | `FUN_1800D0C20` dans le `Step`, `FUN_18003EB90` dans le worker |

Commande :

```powershell
python Documentation/IA_Navigation_Collisions/outils/ba_dis_range.py `
  "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\Simulation.dll" `
  18018E270 0x260
```