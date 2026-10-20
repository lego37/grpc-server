namespace Silk.NET.Maths;

[DataContract]
public struct Quaternion : IEquatable<Quaternion`1<T>>
{
	private const float SlerpEpsilon = 1E-06; //Field offset: 0x0
	[DataMember]
	public T X; //Field offset: 0x0
	[DataMember]
	public T Y; //Field offset: 0x0
	[DataMember]
	public T Z; //Field offset: 0x0
	[DataMember]
	public T W; //Field offset: 0x0

	public static Quaternion<T> Identity
	{
		 get { } //Length: 389
	}

	[IgnoreDataMember]
	public bool IsIdentity
	{
		[IsReadOnly]
		 get { } //Length: 115
	}

	public Quaternion`1(T x, T y, T z, T w) { }

	public Quaternion`1(Vector3D<T> vectorPart, T scalarPart) { }

	public static Quaternion<T> Add(Quaternion<T> value1, Quaternion<T> value2) { }

	public Quaternion<TOther> As() { }

	public static Quaternion<T> Concatenate(Quaternion<T> value1, Quaternion<T> value2) { }

	public static Quaternion<T> Conjugate(Quaternion<T> value) { }

	public static Quaternion<T> CreateFromAxisAngle(Vector3D<T> axis, T angle) { }

	public static Quaternion<T> CreateFromRotationMatrix(Matrix3X3<T> matrix) { }

	public static Quaternion<T> CreateFromRotationMatrix(Matrix4X4<T> matrix) { }

	public static Quaternion<T> CreateFromYawPitchRoll(T yaw, T pitch, T roll) { }

	public static Quaternion<T> Divide(Quaternion<T> value1, Quaternion<T> value2) { }

	public static T Dot(Quaternion<T> quaternion1, Quaternion<T> quaternion2) { }

	[IsReadOnly]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[IsReadOnly]
	public override bool Equals(Quaternion<T> other) { }

	public static Quaternion<T> get_Identity() { }

	[IsReadOnly]
	public bool get_IsIdentity() { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public static Quaternion<T> Inverse(Quaternion<T> value) { }

	[IsReadOnly]
	public T Length() { }

	[IsReadOnly]
	public T LengthSquared() { }

	public static Quaternion<T> Lerp(Quaternion<T> quaternion1, Quaternion<T> quaternion2, T amount) { }

	public static Quaternion<T> Multiply(Quaternion<T> value1, T value2) { }

	public static Quaternion<T> Multiply(Quaternion<T> value1, Quaternion<T> value2) { }

	public static Quaternion<T> Negate(Quaternion<T> value) { }

	public static Quaternion<T> Normalize(Quaternion<T> value) { }

	public static Quaternion<T> op_Addition(Quaternion<T> value1, Quaternion<T> value2) { }

	public static Quaternion<T> op_Division(Quaternion<T> value1, Quaternion<T> value2) { }

	public static bool op_Equality(Quaternion<T> value1, Quaternion<T> value2) { }

	public static Quaternion<UInt64> op_Explicit(Quaternion<T> from) { }

	public static Quaternion<Int32> op_Explicit(Quaternion<T> from) { }

	public static Quaternion<UInt32> op_Explicit(Quaternion<T> from) { }

	public static Quaternion<Int16> op_Explicit(Quaternion<T> from) { }

	public static Quaternion<UInt16> op_Explicit(Quaternion<T> from) { }

	public static Quaternion<Byte> op_Explicit(Quaternion<T> from) { }

	public static Quaternion<SByte> op_Explicit(Quaternion<T> from) { }

	public static Quaternion<Decimal> op_Explicit(Quaternion<T> from) { }

	public static Quaternion<Double> op_Explicit(Quaternion<T> from) { }

	public static Quaternion<Single> op_Explicit(Quaternion<T> from) { }

	public static Quaternion<Int64> op_Explicit(Quaternion<T> from) { }

	public static Quaternion<Half> op_Explicit(Quaternion<T> from) { }

	public static Quaternion op_Explicit(Quaternion<T> from) { }

	public static bool op_Inequality(Quaternion<T> value1, Quaternion<T> value2) { }

	public static Quaternion<T> op_Multiply(Quaternion<T> value1, Quaternion<T> value2) { }

	public static Quaternion<T> op_Multiply(Quaternion<T> value1, T value2) { }

	public static Quaternion<T> op_Subtraction(Quaternion<T> value1, Quaternion<T> value2) { }

	public static Quaternion<T> op_UnaryNegation(Quaternion<T> value) { }

	public static Quaternion<T> Slerp(Quaternion<T> quaternion1, Quaternion<T> quaternion2, T amount) { }

	public static Quaternion<T> Subtract(Quaternion<T> value1, Quaternion<T> value2) { }

	[IsReadOnly]
	[NullableContext(1)]
	public virtual string ToString() { }

}

