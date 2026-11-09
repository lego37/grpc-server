# 04 — Pathfinding, grille de navigation et steering

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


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
- décompilation des constructeurs, des `Step`, du graphe (`0x18013D1C0`), du
  solveur A\* (`0x180136F60`) et du worker (`0x18009FBB0`) — adresses absolues,
  base `0x180000000`.

**Niveau global** : la **structure des données**, l'**ordonnancement** et
l'**algorithme de recherche** sont **prouvés** : le solveur `0x180136F60` est
un A\* (coût, heuristique euclidienne, tas min, ensemble fermé) exécuté sur un
graphe de coins préconstruit (§4). Le binaire ne contient aucun symbole
`A*`/`Dijkstra`/`NavMesh` : la preuve vient du code, pas des noms. Restent
**limites** la sémantique exacte des seuils d'arête et la **dérivation client**
grille → normales (l'export native → flatbuffer est localisé en `0x180017470` ;
le natif travaille depuis `CellData`, cf. §3.4). L'indexation est un simple
tableau trié par état source
(§4.2), pas un index spatial de chunks.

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

> **Preuve (résolu)** : le client **ne lit pas** `.height.bytes`.
> `MapMeta.LoadMapData` (RVA `0x3DBF660`) **génère** `_cellData` depuis
> `PathfindTexture` (`GetPixel` + `BinaryWriter`) ; il n'existe **aucun champ
> hauteur** dans `MapMeta` (seul `_cellData` à `+0x70`). `HeightExtension` est
> une constante d'**outil éditeur** (`RGameConsts.HeightExtension`), et
> `SystemHeight` reçoit sa hauteur d'un composant runtime (`0xBBFF0DB`), pas de
> ce fichier. Voir `09_etat_et_limites.md` §7.2.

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

> **Génération prouvée** : `MapMeta.LoadMapData` (RVA `0x3DBF660`) écrit ce
> header via `ToBytes<SimCellDataHeader>` ; `CellSize` y est converti en
> **Q32.32** (`float * 2^32`, constante `4294967296.0`) — donc `0.5` devient
> `0x0000000080000000`. Les cellules sont ensuite produites une par une depuis
> `PathfindTexture.GetPixel(x, z)` (canal → `SimMapCellFlag`, bit 0 =
> `Pathable`).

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

`EdgeAirSpace` est un `Vector2` de `MapMeta` (`+0x58`) : les cartes 1v1/2v2
utilisent `(5.5, 28)`, les cartes de test `(10, 10)`. **Preuve runtime/statique** :
il est **absent du protobuf `MapConfig`** (qui ne porte que `AssetRuntimeKey`,
`DisplayName`, `CheckSum`, `CellData`, `Alliances`), donc il **n'est pas
consommé par la simulation native** ; c'est un paramètre d'authoring
managé/éditeur (cadrage, spawn, caméra). L'interprétation « marge entre le bord
et la zone jouable » reste **limite** et sans effet sur la physique.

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

Lecture : les six lambdas sont des **visiteurs de sérialisation** ;
`MapFrameBuilder::UpdateMapFrame()` lit le `MapData` **natif** et écrit le
flatbuffer `MapFrame` (dans l'ordre : `CellShape`, entiers, `ConvexCorner`,
`EdgeData`). C'est **la preuve** que le `MapFrame` est dérivé de la grille, et
non l'inverse. Le **loader** (grille → `MapData` natif) est localisé dans la
chaîne de création du monde : `SimCreateWorld` (`0x18000EF80`) parse le
protobuf `GameData` (dont `MapConfig.CellData`), `0x180033120` construit le
monde et `0x180041690` initialise le `PathfindService` (`0x18009E3D0`) à partir
du `MapData` ainsi produit (`0x180040F30` = move-ctor du `MapData`). L'entrée
authorée est la **grille** ; l'extraction exacte des coins (apex + 2 normales)
est interne et **n'est pas un paramètre d'authoring** (aucune config ne
l'expose) ; cf. §3.4 pour l'export `ConvexCorner`.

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

**Représentation runtime (prouvée)** : le flatbuffer stocke deux angles, mais
`MapData` et le graphe runtime stockent deux **normales** `Vec2` en `Fixed`
(Q32.32). Un nœud runtime fait `0x30` octets : `Apex` en `+0x00`, normale 1 en
`+0x10`, normale 2 en `+0x20` (§4.2). Le wedge est donc l'intersection de deux
demi-plans ; il n'est jamais reconstruit par `cos`/`acos` au moment du test.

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
  `EntityBoundaryCollisionEvent` (hash `0xF6F10D6B`, payload `{ Entity }`,
  voir [05_collisions.md](05_collisions.md) §5) ;
- les raycasts de clearance, pour arrêter un segment au bord.

`MapEdge::EdgeData` est aussi le type élément des collecteurs
`AllHitsCollector<EdgeData>` et `ClosestHitCollector<EdgeData>` : le
`MapRaycaster` renvoie donc des **segments touchés**, pas des triangles.

### 3.6 `EdgeObstacleMap`

Un `bool` par **arête** de cellule (et non par cellule). Sémantique limite :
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

### 4.1 Le service et son graphe

`PathfindService` est un objet de **`0x388` octets**, alloué en `0x180041C97`
(`mov ecx, 0x388`) et construit par `0x18009E3D0`. Sa signature RTTI est
`PathfindService::PathfindService(MapData const&, MapRaycaster const&)` ; il
instancie deux `std::function<void()>` (lambdas `lambda_1`, `lambda_2`).

Disposition observée :

| Offset | Contenu |
|---:|---|
| `+0x000` | objet partagé de `0x90` octets : **graphe préconstruit** (constructeur `0x18009E280`) |
| `+0x008` | `MapRaycaster*` |
| `+0x0D8` | booléen d'état (la zone `+0x000..+0x108` est remise à zéro) |
| `+0x110` | pool de travail |
| `+0x1D0` | second pool de travail |
| `+0x200` | `tf::Executor` (constructeur `0x18033D65C`) |
| `+0x250` | file de requêtes de chemin (`0x38` octets par élément) |
| `+0x268`, `+0x368` | objets de travail (rôle limite) |

Le graphe est construit **une seule fois**, à la construction du service :
`0x18013D1C0(MapData+0x80, MapRaycaster*)` est appelé en `0x18009E5C1`.
`MapData+0x80` est le tableau de coins déjà converti en représentation
runtime ; le `MapRaycaster` valide les arêtes.

> **Conséquence** : le graphe ne se met pas à jour tout seul. Modifier la
> carte après la création du monde impose de recréer le `PathfindService`,
> donc le monde.

Types RTTI associés :

| Symbole | Rôle |
|---|---|
| `MapRaycaster` | lancer de rayons 2D contre les arêtes de la carte |
| `MapEdge::EdgeData` | segment (start, end) |
| `AllHitsCollector<EdgeData>` | collecte **tous** les segments touchés |
| `ClosestHitCollector<EdgeData>` | collecte le **premier** segment touché |
| `ClearanceCollector` | mesure le dégagement (clearance) le long d'un segment |
| `LocalSteeringAnchoredCollector` | variante pour unités ancrées |
| `MapBoundaryLayer` | couche de collision du contour |

Chaînes présentes dans `.rdata` mais référencées par **aucune** instruction :
`Pathfinding`, `ResultingPath`, `TangentVisibility`, `Cosines`, `Entries`.
Elles proviennent d'une version antérieure du service : le solveur livré ne
teste pas de cosinus, il fait de l'algèbre linéaire sur des normales (§4.2).

### 4.2 Le graphe : nœuds, arêtes, index

**Nœud = `0x30` octets**, copié tel quel par le **bloc** `0x18013D3D0`
(à l'intérieur de `0x18013D1C0`, trois `movups`) depuis un tableau source de
stride `0x30`. Le lien exact de ce tableau avec `MapData+0x80` est **limite** :
`0x18013D3D0` n'est pas une fonction à part entière.

| Offset | Type | Contenu |
|---:|---|---|
| `+0x00` | `Vec2` | `Apex` (position du coin) |
| `+0x10` | `Vec2` | normale du bord 1 du wedge |
| `+0x20` | `Vec2` | normale du bord 2 du wedge |

`fmath::Fixed` fait 8 octets (Q32.32) ; un `Vec2` en fait donc 16, et les
trois vecteurs remplissent exactement `0x30`.

Le flatbuffer stocke deux scalaires (`DualWedge.FromNormalAngle`,
`ToNormalAngle`) ; le runtime conserve deux **normales**. La conversion
**native → flatbuffer** est localisée en `0x180017470` (lambda_4 de
`MapFrameBuilder::UpdateMapFrame`) : elle lit les six `Fixed` du nœud et écrit
quatre `float` `{Apex.x, Apex.y, n1.y, n2.y}` via `0x180015610`
(`Fixed → float`, multiplication par `2^-32`). Les composantes **X** des
normales ne sont **pas** exportées : le flatbuffer ne transporte donc que leur
composante **Y** (le sinus de l'angle), pas la normale complète.
**La conversion inverse n'existe pas côté natif** : `SimCreateWorld` parse le
protobuf `game_pb::GameData` et `MapConfig` ne transporte que `CellData` (octets
de grille), pas d'angles. Le `MapData` natif dérive donc ses nœuds de la
**grille** ; le flatbuffer `MapFrame` est une sérialisation **client**.

Preuve du sens de lecture : `0x18013F500` calcule `(P_B − P_A)·N` et teste le
signe avec `0x180014660` (`setg`), c'est-à-dire « du bon côté de la normale ».
Ses deux paramètres `char` sont des **indicateurs de côté** (`-1/0/1`) qui
sélectionnent la normale testée pour l'origine et la destination ; la fonction
est donc un **test de visibilité de segment** (`0x180139A80`), sans `cos`,
`acos` ni raycast.

**Arête = `0x28` octets** ; le tableau est trié par `+0x00` (source) et
`0x18013A380` n'est qu'une insertion générique de vecteur :

| Offset | Type | Contenu | Niveau |
|---:|---|---|---|
| `+0x00` | `u32` | état source (clé du tri) | prouvé (`equal_range`) |
| `+0x04` | `u32` | état destination | prouvé (recherche de l'état) |
| `+0x08` | `Fixed` | **longueur** : distance entre les apex source et destination | **prouvé runtime** (5106/5106) |
| `+0x10` | `Fixed` | **`dot(dir, n1(src))`** (`dir` = direction unitaire src→dst) | **prouvé runtime** (5106/5106) |
| `+0x18` | `Fixed` | **`dot(dir, n1(dst))`** | **prouvé runtime** (5106/5106) |
| `+0x20` | `u32` | **id du coin (nœud) de destination** | **prouvé runtime** (5106/5106) ; non lu par l'A\* |
| `+0x24` | `u32` | non écrit par l'insert (padding résiduel) | **prouvé runtime** |

Mesures **runtime** (Frida, carte retail) : **5106 arêtes**, **786 états** de
recherche répartis sur **13 coins** (nœuds `2..14`). Chaque **état** porte un
enregistrement de `0x30` o (apex + deux normales **unitaires** quantifiées sur
les 8 octants, `n2 = n1 + 45°`). Les `src`/`dst` d'arête sont des **ids
d'état** ; le champ `+0x20` donne le **coin** de l'état destination, via la
table `0xC` `{coin, état_de_base, nombre}`. L'arête est toujours à 90–135° de
`n1(src)` et de `n1(dst)`.

Le champ `+0x10` n'est pas un simple filtre par arête : il est comparé au
champ `+0x18` de l'**état courant**. Si `état+0x18 < seuil`, `0x1801354D0`
**retourne immédiatement** et abandonne les arêtes restantes de la plage
(`0x180014640`, `setl`). Le champ `+0x18` est ensuite recopié dans l'état
successeur `+0x18`. Les arêtes d'une plage (même source) sont **(limite native)**
triées par seuil décroissant : c'est la condition de sûreté du `return`.

L'interprétation géométrique est maintenant **prouvée** : `+0x10` et `+0x18`
sont des **cosinus** (`dot(dir, n1)`). La contrainte
`état+0x18 < arête+0x10` est donc une **continuité angulaire de wedge** le long
du chemin (le cosinus entrant doit rester ≥ le cosinus sortant), et **non** une
clearance. L'ancienne hypothèse « clearance » est **abandonnée**.

**Index d'adjacence** : le tableau d'arêtes est trié par `+0x00` (état
source). `0x18013C780` est un `equal_range` (lower_bound + upper_bound) sur ce
tableau (stride `0x28`) : il renvoie la plage `[début, fin)` des arêtes dont la
source est l'état courant. Il n'y a **pas** d'index spatial de chunks ici.

La structure `0xC` (`{u32 nœud, u32 état_de_base, u32 nombre}`) est une table
**nœud → états** utilisée par `0x18013CFD0` (plusieurs états par coin, un par
côté de wedge), et non un index de chunks.

### 4.3 Le solveur : un A* prouvé

Point d'entrée `0x180136F60` (thunk `0x18013F7C0`), initialisation
`0x18013CFD0`, boucle principale `0x180138BC0`, relaxation `0x1801354D0`.
Le worker `0x18009FBB0` traite les requêtes de pathfinding (le lien direct
worker → file `+0x250` → solveur est **limite**).

**État de recherche d'un nœud = `0x28` octets** :

| Offset | Type | Contenu |
|---:|---|---|
| `+0x00` | `u32` | identifiant d'état (nœud + variante) |
| `+0x04` | `u32` | identifiant du parent (`0xFFFFFFFF` = racine) |
| `+0x08` | `Fixed` | `g` — coût depuis le départ |
| `+0x10` | `Fixed` | `h` — heuristique |
| `+0x18` | `Fixed` | valeur transportée (recopiée de l'arête `+0x18`) |
| `+0x20` | `u32` | identifiant du nœud (coin) |
| `+0x24` | `u8` | drapeau copié depuis l'état parent |
| `+0x25` | `u8` | drapeaux ; le masque `0x18` est testé avant la decrease-key |

`0x18013CFD0` crée **plusieurs états par nœud** : il lit un tableau
`{u32 nœud, u32 état_de_base, u32 nombre}` à `param_1+0x18` et initialise
`nombre` états consécutifs. `g`, `h` et la valeur transportée sont initialisés
au sentinelle `0x7FFFFFFF_FFFFFFFF` (« infini »). C'est ce qui permet de
représenter plusieurs côtés de wedge pour un même coin.

**Précision runtime** : le champ `+0x24` est **non initialisé** à la création
(la variable `local_34` de `0x18013CFD0` n'est jamais affectée) ; il ne reçoit
une valeur que lors de la relaxation (recopie depuis l'état parent) ou de
l'insertion dans le tas. Les `185`/`186` observés sur les états non visités sont
donc du **résidu mémoire**, pas une donnée.

`+0x25` : les **deux branches d'insertion** de `0x180138BC0` initialisent la
valeur à `0` puis font `|= 1` — le **bit 0 = « état présent dans le tas »**.
Un scan exhaustif des écritures byte/word/dword à `+0x24`/`+0x25` dans la zone
A\* ne trouve que : l'initialisation `= 0` (`0x18013D18E`), l'insertion
`0` puis `|= 1`, et des **copies** d'état (`0x180139570`, `0x180139A19`,
`0x18013A8CE`, …). **Aucun site de la retail ne pose les bits `3`-`4`** : le test
`(état[+0x25] & 0x18) == 0` qui garde la decrease-key dans `0x1801354D0` est
donc **toujours vrai** en pratique — une **garde héritée/inutilisée**, pas un
marqueur de fermeture actif. `+0x24`, lui, est bien recopié depuis l'état parent
(`0x180135414`, `0x180135714`).

Déroulement :

1. **Test du segment direct** start→goal : deux appels à `0x180014980`, qui
   compare deux `Fixed` avec une tolérance de `0x40000` (1/16384 en Q32.32).
   Si le trajet direct est accepté, le graphe n'est pas exploré.
   *(L'interprétation « segment direct accepté » est l'explication la plus
   simple de ces deux appels ; elle n'est pas prouvée instruction par
   instruction.)*
2. `0x18013CFD0` initialise la table d'états, le tas et le bitset de visités.
3. `0x180138BC0` extrait le minimum du tas, marque le nœud visité (`bts` sur
   `[out+0x30]`) et relaxe toutes les arêtes de sa plage.
4. `0x1801354D0` (relaxation) :
   - `g' = g(parent) + arête[+0x08]` ;
   - rejet si `g' >= g(destination)` (aucune amélioration) ;
   - si `état_courant+0x18 < arête[+0x10]`, la relaxation **retourne** et
     abandonne le reste de la plage (seuil non satisfait ; arêtes triées par
     seuil décroissant) ;
   - `h = sqrt((x_dst − x_goal)² + (y_dst − y_goal)²)` via `0x1800155C0`
     (racine `Fixed`, `0x1800154E0`), calculé sur les `Apex` : heuristique
     **euclidienne**, pas Manhattan ;
   - `f = g' + h` ;
   - écriture du parent, de `g`, de `h` et de la valeur transportée, puis
     insertion ou **decrease-key** dans le tas binaire min
     (`0x18013FAA0` / `0x18013FB20`, clés `qword`, identifiants `u32`).
5. Le résultat est une liste de **waypoints de `0x18` octets** :
   `{Fixed x, Fixed y, u16 drapeaux}` (deux `qword` + un `u16`, aligné sur
   `0x18`). `0x18009C960` les copie dans le `PathStateComponent`
   (`0x7BDB80E5`).

**Conclusion** : coût `g`, heuristique `h` euclidienne, `f = g + h`, tas min
avec decrease-key, ensemble fermé — c'est un A\* classique. Mais il s'exécute
sur un **graphe de coins préconstruit**, pas sur la grille de cellules. Les
arêtes portent un coût et une contrainte de dégagement ; la grille ne sert
qu'à construire le graphe et à répondre aux raycasts.

### 4.4 Points résolus

- ~~formule de la clé d'index de chunks~~ : **résolu** — pas d'index de chunks ;
  `0x18013C780` = `equal_range` sur les arêtes triées par état source ;
- ~~interprétation « clearance » de `+0x10`/`+0x18`~~ : **résolu runtime** —
  cosinus `dot(dir, n1(src))` / `dot(dir, n1(dst))` ;
- ~~champs de 2 bits de l'arête `+0x20`~~ : **résolu runtime** — id du coin de
  destination (5106/5106) ;
- ~~bits de drapeaux d'état~~ : `+0x25` bit 0 = « présent dans le tas » ; bits
  `3`-`4` **jamais posés** (scan exhaustif) ; `+0x24` recopié du parent (§4.3) ;
- ~~deux `char` de `0x18013F500`~~ : **résolu** — indicateurs de côté
  (`-1/0/1`) sélectionnant la normale du wedge ; la fonction est un **test de
  visibilité de segment** (via `0x180139A80`) ;
- ~~conversion inverse flatbuffer → runtime~~ : **résolu** — le natif dérive ses
  nœuds de `MapConfig.CellData` ; le flatbuffer est une sérialisation client
  (§2.5) ;
- ~~usage de `MinObstacleWidthInv`~~ : **résolu** — champ **exporté** par
  `MapFrameBuilder` (calculé depuis le graphe), **aucun lecteur** dans le code
  managé ni dans le solveur natif : ce n'est pas un paramètre d'élagage ;
- ~~projection start/goal hors cellule~~ : **résolu** —
  `ClosestContainedPositionTo` est une API **managée** (`SimMap`), sans appel
  dans le solveur natif (qui travaille sur les coins), donc hors du chemin natif.

### 4.5 Pourquoi ce n'est pas un A* de grille

Le solveur **est** un A\*, mais la grille n'est pas son espace de recherche :

1. les nœuds sont des **coins convexes** (apex + deux normales), pas des
   cellules ;
2. les arêtes sont **précalculées** et indexées par état source (tableau trié,
   `0x18013C780`), pas générées à la volée entre cellules voisines ;
3. `ConvexCorner.DualWedge` n'a aucune utilité dans un A\* de grille ;
4. `MapRaycaster` + `AllHitsCollector` + `ClearanceCollector` sont des
   primitives de visibilité, utilisées à la construction du graphe.

La grille (`CellShape`, `EdgeObstacleMap`, `CellConnectedComponents`) sert à
**décider où sont les coins et quelles arêtes sont valides**, pas à déplacer
l'agent cellule par cellule.

### 4.6 Conséquences pour l'auteur de carte

- Un couloir peut être **déclaré infranchissable** même s'il paraît large à
  l'œil : le seuil effectif vient des **flags de cellule** (`Pathable`) et du
  rayon de l'unité, pas d'un champ du solveur. `MinObstacleWidth` n'est qu'un
  descripteur **exporté** (aucun lecteur runtime).
- Les diagonales sont autorisées : le chemin est une polyligne d'arêtes, donc
  un obstacle en escalier produit un trajet lissé.
- Les coins sont des **points de passage obligés** : un décor purement visuel
  (sans collider) ne change pas le chemin ; un collider crée des coins.
- Un coin dont le wedge est mal orienté peut rendre une arête théoriquement
  valide inutilisable : le test est un test de demi-plan, pas un simple
  « segment libre ».

---

## 5. Les systèmes

> Comportement détaillé et réimplémentation : [`fonctions/`](fonctions/README.md)
> (une fiche par système : rôle, entrées/sorties, algorithme, pseudo-code).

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
= **checksum d'état** (appelle `0x1801697B0`, FNV-1a sur les composants).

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
2. accès au `ClassPool<std::vector<Entity>>` par la clé `0x87D08F8F`
   (`entt::dense_map`) via `0x1800233B0` ; voir §6.2 ;
3. `0x1800F8570` ×3 = test d'appartenance à un storage (sparse set) ;
4. `0x1800E7920` ×3 = récupération du composant ;
5. `0x1800F2A10` = parcours d'une plage d'entités (4 octets par élément) ;
6. `0x1800A2320` = `push_back` d'un identifiant dans un vecteur (file de
   requêtes) ;
7. `0x1800C5550` = libération d'un `shared_ptr` (refcount) ;
8. `0x18001F280` / `0x1800233B0` = accès aux vues du registre entt.

Autrement dit : **`Step` collecte les demandes de chemin et les met en file**,
il ne résout pas le chemin lui-même. Le champ `[rsi+0x28]` est le registre.

> Le `PathfindService` est stocké dans `SystemPathfind` à **`+0x18`** : le
> constructeur `0x1800F6170` y écrit `dep[0xC0]`. C'est un pointeur vers
> l'objet de `0x388` octets décrit en §4.1. Les autres champs mappés sont
> `[+0x10] = dep[0x00]`, `[+0x20] = dep[0x28]` (executor taskflow),
> `[+0x28] = dep[0x18]` et `[+0x30] = dep[0xF0]`. Les `std::array` de 4
> éléments sont à `+0x58`, `+0x158` et `+0x1B8` ; ne pas coder en dur un
> offset sans revérifier la build.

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
| `MovementComponent` | `0x2819A1FA` | paramètres de déplacement (vitesse, accélération) |
| `FootprintComponent` | `0x0BC75F94` | empreinte au sol (rayon / forme) |
| `CollisionComponent` | `0x6F37CC7D` | forme de collision |
| `CollisionFilterComponent` | `0xA6415C77` | masque « qui collisionne qui » |
| `BoundaryEdgeComponent` | `0xF94A3904` | appartenance au bord de carte |
| `AnchorComponent` | `0x93E140FA` | unité ancrée |
| `HQPathComponent` | `0x9904F5A1` | chemin spécial QG (grande taille) |
| `WaypointComponent` | `0x6A658B3C` | waypoint courant |
| `LocalSteeringComponent` | `0x43AA0C09` | paramètres de steering local |
| `CircumventPathRequestComponent` | ? | demande de contournement |
| `UsingCircumventPathComponent` | ? | marqueur « contournement actif » |
| `BypassSpatialHashComponent` | `0xE4D83805` | exclut l'entité du hash spatial |
| `BypassReclusteringComponent` | ? | exclut du reclustering |
| `ClusterComponent` | `0x52AA3BF7` | cluster d'unités |
| `SpatialClusterComponent` | `0x9FE7D027` | cluster spatial |
| `SystemCollision::CollidedComponent` | `0xB8122282` | résultat du tick de collision |
| `VisibilityComponent` | `0x6E3D286D` | visibilité (FOW) |

Les hashs manquants sont calculables : `FNV-1a 32` de
`"struct Uncapped::<Nom>"`. Exemple vérifié :

```python
def entt_hash(name):
    h = 0x811c9dc5
    for c in f"struct Uncapped::{name}".encode():
        h = ((h ^ c) * 0x01000193) & 0xFFFFFFFF
    return h
```

### 6.2 Hash de conteneur `0x87D08F8F` (résolu)

| Hash | Type indexé |
|---:|---|
| `0x87D08F8F` | `Uncapped::ClassPool<std::vector<Uncapped::BasicEntityRegistry<Uncapped::MainType>::Entity, std::allocator<...>>>` |

Preuve : aux quatre sites (`0x180031C63`, `0x18006262E`, `0x180070E30`,
`0x1800F6F15`), le `dense_map` renvoie un objet dont la vftable est
`Uncapped::ClassPool<std::vector<...Entity...>>::vftable`. Ce n'est donc ni un
composant ni une vue, mais un **pool de vecteurs d'entités** (liste d'entités
allouée par classe). Le hash n'est pas reproduit par
`FNV-1a("struct Uncapped::...")` : c'est une clé interne de `ClassPool`, pas un
`entt::type_hash` de composant.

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
| `GameServerIntegration.DefaultSimTickRate` | `20` (**repli** ; 50 ms) | pas de simulation **effectif** : config-driven, mesuré `25 ms` |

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

## 9. Preuves vs limite(s)

| Affirmation | Niveau |
|---|---|
| `MapFrame` contient grille + coins convexes + arêtes de bord | **prouvé** (schéma flatbuffer) |
| `ConvexCorner` = `Apex` + `DualWedge{From,To}` | **prouvé** (schéma) |
| `CellShape` est un masque 4 bits nommé par coin ouvert | **prouvé** (enum + cohérence nom/valeur) |
| `UpdateMapFrame` produit `CellShape`, `ConvexCorner`, `EdgeData` | **prouvé** (RTTI des lambdas) |
| `PathfindService` prend `MapData` + `MapRaycaster` | **prouvé** (RTTI) |
| Le pathfinding est un A\* sur un graphe de coins préconstruit | **prouvé** (solveur `0x180136F60`, relaxation `0x1801354D0`) |
| Le nœud de graphe fait `0x30` octets (`Apex` + 2 normales unitaires à 45°) | **prouvé** (bloc `0x18013D3D0` + **runtime**) |
| L'arête fait `0x28` octets ; `+0x08` = longueur, `+0x10` = `dot(dir,n1src)`, `+0x18` = `dot(dir,n1dst)` | **prouvé runtime** (5106/5106) |
| `+0x20` = id du **coin** de destination | **prouvé runtime** (5106/5106) |
| La table nœud → états fait `0xC` octets (`{nœud, base, nombre}`) | **prouvé** (`0x18013CFD0`) |
| Recherche d'adjacence = `equal_range` sur les arêtes triées par source | **prouvé** (`0x18013C780`, stride `0x28`) |
| `PathfindService` est à `SystemPathfind+0x18` | **prouvé** (constructeur `0x1800F6170`) |
| Le chemin est une suite de waypoints de `0x18` octets | **prouvé** (copie `0x18009C960`) |
| `MinObstacleWidth` = largeur du plus petit goulet | **prouvé** (champ exporté par `MapFrameBuilder` ; **aucun lecteur** runtime) |
| `EdgeObstacleMap` = booléen par arête | **prouvé** (schéma flatbuffer `MapFrame`) |
| `SystemPathfind::Step` met les requêtes en file | **prouvé** (décompilation) |
| Ordre des 10 sous-systèmes | **prouvé** (constructeur) |
| `0x87D08F8F` = clé de `entt::dense_map` | **prouvé** ; type indexé = `ClassPool<std::vector<Entity>>` |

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
11. **Le graphe est en `Fixed` Q32.32**, pas en `float`. Un nœud fait `0x30`
    octets, une arête `0x28` : lire un `Vec2` comme 8 octets décale tout.

Voir [05_collisions.md](05_collisions.md) pour la résolution des contacts,
et [08_echecs_et_pieges.md](08_echecs_et_pieges.md) pour les pièges de
mesure.
