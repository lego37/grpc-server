namespace Silk.NET.Maths;

public static class Plane
{
	private const float NormalizeEpsilon = 1,1920929E-07; //Field offset: 0x0

	public static Plane<T> CreateFromVertices(Vector3D<T> point1, Vector3D<T> point2, Vector3D<T> point3) { }

	public static T Dot(Plane<T> plane, Vector4D<T> value) { }

	public static T DotCoordinate(Plane<T> plane, Vector3D<T> value) { }

	public static T DotNormal(Plane<T> plane, Vector3D<T> value) { }

	public static Plane<T> Normalize(Plane<T> value) { }

	public static Plane<T> Transform(Plane<T> plane, Matrix4X4<T> matrix) { }

	public static Plane<T> Transform(Plane<T> plane, Quaternion<T> rotation) { }

}

