namespace System.Numerics;

public struct Quaternion : IEquatable<Quaternion>
{
	public float X; //Field offset: 0x0
	public float Y; //Field offset: 0x4
	public float Z; //Field offset: 0x8
	public float W; //Field offset: 0xC

	public Quaternion(float x, float y, float z, float w) { }

	public override bool Equals(Quaternion other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}

