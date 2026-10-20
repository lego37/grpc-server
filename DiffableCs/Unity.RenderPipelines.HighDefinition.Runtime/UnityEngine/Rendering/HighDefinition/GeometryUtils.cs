namespace UnityEngine.Rendering.HighDefinition;

internal static class GeometryUtils
{

	public static Matrix4x4 CalculateObliqueMatrix(Matrix4x4 sourceProjection, Vector4 clipPlane) { }

	public static Matrix4x4 CalculateProjectionMatrix(Camera camera) { }

	public static Matrix4x4 CalculateReflectionMatrix(Vector3 position, Vector3 normal) { }

	public static Matrix4x4 CalculateReflectionMatrix(Vector4 plane) { }

	public static Matrix4x4 CalculateWorldToCameraMatrixRHS(Vector3 position, Quaternion rotation) { }

	public static Matrix4x4 CalculateWorldToCameraMatrixRHS(Transform transform) { }

	public static Vector4 CameraSpacePlane(Matrix4x4 worldToCamera, Vector3 positionWS, Vector3 normalWS, float sideSign = 1, float clipPlaneOffset = 0) { }

	public static float DistanceToOBB(OrientedBBox obb, Vector3 point) { }

	private static float DistanceToOriginAABB(Vector3 point, Vector3 aabbSize) { }

	public static bool IsProjectionMatrixOblique(Matrix4x4 projectionMatrix) { }

	public static bool Overlap(OrientedBBox obb, Frustum frustum, int numPlanes, int numCorners) { }

	public static Vector4 Plane(Vector3 position, Vector3 normal) { }

}

