namespace Steamworks.Data;

internal struct HSteamPipe : IEquatable<HSteamPipe>, IComparable<HSteamPipe>
{
	public int Value; //Field offset: 0x0

	public override int CompareTo(HSteamPipe other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(HSteamPipe p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(HSteamPipe a, HSteamPipe b) { }

	public static HSteamPipe op_Implicit(int value) { }

	public static int op_Implicit(HSteamPipe value) { }

	public static bool op_Inequality(HSteamPipe a, HSteamPipe b) { }

	public virtual string ToString() { }

}

