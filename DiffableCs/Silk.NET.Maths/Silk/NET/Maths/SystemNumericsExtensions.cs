namespace Silk.NET.Maths;

[Extension]
public static class SystemNumericsExtensions
{

	[Extension]
	public static Matrix3X2<Single> ToGeneric(Matrix3x2 value) { }

	[Extension]
	public static Matrix4X4<Single> ToGeneric(Matrix4x4 value) { }

	[Extension]
	public static Plane<Single> ToGeneric(Plane value) { }

	[Extension]
	public static Quaternion<Single> ToGeneric(Quaternion value) { }

	[Extension]
	public static Vector2D<Single> ToGeneric(Vector2 value) { }

	[Extension]
	public static Vector3D<Single> ToGeneric(Vector3 value) { }

	public static Vector4D<Single> ToGeneric(Vector4 value) { }

	[Extension]
	public static Matrix3x2 ToSystem(Matrix3X2<Single> value) { }

	[Extension]
	public static Matrix4x4 ToSystem(Matrix4X4<Single> value) { }

	[Extension]
	public static Plane ToSystem(Plane<Single> value) { }

	[Extension]
	public static Quaternion ToSystem(Quaternion<Single> value) { }

	[Extension]
	public static Vector2 ToSystem(Vector2D<Single> value) { }

	[Extension]
	public static Vector3 ToSystem(Vector3D<Single> value) { }

	public static Vector4 ToSystem(Vector4D<Single> value) { }

}

