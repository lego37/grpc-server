namespace Silk.NET.Maths;

public static class Matrix3X2
{
	private const float RotationEpsilon = 1,7453294E-05; //Field offset: 0x0

	public static Matrix3X2<T> Add(Matrix3X2<T> value1, Matrix3X2<T> value2) { }

	public static Matrix3X2<T> CreateRotation(T radians) { }

	public static Matrix3X2<T> CreateRotation(T radians, Vector2D<T> centerPoint) { }

	public static Matrix3X2<T> CreateScale(Vector2D<T> scales) { }

	public static Matrix3X2<T> CreateScale(T xScale, T yScale) { }

	public static Matrix3X2<T> CreateScale(T xScale, T yScale, Vector2D<T> centerPoint) { }

	public static Matrix3X2<T> CreateScale(Vector2D<T> scales, Vector2D<T> centerPoint) { }

	public static Matrix3X2<T> CreateScale(T scale) { }

	public static Matrix3X2<T> CreateScale(T scale, Vector2D<T> centerPoint) { }

	public static Matrix3X2<T> CreateSkew(T radiansX, T radiansY) { }

	public static Matrix3X2<T> CreateSkew(T radiansX, T radiansY, Vector2D<T> centerPoint) { }

	public static Matrix3X2<T> CreateTranslation(T xPosition, T yPosition) { }

	public static Matrix3X2<T> CreateTranslation(Vector2D<T> position) { }

	public static bool Invert(Matrix3X2<T> matrix, out Matrix3X2<T>& result) { }

	public static Matrix3X2<T> Lerp(Matrix3X2<T> matrix1, Matrix3X2<T> matrix2, T amount) { }

	public static Matrix3X2<T> Multiply(Matrix3X2<T> value1, Matrix2X2<T> value2) { }

	public static Vector2D<T> Multiply(Vector3D<T> value1, Matrix3X2<T> value2) { }

	public static Matrix3X3<T> Multiply(Matrix3X2<T> value1, Matrix2X3<T> value2) { }

	public static Matrix2X2<T> Multiply(Matrix2X3<T> value1, Matrix3X2<T> value2) { }

	public static Matrix2X3<T> Multiply(Matrix2X3<T> value1, Matrix3X3<T> value2) { }

	public static Matrix3X2<T> Multiply(Matrix3X2<T> value1, T value2) { }

	public static Matrix3X2<T> Negate(Matrix3X2<T> value) { }

	public static Matrix3X2<T> Subtract(Matrix3X2<T> value1, Matrix3X2<T> value2) { }

}

