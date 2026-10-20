namespace Silk.NET.Maths;

[DataContract]
[DefaultMember("Item")]
public struct Vector2D : IEquatable<Vector2D`1<T>>, IFormattable
{
	[DataMember]
	public T X; //Field offset: 0x0
	[DataMember]
	public T Y; //Field offset: 0x0

	public T Item
	{
		 get { } //Length: 102
	}

	public T Length
	{
		 get { } //Length: 207
	}

	public T LengthSquared
	{
		[IsReadOnly]
		 get { } //Length: 60
	}

	public static Vector2D<T> One
	{
		 get { } //Length: 181
	}

	public static Vector2D<T> UnitX
	{
		 get { } //Length: 253
	}

	public static Vector2D<T> UnitY
	{
		 get { } //Length: 253
	}

	public static Vector2D<T> Zero
	{
		 get { } //Length: 3
	}

	public Vector2D`1(T value) { }

	public Vector2D`1(T x, T y) { }

	[CompilerGenerated]
	internal static void <get_Item>g__ThrowHelper|13_1() { }

	[CompilerGenerated]
	internal static void <get_Item>g__VerifyBounds|13_0(int i) { }

	public Vector2D<TOther> As() { }

	[IsReadOnly]
	public void CopyTo(T[] array) { }

	[IsReadOnly]
	public void CopyTo(T[] array, int index) { }

	[IsReadOnly]
	public override bool Equals(Vector2D<T> other) { }

	[IsReadOnly]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public T get_Item(int i) { }

	public T get_Length() { }

	[IsReadOnly]
	public T get_LengthSquared() { }

	public static Vector2D<T> get_One() { }

	public static Vector2D<T> get_UnitX() { }

	public static Vector2D<T> get_UnitY() { }

	public static Vector2D<T> get_Zero() { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public static Vector2D<T> op_Addition(Vector2D<T> left, Vector2D<T> right) { }

	public static Vector2D<T> op_Division(Vector2D<T> value1, T value2) { }

	public static Vector2D<T> op_Division(Vector2D<T> left, Vector2D<T> right) { }

	public static bool op_Equality(Vector2D<T> left, Vector2D<T> right) { }

	public static Vector2D<SByte> op_Explicit(Vector2D<T> from) { }

	public static Vector2D<Decimal> op_Explicit(Vector2D<T> from) { }

	public static Vector2D<Single> op_Explicit(Vector2D<T> from) { }

	public static Vector2D<Double> op_Explicit(Vector2D<T> from) { }

	public static Vector2 op_Explicit(Vector2D<T> from) { }

	public static Vector2D<Half> op_Explicit(Vector2D<T> from) { }

	public static Vector2D<UInt16> op_Explicit(Vector2D<T> from) { }

	public static Vector2D<UInt32> op_Explicit(Vector2D<T> from) { }

	public static Vector2D<Int32> op_Explicit(Vector2D<T> from) { }

	public static Vector2D<UInt64> op_Explicit(Vector2D<T> from) { }

	public static Vector2D<Int64> op_Explicit(Vector2D<T> from) { }

	public static Vector2D<Byte> op_Explicit(Vector2D<T> from) { }

	public static Vector2D<Int16> op_Explicit(Vector2D<T> from) { }

	public static bool op_Inequality(Vector2D<T> left, Vector2D<T> right) { }

	public static Vector2D<T> op_Multiply(T left, Vector2D<T> right) { }

	public static Vector2D<T> op_Multiply(Vector2D<T> left, T right) { }

	public static Vector2D<T> op_Multiply(Vector2D<T> left, Vector2D<T> right) { }

	public static Vector2D<T> op_Subtraction(Vector2D<T> left, Vector2D<T> right) { }

	public static Vector2D<T> op_UnaryNegation(Vector2D<T> value) { }

	[IsReadOnly]
	[NullableContext(1)]
	public string ToString(string format) { }

	[IsReadOnly]
	[NullableContext(1)]
	public virtual string ToString() { }

	[IsReadOnly]
	[NullableContext(2)]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

