namespace Silk.NET.Maths;

[DataContract]
public struct Circle : IEquatable<Circle`1<T>>
{
	[DataMember]
	public Vector2D<T> Center; //Field offset: 0x0
	[DataMember]
	public T Radius; //Field offset: 0x0

	[IgnoreDataMember]
	public T Circumference
	{
		 get { } //Length: 576
	}

	[IgnoreDataMember]
	public T Diameter
	{
		 get { } //Length: 576
	}

	[IgnoreDataMember]
	public T SquaredRadius
	{
		 get { } //Length: 512
	}

	public Circle`1(Vector2D<T> center, T radius) { }

	public Circle<TOther> As() { }

	public bool Contains(Vector2D<T> point) { }

	public bool Contains(Circle<T> other) { }

	public override bool Equals(Circle<T> other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public T get_Circumference() { }

	public T get_Diameter() { }

	public T get_SquaredRadius() { }

	public T GetDistanceToNearestEdge(Vector2D<T> point) { }

	public T GetDistanceToNearestEdgeSquared(Vector2D<T> point) { }

	public virtual int GetHashCode() { }

	public Circle<T> GetInflated(Vector2D<T> point) { }

	public Circle<T> GetTranslated(Vector2D<T> distance) { }

	public static bool op_Equality(Circle<T> value1, Circle<T> value2) { }

	public static bool op_Inequality(Circle<T> value1, Circle<T> value2) { }

}

