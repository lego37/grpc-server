namespace Steamworks.Data;

internal struct HAuthTicket : IEquatable<HAuthTicket>, IComparable<HAuthTicket>
{
	public uint Value; //Field offset: 0x0

	public override int CompareTo(HAuthTicket other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(HAuthTicket p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(HAuthTicket a, HAuthTicket b) { }

	public static HAuthTicket op_Implicit(uint value) { }

	public static uint op_Implicit(HAuthTicket value) { }

	public static bool op_Inequality(HAuthTicket a, HAuthTicket b) { }

	public virtual string ToString() { }

}

