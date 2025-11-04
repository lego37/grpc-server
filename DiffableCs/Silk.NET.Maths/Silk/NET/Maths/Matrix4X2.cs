namespace Silk.NET.Maths;

public static class Matrix4X2
{

	public static Matrix4X2<T> Add(Matrix4X2<T> value1, Matrix4X2<T> value2) { }

	public static Matrix4X2<T> Lerp(Matrix4X2<T> matrix1, Matrix4X2<T> matrix2, T amount) { }

	public static Matrix4X2<T> Multiply(Matrix4X2<T> value1, Matrix2X2<T> value2) { }

	public static Matrix4X3<T> Multiply(Matrix4X2<T> value1, Matrix2X3<T> value2) { }

	public static Matrix4X4<T> Multiply(Matrix4X2<T> value1, Matrix2X4<T> value2) { }

	public static Matrix2X2<T> Multiply(Matrix2X4<T> value1, Matrix4X2<T> value2) { }

	public static Matrix3X2<T> Multiply(Matrix3X4<T> value1, Matrix4X2<T> value2) { }

	public static Vector2D<T> Multiply(Vector4D<T> value1, Matrix4X2<T> value2) { }

	public static Matrix4X2<T> Multiply(Matrix4X4<T> value1, Matrix4X2<T> value2) { }

	public static Matrix4X2<T> Negate(Matrix4X2<T> value) { }

	public static Matrix4X2<T> Subtract(Matrix4X2<T> value1, Matrix4X2<T> value2) { }

}

