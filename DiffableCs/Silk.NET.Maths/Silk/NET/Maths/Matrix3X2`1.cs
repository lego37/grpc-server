namespace Silk.NET.Maths;

[DataContract]
[DefaultMember("Item")]
public struct Matrix3X2 : IEquatable<Matrix3X2`1<T>>
{
	private static readonly Matrix3X2<T> _identity; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector2D<T> Row1; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector2D<T> Row2; //Field offset: 0x0
	[IgnoreDataMember]
	public Vector2D<T> Row3; //Field offset: 0x0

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

	public static Matrix3X2<T> Identity
	{
		 get { } //Length: 164
	}

	[IgnoreDataMember]
	public bool IsIdentity
	{
		[IsReadOnly]
		 get { } //Length: 345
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

	private static Matrix3X2`1() { }

	public Matrix3X2`1(Matrix4X2<T> value) { }

	public Matrix3X2`1(Matrix2X4<T> value) { }

	public Matrix3X2`1(Matrix3X3<T> value) { }

	public Matrix3X2`1(Matrix3X4<T> value) { }

	public Matrix3X2`1(Matrix4X3<T> value) { }

	public Matrix3X2`1(Vector2D<T> row1, Vector2D<T> row2, Vector2D<T> row3) { }

	public Matrix3X2`1(T m11, T m12, T m21, T m22, T m31, T m32) { }

	[CompilerGenerated]
	internal static void <get_Item>g__ThrowHelper|27_1() { }

	[CompilerGenerated]
	internal static void <get_Item>g__VerifyBounds|27_0(int i) { }

	public Matrix3X2<TOther> As() { }

	[IsReadOnly]
	public override bool Equals(Matrix3X2<T> other) { }

	[IsReadOnly]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public Vector3D<T> get_Column1() { }

	public Vector3D<T> get_Column2() { }

	public static Matrix3X2<T> get_Identity() { }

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
	public T GetDeterminant() { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public static Matrix3X2<T> op_Addition(Matrix3X2<T> value1, Matrix3X2<T> value2) { }

	public static bool op_Equality(Matrix3X2<T> value1, Matrix3X2<T> value2) { }

	public static Matrix3X2<Half> op_Explicit(Matrix3X2<T> from) { }

	public static Matrix3X2<Double> op_Explicit(Matrix3X2<T> from) { }

	public static Matrix3X2<Decimal> op_Explicit(Matrix3X2<T> from) { }

	public static Matrix3X2<SByte> op_Explicit(Matrix3X2<T> from) { }

	public static Matrix3X2<Byte> op_Explicit(Matrix3X2<T> from) { }

	public static Matrix3X2<UInt32> op_Explicit(Matrix3X2<T> from) { }

	public static Matrix3X2<Int16> op_Explicit(Matrix3X2<T> from) { }

	public static Matrix3X2<Single> op_Explicit(Matrix3X2<T> from) { }

	public static Matrix3X2<Int32> op_Explicit(Matrix3X2<T> from) { }

	public static Matrix3X2<UInt64> op_Explicit(Matrix3X2<T> from) { }

	public static Matrix3X2<Int64> op_Explicit(Matrix3X2<T> from) { }

	public static Matrix3X2<UInt16> op_Explicit(Matrix3X2<T> from) { }

	public static Matrix3x2 op_Explicit(Matrix3X2<T> from) { }

	public static bool op_Inequality(Matrix3X2<T> value1, Matrix3X2<T> value2) { }

	public static Matrix3X3<T> op_Multiply(Matrix3X2<T> value1, Matrix2X3<T> value2) { }

	public static Matrix3X2<T> op_Multiply(Matrix3X2<T> value1, T value2) { }

	public static Matrix3X2<T> op_Multiply(Matrix3X3<T> value1, Matrix3X2<T> value2) { }

	public static Matrix3X2<T> op_Multiply(Matrix3X2<T> value1, Matrix2X2<T> value2) { }

	public static Vector2D<T> op_Multiply(Vector3D<T> value1, Matrix3X2<T> value2) { }

	public static Matrix3X2<T> op_Subtraction(Matrix3X2<T> value1, Matrix3X2<T> value2) { }

	public static Matrix3X2<T> op_UnaryNegation(Matrix3X2<T> value) { }

	public void set_M11(T value) { }

	public void set_M12(T value) { }

	public void set_M21(T value) { }

	public void set_M22(T value) { }

	public void set_M31(T value) { }

	public void set_M32(T value) { }

	[IsReadOnly]
	[NullableContext(1)]
	public virtual string ToString() { }

}

