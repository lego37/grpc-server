namespace UnityEngine.Rendering.HighDefinition;

public struct Frustum
{
	public Plane[] planes; //Field offset: 0x0
	public Vector3[] corners; //Field offset: 0x8

	public static void Create(ref Frustum frustum, Matrix4x4 viewProjMatrix, Vector3 viewPos, Vector3 viewDir, float nearClipPlane, float farClipPlane) { }

	private static Vector3 IntersectFrustumPlanes(Plane p0, Plane p1, Plane p2) { }

}

