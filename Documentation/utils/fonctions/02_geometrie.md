# Géométrie

## 1. `BoundsExtensions.ToBoundingSphere(Bounds bounds)` — 0x183B02CF0

```csharp
return new BoundingSphere(bounds.center,
                          Mathf.Max(bounds.extents.x, bounds.extents.y, bounds.extents.z));
```

- **Preuve** : lecture `center` (0x0) + `extents` (0xC) puis `max` des trois
  composantes.
- Sphère **englobante** : rayon = plus grande demi-dimension (pas la diagonale).

## 2. `GeometryUtilityExtensions.ClassifySpherePlaneIntersection(Plane plane, Vector3 p, float r)` — 0x183B07E60

```csharp
float d = plane.normal.x*p.x + plane.normal.y*p.y + plane.normal.z*p.z + plane.distance;
if (d >= r)  return SpherePlaneIntersection.NoIntersect_FrontSide; // 2
if (-r >= d) return SpherePlaneIntersection.NoIntersect_BackSide;  // 3
if (d <= 0f) return SpherePlaneIntersection.Intersects_BackSide;   // 1
return          SpherePlaneIntersection.Intersects_FrontSide;      // 0
```

- **Preuve** : `comiss xmm4, xmm2 ; jae → 2` ; `xorps` (négation) `comiss ; jae → 3` ;
  `comiss xmm4, 0 ; setbe al` → 1 si `d ≤ 0` sinon 0.
- La surcharge `(Plane, BoundingSphere)` (0x183B07DD0) délègue.

## 3. `GeometryUtilityExtensions.TestPlanesSphere(HitTestData t, Vector3 p, float r)` — 0x183B07F10

```csharp
int outside = 0;
foreach (var plane in t.Planes)                 // 4 plans
    if (Classify…(plane, p, r) >= 2) {         // NoIntersect_*
        if (++outside >= 2) return false;
    }
if (outside == 1) {
    foreach (var edge in t.NormalizedEdges)     // 4 arêtes
        if (/* sphère du côté intérieur de l'arête */) return false;
}
return true;
```

- **Preuve** : compteur `r10d` ; `cmp r10d, 2 ; jne` (retour `true` quand
  `outside == 2`) ; `cmp ecx, 1` (cas `outside == 1`) puis boucle sur
  `[rcx+0x18]` (= `NormalizedEdges.Length`).
- Cas `outside == 0` : aucune arête testée (le plan suffit).

## 4. `HitTestData.PopulateFrom2DRect(Camera cam, Rect rect)` — 0x183B06F50

```csharp
float z = cam.nearClipPlane;
_corners = {
    cam.ScreenToWorldPoint(new Vector3(rect.xMin, rect.yMin, z)),
    cam.ScreenToWorldPoint(new Vector3(rect.xMin, rect.yMax, z)),
    cam.ScreenToWorldPoint(new Vector3(rect.xMax, rect.yMin, z)),
    cam.ScreenToWorldPoint(new Vector3(rect.xMax, rect.yMax, z)),
};
_normalizedEdges = /* 4 arêtes normalisées entre coins consécutifs */;
_planes = { new Plane(c0,c1,c2), new Plane(c1,c2,c3), … };   // 4 plans
```

- **Preuve** : `Camera.ScreenToWorldPoint`, `Plane(Vector3,Vector3,Vector3)`.
- `From2DRect` (0x183B06EC0) = `new HitTestData()` + `PopulateFrom2DRect`.