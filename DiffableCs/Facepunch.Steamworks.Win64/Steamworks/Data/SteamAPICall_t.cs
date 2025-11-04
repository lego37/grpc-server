namespace Steamworks.Data;

internal struct SteamAPICall_t : IEquatable<SteamAPICall_t>, IComparable<SteamAPICall_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(SteamAPICall_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(SteamAPICall_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(SteamAPICall_t a, SteamAPICall_t b) { }

	public static SteamAPICall_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(SteamAPICall_t value) { }

	public static bool op_Inequality(SteamAPICall_t a, SteamAPICall_t b) { }

	public virtual string ToString() { }

}

