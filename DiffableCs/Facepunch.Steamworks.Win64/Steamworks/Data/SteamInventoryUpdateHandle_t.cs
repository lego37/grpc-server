namespace Steamworks.Data;

internal struct SteamInventoryUpdateHandle_t : IEquatable<SteamInventoryUpdateHandle_t>, IComparable<SteamInventoryUpdateHandle_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(SteamInventoryUpdateHandle_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(SteamInventoryUpdateHandle_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(SteamInventoryUpdateHandle_t a, SteamInventoryUpdateHandle_t b) { }

	public static SteamInventoryUpdateHandle_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(SteamInventoryUpdateHandle_t value) { }

	public static bool op_Inequality(SteamInventoryUpdateHandle_t a, SteamInventoryUpdateHandle_t b) { }

	public virtual string ToString() { }

}

