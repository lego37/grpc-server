namespace Silk.NET.Maths;

public static class Matrix4X3
{

	public static Matrix4X3<T> Add(Matrix4X3<T> value1, Matrix4X3<T> value2) { }

	public static Matrix4X3<T> Lerp(Matrix4X3<T> matrix1, Matrix4X3<T> matrix2, T amount) { }

	public static Matrix4X3<T> Multiply(Matrix4X3<T> value1, Matrix3X3<T> value2) { }

	public static Matrix4X4<T> Multiply(Matrix4X3<T> value1, Matrix3X4<T> value2) { }

	public static Matrix4X3<T> Multiply(Matrix4X4<T> value1, Matrix4X3<T> value2) { }

	public static Matrix3X3<T> Multiply(Matrix3X4<T> value1, Matrix4X3<T> value2) { }

	public static Matrix4X3<T> Multiply(Matrix4X3<T> value1, T value2) { }

	public static Vector3D<T> Multiply(Vector4D<T> value1, Matrix4X3<T> value2) { }

	public static Matrix4X3<T> Negate(Matrix4X3<T> value) { }

	public static Matrix4X3<T> Subtract(Matrix4X3<T> value1, Matrix4X3<T> value2) { }

}

