namespace Silk.NET.Maths;

[DataContract]
public struct Rectangle : IEquatable<Rectangle`1<T>>
{
	[DataMember]
	public Vector2D<T> Origin; //Field offset: 0x0
	[DataMember]
	public Vector2D<T> Size; //Field offset: 0x0

	[IgnoreDataMember]
	public Vector2D<T> Center
	{
		 get { } //Length: 463
	}

	[IgnoreDataMember]
	public Vector2D<T> HalfSize
	{
		 get { } //Length: 561
	}

	[IgnoreDataMember]
	public Vector2D<T> Max
	{
		 get { } //Length: 457
	}

	public Rectangle`1(Vector2D<T> origin, Vector2D<T> size) { }

	public Rectangle<TOther> As() { }

	public bool Contains(Vector2D<T> point) { }

	public bool Contains(Rectangle<T> other) { }

	public override bool Equals(Rectangle<T> other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public Vector2D<T> get_Center() { }

	public Vector2D<T> get_HalfSize() { }

	public Vector2D<T> get_Max() { }

	public T GetDistanceToNearestEdge(Vector2D<T> point) { }

	public virtual int GetHashCode() { }

	public Rectangle<T> GetInflated(Vector2D<T> point) { }

	public Rectangle<T> GetScaled(Vector2D<TScale> scale, Vector2D<T> anchor) { }

	public Rectangle<T> GetScaled(Vector2D<T> scale, Vector2D<T> anchor) { }

	public Rectangle<T> GetTranslated(Vector2D<T> distance) { }

	public static bool op_Equality(Rectangle<T> value1, Rectangle<T> value2) { }

	public static bool op_Inequality(Rectangle<T> value1, Rectangle<T> value2) { }

}

