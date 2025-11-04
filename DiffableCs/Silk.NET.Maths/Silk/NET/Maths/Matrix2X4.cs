namespace Silk.NET.Maths;

public static class Matrix2X4
{

	public static Matrix2X4<T> Add(Matrix2X4<T> value1, Matrix2X4<T> value2) { }

	public static Matrix2X4<T> Lerp(Matrix2X4<T> matrix1, Matrix2X4<T> matrix2, T amount) { }

	public static Matrix2X4<T> Multiply(Matrix2X4<T> value1, Matrix4X4<T> value2) { }

	public static Matrix2X3<T> Multiply(Matrix2X4<T> value1, Matrix4X3<T> value2) { }

	public static Matrix2X2<T> Multiply(Matrix2X4<T> value1, Matrix4X2<T> value2) { }

	public static Matrix4X4<T> Multiply(Matrix4X2<T> value1, Matrix2X4<T> value2) { }

	public static Matrix3X4<T> Multiply(Matrix3X2<T> value1, Matrix2X4<T> value2) { }

	public static Matrix2X4<T> Multiply(Matrix2X2<T> value1, Matrix2X4<T> value2) { }

	public static Vector4D<T> Multiply(Vector2D<T> value1, Matrix2X4<T> value2) { }

}

