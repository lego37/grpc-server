namespace Silk.NET.Maths;

public static class Vector4D
{

	public static Vector4D<T> Abs(Vector4D<T> value) { }

	public static Vector4D<T> Add(Vector4D<T> left, Vector4D<T> right) { }

	public static Vector4D<T> Clamp(Vector4D<T> value1, Vector4D<T> min, Vector4D<T> max) { }

	public static T Distance(Vector4D<T> value1, Vector4D<T> value2) { }

	public static T DistanceSquared(Vector4D<T> value1, Vector4D<T> value2) { }

	public static Vector4D<T> Divide(Vector4D<T> left, Vector4D<T> right) { }

	public static Vector4D<T> Divide(Vector4D<T> left, T divisor) { }

	public static T Dot(Vector4D<T> vector1, Vector4D<T> vector2) { }

	public static Vector4D<T> Lerp(Vector4D<T> value1, Vector4D<T> value2, T amount) { }

	public static Vector4D<T> Max(Vector4D<T> value1, Vector4D<T> value2) { }

	public static Vector4D<T> Min(Vector4D<T> value1, Vector4D<T> value2) { }

	public static Vector4D<T> Multiply(T left, Vector4D<T> right) { }

	public static Vector4D<T> Multiply(Vector4D<T> left, T right) { }

	public static Vector2D<T> Multiply(Vector4D<T> value1, Matrix4X2<T> value2) { }

	public static Vector3D<T> Multiply(Vector4D<T> value1, Matrix4X3<T> value2) { }

	public static Vector4D<T> Multiply(Vector4D<T> value1, Matrix4X4<T> value2) { }

	public static Vector4D<T> Multiply(Vector4D<T> left, Vector4D<T> right) { }

	public static Vector4D<T> Negate(Vector4D<T> value) { }

	public static Vector4D<T> Normalize(Vector4D<T> vector) { }

	public static Vector4D<T> SquareRoot(Vector4D<T> value) { }

	public static Vector4D<T> Subtract(Vector4D<T> left, Vector4D<T> right) { }

	public static Vector4D<T> Transform(Vector2D<T> position, Matrix4X4<T> matrix) { }

	public static Vector4D<T> Transform(Vector2D<T> value, Quaternion<T> rotation) { }

	public static Vector4D<T> Transform(Vector3D<T> position, Matrix4X4<T> matrix) { }

	public static Vector4D<T> Transform(Vector3D<T> value, Quaternion<T> rotation) { }

	public static Vector4D<T> Transform(Vector4D<T> vector, Matrix4X4<T> matrix) { }

	public static Vector4D<T> Transform(Vector4D<T> value, Quaternion<T> rotation) { }

}

