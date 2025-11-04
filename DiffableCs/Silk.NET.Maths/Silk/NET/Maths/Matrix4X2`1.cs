namespace Silk.NET.Maths;

[DataContract]
[DefaultMember("Item")]
public struct Matrix4X2 : IEquatable<Matrix4X2`1<T>>
{
	private static readonly Matrix4X2<T> _identity; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector2D<T> Row1; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector2D<T> Row2; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector2D<T> Row3; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector2D<T> Row4; //Field offset: 0x0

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

	public static Matrix4X2<T> Identity
	{
		 get { } //Length: 140
	}

	[IgnoreDataMember]
	public bool IsIdentity
	{
		[IsReadOnly]
		 get { } //Length: 2461
	}

	public Vector2D<T> Item
	{
		 get { } //Length: 215
	}

	public T Item
	{
		 get { } //Length: 273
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

	private static Matrix4X2`1() { }

	public Matrix4X2`1(Matrix2X4<T> value) { }

	public Matrix4X2`1(Matrix3X3<T> value) { }

	public Matrix4X2`1(Matrix3X4<T> value) { }

	public Matrix4X2`1(Matrix4X3<T> value) { }

	public Matrix4X2`1(Matrix3X2<T> value) { }

	public Matrix4X2`1(T m11, T m12, T m21, T m22, T m31, T m32, T m41, T m42) { }

	public Matrix4X2`1(Vector2D<T> row1, Vector2D<T> row2, Vector2D<T> row3, Vector2D<T> row4) { }

	[CompilerGenerated]
	internal static void <get_Item>g__ThrowHelper|34_1() { }

	[CompilerGenerated]
	internal static void <get_Item>g__VerifyBounds|34_0(int i) { }

	public Matrix4X2<TOther> As() { }

	[IsReadOnly]
	public override bool Equals(Matrix4X2<T> other) { }

	[IsReadOnly]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public Vector4D<T> get_Column1() { }

	public Vector4D<T> get_Column2() { }

	public static Matrix4X2<T> get_Identity() { }

	[IsReadOnly]
	public bool get_IsIdentity() { }

	public Vector2D<T> get_Item(int x) { }

	public T get_Item(int x, int y) { }

	[IsReadOnly]
	public T get_M11() { }

	[IsReadOnly]
	public T get_M12() { }

	[IsReadOnly]
	public T get_M21() { }

	[IsReadOnly]
	public T get_M22() { }

	[IsReadOnly]
	public T get_M31() { }

	[IsReadOnly]
	public T get_M32() { }

	[IsReadOnly]
	public T get_M41() { }

	[IsReadOnly]
	public T get_M42() { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public static Matrix4X2<T> op_Addition(Matrix4X2<T> value1, Matrix4X2<T> value2) { }

	public static bool op_Equality(Matrix4X2<T> value1, Matrix4X2<T> value2) { }

	public static Matrix4X2<Int16> op_Explicit(Matrix4X2<T> from) { }

	public static Matrix4X2<Byte> op_Explicit(Matrix4X2<T> from) { }

	public static Matrix4X2<SByte> op_Explicit(Matrix4X2<T> from) { }

	public static Matrix4X2<Decimal> op_Explicit(Matrix4X2<T> from) { }

	public static Matrix4X2<Double> op_Explicit(Matrix4X2<T> from) { }

	public static Matrix4X2<Single> op_Explicit(Matrix4X2<T> from) { }

	public static Matrix4X2<Int64> op_Explicit(Matrix4X2<T> from) { }

	public static Matrix4X2<Half> op_Explicit(Matrix4X2<T> from) { }

	public static Matrix4X2<UInt32> op_Explicit(Matrix4X2<T> from) { }

	public static Matrix4X2<Int32> op_Explicit(Matrix4X2<T> from) { }

	public static Matrix4X2<UInt16> op_Explicit(Matrix4X2<T> from) { }

	public static Matrix4X2<UInt64> op_Explicit(Matrix4X2<T> from) { }

	public static bool op_Inequality(Matrix4X2<T> value1, Matrix4X2<T> value2) { }

	public static Matrix4X2<T> op_Multiply(Matrix4X4<T> value1, Matrix4X2<T> value2) { }

	public static Matrix4X2<T> op_Multiply(Matrix4X2<T> value1, T value2) { }

	public static Vector2D<T> op_Multiply(Vector4D<T> value1, Matrix4X2<T> value2) { }

	public static Matrix3X2<T> op_Multiply(Matrix3X4<T> value1, Matrix4X2<T> value2) { }

	public static Matrix2X2<T> op_Multiply(Matrix2X4<T> value1, Matrix4X2<T> value2) { }

	public static Matrix4X4<T> op_Multiply(Matrix4X2<T> value1, Matrix2X4<T> value2) { }

	public static Matrix4X3<T> op_Multiply(Matrix4X2<T> value1, Matrix2X3<T> value2) { }

	public static Matrix4X2<T> op_Multiply(Matrix4X2<T> value1, Matrix2X2<T> value2) { }

	public static Matrix4X2<T> op_Subtraction(Matrix4X2<T> value1, Matrix4X2<T> value2) { }

	public static Matrix4X2<T> op_UnaryNegation(Matrix4X2<T> value) { }

	public void set_M11(T value) { }

	public void set_M12(T value) { }

	public void set_M21(T value) { }

	public void set_M22(T value) { }

	public void set_M31(T value) { }

	public void set_M32(T value) { }

	public void set_M41(T value) { }

	public void set_M42(T value) { }

	[IsReadOnly]
	[NullableContext(1)]
	public virtual string ToString() { }

}

