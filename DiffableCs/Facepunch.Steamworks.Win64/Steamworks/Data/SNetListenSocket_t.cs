namespace Steamworks.Data;

internal struct SNetListenSocket_t : IEquatable<SNetListenSocket_t>, IComparable<SNetListenSocket_t>
{
	public uint Value; //Field offset: 0x0

	public override int CompareTo(SNetListenSocket_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(SNetListenSocket_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(SNetListenSocket_t a, SNetListenSocket_t b) { }

	public static SNetListenSocket_t op_Implicit(uint value) { }

	public static uint op_Implicit(SNetListenSocket_t value) { }

	public static bool op_Inequality(SNetListenSocket_t a, SNetListenSocket_t b) { }

	public virtual string ToString() { }

}

