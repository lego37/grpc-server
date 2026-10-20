namespace Silk.NET.Maths;

[DataContract]
public struct Plane : IEquatable<Plane`1<T>>
{
	[DataMember]
	public Vector3D<T> Normal; //Field offset: 0x0
	[DataMember]
	public T Distance; //Field offset: 0x0

	public Plane`1(T x, T y, T z, T distance) { }

	public Plane`1(Vector3D<T> normal, T distance) { }

	public Plane`1(Vector4D<T> value) { }

	public Plane<TOther> As() { }

	[IsReadOnly]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[IsReadOnly]
	public override bool Equals(Plane<T> other) { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

	public static bool op_Equality(Plane<T> value1, Plane<T> value2) { }

	public static Plane<Decimal> op_Explicit(Plane<T> from) { }

	public static Plane<UInt64> op_Explicit(Plane<T> from) { }

	public static Plane<Int32> op_Explicit(Plane<T> from) { }

	public static Plane<UInt32> op_Explicit(Plane<T> from) { }

	public static Plane<Int16> op_Explicit(Plane<T> from) { }

	public static Plane<UInt16> op_Explicit(Plane<T> from) { }

	public static Plane<Byte> op_Explicit(Plane<T> from) { }

	public static Plane op_Explicit(Plane<T> from) { }

	public static Plane<Double> op_Explicit(Plane<T> from) { }

	public static Plane<Int64> op_Explicit(Plane<T> from) { }

	public static Plane<Single> op_Explicit(Plane<T> from) { }

	public static Plane<Half> op_Explicit(Plane<T> from) { }

	public static Plane<SByte> op_Explicit(Plane<T> from) { }

	public static bool op_Inequality(Plane<T> value1, Plane<T> value2) { }

	[IsReadOnly]
	[NullableContext(1)]
	public virtual string ToString() { }

}

