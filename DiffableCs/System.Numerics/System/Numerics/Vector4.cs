namespace System.Numerics;

public struct Vector4 : IEquatable<Vector4>, IFormattable
{
	public float X; //Field offset: 0x0
	public float Y; //Field offset: 0x4
	public float Z; //Field offset: 0x8
	public float W; //Field offset: 0xC

	[Intrinsic]
	public Vector4(float x, float y, float z, float w) { }

	public virtual bool Equals(object obj) { }

	[Intrinsic]
	public override bool Equals(Vector4 other) { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	public override string ToString(string format, IFormatProvider formatProvider) { }

}

