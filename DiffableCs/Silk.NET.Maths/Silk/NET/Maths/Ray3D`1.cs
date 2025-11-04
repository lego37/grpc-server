namespace Silk.NET.Maths;

[DataContract]
public struct Ray3D : IEquatable<Ray3D`1<T>>
{
	[DataMember]
	public Vector3D<T> Origin; //Field offset: 0x0
	[DataMember]
	public Vector3D<T> Direction; //Field offset: 0x0

	public Ray3D`1(Vector3D<T> origin, Vector3D<T> direction) { }

	public Ray3D<TOther> As() { }

	public override bool Equals(Ray3D<T> other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	[IsReadOnly]
	public Vector3D<T> GetPoint(T distance) { }

	public static bool op_Equality(Ray3D<T> value1, Ray3D<T> value2) { }

	public static bool op_Inequality(Ray3D<T> value1, Ray3D<T> value2) { }

}

