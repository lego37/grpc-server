# Bounds et géométrie

**Identité** : `Uncapped.Extensions.BoundsExtensions` +
`Uncapped.Extensions.GeometryUtilityExtensions` (+ enum interne
`SpherePlaneIntersection`) + `Uncapped.Extensions.HitTestData` —
`RGame.Util.dll` — **prouvé**.
**Sources** : `DiffableCs/RGame.Util/Uncapped/Extensions/{BoundsExtensions,
GeometryUtilityExtensions,HitTestData}.cs` ; désassemblage `_utils_dis1.u8.txt`.

## 1. Rôle et frontière

Calcul de sphères englobantes et **test d'inclusion d'une sphère dans un
frustum/quadrilatère** défini par 4 plans et 4 arêtes (utilisé pour le
culling et les tests de vue 2D→3D). **Ne possède pas** : la caméra, le
`Rect` écran (fournis en argument) ; ne gère pas l'occlusion.

## 2. Cartographie

| Type | Membre | Offset |
|---|---|---|
| `BoundsExtensions` | `static Bounds EmptyBounds` | static 0x0 |
| | `static BoundingSphere EmptyBoundingSphere` | static 0x18 |
| `GeometryUtilityExtensions` | enum `SpherePlaneIntersection` | — |
| `HitTestData` | `Corners` (get) | backing field 0x10 |
| | `NormalizedEdges` (get) | backing field 0x18 |
| | `Planes` (get) | backing field 0x20 |

Enum `SpherePlaneIntersection` :
`Intersects_FrontSide = 0`, `Intersects_BackSide = 1`,
`NoIntersect_FrontSide = 2`, `NoIntersect_BackSide = 3`.

`BoundingSphere` = `{ Vector3 position; float radius; }` (16 o).
`Bounds` = `{ Vector3 center; Vector3 extents; }` (24 o).

## 3. Flux d'exécution

`BoundsExtensions.ToBoundingSphere(Bounds)` (0x183B02CF0) :
`position = bounds.center` ; `radius = max(extents.x, extents.y, extents.z)`.

`GeometryUtilityExtensions.ClassifySpherePlaneIntersection(Plane, Vector3, float)`
(0x183B07E60) — **prouvé instruction par instruction** :

```
d = plane.normal.x*p.x + plane.normal.y*p.y + plane.normal.z*p.z + plane.distance
if (d >= radius)                 return NoIntersect_FrontSide   // 2
if (-radius >= d)                return NoIntersect_BackSide    // 3
return (d <= 0f) ? Intersects_BackSide  // 1
                 : Intersects_FrontSide; // 0
```

(la surcharge `(Plane, BoundingSphere)` à 0x183B07DD0 lit
`sphere.position`/`sphere.radius` et délègue).

`GeometryUtilityExtensions.TestPlanesSphere(HitTestData, Vector3, float)`
(0x183B07F10) — la surcharge `(HitTestData, BoundingSphere)` (0x183B07EE0)
délègue :

```
outside = 0
foreach plane in hitTestData.Planes            // 4 plans
    if ShouldBeOutside? -> ++outside
    if (outside >= 2) return false
if (outside == 1)
    foreach edge in hitTestData.NormalizedEdges  // 4 arêtes
        ...test de distance sphère/segment...
        // permet de rattraper l'unique plan « extérieur »
return true
```

Preuve : compteur `r10d`, comparaisons `cmp r10d, 2 ; jne` (branche retour
`true`), `cmp ecx, 1`, boucle sur les tableaux (`cmp eax, [rcx+0x18]` =
`Planes.Length`).

`HitTestData.PopulateFrom2DRect(Camera camera, Rect screenSpaceRect)`
(0x183B06F50) : calcule les **4 coins** via
`camera.ScreenToWorldPoint(new Vector3(x, y, camera.nearClipPlane))`
(coins `(xMin,yMin),(xMin,yMax),(xMax,yMin),(xMax,yMax)`), remplit
`_corners` (4), `_normalizedEdges` (4 arêtes normalisées) et `_planes`
(4 × `new Plane(a, b, c)`). `From2DRect` (0x183B06EC0) = `new HitTestData()` +
`PopulateFrom2DRect`.

## 4. Dépendances

| fonction | module | attend | produit |
|---|---|---|---|
| `ToBoundingSphere` | `UnityEngine.Bounds` | `Bounds` | `BoundingSphere` |
| `ClassifySpherePlaneIntersection` | `UnityEngine.Plane` | plan + position + rayon | `SpherePlaneIntersection` |
| `TestPlanesSphere` | `HitTestData` | `HitTestData` + sphère | `bool` |
| `PopulateFrom2DRect` | `Camera`, `Rect`, `Plane` | caméra + rect écran | `HitTestData` rempli |

## 5. Points d'entrée

`HitTestData.From2DRect` est le point d'entrée naturel pour un test de
sélection rectangulaire ; `TestPlanesSphere` est le prédicat d'inclusion.

## 6. Contraintes

- `TestPlanesSphere` suppose exactement **4 plans** et **4 arêtes** (structure
  figée par `PopulateFrom2DRect`) ; un `HitTestData` construit autrement peut
  donner un résultat indéfini.
- `ClassifySpherePlaneIntersection` traite une sphère **exactement tangente**
  (`d == radius`) comme `NoIntersect_FrontSide`.

## 7. Exemples techniques

```csharp
var sphere = bounds.ToBoundingSphere();
var hit = HitTestData.From2DRect(camera, screenRect);
bool inside = hit.TestPlanesSphere(unitPos, unitRadius);
var cls = GeometryUtilityExtensions.ClassifySpherePlaneIntersection(plane, pos, r);
// cls == SpherePlaneIntersection.Intersects_FrontSide ⇒ la sphère est devant le plan
```

## 8. Recettes

```powershell
python -u _utils_summarize.py _utils_dis1.u8.txt 0x183B07E60 0x183B07F10 0x183B02CF0
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| Seuils 2/3/1/0 de `ClassifySpherePlaneIntersection` | prouvé | 0x183B07EA9/0x183B07EB5/0x183B07EBF |
| `ToBoundingSphere` : rayon = max des extents | prouvé | 0x183B02CF0 |
| `ClassifySpherePlaneIntersection(Plane,BoundingSphere)` délègue | prouvé | 0x183B07DD0 → 0x183B07E60 |
| `TestPlanesSphere(BoundingSphere)` délègue | prouvé | 0x183B07EE0 → 0x183B07F10 |
| coins via `ScreenToWorldPoint(z=nearClipPlane)` | prouvé | 0x183B06F50 (`Camera.ScreenToWorldPoint`) |

**État** : complet.
