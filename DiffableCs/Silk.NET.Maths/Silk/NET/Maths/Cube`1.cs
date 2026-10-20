namespace Silk.NET.Maths;

[DataContract]
public struct Cube : IEquatable<Cube`1<T>>
{
	[DataMember]
	public Vector3D<T> Origin; //Field offset: 0x0
	[DataMember]
	public Vector3D<T> Size; //Field offset: 0x0

	[IgnoreDataMember]
	public Vector3D<T> Center
	{
		 get { } //Length: 463
	}

	[IgnoreDataMember]
	public Vector3D<T> HalfSize
	{
		 get { } //Length: 561
	}

	[IgnoreDataMember]
	public Vector3D<T> Max
	{
		 get { } //Length: 457
	}

	public Cube`1(Vector3D<T> origin, Vector3D<T> size) { }

	public Cube<TOther> As() { }

	public bool Contains(Vector3D<T> point) { }

	public bool Contains(Cube<T> other) { }

	public override bool Equals(Cube<T> other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public Vector3D<T> get_Center() { }

	public Vector3D<T> get_HalfSize() { }

	public Vector3D<T> get_Max() { }

	public T GetDistanceToNearestEdge(Vector3D<T> point) { }

	public virtual int GetHashCode() { }

	public Cube<T> GetInflated(Vector3D<T> point) { }

	public Cube<T> GetScaled(Vector3D<TScale> scale, Vector3D<T> anchor) { }

	public Cube<T> GetScaled(Vector3D<T> scale, Vector3D<T> anchor) { }

	public Cube<T> GetTranslated(Vector3D<T> distance) { }

	public static bool op_Equality(Cube<T> value1, Cube<T> value2) { }

	public static bool op_Inequality(Cube<T> value1, Cube<T> value2) { }

}

