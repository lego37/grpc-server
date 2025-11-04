namespace Silk.NET.Maths;

public static class Matrix4X4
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
	private const float BillboardMinAngle = 0,99825466; //Field offset: 0x0
	private const float DecomposeEpsilon = 0,0001; //Field offset: 0x0

	[CompilerGenerated]
	internal static bool <Invert>g__SoftwareFallback|34_0(Matrix4X4<T> matrix, out Matrix4X4<T>& result) { }

	public static Matrix4X4<T> Add(Matrix4X4<T> value1, Matrix4X4<T> value2) { }

	public static Matrix4X4<T> CreateBillboard(Vector3D<T> objectPosition, Vector3D<T> cameraPosition, Vector3D<T> cameraUpVector, Vector3D<T> cameraForwardVector) { }

	public static Matrix4X4<T> CreateConstrainedBillboard(Vector3D<T> objectPosition, Vector3D<T> cameraPosition, Vector3D<T> rotateAxis, Vector3D<T> cameraForwardVector, Vector3D<T> objectForwardVector) { }

	public static Matrix4X4<T> CreateFromAxisAngle(Vector3D<T> axis, T angle) { }

	public static Matrix4X4<T> CreateFromQuaternion(Quaternion<T> quaternion) { }

	public static Matrix4X4<T> CreateFromYawPitchRoll(T yaw, T pitch, T roll) { }

	public static Matrix4X4<T> CreateLookAt(Vector3D<T> cameraPosition, Vector3D<T> cameraTarget, Vector3D<T> cameraUpVector) { }

	public static Matrix4X4<T> CreateOrthographic(T width, T height, T zNearPlane, T zFarPlane) { }

	public static Matrix4X4<T> CreateOrthographicOffCenter(T left, T right, T bottom, T top, T zNearPlane, T zFarPlane) { }

	public static Matrix4X4<T> CreatePerspective(T width, T height, T nearPlaneDistance, T farPlaneDistance) { }

	public static Matrix4X4<T> CreatePerspectiveFieldOfView(T fieldOfView, T aspectRatio, T nearPlaneDistance, T farPlaneDistance) { }

	public static Matrix4X4<T> CreatePerspectiveOffCenter(T left, T right, T bottom, T top, T nearPlaneDistance, T farPlaneDistance) { }

	public static Matrix4X4<T> CreateReflection(Plane<T> value) { }

	public static Matrix4X4<T> CreateRotationX(T radians) { }

	public static Matrix4X4<T> CreateRotationX(T radians, Vector3D<T> centerPoint) { }

	public static Matrix4X4<T> CreateRotationY(T radians) { }

	public static Matrix4X4<T> CreateRotationY(T radians, Vector3D<T> centerPoint) { }

	public static Matrix4X4<T> CreateRotationZ(T radians) { }

	public static Matrix4X4<T> CreateRotationZ(T radians, Vector3D<T> centerPoint) { }

	public static Matrix4X4<T> CreateScale(T scale, Vector3D<T> centerPoint) { }

	public static Matrix4X4<T> CreateScale(T scale) { }

	public static Matrix4X4<T> CreateScale(Vector3D<T> scales) { }

	public static Matrix4X4<T> CreateScale(T xScale, T yScale, T zScale, Vector3D<T> centerPoint) { }

	public static Matrix4X4<T> CreateScale(T xScale, T yScale, T zScale) { }

	public static Matrix4X4<T> CreateScale(Vector3D<T> scales, Vector3D<T> centerPoint) { }

	public static Matrix4X4<T> CreateShadow(Vector3D<T> lightDirection, Plane<T> plane) { }

	public static Matrix4X4<T> CreateTranslation(Vector3D<T> position) { }

	public static Matrix4X4<T> CreateTranslation(T xPosition, T yPosition, T zPosition) { }

	public static Matrix4X4<T> CreateWorld(Vector3D<T> position, Vector3D<T> forward, Vector3D<T> up) { }

	public static bool Decompose(Matrix4X4<T> matrix, out Vector3D<T>& scale, out Quaternion<T>& rotation, out Vector3D<T>& translation) { }

	public static bool Invert(Matrix4X4<T> matrix, out Matrix4X4<T>& result) { }

	public static Matrix4X4<T> Lerp(Matrix4X4<T> matrix1, Matrix4X4<T> matrix2, T amount) { }

	public static Matrix4X4<T> Multiply(Matrix4X4<T> value1, T value2) { }

	public static Matrix2X4<T> Multiply(Matrix2X4<T> value1, Matrix4X4<T> value2) { }

	public static Vector4D<T> Multiply(Vector4D<T> value1, Matrix4X4<T> value2) { }

	public static Matrix4X4<T> Multiply(Matrix4X4<T> value1, Matrix4X4<T> value2) { }

	public static Matrix4X2<T> Multiply(Matrix4X4<T> value1, Matrix4X2<T> value2) { }

	public static Matrix4X4<T> Negate(Matrix4X4<T> value) { }

	public static Matrix4X4<T> Subtract(Matrix4X4<T> value1, Matrix4X4<T> value2) { }

	public static Matrix4X4<T> Transform(Matrix4X4<T> value, Quaternion<T> rotation) { }

	public static Matrix4X4<T> Transpose(Matrix4X4<T> matrix) { }

}

