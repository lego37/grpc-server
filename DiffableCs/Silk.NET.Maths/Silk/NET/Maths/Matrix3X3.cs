namespace Silk.NET.Maths;

public static class Matrix3X3
{
	private struct CanonicalBasis
	{
		public Vector3D<T> Row0; //Field offset: 0x0
		public Vector3D<T> Row1; //Field offset: 0x0
		public Vector3D<T> Row2; //Field offset: 0x0

	}

	private struct VectorBasis
	{
		public Vector3D<T>* Element0; //Field offset: 0x0
		public Vector3D<T>* Element1; //Field offset: 0x0
		public Vector3D<T>* Element2; //Field offset: 0x0

	}

	private const float BillboardEpsilon = 0,0001; //Field offset: 0x0
	private const float DecomposeEpsilon = 0,0001; //Field offset: 0x0

	public static Matrix3X3<T> Add(Matrix3X3<T> value1, Matrix3X3<T> value2) { }

	public static Matrix3X3<T> CreateBillboard(Vector3D<T> objectPosition, Vector3D<T> cameraPosition, Vector3D<T> cameraUpVector, Vector3D<T> cameraForwardVector) { }

	public static Matrix3X3<T> CreateFromAxisAngle(Vector3D<T> axis, T angle) { }

	public static Matrix3X3<T> CreateFromQuaternion(Quaternion<T> quaternion) { }

	public static Matrix3X3<T> CreateFromYawPitchRoll(T yaw, T pitch, T roll) { }

	public static Matrix3X3<T> CreateRotationX(T radians) { }

	public static Matrix3X3<T> CreateRotationY(T radians) { }

	public static Matrix3X3<T> CreateRotationZ(T radians) { }

	public static Matrix3X3<T> CreateScale(T xScale, T yScale, T zScale) { }

	public static Matrix3X3<T> CreateScale(Vector3D<T> scales) { }

	public static Matrix3X3<T> CreateScale(T scale) { }

	public static bool Decompose(Matrix3X3<T> matrix, out Vector3D<T>& scale, out Quaternion<T>& rotation) { }

	public static Matrix3X3<T> Lerp(Matrix3X3<T> matrix1, Matrix3X3<T> matrix2, T amount) { }

	public static Vector3D<T> Multiply(Vector3D<T> value1, Matrix3X3<T> value2) { }

	public static Matrix3X3<T> Multiply(Matrix3X3<T> value1, T value2) { }

	public static Matrix3X3<T> Multiply(Matrix3X3<T> value1, Matrix3X3<T> value2) { }

	public static Matrix4X3<T> Multiply(Matrix4X3<T> value1, Matrix3X3<T> value2) { }

	public static Matrix3X2<T> Multiply(Matrix3X3<T> value1, Matrix3X2<T> value2) { }

	public static Matrix2X3<T> Multiply(Matrix2X3<T> value1, Matrix3X3<T> value2) { }

	public static Matrix3X4<T> Multiply(Matrix3X3<T> value1, Matrix3X4<T> value2) { }

	public static Matrix3X3<T> Negate(Matrix3X3<T> value) { }

	public static Matrix3X3<T> Subtract(Matrix3X3<T> value1, Matrix3X3<T> value2) { }

	public static Matrix3X3<T> Transform(Matrix3X3<T> value, Quaternion<T> rotation) { }

	public static Matrix3X3<T> Transpose(Matrix3X3<T> matrix) { }

}

