namespace Steamworks.Data;

internal struct FriendsGroupID_t : IEquatable<FriendsGroupID_t>, IComparable<FriendsGroupID_t>
{
	public short Value; //Field offset: 0x0

	public override int CompareTo(FriendsGroupID_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(FriendsGroupID_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(FriendsGroupID_t a, FriendsGroupID_t b) { }

	public static FriendsGroupID_t op_Implicit(short value) { }

	public static short op_Implicit(FriendsGroupID_t value) { }

	public static bool op_Inequality(FriendsGroupID_t a, FriendsGroupID_t b) { }

	public virtual string ToString() { }

}

