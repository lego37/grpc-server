namespace Steamworks.Data;

internal struct HTTPCookieContainerHandle : IEquatable<HTTPCookieContainerHandle>, IComparable<HTTPCookieContainerHandle>
{
	public uint Value; //Field offset: 0x0

	public override int CompareTo(HTTPCookieContainerHandle other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(HTTPCookieContainerHandle p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(HTTPCookieContainerHandle a, HTTPCookieContainerHandle b) { }

	public static HTTPCookieContainerHandle op_Implicit(uint value) { }

	public static uint op_Implicit(HTTPCookieContainerHandle value) { }

	public static bool op_Inequality(HTTPCookieContainerHandle a, HTTPCookieContainerHandle b) { }

	public virtual string ToString() { }

}

