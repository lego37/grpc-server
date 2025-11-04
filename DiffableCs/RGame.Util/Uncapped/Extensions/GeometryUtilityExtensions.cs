namespace Uncapped.Extensions;

public static class GeometryUtilityExtensions
{
	internal enum SpherePlaneIntersection
	{
		Intersects_FrontSide = 0,
		Intersects_BackSide = 1,
		NoIntersect_FrontSide = 2,
		NoIntersect_BackSide = 3,
	}


	public static SpherePlaneIntersection ClassifySpherePlaneIntersection(Plane plane, BoundingSphere sphere) { }

	public static SpherePlaneIntersection ClassifySpherePlaneIntersection(Plane plane, Vector3 spherePosition, float sphereRadius) { }

	public static bool TestPlanesSphere(HitTestData hitTestData, BoundingSphere sphere) { }

	public static bool TestPlanesSphere(HitTestData hitTestData, Vector3 spherePosition, float sphereRadius) { }

}

