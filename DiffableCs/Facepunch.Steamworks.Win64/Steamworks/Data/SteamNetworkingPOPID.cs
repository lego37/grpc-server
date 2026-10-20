namespace Steamworks.Data;

internal struct SteamNetworkingPOPID : IEquatable<SteamNetworkingPOPID>, IComparable<SteamNetworkingPOPID>
{
	public uint Value; //Field offset: 0x0

	public override int CompareTo(SteamNetworkingPOPID other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(SteamNetworkingPOPID p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(SteamNetworkingPOPID a, SteamNetworkingPOPID b) { }

	public static SteamNetworkingPOPID op_Implicit(uint value) { }

	public static uint op_Implicit(SteamNetworkingPOPID value) { }

	public static bool op_Inequality(SteamNetworkingPOPID a, SteamNetworkingPOPID b) { }

	public virtual string ToString() { }

}

