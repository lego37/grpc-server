namespace Silk.NET.Maths;

public static class Vector3D
{

	public static Vector3D<T> Abs(Vector3D<T> value) { }

	public static Vector3D<T> Add(Vector3D<T> left, Vector3D<T> right) { }

	public static Vector3D<T> Clamp(Vector3D<T> value1, Vector3D<T> min, Vector3D<T> max) { }

	public static Vector3D<T> Cross(Vector3D<T> vector1, Vector3D<T> vector2) { }

	public static T Distance(Vector3D<T> value1, Vector3D<T> value2) { }

	public static T DistanceSquared(Vector3D<T> value1, Vector3D<T> value2) { }

	public static Vector3D<T> Divide(Vector3D<T> left, Vector3D<T> right) { }

	public static Vector3D<T> Divide(Vector3D<T> left, T divisor) { }

	public static T Dot(Vector3D<T> vector1, Vector3D<T> vector2) { }

	public static Vector3D<T> Lerp(Vector3D<T> value1, Vector3D<T> value2, T amount) { }

	public static Vector3D<T> Max(Vector3D<T> value1, Vector3D<T> value2) { }

	public static Vector3D<T> Min(Vector3D<T> value1, Vector3D<T> value2) { }

	public static Vector3D<T> Multiply(T left, Vector3D<T> right) { }

	public static Vector3D<T> Multiply(Vector3D<T> left, T right) { }

	public static Vector2D<T> Multiply(Vector3D<T> value1, Matrix3X2<T> value2) { }

	public static Vector3D<T> Multiply(Vector3D<T> left, Vector3D<T> right) { }

	public static Vector4D<T> Multiply(Vector3D<T> value1, Matrix3X4<T> value2) { }

	public static Vector3D<T> Multiply(Vector3D<T> value1, Matrix3X3<T> value2) { }

	public static Vector3D<T> Negate(Vector3D<T> value) { }

	public static Vector3D<T> Normalize(Vector3D<T> value) { }

	public static Vector3D<T> Reflect(Vector3D<T> vector, Vector3D<T> normal) { }

	public static Vector3D<T> SquareRoot(Vector3D<T> value) { }

	public static Vector3D<T> Subtract(Vector3D<T> left, Vector3D<T> right) { }

	public static Vector3D<T> Transform(Vector3D<T> value, Quaternion<T> rotation) { }

	public static Vector3D<T> Transform(Vector3D<T> position, Matrix4X4<T> matrix) { }

	public static Vector3D<T> TransformNormal(Vector3D<T> normal, Matrix4X4<T> matrix) { }

}

