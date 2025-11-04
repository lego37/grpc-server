namespace Silk.NET.Maths;

[DataContract]
public struct Sphere : IEquatable<Sphere`1<T>>
{
	[DataMember]
	public Vector3D<T> Center; //Field offset: 0x0
	[DataMember]
	public T Radius; //Field offset: 0x0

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

	public Sphere`1(Vector3D<T> center, T radius) { }

	public Sphere<TOther> As() { }

	public bool Contains(Vector3D<T> point) { }

	public bool Contains(Sphere<T> other) { }

	public override bool Equals(Sphere<T> other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public T get_Diameter() { }

	public T get_SquaredRadius() { }

	public T GetDistanceToNearestEdge(Vector3D<T> point) { }

	public T GetDistanceToNearestEdgeSquared(Vector3D<T> point) { }

	public virtual int GetHashCode() { }

	public Sphere<T> GetInflated(Vector3D<T> point) { }

	public Sphere<T> GetTranslated(Vector3D<T> distance) { }

	public static bool op_Equality(Sphere<T> value1, Sphere<T> value2) { }

	public static bool op_Inequality(Sphere<T> value1, Sphere<T> value2) { }

}

