namespace Silk.NET.Maths;

[DataContract]
public struct Box3D : IEquatable<Box3D`1<T>>
{
	[DataMember]
	public Vector3D<T> Min; //Field offset: 0x0
	[DataMember]
	public Vector3D<T> Max; //Field offset: 0x0

	[IgnoreDataMember]
	public Vector3D<T> Center
	{
		 get { } //Length: 794
	}

	[IgnoreDataMember]
	public Vector3D<T> Size
	{
		 get { } //Length: 457
	}

	public Box3D`1(Vector3D<T> min, Vector3D<T> max) { }

	public Box3D<TOther> As() { }

	public bool Contains(Vector3D<T> point) { }

	public bool Contains(Box3D<T> other) { }

	public override bool Equals(Box3D<T> other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public Vector3D<T> get_Center() { }

	public Vector3D<T> get_Size() { }

	public T GetDistanceToNearestEdge(Vector3D<T> point) { }

	public virtual int GetHashCode() { }

	public Box3D<T> GetInflated(Vector3D<T> point) { }

	public Box3D<T> GetScaled(Vector3D<T> scale, Vector3D<T> anchor) { }

	public Box3D<T> GetScaled(Vector3D<TScale> scale, Vector3D<T> anchor) { }

	public Box3D<T> GetTranslated(Vector3D<T> distance) { }

	public static bool op_Equality(Box3D<T> value1, Box3D<T> value2) { }

	public static bool op_Inequality(Box3D<T> value1, Box3D<T> value2) { }

}

