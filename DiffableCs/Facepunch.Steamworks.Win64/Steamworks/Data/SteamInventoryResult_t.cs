namespace Steamworks.Data;

internal struct SteamInventoryResult_t : IEquatable<SteamInventoryResult_t>, IComparable<SteamInventoryResult_t>
{
	public int Value; //Field offset: 0x0

	public override int CompareTo(SteamInventoryResult_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(SteamInventoryResult_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(SteamInventoryResult_t a, SteamInventoryResult_t b) { }

	public static SteamInventoryResult_t op_Implicit(int value) { }

	public static int op_Implicit(SteamInventoryResult_t value) { }

	public static bool op_Inequality(SteamInventoryResult_t a, SteamInventoryResult_t b) { }

	public virtual string ToString() { }

}

