namespace Silk.NET.Maths;

public static class Vector2D
{

	public static Vector2D<T> Abs(Vector2D<T> value) { }

	public static Vector2D<T> Add(Vector2D<T> left, Vector2D<T> right) { }

	public static Vector2D<T> Clamp(Vector2D<T> value1, Vector2D<T> min, Vector2D<T> max) { }

	public static T Distance(Vector2D<T> value1, Vector2D<T> value2) { }

	public static T DistanceSquared(Vector2D<T> value1, Vector2D<T> value2) { }

	public static Vector2D<T> Divide(Vector2D<T> left, Vector2D<T> right) { }

	public static Vector2D<T> Divide(Vector2D<T> left, T divisor) { }

	public static T Dot(Vector2D<T> value1, Vector2D<T> value2) { }

	public static Vector2D<T> Lerp(Vector2D<T> value1, Vector2D<T> value2, T amount) { }

	public static Vector2D<T> Max(Vector2D<T> value1, Vector2D<T> value2) { }

	public static Vector2D<T> Min(Vector2D<T> value1, Vector2D<T> value2) { }

	public static Vector4D<T> Multiply(Vector2D<T> value1, Matrix2X4<T> value2) { }

	public static Vector3D<T> Multiply(Vector2D<T> value1, Matrix2X3<T> value2) { }

	public static Vector2D<T> Multiply(T left, Vector2D<T> right) { }

	public static Vector2D<T> Multiply(Vector2D<T> left, Vector2D<T> right) { }

	public static Vector2D<T> Multiply(Vector2D<T> left, T right) { }

	public static Vector2D<T> Multiply(Vector2D<T> value1, Matrix2X2<T> value2) { }

	public static Vector2D<T> Negate(Vector2D<T> value) { }

	public static Vector2D<T> Normalize(Vector2D<T> value) { }

	public static Vector2D<T> Reflect(Vector2D<T> vector, Vector2D<T> normal) { }

	public static Vector2D<T> SquareRoot(Vector2D<T> value) { }

	public static Vector2D<T> Subtract(Vector2D<T> left, Vector2D<T> right) { }

	public static Vector2D<T> Transform(Vector2D<T> position, Matrix4X4<T> matrix) { }

	public static Vector2D<T> Transform(Vector2D<T> value, Quaternion<T> rotation) { }

	public static Vector2D<T> Transform(Vector2D<T> position, Matrix3X2<T> matrix) { }

	public static Vector2D<T> TransformNormal(Vector2D<T> normal, Matrix4X4<T> matrix) { }

	public static Vector2D<T> TransformNormal(Vector2D<T> normal, Matrix3X2<T> matrix) { }

}

