namespace Steamworks.Data;

internal struct PartyBeaconID_t : IEquatable<PartyBeaconID_t>, IComparable<PartyBeaconID_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(PartyBeaconID_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(PartyBeaconID_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(PartyBeaconID_t a, PartyBeaconID_t b) { }

	public static PartyBeaconID_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(PartyBeaconID_t value) { }

	public static bool op_Inequality(PartyBeaconID_t a, PartyBeaconID_t b) { }

	public virtual string ToString() { }

}

