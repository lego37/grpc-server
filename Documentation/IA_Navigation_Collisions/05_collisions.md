# 05 — Collisions, contacts et résolution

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
(impulsion, projection, pénétration) sont **inférées** : les structures natives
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

| Collecteur | Usage inféré |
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
| `0x180174820` | finalisation de la préparation | inféré |
| `0x180291B10` | soumission du graphe de tâches | **prouvé** (appel + attente qui suit) |
| `0x180175220` | itère la vue `CollisionComponent` + `CollidedComponent` | **prouvé** (hashs `0x6F37CC7D` / `0xB8122282`) |
| `0x1801755D0` | helper de contacts | non établi |
| `0x180175040` | helper de contacts | non établi |

Lecture :

- `[rbx+0x18]` = exécuteur de tâches (pointeur) ;
- `[rbx+0x48]` = graphe de tâches (taskflow ou équivalent) ;
- `[rbx+0x40]` = flag booléen remis à 0 avant la soumission ;
- `[rbx+0x88]` = dépendance monde copiée depuis `[rdx]` ;
- `[rbx+0x1120]` = **compteur de tâches en attente** (int32).

La boucle finale est une **attente active** : `Step` ne rend pas la main tant
que le compteur n'est pas à zéro. C'est prouvé par la structure ; en revanche
« plusieurs threads » est une **inférence** (présence d'un exécuteur et d'un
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

Rôles (prouvés par les noms, inférés pour le détail) :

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

Deux `emplace` coexistent : `0x18016C4F0` (construit à partir de trois `u16`
lus chez les voisins) et `0x18016C5A0` (met tout à zéro). Le storage est créé
**paresseusement** par `0x18016A7D0`, qui alloue `0xB8` octets ; `0x18016A6B0`
est l'équivalent pour `BoundaryEdgeComponent`, et `0x18016A8F0` teste la
validité d'une entité (`registry.valid`). La sémantique des champs `a/b/c/d`
reste **inconnue** (identifiants ? compteurs ? le `qword` suggère une paire de
`u32` ou un horodatage).

**`CollisionComponent` — `0x38` octets**

| Offset | Contenu | Niveau |
|---:|---|---|
| `+0x20` | booléen (état) | **prouvé** (lecture) |
| autres | inconnus | — |

La vue construite en `0x180175220` itère `CollisionComponent`
(`0x6F37CC7D`) puis `CollidedComponent` (`0xB8122282`) ; c'est le canal de
communication intra-tick entre la tâche de contacts et les systèmes suivants.

**`FootprintComponent`** — taille non établie ; seul le rôle (rayon) est
inféré, voir §4.3.

Ce qui est **inféré** : `CollisionComponent` décrit un cercle
(`fmath::FCircle` est présent dans le RTTI, et tous les collecteurs sont
paramétrés par `fmath::Fixed` / `fmath::FVector2`). Il n'y a **aucune** trace de
capsule, de polygone convexe ou d'OBB dans les noms : la collision retail est
**2D, par cercles**.

### 4.3 `FootprintComponent` ≠ `UnitRadius`

Rappel de [04_pathfinding.md](04_pathfinding.md) §6.3 : `UnitDefinition.UnitRadius`
et `EntityConfig.UnitRadius` sont des données d'authoring ; `FootprintComponent`
est la valeur runtime utilisée par la physique. Elles sont initialisées ensemble
mais **jamais resynchronisées**. Un modificateur de taille doit mettre à jour le
footprint explicitement.

---

## 5. Les trois événements de collision

| Événement | Émis quand | Consommateur retail |
|---|---|---|
| `EntityEntityCollisionEvent` | deux entités se touchent | inconnu (RTTI seul) |
| `EntityBoundaryCollisionEvent` | une entité touche le bord de carte | inconnu |
| `EntityAnchoredCollisionEvent` | une entité touche une entité ancrée | inconnu |

Preuve : les trois `entt::dispatcher::pool_handler<…>` sont instanciés dans le
binaire à partir de `0x1803DCFF0`. Le **nom** et l'**existence** sont prouvés ;
le **contenu** (champs du payload) ne l'est pas.

Faits supplémentaires :

- un gestionnaire explicitement lié à `BoundaryEdgeComponent` est identifié en
  `0x180151030` ;
- les contacts collectés sont stockés dans une file à
  `SystemCollision+0x1630`, avec des éléments de `0x18` octets. C'est la
  matière première des événements, mais le mapping contact → payload n'est pas
  établi.

Précautions :

1. **Ne pas supposer un ordre** entre les trois familles : elles sont produites
   par des tâches différentes, potentiellement parallèles.
2. **Ne pas modifier la position dans un handler** : `SystemPositionUpdate`
   s'exécute après et écraserait la correction. Utiliser les événements pour de
   la présentation (SFX, décals, secousses) ou pour marquer un état.
3. Un événement `EntityBoundaryCollisionEvent` **n'est pas** une sortie de
   carte : le pathfinding borne déjà les destinations ; c'est un contact avec
   un segment de `MapBoundaryEdges`.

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
                     - publier EntityEntityCollisionEvent
3. SpecialContacts: bords de carte + entités ancrées
                     - BoundaryEdgeComponent → EntityBoundaryCollisionEvent
                     - AnchoredLayer        → EntityAnchoredCollisionEvent
4. Step attend la fin des trois tâches
5. LocalSteering / PositionUpdate consomment CollidedComponent
```

### 8.2 Ce qui n'est **pas** fait

- Pas de résolution **par impulsion physique** (aucun symbole `RigidBody`,
  `ContactSolver`, `Friction`, `Restitution` dans le binaire).
- Pas de **continuous collision detection** : les unités rapides peuvent
  traverser un mur fin entre deux ticks. Le pas de simulation est de 50 ms
  (`GameServerIntegration.DefaultSimTickRate = 20`), soit 2 m à 40 m/s.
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

## 11. Preuves vs inférences

| Affirmation | Niveau |
|---|---|
| `SystemCollision` fait `0x1658` octets | **prouvé** (site d'allocation) |
| `Step` = wrapper `0x180175890` ; corps réel `0x180174180` | **prouvé** (décompilation) |
| `Step` construit trois tâches puis attend | **prouvé** (décompilation + vtables de lambdas) |
| Trois tâches : densité, contacts d'entités, contacts spéciaux | **prouvé** (noms RTTI + corps) |
| `CollidedComponent` fait `0x10` octets (3 `u16` + `pad` + `qword`) | **prouvé** (`emplace` `0x18016C4F0`) |
| `CollisionComponent` fait `0x38` octets, booléen en `+0x20` | **prouvé** (stride du storage + lecture) |
| `CollidedComponent` est écrit par la tâche de contacts | **prouvé** (accès storage `0xB8122282`) |
| Collision 2D par cercles | **inféré** (aucun symbole de capsule/polygone ; `FCircle` présent) |
| Résolution par steering, pas par impulsion | **inféré** (aucun symbole de solveur ; ordre des systèmes) |
| Trois événements de collision | **prouvé** (RTTI `pool_handler`) |
| Contenu des événements | **inconnu** |
| Champs sémantiques de `CollisionComponent` / `FootprintComponent` | **inconnus** (seules la taille et la présence du booléen sont établies) |
| Exécution parallèle | **inféré** (exécuteur + compteur) |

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

Voir [06_flux_commandes_et_authoring.md](06_flux_commandes_et_authoring.md) pour
le chemin d'une commande jusqu'à la simulation, et
[08_echecs_et_pieges.md](08_echecs_et_pieges.md) pour les pièges de méthode.
