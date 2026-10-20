namespace System.Numerics;

public struct Plane : IEquatable<Plane>
{
	public Vector3 Normal; //Field offset: 0x0
	public float D; //Field offset: 0xC

	public Plane(Vector3 normal, float d) { }

	public override bool Equals(Plane other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}

