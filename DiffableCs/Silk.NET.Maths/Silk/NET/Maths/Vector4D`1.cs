namespace Silk.NET.Maths;

[DataContract]
[DefaultMember("Item")]
public struct Vector4D : IEquatable<Vector4D`1<T>>, IFormattable
{
	[DataMember]
	public T X; //Field offset: 0x0
	[DataMember]
	public T Y; //Field offset: 0x0
	[DataMember]
	public T Z; //Field offset: 0x0
	[DataMember]
	public T W; //Field offset: 0x0

	public T Item
	{
		 get { } //Length: 101
	}

	public T Length
	{
		 get { } //Length: 207
	}

	public T LengthSquared
	{
		 get { } //Length: 57
	}

	public static Vector4D<T> One
	{
		 get { } //Length: 188
	}

	public static Vector4D<T> UnitW
	{
		 get { } //Length: 389
	}

	public static Vector4D<T> UnitX
	{
		 get { } //Length: 389
	}

	public static Vector4D<T> UnitY
	{
		 get { } //Length: 389
	}

	public static Vector4D<T> UnitZ
	{
		 get { } //Length: 389
	}

	public static Vector4D<T> Zero
	{
		 get { } //Length: 3
	}

	public Vector4D`1(T value) { }

	public Vector4D`1(Vector2D<T> value, T z, T w) { }

	public Vector4D`1(Vector3D<T> value, T w) { }

	public Vector4D`1(T x, T y, T z, T w) { }

	[CompilerGenerated]
	internal static void <get_Item>g__ThrowHelper|5_1() { }

	[CompilerGenerated]
	internal static void <get_Item>g__VerifyBounds|5_0(int i) { }

	public Vector4D<TOther> As() { }

	[IsReadOnly]
	public void CopyTo(T[] array, int index) { }

	[IsReadOnly]
	public void CopyTo(T[] array) { }

	[IsReadOnly]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[IsReadOnly]
	public override bool Equals(Vector4D<T> other) { }

	public T get_Item(int i) { }

	public T get_Length() { }

	public T get_LengthSquared() { }

	public static Vector4D<T> get_One() { }

	public static Vector4D<T> get_UnitW() { }

	public static Vector4D<T> get_UnitX() { }

	public static Vector4D<T> get_UnitY() { }

	public static Vector4D<T> get_UnitZ() { }

	public static Vector4D<T> get_Zero() { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public static Vector4D<T> op_Addition(Vector4D<T> left, Vector4D<T> right) { }

	public static Vector4D<T> op_Division(Vector4D<T> value1, T value2) { }

	public static Vector4D<T> op_Division(Vector4D<T> left, Vector4D<T> right) { }

	public static bool op_Equality(Vector4D<T> left, Vector4D<T> right) { }

	public static Vector4D<Double> op_Explicit(Vector4D<T> from) { }

	public static Vector4D<Int16> op_Explicit(Vector4D<T> from) { }

	public static Vector4D<UInt16> op_Explicit(Vector4D<T> from) { }

	public static Vector4D<Byte> op_Explicit(Vector4D<T> from) { }

	public static Vector4D<SByte> op_Explicit(Vector4D<T> from) { }

	public static Vector4D<Decimal> op_Explicit(Vector4D<T> from) { }

	public static Vector4D<UInt64> op_Explicit(Vector4D<T> from) { }

	public static Vector4 op_Explicit(Vector4D<T> from) { }

	public static Vector4D<Half> op_Explicit(Vector4D<T> from) { }

	public static Vector4D<UInt32> op_Explicit(Vector4D<T> from) { }

	public static Vector4D<Int64> op_Explicit(Vector4D<T> from) { }

	public static Vector4D<Single> op_Explicit(Vector4D<T> from) { }

	public static Vector4D<Int32> op_Explicit(Vector4D<T> from) { }

	public static bool op_Inequality(Vector4D<T> left, Vector4D<T> right) { }

	public static Vector4D<T> op_Multiply(Vector4D<T> left, Vector4D<T> right) { }

	public static Vector4D<T> op_Multiply(Vector4D<T> left, T right) { }

	public static Vector4D<T> op_Multiply(T left, Vector4D<T> right) { }

	public static Vector4D<T> op_Subtraction(Vector4D<T> left, Vector4D<T> right) { }

	public static Vector4D<T> op_UnaryNegation(Vector4D<T> value) { }

	[IsReadOnly]
	[NullableContext(2)]
	public override string ToString(string format, IFormatProvider formatProvider) { }

	[IsReadOnly]
	[NullableContext(1)]
	public string ToString(string format) { }

	[IsReadOnly]
	[NullableContext(1)]
	public virtual string ToString() { }

}

