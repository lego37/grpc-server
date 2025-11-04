namespace System.Numerics;

public struct Matrix3x2 : IEquatable<Matrix3x2>
{
	private static readonly Matrix3x2 _identity; //Field offset: 0x0
	public float M11; //Field offset: 0x0
	public float M12; //Field offset: 0x4
	public float M21; //Field offset: 0x8
	public float M22; //Field offset: 0xC
	public float M31; //Field offset: 0x10
	public float M32; //Field offset: 0x14

	private static Matrix3x2() { }

	public Matrix3x2(float m11, float m12, float m21, float m22, float m31, float m32) { }

	public override bool Equals(Matrix3x2 other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}

