namespace Steamworks.Data;

internal struct SteamLeaderboard_t : IEquatable<SteamLeaderboard_t>, IComparable<SteamLeaderboard_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(SteamLeaderboard_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(SteamLeaderboard_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(SteamLeaderboard_t a, SteamLeaderboard_t b) { }

	public static SteamLeaderboard_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(SteamLeaderboard_t value) { }

	public static bool op_Inequality(SteamLeaderboard_t a, SteamLeaderboard_t b) { }

	public virtual string ToString() { }

}

