namespace System.Numerics;

public struct Vector3 : IEquatable<Vector3>, IFormattable
{
	public float X; //Field offset: 0x0
	public float Y; //Field offset: 0x4
	public float Z; //Field offset: 0x8

	[Intrinsic]
	public Vector3(float x, float y, float z) { }

	public virtual bool Equals(object obj) { }

	[Intrinsic]
	public override bool Equals(Vector3 other) { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	public override string ToString(string format, IFormatProvider formatProvider) { }

}

