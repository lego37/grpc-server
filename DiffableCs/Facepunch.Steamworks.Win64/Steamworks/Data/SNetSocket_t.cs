namespace Steamworks.Data;

internal struct SNetSocket_t : IEquatable<SNetSocket_t>, IComparable<SNetSocket_t>
{
	public uint Value; //Field offset: 0x0

	public override int CompareTo(SNetSocket_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(SNetSocket_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(SNetSocket_t a, SNetSocket_t b) { }

	public static SNetSocket_t op_Implicit(uint value) { }

	public static uint op_Implicit(SNetSocket_t value) { }

	public static bool op_Inequality(SNetSocket_t a, SNetSocket_t b) { }

	public virtual string ToString() { }

}

