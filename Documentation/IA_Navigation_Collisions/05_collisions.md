# 05 — Collisions, contacts et résolution

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Rôle** : décrire comment les unités, les bâtiments ancrés et le bord de carte
entrent en contact, comment ces contacts sont détectés, et comment ils sont
résolus avant l'écriture des positions.

**Preuves** :

- RTTI de `Simulation.dll` : `SystemCollision`, `SystemCollisionFilter`,
  `SystemSpatialClustering`, `AnchoredLayer`, `UnitLayer`, `MapBoundaryLayer`,
  `AnchorLayerCaster`, `BroaphaseUnitCollector`, `ImmobileUnitCollector`,
  `EnemyUnitCollector`, `CumulativeCollector`, `AsClosestHitCollector` ;
- symboles de méthodes : `SystemCollision::MakeDensityTask`,
  `SystemCollision::MakeDetectEntityContactsTask`,
  `SystemCollision::MakeDetectSpecialEntityContactsTask`,
  `SystemCollision::DensityTaskPayload`, `SystemCollision::ContactTaskPayload`,
  `SystemCollision::CollidedComponent` ;
- événements entt : `EntityEntityCollisionEvent`,
  `EntityBoundaryCollisionEvent`, `EntityAnchoredCollisionEvent` ;
- noms de composants `entt::internal::stripped_type_name<struct Uncapped::…>`
  (hash FNV-1a vérifiés, voir §4) ;
- décompilation de `SystemCollision::Step` (wrapper `0x180175890`, corps réel
  `0x180174180`), de son constructeur (`0x18016CF50`) et des trois corps de
  tâches (`0x18016DF80`, `0x18016EE20`, `0x1801702D0`).

**Niveau global** : la **décomposition en tâches**, les **types de composants**,
les **tailles de `CollidedComponent` / `CollisionComponent`** et les **trois
familles d'événements** sont **prouvés**. La sémantique exacte des champs de
`CollisionComponent` / `FootprintComponent` et la formule de résolution
(impulsion, projection, pénétration) sont **limite** : les structures natives
n'ont pas de pendant managé et aucun symbole ne nomme les champs.

---

## 1. Place des collisions dans le tick

Ordre prouvé dans la boucle simulation (`0x18008EA30`, 41 systèmes) :

```
… OutOfCombat → PathValidation → Pathfind → Pathing → PerformAction → …
```

et **à l'intérieur** de `SystemPathing` (sous-monde de 10 systèmes, voir
[04_pathfinding.md](04_pathfinding.md) §5.4) :

```
CollisionFilter → SpatialClustering → AreaModifier → EntityVelocity →
LocalSteering → CircumventObstacles → AttackSurround → CirclingBehavior →
Collision → PositionUpdate
```

Trois conséquences :

1. `SystemCollision` travaille sur des **vitesses déjà calculées** par
   `LocalSteering` / `CircumventObstacles` ; il ne décide pas où aller, il
   corrige ce qui se chevauche.
2. `SystemPositionUpdate` est le **seul** à écrire `PositionComponent` : une
   collision qui modifierait directement la position serait écrasée.
3. `SystemCollisionFilter` s'exécute **avant** le clustering et le steering :
   il décide quelles paires sont même candidates au contact.

---

## 2. Trois couches, trois collecteurs

Le RTTI expose trois `BaseLayer` :

| Layer | Contenu | Preuve |
|---|---|---|
| `UnitLayer` | unités mobiles | `.?AVUnitLayer@Uncapped@@` |
| `AnchoredLayer` | unités ancrées (bâtiments, tourelles) | `.?AVAnchoredLayer@Uncapped@@` |
| `MapBoundaryLayer` | segments de bord de carte | `.?AVMapBoundaryLayer@Uncapped@@` |

et un caster dédié aux ancres :

```
.?AVAnchorLayerCaster@Uncapped@@
```

Les collecteurs associés (RTTI) :

| Collecteur | Usage limite |
|---|---|
| `BroaphaseUnitCollector` (sic, « Broaphase ») | collecte large des unités d'une zone |
| `ImmobileUnitCollector` | unités immobiles (ne peuvent pas être poussées) |
| `EnemyUnitCollector` | unités ennemies d'un rayon |
| `CumulativeCollector` | accumule plusieurs résultats (somme de poussées) |
| `AsClosestHitCollector` | adapte un collecteur « tous les hits » en « premier hit » |

Le préfixe `Broaphase` est une **faute de frappe présente dans le binaire
retail** : la chercher avec l'orthographe correcte `Broadphase` ne donne rien
dans les noms de collecteurs (mais `SystemBroadphase` existe bien, lui).

---

## 3. `SystemCollision` — anatomie

### 3.1 Taille et disposition observées

| Élément | Valeur | Preuve |
|---|---:|---|
| Taille allouée | `0x1658` | `mov ecx, 0x1658` avant `0x18016CF50` |
| Constructeur | `0x18016CF50` | site d'allocation |
| Vtable (`COL+8`) | `0x1803932D8` | slot 0 = `0x180173CE0`, slot 1 = `0x180175890` |
| `Step` (vtable[1]) | `0x180175890` | **wrapper de `0x73` octets** ; corps réel `0x180174180` |
| Second virtuel | `0x180174170` | `vtable[2]`, quelques octets |

`0x1658` octets = **5 720** : c'est de loin le plus gros système du sous-monde
physique (le suivant, `SystemPositionUpdate`, fait `0xB0`). Il embarque ses
propres buffers de tâches, ses listes de contacts et son état de synchronisation.

### 3.2 `Step` : wrapper, corps réel, attente

Attention : `0x180175890` n'est **pas** le corps du tick. C'est un wrapper de
`0x73` octets qui :

1. copie la dépendance monde dans `[rcx+0x88]` ;
2. appelle le **corps réel** `0x180174180` (426 instructions), qui effectue
   la préparation du tick et manipule les storages de collision
   (`CollidedComponent`, `BoundaryEdgeComponent`) ;
3. appelle `0x180174820` (finalisation de la préparation) ;
4. soumet le graphe de tâches (`0x180291B10`) après avoir remis le drapeau
   `[rbx+0x40]` à 0 ;
5. appelle `0x180175220` (parcours de la vue `CollisionComponent` +
   `CollidedComponent`), puis `0x1801755D0` et `0x180175040` (helpers de
   contacts) ;
6. attend la fin des tâches.

```asm
; 0x180175890 — wrapper
mov  rax, [rdx]          ; dépendance monde
mov  [rcx+0x88], rax
call 0x180174180         ; corps réel du Step
call 0x180174820
mov  rcx, [rbx+0x18]     ; exécuteur de tâches
lea  rdx, [rbx+0x48]     ; graphe de tâches
mov  byte [rbx+0x40], 0  ; flag « travail en cours »
call 0x180291B10         ; soumission du graphe
call 0x180175220         ; vue Collision + Collided
call 0x1801755D0
call 0x180175040
; boucle d'attente
0x1801758E0:
    mov  rcx, [rbx+0x18]
    call 0x180291C00     ; teste/avance l'exécuteur
    test al, al
    jne  0x1801758E0
    cmp  byte [rbx+0x40], al
    je   0x1801758E0
    mov  eax, [rbx+0x1120]   ; compteur de tâches restantes
    test eax, eax
    jne  0x1801758E0
ret
```

| Appel | Rôle | Niveau |
|---|---|---|
| `0x180174180` | corps réel du tick : préparation, accès aux storages de collision | **prouvé** (taille, hashs `0xB8122282` / `0xF94A3904`) |
| `0x180174820` | prépare la vue/requête de collision (choisit le plus petit pool typé) | **prouvé** (hashs `0x4FD5B184`/`0x6F37CC7D`/`0xA6415C77`) |
| `0x180291B10` | soumission du graphe de tâches | **prouvé** (appel + attente qui suit) |
| `0x180175220` | itère la vue `CollisionComponent` + `CollidedComponent` | **prouvé** (hashs `0x6F37CC7D` / `0xB8122282`) |
| `0x1801755D0` | prépare la vue de collision et les contacts (`0x18016C1A0`) | **prouvé** (hashs) |
| `0x180175040` | **publication** des événements (`→ variantes → 0x1801710A0`) | **prouvé** |

Lecture :

- `[rbx+0x18]` = exécuteur de tâches (pointeur) ;
- `[rbx+0x48]` = graphe de tâches (taskflow ou équivalent) ;
- `[rbx+0x40]` = flag booléen remis à 0 avant la soumission ;
- `[rbx+0x88]` = dépendance monde copiée depuis `[rdx]` ;
- `[rbx+0x1120]` = **compteur de tâches en attente** (int32).

La boucle finale est une **attente active** : `Step` ne rend pas la main tant
que le compteur n'est pas à zéro. C'est prouvé par la structure ; en revanche
« plusieurs threads » est une **limite** (présence d'un exécuteur et d'un
compteur atomique), pas une observation directe.

> **Conséquence pratique** : l'ordre des contacts à l'intérieur d'un tick n'est
> pas garanti. Deux unités qui se touchent peuvent produire
> `EntityEntityCollisionEvent` dans un ordre différent d'un tick à l'autre.
> Ne jamais faire dépendre une logique de jeu de l'ordre de réception de ces
> événements.

### 3.3 Les trois tâches

Les trois lambdas de tâche sont identifiables sans ambiguïté par leur vtable
`std::function` :

| Tâche | Vtable lambda | Clone | Invoke (corps) |
|---|---|---|---|
| `MakeDensityTask` | `0x180393458` | `0x180175B40` | `0x180175DA0` → **`0x18016DF80`** |
| `MakeDetectEntityContactsTask` | `0x180393490` | `0x180175B90` | `0x180175DB0` → **`0x18016EE20`** |
| `MakeDetectSpecialEntityContactsTask` | `0x1803934C8` | `0x180175BE0` | `0x180175DC0` → **`0x1801702D0`** |

Chaque lambda est copiée dans un bloc de `0x50` octets (vtable + 0x48 octets de
payload) : `DensityTaskPayload` et `ContactTaskPayload` font donc **0x48
octets**. Le `std::function` est ensuite transmis à l'exécuteur.

Rôles (prouvés par les noms, limite(s) pour le détail) :

1. **Density** — remplit une grille de densité (probablement
   `vector<fmath::FCircle>` par cellule, cf. RTTI
   `ClassPool<vector<FCircle>>`). Sert à écarter les paires trop éloignées :
   c'est le **broadphase** de `SystemCollision`.
2. **EntityContacts** — teste les paires d'entités retenues et remplit
   `SystemCollision::CollidedComponent`.
3. **SpecialContacts** — traite les contacts « spéciaux » : bords de carte
   (`MapBoundaryLayer` / `BoundaryEdgeComponent`) et unités ancrées
   (`AnchoredLayer`). Ce sont les deux cas qui ne sont pas de simples
   cercles-contre-cercles.

La tâche `EntityContacts` accède explicitement aux storages
`0x6F37CC7D` (`CollisionComponent`) puis `0xB8122282`
(`SystemCollision::CollidedComponent`) : elle lit la forme de collision et
écrit le résultat dans le composant de collision **du tick**.

---

## 4. Composants de collision

### 4.1 Table des composants

Tous les hashs ci-dessous sont **vérifiés** : `FNV-1a 32` de
`"struct Uncapped::<Nom>"` (voir §9 pour le script).

| Composant | Hash | Rôle | Utilisé par |
|---|---:|---|---|
| `CollisionComponent` | `0x6F37CC7D` | forme de collision | Collision, LocalSteering, PositionUpdate |
| `CollisionFilterComponent` | `0xA6415C77` | masque « qui collisionne qui » | Collision, CollisionFilter, Clustering, LocalSteering, PositionUpdate |
| `FootprintComponent` | `0x0BC75F94` | empreinte au sol (rayon) | Collision, CollisionFilter, Clustering, LocalSteering, PositionUpdate |
| `BoundaryEdgeComponent` | `0xF94A3904` | appartenance au bord de carte | Collision (contacts spéciaux) |
| `AnchorComponent` | `0x93E140FA` | unité ancrée | Collision, CollisionFilter, LocalSteering |
| `PositionComponent` | `0x4FD5B184` | position monde | tous |
| `VelocityComponent` | `0xFC9BDF18` | vitesse | Collision, LocalSteering |
| `SpatialClusterComponent` | `0x9FE7D027` | cluster spatial courant | Collision, Clustering, LocalSteering, PositionUpdate |
| `ClusterComponent` | `0x52AA3BF7` | cluster logique (armée) | Collision |
| `TempMarkComponent` | `0x50BA40A0` | marque temporaire de parcours | Collision, PositionUpdate |
| `TypeComponent` | `0xADB52B9D` | type d'entité | Collision, CollisionFilter, Clustering, LocalSteering |
| `ReplicaComponent` | `0x4E6DD725` | entité répliquée (client) | Collision, Clustering |
| `IdleComponent` | `0xB50619E7` | unité inactive | Collision, PositionUpdate |
| `SystemCollision::CollidedComponent` | `0xB8122282` | **résultat** du tick | Collision |

`CollidedComponent` est **imbriqué** dans `SystemCollision` : son nom complet
est `Uncapped::SystemCollision::CollidedComponent`, et c'est ce nom complet qui
entre dans le hash. Un hash calculé sur `Uncapped::CollidedComponent` ne
correspond à rien.

### 4.2 Layouts prouvés

Aucun de ces composants n'a de pendant managé (`DiffableCs` ne contient que
`MapFrame` côté collision). Les tailles et offsets ci-dessous viennent de la
décompilation des accesseurs et des `emplace`.

**`SystemCollision::CollidedComponent` — `0x10` octets**

```c
struct CollidedComponent {   // 0x10
    uint16_t a;       // +0x00
    uint16_t b;       // +0x02
    uint16_t c;       // +0x04
    uint16_t pad;     // +0x06
    uint64_t d;       // +0x08
};
```

Deux `emplace` coexistent : `0x18016C4F0` (construit à partir de trois `u16`)
et `0x18016C5A0` (met tout à zéro). Le storage est créé **paresseusement** par
`0x18016A7D0`, qui alloue `0xB8` octets ; `0x18016A6B0` est l'équivalent pour
`BoundaryEdgeComponent`, et `0x18016A8F0` teste la validité d'une entité
(`registry.valid`).

Le premier `u16` (`a`) est l'**index de la tâche/worker** (`iVar16` dans
`0x180174180`). `b`, `c` et `d` proviennent d'un **résumé de collisions par
entité** de `0x18` octets, construit par la tâche `0x18016EE20` dans un vecteur
(stride `0x18`) :

| Champ record | Offset | Sens | Niveau |
|---|---:|---|---|
| `entity` | `+0x00` | clé entité | prouvé |
| `b` | `+0x08` (`u16`) | **index du premier `Contact`** de l'entité dans la table de contacts (stride `0x30`) : `local_388` = nombre d'éléments de cette table au moment de la création du résumé | **prouvé** |
| `c` | `+0x0A` (`u16`) | **nombre de contacts** de l'entité (`+= 1` par contact, `0x18016EE20`) | **prouvé** |
| `d` | `+0x10` (`Fixed`) | **profondeur de pénétration accumulée** (`+=` via `0x180014890`) | **prouvé** |

En l'absence de contact, `0x18016C5A0` pose `a = iVar16`, `b = 0xFFFF` et zéro
ailleurs.

**Relevé runtime** (`0x16C4F0`) : `a = 0`, `b ∈ {0,1}`, `c = 1` (un contact par
entité), `d` = profondeur **égale pour les deux entités d'une paire** et
décroissant d'environ `×0.40`/tick (les unités se séparent).

**`CollisionComponent` — `0x38` octets**

| Offset | Contenu | Niveau |
|---:|---|---|
| `+0x18` | `u32` remis à `0` lors d'une collision | **prouvé** (écriture `0x18016EE20`) |
| `+0x1C` | `u32` état (`0xFFFFFFFF` ou `0`) | **prouvé** (écriture `0x18016EE20`) |
| `+0x20` | `u8` drapeau « collisionné » | **prouvé** (lecture/écriture) |
| `+0x21` | `u8` second drapeau | **prouvé** (écriture) |
| `+0x28` | `qword` remis à 0 | **prouvé** (écriture) |
| `+0x00…+0x17` | **aucun lecteur ni écrivain observé** (réserve, initialisée) | **prouvé négatif** (23 sites de hash examinés) |
| `+0x22...+0x27`, `+0x30...+0x37` | **padding / réserve** (couverts par le checksum, aucun rôle logique observé) | — |

> Le checksum `0x1801697B0` hashe pourtant les **`0x38` octets** entiers (FNV-1a) :
> les champs `+0x00…+0x17` sont donc initialisés (probablement à zéro) mais ne
> portent pas de données lues par la simulation.

**`CollisionFilterComponent` — `0x08` octets**

```c
struct CollisionFilterComponent { // 0x08
    uint32_t flags; // +0x00
    uint32_t mask;  // +0x04
};
```

Le test de paire est `(mask(self) & flags(other)) != 0` (`0x18016EE20`) ; le
`Contact` enregistre ensuite `flags(other)` en `+4`/`+5`. Les bits `2/3/4/6/8/10`
(masque `0x55C`) et le bit `7` sont les seuls utilisés dans le chemin de
contact ; ce sont des **catégories de collision anonymes** (inclusion/exclusion),
sans enum dans le binaire.

La vue construite en `0x180175220` itère `CollisionComponent`
(`0x6F37CC7D`) puis `CollidedComponent` (`0xB8122282`) ; c'est le canal de
communication intra-tick entre la tâche de contacts et les systèmes suivants.

**`FootprintComponent` — `0x30` octets**

L'accesseur `0x180088CB0` crée un storage de `0xB8` octets et renvoie
`(index & 0x3FF) * 0x30 + packed_array` : l'élément fait **`0x30` octets**.

| Offset | Contenu | Niveau |
|---:|---|---|
| `+0x00` | `fmath::Fixed` (Q32.32, 8 o) : **rayon de l'unité**, copié depuis `UnitRadius` de la définition (`0x1800BA9F0` : `0x18029CD90` → `0x18029FC50`) ; observé `0.80` / `1.30` / `3.25` | **prouvé** (code + runtime) |
| `+0x10` | `int32` — coin 1.x du rectangle local | **prouvé** (`0x180297070`) |
| `+0x14` | `int32` — coin 1.y | **prouvé** |
| `+0x18` | `int32` — coin 2.x | **prouvé** |
| `+0x1C` | `int32` — coin 2.y | **prouvé** |
| `+0x20` | `int32` — **échelle** (`= 4` observé ; partie entière d'un `Fixed` : `n << 32`) | **prouvé** (code + runtime) |
| `+0x08` | **jamais écrit** par le constructeur (`0x18008A020`) ni par le setter (`0x1800BA9F0`), jamais lu → **réserve / résidu** | **prouvé négatif** |
| `+0x24..+0x2F` | **non écrit** (le buffer de sortie `0x180296D30` ne remplit que 5 `int32` = `+0x10..+0x23`) → **résidu de pile** | **prouvé négatif** |

Preuve du rectangle : `0x1801421E0` (collecteur ancré) lit le footprint puis
appelle `0x180297070(out, footprint + 0x10, position)` ; cette fonction
désassemble en cinq copies de `dword` (`+0x10, +0x14, +0x18, +0x1C, +0x20`) :

```c
out[0] = (int32)fp[+0x10] + offx;   // offx = (Fixed)pos.x * Fixed(fp[+0x20]) >> 32
out[1] = (int32)fp[+0x14] + offy;   // offy = (Fixed)pos.y * Fixed(fp[+0x20]) >> 32
out[2] = (int32)fp[+0x18] + offx;
out[3] = (int32)fp[+0x1C] + offy;
out[4] = (int32)fp[+0x20];
```

Le rectangle `+0x10` est une empreinte **locale** (référentiel de l'unité,
coordonnées entières) translatée par `échelle × position` au moment de la
requête. `position` provient d'un composant `0x4FD5B184` (élément `0x48` o,
deux `Fixed` en `+0x00` et `+0x10`), présent aux côtés de `FootprintComponent`
dans les tests d'appartenance (`0x180089A20` / `0x180089B80`).

**Dérivation (prouvée)** : le setter `0x1800BA9F0` écrit le rayon en `+0x00`,
puis remplit `+0x10..+0x23` avec la sortie de `0x180296BB0` → `0x180296D30`.
Ce dernier convertit quatre `Fixed` en `int32` :

```c
d = (int)( (rayon + 1/4) * 4 + 1.0 )   // troncature vers zéro ; 1/4 = 1/échelle
fp[+0x10] = -d;  fp[+0x14] = +d;
fp[+0x18] = +d;  fp[+0x1C] = -d;
fp[+0x20] = 4;                         // échelle (cellules par mètre)
```

Le footprint est donc un **carré** de demi-extension `rayon + 0.25 m`, stocké en
**cellules de 0.25 m** (`échelle = 4`). La constante de base de `0x180296BB0`
(`DAT_180460598`, un `Fixed2` initialisé au runtime) vaut `(0, 0)` pour ces
unités. `+0x08` et `+0x24..+0x2F` ne sont **pas** remplis ici : ce sont des
résidus (cf. table).

**Relevé runtime** (partie 1v1, 48 footprints via `Simulation.dll+0x88CB0`) —
la formule `d = ⌊(rayon + 0.25)·4 + 1⌋` reproduit exactement les valeurs :

| Rayon `+0x00` | Rectangle `+0x10` | `d` attendu |
|---:|---|---:|
| 0.80 | `{-5, 5, 5, -5}` | 5 |
| 1.30 | `{-7, 7, 7, -7}` | 7 |
| 3.25 | `{-15, 15, 15, -15}` | 15 |

Les valeurs `+0x24/+0x28/+0x2C` observées (`443`, `0x6D4FCAC0`, `443`) sont
**constantes** sur toute la partie : c'est un **artéfact de pile** (zone de
sortie de `0x180296D30` partiellement écrite), pas une référence de carte.

Le rayon `+0x00` est la **copie runtime de `UnitRadius`** (même source que
`Contact.radius`, §5.2) : le setter `0x1800BA9F0` lit la définition via
`0x18029CD90`/`0x18029FC50` et l'écrit tel quel. Il sert de rayon de cercle et
d'extension de requête (`0x180158590` / `0x18015A640` en prennent le **double**
= diamètre ; `0x180141E70` l'additionne à une position).

Ce qui est **limite** : `CollisionComponent` décrit un cercle
(`fmath::FCircle` est présent dans le RTTI, et tous les collecteurs sont
paramétrés par `fmath::Fixed` / `fmath::FVector2`). Il n'y a **aucune** trace de
capsule, de polygone convexe ou d'OBB dans les noms : la collision retail est
**2D, par cercles**.

### 4.3 `FootprintComponent` ≠ `UnitRadius`

Rappel de [04_pathfinding.md](04_pathfinding.md) §6.3 : `UnitDefinition.UnitRadius`
et `EntityConfig.UnitRadius` sont des données d'authoring ; `FootprintComponent`
est une valeur runtime distincte. Elles sont initialisées ensemble mais
**jamais resynchronisées**. Un modificateur de taille doit mettre à jour le
footprint explicitement.

Nuance prouvée : le **test de densité** (`0x18016DF80`) utilise le rayon de la
config (`UnitRadius`, champ `+0x18`), pas `FootprintComponent`. Le champ
`FootprintComponent+0x00` sert de rayon/offset dans d'autres tests
(`0x1801580C0`). Les deux valeurs ne sont donc pas interchangeables.

---

## 5. Les trois événements de collision

### 5.1 Identité et payload (prouvés)

| Événement | Hash | Taille | Payload |
|---|---:|---:|---|
| `EntityEntityCollisionEvent` | `0x7323E51E` | `0x08` | `Entity a` en `+0`, `Entity b` en `+4` |
| `EntityBoundaryCollisionEvent` | `0xF6F10D6B` | `0x04` | `Entity entity` en `+0` |
| `EntityAnchoredCollisionEvent` | `0xB9E6FB45` | `0x38` | `Entity anchor` en `+0`, `Contact` en `+8` |

Les trois `entt::dispatcher::pool_handler<...>` correspondants sont prouvés par
la RTTI **corrigée** (voir §9.4 et
[08_echecs_et_pieges.md](08_echecs_et_pieges.md) §4.10) :

| `pool_handler` de | slot `vtable-8` | COL | vtable |
|---|---:|---:|---:|
| `EntityEntityCollisionEvent` | `0x180393120` | `0x1803DE5E8` | `0x180393128` |
| `EntityBoundaryCollisionEvent` | `0x180393148` | `0x1803DE668` | `0x180393150` |
| `EntityAnchoredCollisionEvent` | `0x180393170` | `0x1803DE6E8` | `0x180393178` |

> **Correction** : une première passe (`allrtti.py`) avait produit
> `0x1803DCFF0` / `0x1803DD070` / `0x1803DD0F0`. Ces valeurs sont **fausses** ;
> le script imprimait `base + offset_fichier` au lieu de `base + RVA`. Cet
> écart de `0x1600` ne concernait que les tables de `.rdata`.

### 5.2 `Contact` — l'enregistrement de contact (`0x30` octets)

Les contacts d'**entité** sont produits par la tâche `0x18016EE20` sous la
forme d'enregistrements de `0x30` octets, dans un tableau de stride `0x30`
(indexé par `lea reg,[reg+reg*2] ; shl reg,4`) :

```c
struct Contact {            // 0x30
    Entity          other;   // +0x00
    uint8_t         b0;      // +0x04  (velocity nulle ou filtre & 0x55C)
    uint8_t         b1;      // +0x05  ((filter >> 7) & 1)
    uint8_t         pad[2];  // +0x06
    fmath::Fixed    pos[3];  // +0x08  X, Y, Z prédits de other
    fmath::Fixed    radius;  // +0x20  rayon de other
    fmath::Fixed    depth;   // +0x28  r_self + r_other - distance (X/Z)
};
```

`b0` et `b1` décrivent l'entité **`other`**, pas l'entité courante :

- `b0 = (VelocityComponent(other) == null) || ((CollisionFilterComponent(other).flags & 0x55C) != 0)` ;
- `b1 = (CollisionFilterComponent(other).flags >> 7) & 1`.

Ces deux formules sont **prouvées** : le code lit
`CollisionFilterComponent(other)` (hash `0xA6415C77`, accesseur `0x1800BA7D0`)
et appelle l'accesseur `VelocityComponent` (`0x180103250`).

La décompilation de `0x18016EE20` établit la **sémantique complète** des cinq
`fmath::Fixed` (notés `v0..v4` dans la suite, soit `pos[0..2]`, `radius`,
`depth`) :

- `v0`, `v1`, `v2` = **position prédite de `other`** : les trois premiers
  `fmath::Fixed` de `PositionComponent(other)` (élément de `0x48` o, `[0]/[1]/[2]`
  = X/Y/Z), auxquels s'ajoute `VelocityComponent(other) * dt` si `b0 == 0` **et**
  `b1 == 0` (`VelocityComponent` a un élément de `0x90` o). `dt` est le premier
  qword de la structure pointée par `param_1[3]` : **mesuré runtime à `0.025 s`**
  (Fixed `0x06666666`). C'est **le pas de simulation complet** (`pos + vel·dt`) :
  `SystemCollision::Step` s'exécute **2 fois par frame de ~50 ms**, soit un pas
  de **25 ms / 40 Hz**. La constante managée `DefaultSimTickRate = 20` (50 ms)
  n'est qu'un **repli** ; la valeur réelle est lue dans la config
  (`GameServerIntegration+0x168 → +0x70`, `GetUnscaledSimTickRate`), puis divisée
  par le time scale (`+0x74`).
- `v3` = **rayon de collision de `other`** : champ `+0x18` d'une entrée de
  `0x210` o indexée par l'entité (`0x18029CD90` puis `0x18029FC50`), homologue
  de `UnitRadius` (cf. `../HDRP/04_unites_et_donnees.md` §1).
- `v4` = **profondeur de pénétration** :
  `v4 = UnitRadius(self) + UnitRadius(other) - distance(self, other)`, la
  distance étant euclidienne en **X/Z** (`sqrt(dX² + dZ²)`, Y ignoré (hauteur)). Le
  contact n'est conservé que si `v4 >= 0x40000` (epsilon `Q32.32` = `6.1e-5`) ;
  sinon il est rejeté (`0x180014640`).
- La profondeur est également **accumulée** dans un enregistrement par entité de
  `0x18` o (vecteur à `+0x30` du contexte) via `0x180014890` (`*dest += v4`) ;
  le `Contact` de `0x30` o porte, lui, la profondeur **instantanée**.

Seuls `v0`, `v2` et `v3` sont relus par le consommateur ancré (§5.5) ; `v1` (Y)
et `v4` ne le sont pas dans ce chemin.

L'événement ancré **embarque** ce `Contact` à `+8`, après l'entité ancre :

```c
struct EntityAnchoredCollisionEvent { // 0x38
    Entity   anchor;   // +0x00
    uint32_t pad;      // +0x04
    Contact  contact;  // +0x08
};
```

Le helper `0x18016C640` copie en effet `[rdx]` (ancre) puis `0x30` octets lus
en `[rsi+0]` … `[rsi+0x28]` (le `Contact`) dans un tampon local de `0x38`
octets avant de dispatcher.

### 5.3 Publication (prouvée)

Chaque famille possède un helper de publication dédié :

| Helper | Événement | Constante écrite |
|---|---|---|
| `0x18016C640` | `EntityAnchoredCollisionEvent` | `0xB9E6FB45` |
| `0x18016C790` | `EntityBoundaryCollisionEvent` | `0xF6F10D6B` |
| `0x18016C880` | `EntityEntityCollisionEvent` | `0x7323E51E` |

Les trois helpers suivent **le même squelette** (extrait de `0x18016C880`) :

```asm
mov  dword ptr [rsp+0x68], 0x7323e51e   ; hash de l'événement
call 0x1800233b0                        ; accès au pool_handler (out-param)
mov  rdi, [rsp+0x30]                    ; dispatcher
mov  rbx, [rdi+0x10]                    ; pool_handler déjà créé ?
test rbx, rbx
jne  .iter
lea  ecx, [rbx+0x38]                    ; 0x38 octets
call 0x180288a90                        ; operator new
...
mov  [rdi+0x10], rbx                    ; installation paresseuse
.iter:
mov  rbx, [rbx+8]                       ; début de la liste de listeners
mov  rdi, [rbx+0x10]                    ; fin
.loop:
mov  rcx, [rbx+8]                       ; listener
lea  rdx, [rsp+0x60]                    ; &payload
call qword ptr [rbx]                    ; listener(payload)
add  rbx, 0x10                          ; pas de 0x10
cmp  rbx, rdi
jne  .loop
```

Le **dispatcher** est `D0 = *(world+0x38)` et `D1 = D0 + 0x48` : chaque helper
est appelé **deux fois**, d'abord avec `rcx = D0`, puis avec `rcx = D0+0x48`.
Les deux appels portent le même payload (deux bus d'événements distincts, par
exemple simulation et présentation — le rôle exact de `+0x48` est **limite**).

Sites d'appel (prouvés) :

| Événement | Sites |
|---|---|
| ancré | `0x1801716A1`, `0x1801716B4` |
| frontière | `0x180173476`, `0x180173486` |
| entité-entité | `0x180171E62`, `0x180171E75`, `0x180172172`, `0x180172185`, `0x18017239D`, `0x1801723B0` |

Conditions du site frontière : `[rbp+0x480] == 0` **et** `[r14+0x30] == 1`.

> **Routage (prouvé)** : les helpers ne sont **pas** appelés depuis les corps
> des tâches `0x18016EE20` / `0x1801702D0` (aucun `call` dans ces plages). La
> chaîne est :
>
> ```
> Step 0x180175890
>   └─ 0x180174180   (corps : construit/soumet les tâches, attend)
>   └─ 0x180175040   (dispatch des vues)
>        └─ une des 5 variantes 0x18016AE00 / B350 / B8B0 / BBB0 / BEA0
>             └─ 0x1801710A0  (traitement par entité)
>                  ├─ 0x180171260  → helpers 0x18016C880 (entité-entité)
>                  │                  et 0x18016C640 (ancré)
>                  └─ 0x180172594  → helper 0x18016C790 (frontière)
> ```
>
> `0x180175040` choisit la **plus petite** des cinq storages de la vue
> (`PositionComponent`, `TypeComponent`, `CollisionComponent`,
> `CollisionFilterComponent`, `CollidedComponent`) et appelle la variante
> correspondante. Les plages `0x1801710A0` / `0x180171260` / `0x180172594` sont
> des **découpages `.pdata` d'une même fonction** (le `jae` de `0x180171256`
> saute à `0x180172594`, et le `jb` de `0x180172586` reboucle sur
> `0x180171270`) : ce ne sont pas trois fonctions distinctes.

### 5.4 Enregistrement des listeners (prouvé)

La fonction `0x180151EC0` enregistre les trois abonnés ; elle écrit
successivement les trois hashes `0x7323E51E`, `0xF6F10D6B`, `0xB9E6FB45` et
crée (paresseusement) les trois `pool_handler` de `0x38` octets. Thunks
d'abonnement et gestionnaires :

| Thunk | Gestionnaire | Événement | Lit |
|---|---|---|---|
| `0x180143780` | `0x18015ADE0` | entité-entité | `event+0`, `event+4` |
| `0x180143790` | `0x18015A640` | frontière | `event+0` |
| `0x1801437A0` | `0x180159F80` | ancré | `event+0`, `+8`, `+0x10`, `+0x20`, `+0x28` |

- le gestionnaire entité-entité valide les **deux** entités (helper
  `0x1801439A0`) avant de traiter ;
- le gestionnaire frontière teste `BoundaryEdgeComponent` (`0xF94A3904`) sur
  l'entité reçue ;
- le gestionnaire ancré teste `AttackSurroundComponent` (`0xC4B5443F`) sur
  l'ancre et sort si le composant est absent.

### 5.5 Consommateur ancré (prouvé, sémantique partielle)

`0x180159F80` :

1. lit `event+0` (l'ancre), vérifie qu'elle est valide, puis qu'elle porte
   `AttackSurroundComponent` (`0xC4B5443F`) ;
2. lit `event+8` (l'autre entité) et la valide ;
3. lit `PositionComponent` (`0x4FD5B184`) des deux entités ;
4. lit `WaypointComponent` (`0x6A658B3C`) de l'ancre (élément de `0x38` octets) ;
5. combine les `Fixed` du contact `event+0x10` (`pos.X`), `event+0x20`
   (`pos.Z`) et `event+0x28` (`radius`) avec les positions ;
6. écrit une structure de **`0x28` octets** (probablement une intention de
   mouvement / correction de position ; **limite**).

### 5.6 Précautions

1. **Ne pas supposer un ordre** entre les trois familles : elles sont produites
   par des tâches différentes, potentiellement parallèles.
2. **Ne pas modifier la position dans un handler** : `SystemPositionUpdate`
   s'exécute après et écraserait la correction. Utiliser les événements pour de
   la présentation (SFX, décals, secousses) ou pour marquer un état.
3. Un événement `EntityBoundaryCollisionEvent` **n'est pas** une sortie de
   carte : le pathfinding borne déjà les destinations ; c'est un contact avec
   un segment de `MapBoundaryEdges`.
4. Les cinq `Fixed` du `Contact` n'ont **pas** de sémantique prouvée : ne pas
   les interpréter comme position/normale sans instrumentation runtime.

---

## 6. `SystemCollisionFilter` — qui peut pousser qui

| Élément | Valeur |
|---|---|
| Taille | `0x28` |
| Constructeur | `0x180178020` |
| Vtable (`COL+8`) | `0x180393568` |
| `Step` | `0x180179190` |

Le constructeur ne fait que stocker la dépendance monde :

```asm
0x180178020  lea rax,[rip+…]      ; vtable
0x180178031  mov [rcx+8], r8      ; dépendance
0x180178035  mov [rcx], rax
0x180178041  call 0x180043210     ; résolution d'un service
0x180178046  mov [rcx+0x10], rax
0x18017804E  lea rax,[rbx+0x10]
0x180178052  mov [rcx+0x18], rbx
0x18017804E  mov [rcx+0x20], rax
```

et le seul hash de composant chargé en dur dans le constructeur est
`0xA6415C77` = `CollisionFilterComponent`.

Composants touchés dans la plage `0x180177000`–`0x18017A200` (donc par
`SystemCollisionFilter` et ses helpers) :

```
AnchorComponent, BypassCommandsComponent, BypassInitializationComponent,
BypassSpatialHashComponent, CloakedComponent, CollisionFilterComponent,
ExpansionComponent, FlyingComponent, FootprintComponent, HQComponent,
PositionComponent, TypeComponent, VisibilityComponent, WorkerComponent
```

Lecture : le filtre tient compte du **type** (bâtiment/unité/ouvrier), du
**vol** (`FlyingComponent`), du **cloaking**, des **exceptions** de
pathfinding (`Bypass*`) et de la **propriété** (`VisibilityComponent`,
`ArmyComponent`). C'est lui qui implémente « les unités volantes ne
collisionnent pas avec les unités au sol », « les bâtiments ne sont pas poussés
par les unités », etc.

> **Piège** : il n'existe **aucun** champ « collision matrix » dans les assets.
> Le comportement est entièrement porté par la présence/absence de composants à
> l'initialisation. Ajouter un type d'unité = décider quels composants il reçoit,
> pas remplir une table.

---

## 7. `SystemSpatialClustering` — regrouper avant de tester

| Élément | Valeur |
|---|---|
| Taille | `0x60` |
| Constructeur | `0x180191F50` |
| Vtable (`COL+8`) | `0x180393800` |
| `Step` | `0x180194450` |

Composants touchés dans la plage `0x180190000`–`0x18019A000` :

```
AllowStackingDamageComponent, ArmyComponent, BypassSpatialHashComponent,
ChargeComponent, CollisionFilterComponent, CycleComponent,
DespawnTimerComponent, DoAreaDamageComponent, FootprintComponent,
HardpointComponent, PositionComponent, ReplicaComponent,
SpatialClusterComponent, TypeComponent
```

Il maintient `SpatialClusterComponent` (hash `0x9FE7D027`) : un identifiant de
groupe spatial recalculé périodiquement. `ClusterComponent` (`0x52AA3BF7`,
« cluster logique » d'armée) est distinct et ne doit pas être confondu.

`BypassSpatialHashComponent` (`0xE4D83805`) exclut une entité du hash spatial :
c'est le mécanisme à utiliser pour les objets purement visuels ou les entités
qui doivent rester introuvables par le broadphase.

---

## 8. Résolution : ce que fait réellement le moteur

### 8.1 Pipeline interne (reconstruction)

```
1. Density       : grille de densité des cercles (broadphase)
2. EntityContacts: pour chaque paire candidate
                     - test cercle/cercle
                     - si pénétration → écrire CollidedComponent
3. SpecialContacts: bords de carte + entités ancrées
4. 0x180174180   : soumet les trois tâches et attend leur fin (0x180291C00)
5. 0x180175040   : choisit la plus petite des 5 storages de la vue et appelle
                   une des variantes 0x18016AE00 / B350 / B8B0 / BBB0 / BEA0
   └ 0x1801710A0 (par entité) publie :
        - EntityEntityCollisionEvent      (helper 0x18016C880)
        - EntityAnchoredCollisionEvent    (helper 0x18016C640)
        - EntityBoundaryCollisionEvent    (helper 0x18016C790)
        - chaque helper est appelé deux fois : D0 puis D0+0x48
6. LocalSteering / PositionUpdate consomment CollidedComponent
```

> **Niveau** : les étapes 1–4 et 6 sont prouvées par les corps et l'ordre des
> systèmes ; l'étape 5 est prouvée par le graphe d'appels
> (`Step → 0x180175040 → variantes → 0x1801710A0`). La publication **n'est
> pas** dans les corps `0x18016EE20` / `0x1801702D0`. Le wrapper soumet, avant `0x180175040`, un **second** graphe de **tâches**
> (taskflow `[rbx+0x48]` via `0x180291B10`, attendu par `0x180291C00`), soumis
> après la phase de préparation (`0x180174820`) : ni un graphe de pathfinding ni
> une donnée de collision. `SystemCollision` n'a **qu'une instance** (ctor
> `0x18016CF50`, appelé uniquement par le sous-monde `0x1800F9100`) : ses
> **2 appels par frame** de ~50 ms sont **2 pas de simulation** (25 ms, §5.2),
> pas deux mondes.

### 8.2 Ce qui n'est **pas** fait

- Pas de résolution **par impulsion physique** (aucun symbole `RigidBody`,
  `ContactSolver`, `Friction`, `Restitution` dans le binaire).
- Pas de **continuous collision detection** : les unités rapides peuvent
  traverser un mur fin entre deux ticks. Le pas de simulation mesuré est de
  **25 ms** (`dt = 0.025 s`, §5.2), soit **1 m** à 40 m/s.
- Pas de **collision 3D** : tout est en X/Z ; la hauteur est décorative.

### 8.3 Comment une unité est « poussée »

La correction est appliquée par `SystemLocalSteering` et
`SystemPositionUpdate`, pas par `SystemCollision`. Concrètement :

- `SystemCollision` **détecte** et **marque** (`CollidedComponent`) ;
- `SystemLocalSteering` recalcule une vitesse d'évitement ;
- `SystemPositionUpdate` intègre et écrit la position.

C'est pour cela que `SystemCollision` est **avant-dernier** dans le sous-monde,
et `SystemPositionUpdate` **dernier**.

---

## 9. Outils de vérification

### 9.1 Calculer un hash entt

```python
def entt_hash(name: str) -> int:
    """hash entt d'un composant Uncapped (FNV-1a 32 sur le nom complet)."""
    h = 0x811C9DC5
    for c in f"struct Uncapped::{name}".encode():
        h = ((h ^ c) * 0x01000193) & 0xFFFFFFFF
    return h

assert entt_hash("CollisionComponent") == 0x6F37CC7D
assert entt_hash("SystemCollision::CollidedComponent") == 0xB8122282
```

### 9.2 Retrouver les composants d'une fonction

Chercher les `mov edx, <imm32>` / `mov ecx, <imm32>` dont la valeur est un hash
connu, dans la plage d'adresses de la fonction. C'est la méthode qui a produit
les listes des §6 et §7. Le script archivé `outils/ba_hash_scan.py` fait
exactement cela.

### 9.3 Retrouver les tâches

1. scanner les vtables RTTI pour `_Func_impl_no_alloc<lambda_1@MakeXTask…>` ;
2. la vtable réelle est à `loc+8` ; slot 2 = `operator()` ;
3. l'`operator()` est un stub `add rcx, 8; jmp <corps>` → le corps réel est la
   cible du `jmp`.

C'est ainsi que `0x18016DF80` / `0x18016EE20` / `0x1801702D0` ont été trouvés.

### 9.4 Corriger les adresses RTTI (`allrtti.py`)

`allrtti.py` mélangeait **offset de fichier** et **RVA** : il imprimait
`base + offset_fichier`, soit un décalage constant de `0x1600` dans `.rdata`
pour cette build. Deux conséquences :

- les « vtables » annoncées `0x1803DCFF0` / `0x1803DD070` / `0x1803DD0F0`
  étaient fausses ;
- la RTTI restait correcte pour les **noms** (le `TypeDescriptor` est lu à
  partir du RVA), ce qui masquait le bug.

Le script corrigé (`rtti_fix.py`, archivé dans `outils/`) convertit l'offset en
RVA avant d'ajouter la base. Vérification indépendante : rechercher dans le
fichier le `qword` égal à l'adresse du COL ; le slot trouvé est `vtable-8`.
Pour les trois événements :

```
COL 0x1803DE5E8  -> référencé en 0x180393120  -> vtable 0x180393128
COL 0x1803DE668  -> référencé en 0x180393148  -> vtable 0x180393150
COL 0x1803DE6E8  -> référencé en 0x180393170  -> vtable 0x180393178
```

---

## 10. Recettes

### 10.1 Ajouter une unité qui collisionne

1. Renseigner `UnitRadius` dans `UnitDefinition` / `EntityConfig`.
2. À l'initialisation, l'entité doit recevoir :
   `PositionComponent`, `VelocityComponent`, `FootprintComponent`,
   `CollisionComponent`, `CollisionFilterComponent`.
3. Laisser `SystemCollision` créer le storage de `CollidedComponent` à la
   demande (`0x18016A7D0`, allocation `0xB8`) ; ne pas l'ajouter à la main, il
   est réinitialisé chaque tick.
4. Tester : deux unités envoyées l'une contre l'autre doivent se contourner,
   pas se superposer.

### 10.2 Unité volante

1. Ajouter `FlyingComponent` (le filtre le teste explicitement).
2. **Ne pas** ajouter `PathStateComponent` (pathfinding 2D sol).
3. Vérifier que le filtre ne la fait pas pousser par les unités au sol.

### 10.3 Bâtiment / tourelle

1. Ajouter `AnchorComponent` + `CollisionFilterComponent` statique.
2. Ajouter `BypassSpatialHashComponent` si le bâtiment ne doit jamais être
   déplacé par une poussée.
3. Un bâtiment **doit** rester dans `AnchoredLayer` pour que
   `EntityAnchoredCollisionEvent` soit émis ; sinon il est traité comme une
   unité mobile et peut être poussé.

### 10.4 Déboguer un contact

| Symptôme | Cause probable | Vérification |
|---|---|---|
| deux unités se superposent | pas de `CollisionComponent` | hash `0x6F37CC7D` dans le storage |
| une unité traverse un bâtiment | bâtiment pas dans `AnchoredLayer` | `AnchorComponent` présent ? |
| une unité sort de la carte | pas de `BoundaryEdgeComponent` | `MapBoundaryEdges` non vide ? |
| une unité vibre contre un mur | `FootprintComponent` trop grand pour le couloir | comparer au `MinObstacleWidth` |
| les unités volantes sont bloquées | `FlyingComponent` absent | filtre |
| un bâtiment est poussé | `BypassSpatialHashComponent` absent | filtre |

---

## 11. Preuves vs limite(s)

| Affirmation | Niveau |
|---|---|
| `SystemCollision` fait `0x1658` octets | **prouvé** (site d'allocation) |
| `Step` = wrapper `0x180175890` ; corps réel `0x180174180` | **prouvé** (décompilation) |
| `Step` construit trois tâches puis attend | **prouvé** (décompilation + vtables de lambdas) |
| Trois tâches : densité, contacts d'entités, contacts spéciaux | **prouvé** (noms RTTI + corps) |
| `CollidedComponent` fait `0x10` octets (3 `u16` + `pad` + `qword`) | **prouvé** (`emplace` `0x18016C4F0`) |
| `CollisionComponent` fait `0x38` octets, booléen en `+0x20` | **prouvé** (stride du storage + lecture) |
| `CollidedComponent` est écrit par la tâche de contacts | **prouvé** (accès storage `0xB8122282`) |
| Collision 2D par cercles | **limite** (aucun symbole de capsule/polygone ; `FCircle` présent) |
| Résolution par steering, pas par impulsion | **limite** (aucun symbole de solveur ; ordre des systèmes) |
| Trois événements de collision | **prouvé** (RTTI `pool_handler` corrigée) |
| Hashes et tailles des trois événements | **prouvés** (`0x7323E51E`/8, `0xF6F10D6B`/4, `0xB9E6FB45`/0x38) |
| Payloads : `{Entity,Entity}`, `{Entity}`, `{Entity,Contact}` | **prouvés** (copies dans `0x18016C640/C790/C880`) |
| `Contact` = `0x30` o, stride `0x30`, cinq `Fixed` en `+8…+0x28` | **prouvés** (tâche `0x18016EE20`) |
| `Contact.b0` / `b1` décrivent `other` | **prouvé** (accès `VelocityComponent` + `CollisionFilterComponent(other)`) |
| `Contact` : `pos[3]` = position prédite de `other`, `radius` = rayon, `depth` = `r_self + r_other - dist(X/Z)` | **prouvé** (décompilation `0x18016EE20`) |
| Seuil de conservation : `depth >= 0x40000` (epsilon `Q32.32`) | **prouvé** (`0x180014640`) |
| Facteur `dt` = premier qword du payload de tâche | **prouvé runtime** = `0.025 s` = **pas de simulation** (config-driven) |
| Publication par helpers + `pool_handler` paresseux de `0x38` o | **prouvé** (`0x18016C640/C790/C880`) |
| Dispatchers `D0 = *(world+0x38)` et `D0+0x48` | **prouvé** (sites d'appel) |
| Publication hors des corps de tâches | **prouvé** (aucun `call` dans `0x18016EE20`/`0x1801702D0`) |
| Routage `Step → 0x180175040 → variantes → 0x1801710A0` | **prouvé** (graphe d'appels Ghidra) |
| `0x1801710A0/0x180171260/0x180172594` = une seule fonction découpée en `.pdata` | **prouvé** (`jae`/`jb` de boucle) |
| Handlers `0x18015ADE0` / `0x18015A640` / `0x180159F80` | **prouvés** (thunks `0x180143780/90/A0`) |
| Écriture d'une intention de `0x28` o par le handler ancré | **prouvée** en taille, **limite** en sémantique |
| `FootprintComponent` = `0x30` o : `+0x00` rayon `Fixed`, `+0x10..+0x1C` carré local `±⌊(rayon+0.25)·4+1⌋`, `+0x20` échelle `4` | **prouvé** (setter `0x1800BA9F0`, `0x180296BB0`/`D30`, runtime) |
| `FootprintComponent+0x08` et `+0x24..+0x2F` | **résidus** (jamais écrits) |
| Champs sémantiques de `CollisionComponent+0x00..0x17` | **aucun lecteur/écrivain** (réserve) |
| Exécution parallèle | **limite** (exécuteur + compteur) |

---

## 12. Pièges

1. **`CollidedComponent` est imbriqué** : `Uncapped::SystemCollision::CollidedComponent`,
   hash `0xB8122282`. Un hash sur `Uncapped::CollidedComponent` est faux.
2. **`BroaphaseUnitCollector` est mal orthographié dans le binaire.** Chercher
   `BroadphaseUnitCollector` échoue.
3. **La vtable commence à `COL+8`.** `vtable[0]` = destructeur, `vtable[1]` =
   `Step`, `vtable[2]` = second virtuel. Voir
   [04_pathfinding.md](04_pathfinding.md) §5.2.
4. **Ne pas confondre `ClusterComponent` et `SpatialClusterComponent`** :
   `0x52AA3BF7` (logique, armée) vs `0x9FE7D027` (spatial, recalculé).
5. **Ne pas écrire la position dans un handler d'événement** : elle est écrasée
   par `SystemPositionUpdate`.
6. **Ne pas dépendre de l'ordre des événements** : les tâches sont
   indépendantes.
7. **Pas de CCD** : une unité très rapide peut traverser un mur d'une cellule.
8. **Le filtre de collision n'est pas une matrice d'assets** : c'est un
   ensemble de composants.
9. **`FootprintComponent` n'est pas mis à jour par les buffs de taille.**
10. **La collision ignore Y** : deux unités à des hauteurs différentes mais aux
    mêmes X/Z se collisionnent si elles sont dans les mêmes layers.
11. **Les cinq `Fixed` du `Contact` ne sont pas documentés sémantiquement.** Leur
    position et leur taille sont prouvées ; leur sens (point, normale,
    pénétration) ne l'est pas. Seuls `v0`, `v2`, `v3` sont consommés par le
    handler ancré.
12. **Les adresses RTTI issues d'`allrtti.py` sont décalées de `0x1600`** dans
    `.rdata` pour la build `37822`. Utiliser `rtti_fix.py` ou vérifier par
    recherche du `qword` du COL.

Voir [06_flux_commandes_et_authoring.md](06_flux_commandes_et_authoring.md) pour
le chemin d'une commande jusqu'à la simulation, et
[08_echecs_et_pieges.md](08_echecs_et_pieges.md) pour les pièges de méthode.
