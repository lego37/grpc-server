namespace Silk.NET.Maths;

[DataContract]
[DefaultMember("Item")]
public struct Matrix2X2 : IEquatable<Matrix2X2`1<T>>
{
	private static readonly Matrix2X2<T> _identity; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector2D<T> Row1; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector2D<T> Row2; //Field offset: 0x0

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

	public static Matrix2X2<T> Identity
	{
		 get { } //Length: 139
	}

	public bool IsIdentity
	{
		[IsReadOnly]
		 get { } //Length: 1269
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

	private static Matrix2X2`1() { }

	public Matrix2X2`1(Matrix4X2<T> value) { }

	public Matrix2X2`1(Matrix2X4<T> value) { }

	public Matrix2X2`1(Matrix3X4<T> value) { }

	public Matrix2X2`1(Matrix4X3<T> value) { }

	public Matrix2X2`1(Matrix3X2<T> value) { }

	public Matrix2X2`1(Vector2D<T> row1, Vector2D<T> row2) { }

	public Matrix2X2`1(T m11, T m12, T m21, T m22) { }

	[CompilerGenerated]
	internal static void <get_Item>g__ThrowHelper|20_1() { }

	[CompilerGenerated]
	internal static void <get_Item>g__VerifyBounds|20_0(int i) { }

	public Matrix2X2<TOther> As() { }

	[IsReadOnly]
	public override bool Equals(Matrix2X2<T> other) { }

	[IsReadOnly]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public Vector2D<T> get_Column1() { }

	public Vector2D<T> get_Column2() { }

	public static Matrix2X2<T> get_Identity() { }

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
	public T GetDeterminant() { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public static Matrix2X2<T> op_Addition(Matrix2X2<T> value1, Matrix2X2<T> value2) { }

	public static bool op_Equality(Matrix2X2<T> value1, Matrix2X2<T> value2) { }

	public static Matrix2X2<Decimal> op_Explicit(Matrix2X2<T> from) { }

	public static Matrix2X2<Double> op_Explicit(Matrix2X2<T> from) { }

	public static Matrix2X2<Single> op_Explicit(Matrix2X2<T> from) { }

	public static Matrix2X2<Half> op_Explicit(Matrix2X2<T> from) { }

	public static Matrix2X2<UInt16> op_Explicit(Matrix2X2<T> from) { }

	public static Matrix2X2<Int32> op_Explicit(Matrix2X2<T> from) { }

	public static Matrix2X2<UInt32> op_Explicit(Matrix2X2<T> from) { }

	public static Matrix2X2<SByte> op_Explicit(Matrix2X2<T> from) { }

	public static Matrix2X2<UInt64> op_Explicit(Matrix2X2<T> from) { }

	public static Matrix2X2<Int64> op_Explicit(Matrix2X2<T> from) { }

	public static Matrix2X2<Int16> op_Explicit(Matrix2X2<T> from) { }

	public static Matrix2X2<Byte> op_Explicit(Matrix2X2<T> from) { }

	public static bool op_Inequality(Matrix2X2<T> value1, Matrix2X2<T> value2) { }

	public static Matrix2X2<T> op_Multiply(Matrix2X2<T> value1, Matrix2X2<T> value2) { }

	public static Matrix2X2<T> op_Multiply(Matrix2X2<T> value1, T value2) { }

	public static Vector2D<T> op_Multiply(Vector2D<T> value1, Matrix2X2<T> value2) { }

	public static Matrix2X2<T> op_Subtraction(Matrix2X2<T> value1, Matrix2X2<T> value2) { }

	public static Matrix2X2<T> op_UnaryNegation(Matrix2X2<T> value) { }

	public void set_M11(T value) { }

	public void set_M12(T value) { }

	public void set_M21(T value) { }

	public void set_M22(T value) { }

	[IsReadOnly]
	[NullableContext(1)]
	public virtual string ToString() { }

}

