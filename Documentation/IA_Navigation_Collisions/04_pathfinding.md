# 04 — Pathfinding, grille de navigation et steering

**Rôle** : expliquer comment une carte devient une structure navigable, comment un
ordre de déplacement se transforme en chemin, et comment les unités suivent ce
chemin sans se traverser.

**Preuves** :

- `Simulation.dll` : RTTI des classes `MapBoundaryLayer`, `MapFrameBuilder::UpdateMapFrame`,
  `PathfindService`, `MapRaycaster`, `ClearanceCollector`, `LocalSteeringAnchoredCollector`,
  `AllHitsCollector<MapEdge::EdgeData>`, `ClosestHitCollector<MapEdge::EdgeData>`,
  `SystemPathfind`, `SystemPathValidation`, `SystemPathing` et les 10 sous-systèmes
  physiques (voir §5) ;
- exports natifs `SimGetMapFrame` / `SimGetMapFrameSize` ;
- flatbuffers `MapFrame`, `MapGridData`, `RegularGridData`, `ConvexCorner`,
  `DualWedge`, `EdgeData`, `CellShape`, `Rect`, `Vec2`
  (`DiffableCs/RGame.Generated/Uncapped/Flatbuffers/`) ;
- données retail : `RGame1v1_MetaData.asset`, `RGame2v2_MetaData.asset`,
  `RGamePlane*.asset`, `SimCellDataHeader`, `SimMapCellFlag`,
  `RGameConsts.Map` ;
- décompilation des constructeurs et `Step` (adresses absolues, base
  `0x180000000`).

**Niveau global** : la **structure des données** et l'**ordonnancement** sont
prouvés. L'**algorithme de recherche de chemin** est une reconstruction
fortement étayée (voir §4) : le binaire retail ne contient aucun symbole
`A*`, `Dijkstra` ou `NavMesh`, mais exporte exactement les structures d'un
graphe de tangence à coins convexes.

---

## 1. Deux mondes, une seule carte

Le pathfinding existe en deux exemplaires qui partagent le **même** `MapFrame` :

```
                         MapMeta (.asset)
                              │  CellData (.cells.bytes) + height (.height.bytes)
                              ▼
                       MapData (natif)
                              │  MapFrameBuilder::UpdateMapFrame
                              ▼
                       MapFrame (flatbuffer)
                    ┌─────────┴──────────┐
                    │                    │
        SimGetMapFrame(handle)   AICreateWorld(mapFrame)
                    │                    │
                    ▼                    ▼
          monde simulation        monde IA (aiprogram.dll)
          SystemPathfind          SystemCalculateIntel
          SystemPathing           (lecture des mêmes cellules)
```

Conséquence pratique : **une carte n'est décrite qu'une fois**. Améliorer le
`CellData` améliore simultanément le pathfinding des unités et la perception
de l'IA (distances, obstacles, bases).

> **Piège** : le monde IA reçoit une **copie** du `MapFrame` au moment de
> `AICreateWorld`. Toute modification de la carte après la création du monde
> (destruction de rocher, terrain dynamique) doit être renvoyée par un
> mécanisme séparé ; le monde IA ne la verra pas tout seul.

---

## 2. Du fichier carte au `MapFrame`

### 2.1 Les deux fichiers

`RGameConsts.Map` (managé) définit les extensions :

| Constante | Valeur | Contenu |
|---|---|---|
| `CellDataExtension` | `.cells.bytes` | grille de navigabilité |
| `HeightExtension` | `.height.bytes` | champ de hauteur |

`MapMeta` les charge via `LoadMapData()` et expose
`ReadOnlySpan<byte> CellData` (champ privé `_cellData`, offset `0x70`).

### 2.2 En-tête binaire

```csharp
namespace Sim;
public struct SimCellDataHeader {
    public int  NumVertsX;  // 0x00
    public int  NumVertsZ;  // 0x04
    public long CellSize;   // 0x08  ← long (8 octets), pas float !
}
```

Trois pièges :

1. **`CellSize` est un `long`** dans l'en-tête, alors que `MapMeta.CellSize` et
   `RegularGridData.CellSize` sont des `float`. Lire l'en-tête comme
   `(int,int,float)` décale tout le reste de 4 octets.
2. Les champs s'appellent `NumVerts` : ce sont des **sommets**, pas des
   cellules. Une grille de `N×M` sommets contient `(N-1)×(M-1)` cellules.
3. Le fichier n'a **pas** de magic/version : c'est un dump brut, produit par
   l'éditeur. Un fichier d'une autre build peut être silencieusement
   incompatible.

### 2.3 Le flag de cellule

```csharp
public enum SimMapCellFlag {
    SimMapCellFlagNone     = 0,
    SimMapCellFlagPathable = 1,
}
```

Le flag est un **bitfield** : `Pathable` est le bit 0. Les autres bits ne sont
pas documentés dans le code managé ; ne pas les interpréter.

### 2.4 Valeurs retail

| `MapMeta` | `GameMode` | `CellSize` | `EdgeAirSpace` | `FOWMinCellsPerMeter` | `FOWMaxSize` | `FOWPadding` |
|---|---|---:|---|---:|---:|---:|
| `RGame1v1_MetaData` | 1 | 0.5 | `(5.5, 28)` | 4 | 256 | 2 |
| `RGame2v2_MetaData` | 1 | 0.5 | `(5.5, 28)` | 4 | 256 | 2 |
| `RGamePlane_MetaData` | ? | 0.5 | `(10, 10)` | ? | ? | ? |
| `RGamePlaneLarge_MetaData` | ? | 0.5 | `(10, 10)` | ? | ? | ? |

`CellSize = 0.5` m est la **résolution de navigation** : chaque cellule fait
50 cm de côté. Une unité de rayon 1 m occupe donc ~4 cellules de large.

`EdgeAirSpace` est un `Vector2` : la marge appliquée entre le bord de la carte
et la zone jouable. Les cartes 1v1/2v2 utilisent `(5.5, 28)` — probablement
`(marge latérale, marge des bases)` ; les cartes de test utilisent `(10, 10)`.
Sémantique exacte **inférée** : c'est le seul champ nommé « air space » et il
varie avec le type de carte.

### 2.5 `MapData` → `MapFrame`

Le type natif `MapData` et le builder sont prouvés par les RTTI de lambdas :

```
.?AV<lambda_1>@?1??UpdateMapFrame@MapFrameBuilder@Uncapped@@QEAAXXZ@W4CellShape@Flatbuffers@4@_K@std@@
.?AV<lambda_2>@?1??UpdateMapFrame@MapFrameBuilder@Uncapped@@QEAAXXZ@I_K@std@@
.?AV<lambda_3>@?1??UpdateMapFrame@MapFrameBuilder@Uncapped@@QEAAXXZ@E_K@std@@
.?AV<lambda_4>@?1??UpdateMapFrame@MapFrameBuilder@Uncapped@@QEAAXXZ@X_KPEAUConvexCorner@Flatbuffers@4@@std@@
.?AV<lambda_5>@?1??UpdateMapFrame@MapFrameBuilder@Uncapped@@QEAAXXZ@I_K@std@@
.?AV<lambda_6>@?1??UpdateMapFrame@MapFrameBuilder@Uncapped@@QEAAXXZ@X_KPEAUEdgeData@Flatbuffers@4@@std@@
```

Lecture : `UpdateMapFrame()` remplit, dans cet ordre, des tableaux de
`CellShape`, d'entiers, de `ConvexCorner` et d'`EdgeData`. C'est **la preuve**
que le `MapFrame` est dérivé de la grille, et non l'inverse.

### 2.6 API runtime

```c
int SimGetMapFrameSize(ulong worldHandle, int* size);
int SimGetMapFrame(ulong worldHandle, byte** dst);   // côté managé : out Byte[]
```

Côté managé (`Simulation.cs`) :

```csharp
public Byte[] SimMapRaw { get; }   // flatbuffer MapFrame sérialisé
public SimMap  SimMap     { get; } // wrapper managé (lecture seule)
```

`SimMap` (managé) n'expose que quatre opérations :

```csharp
public float CellSize { get; }
public Vector2 GetClosestCellCenterTo(Vector2 position);
public Vector2 ClosestContainedPositionTo(Vector2 position);
public bool PositionRadiusWithinBounds(Vector2 position, float radius);
```

C'est l'API à utiliser pour convertir une position monde en cellule, ou pour
vérifier qu'un point de spawn est dans la carte. **Ne pas** refaire ce calcul
à la main : la conversion implique le `Rect` du `MapFrame` et l'origine de la
grille.

---

## 3. Anatomie du `MapFrame`

### 3.1 Vue d'ensemble

```
MapFrame
├─ Rect                  {min.X, min.Y, max.X, max.Y}   bornes monde de la grille
├─ MinObstacleWidth      float
├─ MinObstacleWidthInv   float
├─ GridData              MapGridData
│   ├─ BaseGridData              RegularGridData {CellSize, CellCountX, CellCountY}
│   ├─ CellShapes[]              CellShape        (1 octet / cellule)
│   ├─ CellConnectedComponents[] uint             (1 / cellule)
│   └─ EdgeObstacleMap[]         bool             (1 / arête de cellule)
├─ ConvexCornerData
│   ├─ ConvexCorners[]           ConvexCorner {Apex, DualWedge}
│   └─ CornerConnectedComponent[] uint
└─ MapBoundaryEdges[]            EdgeData {Start, End}
```

Toutes les coordonnées (`Rect`, `Apex`, `EdgeData`) sont en **mètres monde**,
pas en indices de cellule. `Rect` est le seul moyen de retrouver l'indice :
`ix = floor((x - Rect.Min.X) / CellSize)`.

### 3.2 `RegularGridData`

```csharp
CreateRegularGridData(builder, float CellSize, uint CellCountX, uint CellCountY);
```

Structure **inline** (pas une table) : ses trois champs sont dans le corps du
parent, ce qui explique qu'elle soit déclarée `private Struct __p` et non
`Table __p`. Elle ne peut pas être `null` : `MapGridData.BaseGridData` est un
`Nullable<RegularGridData>` côté C#, mais le buffer retail en contient toujours.

### 3.3 `CellShape` — masque 4 bits

```csharp
public enum CellShape {
    OpenCell     = 0,
    OpenMinMax   = 7,
    OpenMaxMax   = 11,
    OpenMaxMin   = 13,
    OpenMinMin   = 14,
    BlockedCell  = 15,
}
```

Les valeurs sont des **masques de 4 bits** ; les noms et les valeurs se
correspondent exactement :

| Valeur | Binaire | Bit clair | Nom | Coin **ouvert** |
|---:|---|---|---|---|
| 0 | `0000` | — | `OpenCell` | cellule entièrement ouverte |
| 7 | `0111` | bit 3 | `OpenMinMax` | `(min X, max Z)` |
| 11 | `1011` | bit 2 | `OpenMaxMax` | `(max X, max Z)` |
| 13 | `1101` | bit 1 | `OpenMaxMin` | `(max X, min Z)` |
| 14 | `1110` | bit 0 | `OpenMinMin` | `(min X, min Z)` |
| 15 | `1111` | — | `BlockedCell` | cellule entièrement bloquée |

Numérotation des bits (déduite de la correspondance ci-dessus) :
`bit0 = (minX,minZ)`, `bit1 = (maxX,minZ)`, `bit2 = (maxX,maxZ)`,
`bit3 = (minX,maxZ)` — sens antihoraire depuis le coin min/min.

Un bit à 1 signifie **« ce coin est bloqué »**. Une cellule partiellement
bloquée ne peut donc laisser qu'**un seul** coin ouvert : c'est une cellule
d'angle convexe, pas un mur fin. C'est exactement ce que produit un obstacle
rasterisé sur une grille de 50 cm : les cellules coupées par le contour d'un
obstacle sont des coins.

> **Preuve** : seules ces 6 valeurs existent dans l'enum, et les 4 valeurs
> intermédiaires sont nommées d'après le coin **ouvert**. Une implémentation
> qui traiterait `CellShape` comme un booléen `0/15` perdrait tous les coins.

### 3.4 `ConvexCorner` et `DualWedge`

```csharp
CreateConvexCorner(builder,
    float apex_X, float apex_Y,
    float dual_wedge_FromNormalAngle,
    float dual_wedge_ToNormalAngle);

CreateDualWedge(builder, float FromNormalAngle, float ToNormalAngle);
```

```
        DualWedge
       ╱‾‾‾‾‾‾‾╲
      ╱  From   To ╲
     ╱      ╲│╱      ╲
    ─────────●─────────  Apex
```

Un coin convexe est un point (`Apex`) accompagné d'un **double wedge** :
l'intervalle angulaire `[FromNormalAngle, ToNormalAngle]` des directions
normales sous lesquelles le coin est « utilisable ». C'est la structure
canonique d'un **graphe de tangence par coins** (*corner graph*) : deux coins
sont connectés si leurs wedges se recouvrent et si le segment qui les relie
ne traverse aucun obstacle.

`CornerConnectedComponent[]` donne, pour chaque coin, l'identifiant de sa
composante connexe. Deux coins de composantes différentes ne peuvent jamais
être reliés : le test est **O(1)** et évite un raycast.

`MinObstacleWidth` / `MinObstacleWidthInv` donnent la largeur du plus petit
obstacle de la carte. En pratique : si le diamètre d'une unité dépasse
`MinObstacleWidth`, elle ne pourra pas emprunter certains goulets ; l'inverse
est précalculé pour éviter une division par cellule dans la boucle chaude.

### 3.5 `EdgeData` et `MapBoundaryEdges`

```csharp
CreateEdgeData(builder, float start_X, float start_Y, float end_X, float end_Y);
```

`MapBoundaryEdges` est la liste des segments du **contour extérieur** de la
carte. Elle est consommée par :

- `MapBoundaryLayer` (RTTI) — le layer de collision des bords ;
- `SystemCollision` — via `BoundaryEdgeComponent` et l'événement
  `EntityBoundaryCollisionEvent` (RTTI) ;
- les raycasts de clearance, pour arrêter un segment au bord.

`MapEdge::EdgeData` est aussi le type élément des collecteurs
`AllHitsCollector<EdgeData>` et `ClosestHitCollector<EdgeData>` : le
`MapRaycaster` renvoie donc des **segments touchés**, pas des triangles.

### 3.6 `EdgeObstacleMap`

Un `bool` par **arête** de cellule (et non par cellule). Sémantique inférée :
`true` = l'arête sépare deux cellules non connectées (obstacle ou bord).
C'est la structure qui permet de répondre à « peut-on passer de la cellule A
à la cellule B ? » sans relire les 8 cellules voisines.

> **Piège d'indexation** : les tableaux `CellShapes` et
> `CellConnectedComponents` sont indexés par cellule
> (`z * CellCountX + x`), tandis que `EdgeObstacleMap` est indexé par arête
> (`CellCountX+1` verticales et `CellCountZ+1` horizontales, ou l'inverse).
> Vérifier `EdgeObstacleMapLength` avant de boucler : il vaut
> `2*CellCountX*CellCountZ + CellCountX + CellCountZ` dans l'hypothèse
> « une booléenne par arête intérieure + bord ».

---

## 4. `PathfindService` — l'algorithme

### 4.1 Ce qui est prouvé

Le constructeur natif a pour signature RTTI :

```
PathfindService::PathfindService(MapData const&, MapRaycaster const&)
```

et il instancie deux `std::function<void()>` (lambdas `lambda_1`, `lambda_2`).
Les types associés au pathfinding sont :

| Symbole | Rôle |
|---|---|
| `MapRaycaster` | lancer de rayons 2D contre les arêtes de la carte |
| `MapEdge::EdgeData` | segment (start, end) |
| `AllHitsCollector<EdgeData>` | collecte **tous** les segments touchés |
| `ClosestHitCollector<EdgeData>` | collecte le **premier** segment touché |
| `ClearanceCollector` | mesure le dégagement (clearance) le long d'un segment |
| `LocalSteeringAnchoredCollector` | variante pour unités ancrées |
| `MapBoundaryLayer` | couche de collision du contour |

Chaînes présentes dans `.rdata` mais **sans référence** dans le binaire
shipé (probablement du debug compilé hors build) :

```
Pathfinding
ResultingPath
TangentVisibility
Cosines
Entries
```

`TangentVisibility` et `Cosines` sont les deux mots qui manquaient pour
trancher : le service ne fait **pas** un A* sur grille, il construit un
**graphe de visibilité tangent**.

### 4.2 Reconstruction de l'algorithme

```
1. Entrée : start (x,z), goal (x,z), rayon de l'agent r.
2. Si start/goal ne sont pas dans une cellule ouverte :
      les projeter sur la cellule ouverte la plus proche (SimMap.
      ClosestContainedPositionTo).
3. Sélectionner les coins convexes dont le DualWedge intersecte le
   cône [start→goal] (test d'angle, d'où « Cosines »).
4. Construire le graphe :
      - arête start ↔ coin  si le segment ne touche aucune arête
        (ClosestHitCollector) et si la clearance ≥ r (ClearanceCollector) ;
      - arête coin ↔ coin   si wedges compatibles, même composante
        connexe, segment libre et clearance ≥ r ;
      - arête coin ↔ goal   idem.
5. Plus court chemin dans le graphe (Dijkstra/A* — non identifié).
6. Lisser : le chemin final est une polyligne de tangentes, pas une
   suite de centres de cellules.
7. Écrire le résultat dans PathStateComponent (waypoints, index courant).
```

Points **inférés** : l'usage exact de `MinObstacleWidthInv` (normalisation de
la clearance ou seuil d'élagage), le critère de sélection des coins
(`Cosines` suggère un test de cône), et l'algorithme de plus court chemin.

Points **prouvés** : les coins ont un apex + wedge (donc le graphe est
angulaire), les raycasts renvoient des segments, les composantes connexes
sont précalculées, et la clearance est mesurée par un collecteur dédié.

### 4.3 Pourquoi pas un A* de grille

Trois faits rendent un A* cellule-par-cellule improbable :

1. aucune chaîne `A*`, `Dijkstra`, `NavMesh`, `OpenSet` ou `ClosedSet` dans
   le binaire (les occurrences de « A* » sont des octets de code) ;
2. `ConvexCorner.DualWedge` n'a **aucune utilité** dans un A* de grille ;
3. `MapRaycaster` + `AllHitsCollector` + `ClearanceCollector` sont des
   primitives de graphe de visibilité, pas de grille.

### 4.4 Conséquences pour l'auteur de carte

- Un couloir plus étroit que `MinObstacleWidth` peut être **declaré
  infranchissable** même s'il paraît large à l'œil.
- Les diagonales sont autorisées (le chemin est une polyligne), donc un
  obstacle en escalier produit un chemin lisse.
- Les coins sont des **points de passage obligés** : placer un décor purement
  visuel (sans collider) ne change pas le chemin ; placer un collider crée
  des coins.

---

## 5. Les systèmes

### 5.1 Position dans la boucle simulation

La boucle `0x18008EA30` enregistre 41 systèmes. Ordre relatif (extrait) :

```
… Height → LabelState → LingerVision → LinkedEntities → Modifier →
OutOfCombat → PathValidation → Pathfind → Pathing → PerformAction → …
```

`Height` précède le pathfinding : les hauteurs sont résolues avant que les
chemins ne soient calculés.

### 5.2 Table des systèmes

Rappel de convention (vérifiée sur `SystemPathfind` et `SystemCollision`) :
le pointeur RTTI pointe sur `COL` ; la vtable réelle commence à `COL+8`.
`vtable[0]` = destructeur, **`vtable[1]` (offset `+8`) = `Step`**, `vtable[2]`
= seconde fonction virtuelle (nom non identifié, quelques octets).

| Système | Taille | Constructeur | Vtable (`COL+8`) | `Step` |
|---|---:|---|---|---|
| `SystemPathValidation` | `0x30` | `0x1800F11A0` | `0x180391030` | `0x1800F1C20` |
| `SystemPathfind` | `0x218` | `0x1800F6170` | `0x1803911C0` | `0x1800F6EB0` |
| `SystemPathing` | `0x38` | `0x1800F8E80` | `0x180391280` | `0x1800F9540` |
| `SystemCollisionFilter` | `0x28` | `0x180178020` | `0x180393568` | `0x180179190` |
| `SystemSpatialClustering` | `0x60` | `0x180191F50` | `0x180393800` | `0x180194450` |
| `SystemAreaModifier` | `0x18` | `0x180143140` | `0x180392AE8` | `0x1801435F0` |
| `SystemEntityVelocity` | `0x18` | `0x18017A6A0` | `0x180393598` | `0x18017AEA0` |
| `SystemLocalSteering` | `0x38` | `0x1801810F0` | `0x1803935D8` | `0x1801898E0` |
| `SystemCircumventObstacles` | `0x20` | `0x180168DE0` | `0x1803932A0` | `0x180169500` |
| `SystemAttackSurround` | `0x30` | `0x180151EC0` | `0x180392C50` | `0x18015B290` |
| `SystemCirclingBehavior` | `0x28` | `0x180160FF0` | `0x180393258` | `0x180168180` |
| `SystemCollision` | `0x1658` | `0x18016CF50` | `0x1803932D8` | `0x180175890` |
| `SystemPositionUpdate` | `0xB0` | `0x18018C8C0` | `0x180393630` | `0x18018E270` |
| `SystemHeight` | ? | ? | `0x180390A38` | `0x1800E8580` |

> **Correction importante** : les tailles `0x28` (Pathfind) et « 9
> sous-systèmes » circulaient dans les notes précédentes. La taille réelle
> vient du site d'allocation (`mov ecx, 0x218` avant l'appel du constructeur
> `0x1800F6170` dans la fonction d'enregistrement `0x180094C25`), et le
> sous-monde en contient **10** (avec `SystemEntityVelocity`). Voir §5.4.

### 5.3 `SystemPathfind::Step` (`0x1800F6EB0`)

Séquence observée (956 instructions désassemblées) :

1. `0x1800F6EEB` : `edx = 0x7BDB80E5` → `0x1800BDF90` = accès au storage
   `PathStateComponent` (hash FNV-1a vérifié) ;
2. construction d'une liste de types avec `0x87D08F8F` (hash **non résolu**,
   probablement une vue multi-composants) via `0x1800233B0` ;
3. `0x1800F8570` ×3 = test d'appartenance à un storage (sparse set) ;
4. `0x1800E7920` ×3 = récupération du composant ;
5. `0x1800F2A10` = parcours d'une plage d'entités (4 octets par élément) ;
6. `0x1800A2320` = `push_back` d'un identifiant dans un vecteur (file de
   requêtes) ;
7. `0x1800C5550` = libération d'un `shared_ptr` (refcount) ;
8. `0x18001F280` / `0x1800233B0` = accès aux vues du registre entt.

Autrement dit : **`Step` collecte les demandes de chemin et les met en file**,
il ne résout pas le chemin lui-même. Le champ `[rsi+0x28]` est le registre.

> Le service de pathfinding est un objet à l'intérieur du `SystemPathfind`
> (`0x218` octets, avec des `std::array` de 4 éléments construites à
> `+0x58`, `+0x158`, `+0x1B8`). Le pointeur exact du `PathfindService` n'a pas
> été identifié ; ne pas coder en dur un offset.

### 5.4 `SystemPathing` et son sous-monde

`SystemPathing::Step` (`0x1800F9540`) est un **gate** : il teste deux vues
résolues :

| Hash | Type | Preuve |
|---:|---|---|
| `0x4FD5B184` | `PositionComponent` | FNV-1a de `"struct Uncapped::PositionComponent"` |
| `0xFC9BDF18` | `VelocityComponent` | FNV-1a de `"struct Uncapped::VelocityComponent"` |

puis il intersecte les deux pools (`0x18001F280`) et exécute le sous-monde.

Le constructeur `0x1800F8E80` (corps à `0x1800F9100`) enregistre **10**
systèmes, dans cet ordre exact (taille allouée → constructeur) :

| # | Système | Taille | Constructeur |
|---:|---|---:|---|
| 1 | `SystemCollisionFilter` | `0x28` | `0x180178020` |
| 2 | `SystemSpatialClustering` | `0x60` | `0x180191F50` |
| 3 | `SystemAreaModifier` | `0x18` | `0x180143140` |
| 4 | `SystemEntityVelocity` | `0x18` | `0x18017A6A0` |
| 5 | `SystemLocalSteering` | `0x38` | `0x1801810F0` |
| 6 | `SystemCircumventObstacles` | `0x20` | `0x180168DE0` |
| 7 | `SystemAttackSurround` | `0x30` | `0x180151EC0` |
| 8 | `SystemCirclingBehavior` | `0x28` | `0x180160FF0` |
| 9 | `SystemCollision` | `0x1658` | `0x18016CF50` |
| 10 | `SystemPositionUpdate` | `0xB0` | `0x18018C8C0` |

**Lecture du pipeline** :

```
Velocity (intégration)
   → CollisionFilter (qui peut en pousser qui)
   → SpatialClustering (regroupement spatial)
   → AreaModifier (modificateurs de zone : ralentissement, etc.)
   → EntityVelocity (vitesse effective)
   → LocalSteering (évitement local)
   → CircumventObstacles (contournement)
   → AttackSurround (encerclement)
   → CirclingBehavior (orbite)
   → Collision (résolution des contacts)
   → PositionUpdate (écriture des positions)
```

L'ordre n'est pas décoratif : `SystemEntityVelocity` **précède**
`SystemLocalSteering`, qui **précède** `SystemCollision` et
`SystemPositionUpdate`. Une unité dont la vitesse est modifiée après le
steering ne sera pas correctement évitée.

### 5.5 `SystemPathValidation::Step` (`0x1800F1C20`)

Six appels directs, tous de la forme « tableau de composants indexé par
entité » :

| Helper | Champ de base | Taille d'élément |
|---|---|---|
| `0x1800F0FA0` | `+0x20` | 4 octets |
| `0x1800F0BA0` | `+0x20` | 4 |
| `0x1800EFE10` | `+0x18` | 4 |
| `0x1800F0180` | `+0x10` | 4 |
| `0x1800F04E0` | `+0x08` | 4 |
| `0x1800F0840` | `+0x00` | 4 |

Chaque helper fait `end - begin` puis `sar 2` (division par 4) : les six
storages contiennent des **identifiants 32 bits**. `SystemPathValidation`
vérifie donc la cohérence de six composants pour chaque entité avant de
laisser passer le chemin (typiquement : chemin existant, destination
atteignable, pas d'obstacle, pas de bord).

> **Conséquence** : un `PathStateComponent` orphelin (entité détruite,
> composant non retiré) est détecté ici et purgé. Si vous ajoutez un
> composant de chemin, ajoutez-le aussi à cette validation.

### 5.6 `SystemHeight` (`0x1800E8580`)

`Height` lit `0x1800E7920` (accès composant), `0x1800E76B0`/`0x1800E7C80`/
`0x1800E7A50` (helpers de hauteur), et `0x18004F350`. Il s'exécute **avant**
`Pathfind` : la coordonnée Y est résolue avant le calcul 2D. Le champ
`.height.bytes` de la carte est la source ; `SystemPositionUpdate` écrit
ensuite `PositionComponent.Y`.

> Le pathfinding est **2D** (X/Z). La hauteur ne change pas le chemin, elle
> ne fait que plaquer les waypoints sur le sol.

---

## 6. Composants

### 6.1 Composants prouvés par RTTI

| Composant | Hash entt | Rôle |
|---|---:|---|
| `PathStateComponent` | `0x7BDB80E5` | état du chemin (waypoints, index, statut) |
| `DestinationComponent` | `0x2E6DBF31` | destination demandée |
| `MovementIntentionComponent` | `0xFB2A2048` | intention de mouvement (vecteur, mode) |
| `MovementComponent` | ? | paramètres de déplacement (vitesse, accélération) |
| `FootprintComponent` | ? | empreinte au sol (rayon / forme) |
| `CollisionComponent` | ? | forme de collision |
| `CollisionFilterComponent` | ? | masque « qui collisionne qui » |
| `BoundaryEdgeComponent` | ? | appartenance au bord de carte |
| `HQPathComponent` | ? | chemin spécial QG (grande taille) |
| `WaypointComponent` | ? | waypoint courant |
| `LocalSteeringComponent` | ? | paramètres de steering local |
| `CircumventPathRequestComponent` | ? | demande de contournement |
| `UsingCircumventPathComponent` | ? | marqueur « contournement actif » |
| `BypassSpatialHashComponent` | ? | exclut l'entité du hash spatial |
| `BypassReclusteringComponent` | ? | exclut du reclustering |
| `ClusterComponent` | `0x52AA3BF7` | cluster d'unités |
| `SpatialClusterComponent` | ? | cluster spatial |
| `VisibilityComponent` | ? | visibilité (FOW) |

Les hashs manquants sont calculables : `FNV-1a 32` de
`"struct Uncapped::<Nom>"`. Exemple vérifié :

```python
def entt_hash(name):
    h = 0x811c9dc5
    for c in f"struct Uncapped::{name}".encode():
        h = ((h ^ c) * 0x01000193) & 0xFFFFFFFF
    return h
```

### 6.2 Hashs non résolus

| Hash | Contexte | Hypothèse |
|---:|---|---|
| `0x87D08F8F` | `SystemPathfind::Step` | vue multi-composants (pas un nom de composant) |

### 6.3 Le cas `FootprintComponent` vs `UnitRadius`

Deux rayons coexistent :

- `UnitDefinition.UnitRadius` / `EntityConfig.UnitRadius` — rayon de
  **sélection et de données** (voir `../HDRP/04_unites_et_donnees.md`) ;
- `FootprintComponent` — rayon effectif utilisé par le pathfinding et les
  collisions.

Ils sont initialisés à partir de la même valeur mais **ne sont pas
synchronisés** : un buff de taille (`AreaModifier`, `ScaleModifier`) doit
mettre à jour le footprint, pas seulement le visuel. Sinon l'unité « rentre »
dans les murs visuellement.

---

## 7. Réglages et paramètres

| Paramètre | Où | Effet |
|---|---|---|
| `CellSize` | `MapMeta` + `SimCellDataHeader` + `RegularGridData` | résolution de navigation ; **doit être identique aux trois** |
| `EdgeAirSpace` | `MapMeta` | marge de bord |
| `MinObstacleWidth` | calculé par `MapFrameBuilder` | goulet minimal franchissable |
| `MinObstacleWidthInv` | idem | inverse précalculé |
| `FootprintComponent` | runtime | rayon de navigation de l'unité |
| `CollisionFilterComponent` | runtime | qui pousse qui |
| `AIManager` | `RGameConsts.AIUpdateSimFrameRateMS = 250` | fréquence de mise à jour IA (pas le pathfinding) |
| `GameServerIntegration.DefaultSimTickRate` | `20` (50 ms) | pas de simulation |

> `CellSize` est dupliqué dans `MapMeta` (authoring), `SimCellDataHeader`
> (fichier) et `RegularGridData` (flatbuffer). Une incohérence produit des
> chemins décalés d'un demi-cellule — un bug visuellement « flou » très
> difficile à diagnostiquer.

---

## 8. Recettes

### 8.1 Créer une carte jouable

1. Partir d'une scène `RGame1v1` / `RGame2v2` et de son `MapMeta`.
2. Dessiner le terrain **sur la grille de 0,5 m** : un obstacle doit
   s'aligner sur les bords de cellules, sinon il génère des `CellShape`
   partiels inutiles (et donc des coins) le long de son contour.
3. Laisser au moins `MinObstacleWidth` (≈ 2–3 m sur les cartes retail) entre
   deux obstacles pour que les unités puissent passer.
4. Vérifier `EdgeAirSpace` : les bords de la carte doivent laisser la marge
   prévue, sinon les unités spawnées près du bord sont projetées.
5. Régénérer `.cells.bytes` et `.height.bytes` via l'outil éditeur.
6. Contrôler au runtime : `Simulation.SimMap.CellSize == MapMeta.CellSize`.

### 8.2 Ajouter une unité qui se déplace

1. Renseigner `UnitRadius` dans `UnitDefinition` / `EntityConfig`.
2. Vérifier que l'unité reçoit bien `FootprintComponent`,
   `CollisionComponent`, `MovementComponent` et `PathStateComponent` à
   l'initialisation (`SystemEntityInitialization`).
3. Si l'unité est **ancrée** (bâtiment, tourelle), ajouter
   `CollisionFilterComponent` avec un filtre statique et
   `BypassSpatialHashComponent` si elle ne doit jamais être poussée.
4. Si l'unité vole, elle ne doit **pas** recevoir de `PathStateComponent`
   (le pathfinding est 2D sol) ; utiliser `MovementIntentionComponent` seul.
5. Tester un déplacement forcé vers un coin de la carte : le chemin doit
   s'arrêter à `EdgeAirSpace`, pas sortir du `Rect`.

### 8.3 Déboguer un chemin

| Symptôme | Cause probable | Vérification |
|---|---|---|
| l'unité ne bouge pas | pas de `PathStateComponent` ou `Step` en file | `Pathfind` tourne-t-il ? |
| chemin en ligne droite à travers un mur | obstacle sans collider | `MapFrame.MinObstacleWidth`, `CellShape` |
| l'unité vibre sur place | `LocalSteering` + `Collision` en conflit | rayon > demi-couloir |
| l'unité traverse ses alliés | `CollisionFilterComponent` trop permissif | masque de collision |
| chemin décalé d'un demi-mètre | `CellSize` incohérent | les trois copies |
| unité bloquée dans un goulet | `MinObstacleWidth` > diamètre | réduire le rayon ou élargir |

### 8.4 Ajouter un mode de déplacement

Il n'existe **pas** de champ « type de pathfinding » dans les données. Les
modes retail sont obtenus par **composition de composants** :

- **sol** : `PathStateComponent` + `FootprintComponent` + `CollisionComponent` ;
- **vol** : pas de `PathStateComponent`, `MovementIntentionComponent` seul ;
- **ancré** : `CollisionFilterComponent` statique +
  `BypassSpatialHashComponent` ;
- **contournement** : `CircumventPathRequestComponent` +
  `UsingCircumventPathComponent` (gérés par `SystemCircumventObstacles`).

Ajouter un mode = ajouter/retirer ces composants à l'initialisation, pas
modifier le pathfinding.

---

## 9. Preuves vs inférences

| Affirmation | Niveau |
|---|---|
| `MapFrame` contient grille + coins convexes + arêtes de bord | **prouvé** (schéma flatbuffer) |
| `ConvexCorner` = `Apex` + `DualWedge{From,To}` | **prouvé** (schéma) |
| `CellShape` est un masque 4 bits nommé par coin ouvert | **prouvé** (enum + cohérence nom/valeur) |
| `UpdateMapFrame` produit `CellShape`, `ConvexCorner`, `EdgeData` | **prouvé** (RTTI des lambdas) |
| `PathfindService` prend `MapData` + `MapRaycaster` | **prouvé** (RTTI) |
| Le pathfinding est un graphe de tangence, pas un A* de grille | **reconstruction** (très étayée) |
| Le chemin est lissé (polyligne) | **reconstruction** |
| `MinObstacleWidth` = largeur du plus petit goulet | **inféré** (nom + usage) |
| `EdgeObstacleMap` = booléen par arête | **inféré** (nom) |
| `SystemPathfind::Step` met les requêtes en file | **prouvé** (décompilation) |
| Ordre des 10 sous-systèmes | **prouvé** (constructeur) |
| `0x87D08F8F` = vue multi-composants | **inféré** |

---

## 10. Pièges

1. **Ne jamais compter les cellules avec `NumVertsX * NumVertsZ`.**
   C'est `(N-1)*(M-1)`.
2. **`SimCellDataHeader.CellSize` est un `long`.** Un `float` décale tout.
3. **La vtable commence à `COL+8`, pas à `COL`.** Les anciennes notes
   listaient `COL` ; `Step` est `vtable[1]`.
4. **`SystemPathfind` fait `0x218` octets**, pas `0x28`. Un override qui
   suppose 40 octets écrase la mémoire.
5. **Le sous-monde physique contient 10 systèmes**, pas 9.
6. **`PathStateComponent` n'est pas un chemin de grille.** Ce sont des
   waypoints monde ; ne pas les convertir en indices de cellule.
7. **Les coins convexes sont la seule source de waypoints intermédiaires.**
   Un obstacle parfaitement aligné sur la grille sans cellule partielle ne
   produit aucun coin.
8. **Le monde IA ne voit pas les changements de carte après
   `AICreateWorld`.**
9. **Le pathfinding ignore Y.** Une unité au sol et une unité en vol peuvent
   avoir le même chemin 2D.
10. **`MinObstacleWidth` peut être supérieur au diamètre visuel du couloir.**
    Toujours tester avec le rayon réel de l'unité la plus grosse.

Voir [05_collisions.md](05_collisions.md) pour la résolution des contacts,
et [08_echecs_et_pieges.md](08_echecs_et_pieges.md) pour les pièges de
mesure.
