namespace Steamworks.Data;

internal struct HSteamUser : IEquatable<HSteamUser>, IComparable<HSteamUser>
{
	public int Value; //Field offset: 0x0

	public override int CompareTo(HSteamUser other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(HSteamUser p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(HSteamUser a, HSteamUser b) { }

	public static HSteamUser op_Implicit(int value) { }

	public static int op_Implicit(HSteamUser value) { }

	public static bool op_Inequality(HSteamUser a, HSteamUser b) { }

	public virtual string ToString() { }

}

