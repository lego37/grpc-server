namespace Steamworks.Data;

internal struct HTTPRequestHandle : IEquatable<HTTPRequestHandle>, IComparable<HTTPRequestHandle>
{
	public uint Value; //Field offset: 0x0

	public override int CompareTo(HTTPRequestHandle other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(HTTPRequestHandle p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(HTTPRequestHandle a, HTTPRequestHandle b) { }

	public static HTTPRequestHandle op_Implicit(uint value) { }

	public static uint op_Implicit(HTTPRequestHandle value) { }

	public static bool op_Inequality(HTTPRequestHandle a, HTTPRequestHandle b) { }

	public virtual string ToString() { }

}

