namespace Silk.NET.Maths;

[DataContract]
public struct Box2D : IEquatable<Box2D`1<T>>
{
	[DataMember]
	public Vector2D<T> Min; //Field offset: 0x0
	[DataMember]
	public Vector2D<T> Max; //Field offset: 0x0

	[IgnoreDataMember]
	public Vector2D<T> Center
	{
		 get { } //Length: 794
	}

	[IgnoreDataMember]
	public Vector2D<T> Size
	{
		 get { } //Length: 457
	}

	public Box2D`1(Vector2D<T> min, Vector2D<T> max) { }

	public Box2D<TOther> As() { }

	public bool Contains(Vector2D<T> point) { }

	public bool Contains(Box2D<T> other) { }

	public override bool Equals(Box2D<T> other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public Vector2D<T> get_Center() { }

	public Vector2D<T> get_Size() { }

	public T GetDistanceToNearestEdge(Vector2D<T> point) { }

	public virtual int GetHashCode() { }

	public Box2D<T> GetInflated(Vector2D<T> point) { }

	public Box2D<T> GetScaled(Vector2D<T> scale, Vector2D<T> anchor) { }

	public Box2D<T> GetScaled(Vector2D<TScale> scale, Vector2D<T> anchor) { }

	public Box2D<T> GetTranslated(Vector2D<T> distance) { }

	public static bool op_Equality(Box2D<T> value1, Box2D<T> value2) { }

	public static bool op_Inequality(Box2D<T> value1, Box2D<T> value2) { }

}

