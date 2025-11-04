namespace Steamworks.Data;

internal struct HSteamNetPollGroup : IEquatable<HSteamNetPollGroup>, IComparable<HSteamNetPollGroup>
{
	public uint Value; //Field offset: 0x0

	public override int CompareTo(HSteamNetPollGroup other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(HSteamNetPollGroup p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(HSteamNetPollGroup a, HSteamNetPollGroup b) { }

	public static HSteamNetPollGroup op_Implicit(uint value) { }

	public static uint op_Implicit(HSteamNetPollGroup value) { }

	public static bool op_Inequality(HSteamNetPollGroup a, HSteamNetPollGroup b) { }

	public virtual string ToString() { }

}

