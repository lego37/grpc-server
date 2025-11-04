namespace Silk.NET.Maths;

public static class Matrix2X3
{
	private const float BillboardEpsilon = 0,0001; //Field offset: 0x0

	public static Matrix2X3<T> Add(Matrix2X3<T> value1, Matrix2X3<T> value2) { }

	public static Matrix2X3<T> CreateBillboard(Vector3D<T> objectPosition, Vector3D<T> cameraPosition, Vector3D<T> cameraUpVector, Vector3D<T> cameraForwardVector) { }

	public static Matrix2X3<T> CreateFromAxisAngle(Vector3D<T> axis, T angle) { }

	public static Matrix2X3<T> CreateFromQuaternion(Quaternion<T> quaternion) { }

	public static Matrix2X3<T> CreateFromYawPitchRoll(T yaw, T pitch, T roll) { }

	public static Matrix2X3<T> Lerp(Matrix2X3<T> matrix1, Matrix2X3<T> matrix2, T amount) { }

	public static Matrix2X3<T> Multiply(Matrix2X3<T> value1, Matrix3X3<T> value2) { }

	public static Matrix2X2<T> Multiply(Matrix2X3<T> value1, Matrix3X2<T> value2) { }

	public static Matrix2X3<T> Multiply(Matrix2X2<T> value1, Matrix2X3<T> value2) { }

	public static Matrix2X3<T> Multiply(Matrix2X3<T> value1, T value2) { }

	public static Vector3D<T> Multiply(Vector2D<T> value1, Matrix2X3<T> value2) { }

	public static Matrix2X3<T> Negate(Matrix2X3<T> value) { }

	public static Matrix2X3<T> Subtract(Matrix2X3<T> value1, Matrix2X3<T> value2) { }

	public static Matrix2X3<T> Transform(Matrix2X3<T> value, Quaternion<T> rotation) { }

}

