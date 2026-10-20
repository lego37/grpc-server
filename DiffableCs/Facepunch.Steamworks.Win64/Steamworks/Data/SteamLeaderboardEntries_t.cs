namespace Steamworks.Data;

internal struct SteamLeaderboardEntries_t : IEquatable<SteamLeaderboardEntries_t>, IComparable<SteamLeaderboardEntries_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(SteamLeaderboardEntries_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(SteamLeaderboardEntries_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(SteamLeaderboardEntries_t a, SteamLeaderboardEntries_t b) { }

	public static SteamLeaderboardEntries_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(SteamLeaderboardEntries_t value) { }

	public static bool op_Inequality(SteamLeaderboardEntries_t a, SteamLeaderboardEntries_t b) { }

	public virtual string ToString() { }

}

