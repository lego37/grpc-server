namespace Silk.NET.Maths;

[DataContract]
[DefaultMember("Item")]
public struct Vector3D : IEquatable<Vector3D`1<T>>, IFormattable
{
	[DataMember]
	public T X; //Field offset: 0x0
	[DataMember]
	public T Y; //Field offset: 0x0
	[DataMember]
	public T Z; //Field offset: 0x0

	public T Item
	{
		 get { } //Length: 102
	}

	public T Length
	{
		 get { } //Length: 244
	}

	public T LengthSquared
	{
		 get { } //Length: 91
	}

	public static Vector3D<T> One
	{
		 get { } //Length: 203
	}

	public static Vector3D<T> UnitX
	{
		 get { } //Length: 346
	}

	public static Vector3D<T> UnitY
	{
		 get { } //Length: 346
	}

	public static Vector3D<T> UnitZ
	{
		 get { } //Length: 346
	}

	public static Vector3D<T> Zero
	{
		 get { } //Length: 12
	}

	public Vector3D`1(T value) { }

	public Vector3D`1(Vector2D<T> value, T z) { }

	public Vector3D`1(T x, T y, T z) { }

	[CompilerGenerated]
	internal static void <get_Item>g__ThrowHelper|17_1() { }

	[CompilerGenerated]
	internal static void <get_Item>g__VerifyBounds|17_0(int i) { }

	public Vector3D<TOther> As() { }

	[IsReadOnly]
	public void CopyTo(T[] array, int index) { }

	[IsReadOnly]
	public void CopyTo(T[] array) { }

	[IsReadOnly]
	public override bool Equals(Vector3D<T> other) { }

	[IsReadOnly]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public T get_Item(int i) { }

	public T get_Length() { }

	public T get_LengthSquared() { }

	public static Vector3D<T> get_One() { }

	public static Vector3D<T> get_UnitX() { }

	public static Vector3D<T> get_UnitY() { }

	public static Vector3D<T> get_UnitZ() { }

	public static Vector3D<T> get_Zero() { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public static Vector3D<T> op_Addition(Vector3D<T> left, Vector3D<T> right) { }

	public static Vector3D<T> op_Division(Vector3D<T> value1, T value2) { }

	public static Vector3D<T> op_Division(Vector3D<T> left, Vector3D<T> right) { }

	public static bool op_Equality(Vector3D<T> left, Vector3D<T> right) { }

	public static Vector3D<Decimal> op_Explicit(Vector3D<T> from) { }

	public static Vector3D<Int16> op_Explicit(Vector3D<T> from) { }

	public static Vector3D<UInt16> op_Explicit(Vector3D<T> from) { }

	public static Vector3D<Byte> op_Explicit(Vector3D<T> from) { }

	public static Vector3D<SByte> op_Explicit(Vector3D<T> from) { }

	public static Vector3D<UInt64> op_Explicit(Vector3D<T> from) { }

	public static Vector3D<Double> op_Explicit(Vector3D<T> from) { }

	public static Vector3D<UInt32> op_Explicit(Vector3D<T> from) { }

	public static Vector3 op_Explicit(Vector3D<T> from) { }

	public static Vector3D<Half> op_Explicit(Vector3D<T> from) { }

	public static Vector3D<Int64> op_Explicit(Vector3D<T> from) { }

	public static Vector3D<Single> op_Explicit(Vector3D<T> from) { }

	public static Vector3D<Int32> op_Explicit(Vector3D<T> from) { }

	public static bool op_Inequality(Vector3D<T> left, Vector3D<T> right) { }

	public static Vector3D<T> op_Multiply(Vector3D<T> left, Vector3D<T> right) { }

	public static Vector3D<T> op_Multiply(Vector3D<T> left, T right) { }

	public static Vector3D<T> op_Multiply(T left, Vector3D<T> right) { }

	public static Vector3D<T> op_Subtraction(Vector3D<T> left, Vector3D<T> right) { }

	public static Vector3D<T> op_UnaryNegation(Vector3D<T> value) { }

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

