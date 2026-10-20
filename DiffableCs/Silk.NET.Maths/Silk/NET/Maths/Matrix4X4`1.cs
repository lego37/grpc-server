namespace Silk.NET.Maths;

[DataContract]
[DefaultMember("Item")]
public struct Matrix4X4 : IEquatable<Matrix4X4`1<T>>
{
	private static readonly Matrix4X4<T> _identity; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector4D<T> Row1; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector4D<T> Row2; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector4D<T> Row3; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector4D<T> Row4; //Field offset: 0x0

	[IgnoreDataMember]
	public Vector4D<T> Column1
	{
		 get { } //Length: 97
	}

	[IgnoreDataMember]
	public Vector4D<T> Column2
	{
		 get { } //Length: 98
	}

	[IgnoreDataMember]
	public Vector4D<T> Column3
	{
		 get { } //Length: 98
	}

	[IgnoreDataMember]
	public Vector4D<T> Column4
	{
		 get { } //Length: 98
	}

	public static Matrix4X4<T> Identity
	{
		 get { } //Length: 158
	}

	[IgnoreDataMember]
	public bool IsIdentity
	{
		[IsReadOnly]
		 get { } //Length: 4845
	}

	public T Item
	{
		 get { } //Length: 271
	}

	public Vector4D<T> Item
	{
		 get { } //Length: 214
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
	public T M14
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
	public T M24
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

	[DataMember]
	public T M34
	{
		[IsReadOnly]
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DataMember]
	public T M41
	{
		[IsReadOnly]
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DataMember]
	public T M42
	{
		[IsReadOnly]
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DataMember]
	public T M43
	{
		[IsReadOnly]
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DataMember]
	public T M44
	{
		[IsReadOnly]
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private static Matrix4X4`1() { }

	public Matrix4X4`1(T m11, T m12, T m13, T m14, T m21, T m22, T m23, T m24, T m31, T m32, T m33, T m34, T m41, T m42, T m43, T m44) { }

	public Matrix4X4`1(Matrix4X2<T> value) { }

	public Matrix4X4`1(Matrix2X4<T> value) { }

	public Matrix4X4`1(Matrix3X3<T> value) { }

	public Matrix4X4`1(Matrix3X4<T> value) { }

	public Matrix4X4`1(Matrix4X3<T> value) { }

	public Matrix4X4`1(Matrix3X2<T> value) { }

	public Matrix4X4`1(Vector4D<T> row1, Vector4D<T> row2, Vector4D<T> row3, Vector4D<T> row4) { }

	[CompilerGenerated]
	internal static void <get_Item>g__ThrowHelper|62_1() { }

	[CompilerGenerated]
	internal static void <get_Item>g__VerifyBounds|62_0(int i) { }

	public Matrix4X4<TOther> As() { }

	[IsReadOnly]
	public override bool Equals(Matrix4X4<T> other) { }

	[IsReadOnly]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public Vector4D<T> get_Column1() { }

	public Vector4D<T> get_Column2() { }

	public Vector4D<T> get_Column3() { }

	public Vector4D<T> get_Column4() { }

	public static Matrix4X4<T> get_Identity() { }

	[IsReadOnly]
	public bool get_IsIdentity() { }

	public T get_Item(int x, int y) { }

	public Vector4D<T> get_Item(int x) { }

	[IsReadOnly]
	public T get_M11() { }

	[IsReadOnly]
	public T get_M12() { }

	[IsReadOnly]
	public T get_M13() { }

	[IsReadOnly]
	public T get_M14() { }

	[IsReadOnly]
	public T get_M21() { }

	[IsReadOnly]
	public T get_M22() { }

	[IsReadOnly]
	public T get_M23() { }

	[IsReadOnly]
	public T get_M24() { }

	[IsReadOnly]
	public T get_M31() { }

	[IsReadOnly]
	public T get_M32() { }

	[IsReadOnly]
	public T get_M33() { }

	[IsReadOnly]
	public T get_M34() { }

	[IsReadOnly]
	public T get_M41() { }

	[IsReadOnly]
	public T get_M42() { }

	[IsReadOnly]
	public T get_M43() { }

	[IsReadOnly]
	public T get_M44() { }

	[IsReadOnly]
	public T GetDeterminant() { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public static Matrix4X4<T> op_Addition(Matrix4X4<T> value1, Matrix4X4<T> value2) { }

	public static bool op_Equality(Matrix4X4<T> value1, Matrix4X4<T> value2) { }

	public static Matrix4X4<Double> op_Explicit(Matrix4X4<T> from) { }

	public static Matrix4X4<Half> op_Explicit(Matrix4X4<T> from) { }

	public static Matrix4X4<Decimal> op_Explicit(Matrix4X4<T> from) { }

	public static Matrix4X4<SByte> op_Explicit(Matrix4X4<T> from) { }

	public static Matrix4X4<Int64> op_Explicit(Matrix4X4<T> from) { }

	public static Matrix4X4<UInt64> op_Explicit(Matrix4X4<T> from) { }

	public static Matrix4X4<Int32> op_Explicit(Matrix4X4<T> from) { }

	public static Matrix4X4<UInt32> op_Explicit(Matrix4X4<T> from) { }

	public static Matrix4X4<Byte> op_Explicit(Matrix4X4<T> from) { }

	public static Matrix4X4<UInt16> op_Explicit(Matrix4X4<T> from) { }

	public static Matrix4X4<Single> op_Explicit(Matrix4X4<T> from) { }

	public static Matrix4X4<Int16> op_Explicit(Matrix4X4<T> from) { }

	public static bool op_Inequality(Matrix4X4<T> value1, Matrix4X4<T> value2) { }

	public static Matrix3X4<T> op_Multiply(Matrix3X4<T> value1, Matrix4X4<T> value2) { }

	public static Vector4D<T> op_Multiply(Vector4D<T> value1, Matrix4X4<T> value2) { }

	public static Matrix4X4<T> op_Multiply(Matrix4X4<T> value1, Matrix4X4<T> value2) { }

	public static Matrix4X4<T> op_Multiply(Matrix4X4<T> value1, T value2) { }

	public static Matrix4X3<T> op_Multiply(Matrix4X4<T> value1, Matrix4X3<T> value2) { }

	public static Matrix4X4<T> op_Subtraction(Matrix4X4<T> value1, Matrix4X4<T> value2) { }

	public static Matrix4X4<T> op_UnaryNegation(Matrix4X4<T> value) { }

	public void set_M11(T value) { }

	public void set_M12(T value) { }

	public void set_M13(T value) { }

	public void set_M14(T value) { }

	public void set_M21(T value) { }

	public void set_M22(T value) { }

	public void set_M23(T value) { }

	public void set_M24(T value) { }

	public void set_M31(T value) { }

	public void set_M32(T value) { }

	public void set_M33(T value) { }

	public void set_M34(T value) { }

	public void set_M41(T value) { }

	public void set_M42(T value) { }

	public void set_M43(T value) { }

	public void set_M44(T value) { }

	[IsReadOnly]
	[NullableContext(1)]
	public virtual string ToString() { }

}

