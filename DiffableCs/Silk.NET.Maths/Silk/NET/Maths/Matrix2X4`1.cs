namespace Silk.NET.Maths;

[DataContract]
[DefaultMember("Item")]
public struct Matrix2X4 : IEquatable<Matrix2X4`1<T>>
{
	private static readonly Matrix2X4<T> _identity; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector4D<T> Row1; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector4D<T> Row2; //Field offset: 0x0

	[IgnoreDataMember]
	public Vector2D<T> Column1
	{
		 get { } //Length: 179
	}

	[IgnoreDataMember]
	public Vector2D<T> Column2
	{
		 get { } //Length: 180
	}

	[IgnoreDataMember]
	public Vector2D<T> Column3
	{
		 get { } //Length: 180
	}

	[IgnoreDataMember]
	public Vector2D<T> Column4
	{
		 get { } //Length: 180
	}

	public static Matrix2X4<T> Identity
	{
		 get { } //Length: 140
	}

	[IgnoreDataMember]
	public bool IsIdentity
	{
		[IsReadOnly]
		 get { } //Length: 2461
	}

	public Vector4D<T> Item
	{
		 get { } //Length: 214
	}

	public T Item
	{
		 get { } //Length: 277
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

	private static Matrix2X4`1() { }

	public Matrix2X4`1(Matrix4X2<T> value) { }

	public Matrix2X4`1(Matrix3X3<T> value) { }

	public Matrix2X4`1(Matrix3X4<T> value) { }

	public Matrix2X4`1(Matrix4X3<T> value) { }

	public Matrix2X4`1(Matrix3X2<T> value) { }

	public Matrix2X4`1(T m11, T m12, T m13, T m14, T m21, T m22, T m23, T m24) { }

	public Matrix2X4`1(Vector4D<T> row1, Vector4D<T> row2) { }

	[CompilerGenerated]
	internal static void <get_Item>g__ThrowHelper|36_1() { }

	[CompilerGenerated]
	internal static void <get_Item>g__VerifyBounds|36_0(int i) { }

	public Matrix2X4<TOther> As() { }

	[IsReadOnly]
	public override bool Equals(Matrix2X4<T> other) { }

	[IsReadOnly]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public Vector2D<T> get_Column1() { }

	public Vector2D<T> get_Column2() { }

	public Vector2D<T> get_Column3() { }

	public Vector2D<T> get_Column4() { }

	public static Matrix2X4<T> get_Identity() { }

	[IsReadOnly]
	public bool get_IsIdentity() { }

	public Vector4D<T> get_Item(int x) { }

	public T get_Item(int x, int j) { }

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
	public virtual int GetHashCode() { }

	public static Matrix2X4<T> op_Addition(Matrix2X4<T> value1, Matrix2X4<T> value2) { }

	public static bool op_Equality(Matrix2X4<T> value1, Matrix2X4<T> value2) { }

	public static Matrix2X4<Double> op_Explicit(Matrix2X4<T> from) { }

	public static Matrix2X4<Decimal> op_Explicit(Matrix2X4<T> from) { }

	public static Matrix2X4<SByte> op_Explicit(Matrix2X4<T> from) { }

	public static Matrix2X4<Byte> op_Explicit(Matrix2X4<T> from) { }

	public static Matrix2X4<UInt16> op_Explicit(Matrix2X4<T> from) { }

	public static Matrix2X4<UInt32> op_Explicit(Matrix2X4<T> from) { }

	public static Matrix2X4<Single> op_Explicit(Matrix2X4<T> from) { }

	public static Matrix2X4<Int32> op_Explicit(Matrix2X4<T> from) { }

	public static Matrix2X4<UInt64> op_Explicit(Matrix2X4<T> from) { }

	public static Matrix2X4<Int64> op_Explicit(Matrix2X4<T> from) { }

	public static Matrix2X4<Int16> op_Explicit(Matrix2X4<T> from) { }

	public static Matrix2X4<Half> op_Explicit(Matrix2X4<T> from) { }

	public static bool op_Inequality(Matrix2X4<T> value1, Matrix2X4<T> value2) { }

	public static Matrix3X4<T> op_Multiply(Matrix3X2<T> value1, Matrix2X4<T> value2) { }

	public static Matrix2X4<T> op_Multiply(Matrix2X4<T> value1, T value2) { }

	public static Matrix2X4<T> op_Multiply(Matrix2X2<T> value1, Matrix2X4<T> value2) { }

	public static Matrix2X3<T> op_Multiply(Matrix2X4<T> value1, Matrix4X3<T> value2) { }

	public static Vector4D<T> op_Multiply(Vector2D<T> value1, Matrix2X4<T> value2) { }

	public static Matrix2X4<T> op_Multiply(Matrix2X4<T> value1, Matrix4X4<T> value2) { }

	public static Matrix2X4<T> op_Subtraction(Matrix2X4<T> value1, Matrix2X4<T> value2) { }

	public static Matrix2X4<T> op_UnaryNegation(Matrix2X4<T> value) { }

	public void set_M11(T value) { }

	public void set_M12(T value) { }

	public void set_M13(T value) { }

	public void set_M14(T value) { }

	public void set_M21(T value) { }

	public void set_M22(T value) { }

	public void set_M23(T value) { }

	public void set_M24(T value) { }

	[IsReadOnly]
	[NullableContext(1)]
	public virtual string ToString() { }

}

