namespace Silk.NET.Maths;

[DataContract]
[DefaultMember("Item")]
public struct Matrix3X3 : IEquatable<Matrix3X3`1<T>>
{
	private static readonly Matrix3X3<T> _identity; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector3D<T> Row1; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector3D<T> Row2; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector3D<T> Row3; //Field offset: 0x0

	[IgnoreDataMember]
	public Vector3D<T> Column1
	{
		 get { } //Length: 95
	}

	[IgnoreDataMember]
	public Vector3D<T> Column2
	{
		 get { } //Length: 96
	}

	[IgnoreDataMember]
	public Vector3D<T> Column3
	{
		 get { } //Length: 96
	}

	public static Matrix3X3<T> Identity
	{
		 get { } //Length: 167
	}

	[IgnoreDataMember]
	public bool IsIdentity
	{
		[IsReadOnly]
		 get { } //Length: 2759
	}

	public Vector3D<T> Item
	{
		 get { } //Length: 248
	}

	public T Item
	{
		 get { } //Length: 274
	}

	[DataMember]
	public T M11
	{
		[IsReadOnly]
		 get { } //Length: 4
		 set { } //Length: 3
	}

	[DataMember]
	public T M12
	{
		[IsReadOnly]
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DataMember]
	public T M13
	{
		[IsReadOnly]
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DataMember]
	public T M21
	{
		[IsReadOnly]
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DataMember]
	public T M22
	{
		[IsReadOnly]
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DataMember]
	public T M23
	{
		[IsReadOnly]
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DataMember]
	public T M31
	{
		[IsReadOnly]
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DataMember]
	public T M32
	{
		[IsReadOnly]
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DataMember]
	public T M33
	{
		[IsReadOnly]
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private static Matrix3X3`1() { }

	public Matrix3X3`1(Matrix4X4<T> value) { }

	public Matrix3X3`1(Matrix4X2<T> value) { }

	public Matrix3X3`1(Matrix2X4<T> value) { }

	public Matrix3X3`1(Matrix3X3<T> value) { }

	public Matrix3X3`1(Matrix3X4<T> value) { }

	public Matrix3X3`1(Matrix4X3<T> value) { }

	public Matrix3X3`1(Matrix3X2<T> value) { }

	public Matrix3X3`1(T m11, T m12, T m13, T m21, T m22, T m23, T m31, T m32, T m33) { }

	public Matrix3X3`1(Vector3D<T> row1, Vector3D<T> row2, Vector3D<T> row3) { }

	[CompilerGenerated]
	internal static void <get_Item>g__ThrowHelper|38_1() { }

	[CompilerGenerated]
	internal static void <get_Item>g__VerifyBounds|38_0(int i) { }

	public Matrix3X3<TOther> As() { }

	[IsReadOnly]
	public override bool Equals(Matrix3X3<T> other) { }

	[IsReadOnly]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public Vector3D<T> get_Column1() { }

	public Vector3D<T> get_Column2() { }

	public Vector3D<T> get_Column3() { }

	public static Matrix3X3<T> get_Identity() { }

	[IsReadOnly]
	public bool get_IsIdentity() { }

	public Vector3D<T> get_Item(int x) { }

	public T get_Item(int x, int i) { }

	[IsReadOnly]
	public T get_M11() { }

	[IsReadOnly]
	public T get_M12() { }

	[IsReadOnly]
	public T get_M13() { }

	[IsReadOnly]
	public T get_M21() { }

	[IsReadOnly]
	public T get_M22() { }

	[IsReadOnly]
	public T get_M23() { }

	[IsReadOnly]
	public T get_M31() { }

	[IsReadOnly]
	public T get_M32() { }

	[IsReadOnly]
	public T get_M33() { }

	[IsReadOnly]
	public T GetDeterminant() { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public static Matrix3X3<T> op_Addition(Matrix3X3<T> value1, Matrix3X3<T> value2) { }

	public static bool op_Equality(Matrix3X3<T> value1, Matrix3X3<T> value2) { }

	public static Matrix3X3<Single> op_Explicit(Matrix3X3<T> from) { }

	public static Matrix3X3<Double> op_Explicit(Matrix3X3<T> from) { }

	public static Matrix3X3<Decimal> op_Explicit(Matrix3X3<T> from) { }

	public static Matrix3X3<SByte> op_Explicit(Matrix3X3<T> from) { }

	public static Matrix3X3<UInt32> op_Explicit(Matrix3X3<T> from) { }

	public static Matrix3X3<UInt16> op_Explicit(Matrix3X3<T> from) { }

	public static Matrix3X3<Int16> op_Explicit(Matrix3X3<T> from) { }

	public static Matrix3X3<Int32> op_Explicit(Matrix3X3<T> from) { }

	public static Matrix3X3<UInt64> op_Explicit(Matrix3X3<T> from) { }

	public static Matrix3X3<Int64> op_Explicit(Matrix3X3<T> from) { }

	public static Matrix3X3<Byte> op_Explicit(Matrix3X3<T> from) { }

	public static Matrix3X3<Half> op_Explicit(Matrix3X3<T> from) { }

	public static bool op_Inequality(Matrix3X3<T> value1, Matrix3X3<T> value2) { }

	public static Matrix3X3<T> op_Multiply(Matrix3X3<T> value1, T value2) { }

	public static Vector3D<T> op_Multiply(Vector3D<T> value1, Matrix3X3<T> value2) { }

	public static Matrix3X3<T> op_Multiply(Matrix3X3<T> value1, Matrix3X3<T> value2) { }

	public static Matrix3X3<T> op_Subtraction(Matrix3X3<T> value1, Matrix3X3<T> value2) { }

	public static Matrix3X3<T> op_UnaryNegation(Matrix3X3<T> value) { }

	public void set_M11(T value) { }

	public void set_M12(T value) { }

	public void set_M13(T value) { }

	public void set_M21(T value) { }

	public void set_M22(T value) { }

	public void set_M23(T value) { }

	public void set_M31(T value) { }

	public void set_M32(T value) { }

	public void set_M33(T value) { }

	[IsReadOnly]
	[NullableContext(1)]
	public virtual string ToString() { }

}

