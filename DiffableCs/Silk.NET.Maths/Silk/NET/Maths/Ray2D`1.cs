namespace Silk.NET.Maths;

[DataContract]
public struct Ray2D : IEquatable<Ray2D`1<T>>
{
	[DataMember]
	public Vector2D<T> Origin; //Field offset: 0x0
	[DataMember]
	public Vector2D<T> Direction; //Field offset: 0x0

	public Ray2D`1(Vector2D<T> origin, Vector2D<T> direction) { }

	public Ray2D<TOther> As() { }

	public override bool Equals(Ray2D<T> other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	[IsReadOnly]
	public Vector2D<T> GetPoint(T distance) { }

	public static bool op_Equality(Ray2D<T> value1, Ray2D<T> value2) { }

	public static bool op_Inequality(Ray2D<T> value1, Ray2D<T> value2) { }

}

