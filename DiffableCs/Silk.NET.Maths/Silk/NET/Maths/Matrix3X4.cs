namespace Silk.NET.Maths;

public static class Matrix3X4
{

	public static Matrix3X4<T> Add(Matrix3X4<T> value1, Matrix3X4<T> value2) { }

	public static Matrix3X4<T> Lerp(Matrix3X4<T> matrix1, Matrix3X4<T> matrix2, T amount) { }

	public static Matrix3X3<T> Multiply(Matrix3X4<T> value1, Matrix4X3<T> value2) { }

	public static Matrix3X4<T> Multiply(Matrix3X4<T> value1, Matrix4X4<T> value2) { }

	public static Matrix3X4<T> Multiply(Matrix3X3<T> value1, Matrix3X4<T> value2) { }

	public static Matrix4X4<T> Multiply(Matrix4X3<T> value1, Matrix3X4<T> value2) { }

	public static Matrix3X4<T> Multiply(Matrix3X4<T> value1, T value2) { }

	public static Vector4D<T> Multiply(Vector3D<T> value1, Matrix3X4<T> value2) { }

	public static Matrix3X4<T> Negate(Matrix3X4<T> value) { }

	public static Matrix3X4<T> Subtract(Matrix3X4<T> value1, Matrix3X4<T> value2) { }

}

